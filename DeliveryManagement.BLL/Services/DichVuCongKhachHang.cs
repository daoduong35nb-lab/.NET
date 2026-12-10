using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.DTO.Reports;

namespace DeliveryManagement.BLL.Services;

/// <summary>
/// Nghiệp vụ dành cho KHÁCH HÀNG đã đăng nhập: xem đơn của mình, theo dõi hành trình, hủy đơn chưa xử lý.
/// Mọi truy vấn đều bị ép theo mã khách hàng của phiên đăng nhập, khách không thể xem đơn của người khác.
/// </summary>
public class CustomerPortalService
{
    private const string NotFoundMessage = "Không tìm thấy đơn hàng của bạn.";

    private readonly OrderRepository _orders;
    private readonly ReportRepository _reports;
    private readonly TrackingRepository _tracking;

    public CustomerPortalService(OrderRepository? orders = null, ReportRepository? reports = null, TrackingRepository? tracking = null)
    {
        _orders = orders ?? new OrderRepository();
        _reports = reports ?? new ReportRepository();
        _tracking = tracking ?? new TrackingRepository();
    }

    private static int RequireCustomerId()
    {
        SessionContext.Require(Permission.ViewMyOrders);
        return SessionContext.CustomerId
               ?? throw new PermissionDeniedException("Tài khoản của bạn chưa có hồ sơ khách hàng. Vui lòng liên hệ bưu cục.");
    }

    public Task<CustomerOrderSummary> GetMySummaryAsync() => _reports.GetCustomerSummaryAsync(RequireCustomerId());

    public async Task<PagedResult<Order>> GetMyOrdersAsync(
        OrderStatus? status, string? trackingCode, DateTime? fromDate, DateTime? toDate, int pageIndex, int pageSize)
    {
        var customerId = RequireCustomerId();

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            throw new ValidationException("FromDate", "Ngày bắt đầu không được sau ngày kết thúc.");

        var filter = new OrderSearchFilter
        {
            SenderId = customerId,
            Status = status,
            TrackingCode = string.IsNullOrWhiteSpace(trackingCode) ? null : trackingCode.Trim(),
            FromDate = fromDate,
            ToDate = toDate,
            PageIndex = Math.Max(1, pageIndex),
            PageSize = Math.Clamp(pageSize, 1, 100)
        };

        var items = await _orders.SearchAsync(filter);
        var total = await _orders.CountAsync(filter);
        return new PagedResult<Order>(items, total, filter.PageIndex, filter.PageSize);
    }

    public async Task<Order> GetMyOrderAsync(int orderId)
    {
        var customerId = RequireCustomerId();
        var order = await _orders.GetByIdAsync(orderId);

        // Cùng một thông báo cho "không tồn tại" và "không phải của bạn" để không lộ sự tồn tại của đơn người khác.
        if (order is null || order.SenderId != customerId) throw new BusinessException(NotFoundMessage);
        return order;
    }

    /// <summary>Tra cứu nhanh theo mã vận đơn (chỉ trong các đơn của chính mình).</summary>
    public async Task<Order> TrackAsync(string? trackingCode)
    {
        var customerId = RequireCustomerId();

        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ValidationException("TrackingCode", "Vui lòng nhập mã vận đơn.");

        var order = await _orders.GetByTrackingCodeAsync(trackingCode);
        if (order is null || order.SenderId != customerId) throw new BusinessException(NotFoundMessage);
        return order;
    }

    public async Task<List<OrderTrackingHistory>> GetMyTrackingAsync(int orderId)
    {
        await GetMyOrderAsync(orderId);   // kiểm tra quyền sở hữu
        return await _tracking.GetByOrderIdAsync(orderId);
    }

    /// <summary>Khách tự hủy đơn khi đơn còn "Chờ xác nhận" (chưa gán tài xế). Bắt buộc nhập lý do.</summary>
    public async Task<Order> CancelMyOrderAsync(int orderId, string? reason)
    {
        SessionContext.Require(Permission.CancelMyOrder);
        var order = await GetMyOrderAsync(orderId);

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason)) throw new ValidationException("Reason", "Vui lòng nhập lý do hủy đơn.");
        if (reason.Length > 200) throw new ValidationException("Reason", "Lý do tối đa 200 ký tự.");

        if (order.Status != OrderStatus.Pending)
            throw new BusinessException(
                $"Đơn đang ở trạng thái \"{order.StatusName}\" nên không thể tự hủy. Vui lòng liên hệ bưu cục để được hỗ trợ.");

        var result = await _orders.ChangeStatusAsync(new OrderStatusChange
        {
            OrderId = orderId,
            ExpectedOldStatus = OrderStatus.Pending,
            NewStatus = OrderStatus.Cancelled,
            Note = "Khách hàng hủy đơn: " + reason,
            FailReason = reason,
            ChangedBy = SessionContext.UserId
        });

        if (result != StatusChangeResult.Success)
            throw new BusinessException("Đơn hàng vừa được bưu cục xử lý nên không thể hủy. Vui lòng tải lại danh sách.");

        return await GetMyOrderAsync(orderId);
    }
}
