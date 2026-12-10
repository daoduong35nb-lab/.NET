namespace DeliveryManagement.DTO.Reports;

/// <summary>Tổng quan đơn hàng của một khách hàng (hiển thị ở Trang chủ của khách).</summary>
public class CustomerOrderSummary
{
    public int TotalOrders { get; set; }

    /// <summary>Đang xử lý: Chờ xác nhận, Đã gán tài xế, Đã lấy hàng, Đang giao.</summary>
    public int InProgress { get; set; }

    public int Delivered { get; set; }

    /// <summary>Giao thất bại, hoàn hàng hoặc đã hủy.</summary>
    public int Problem { get; set; }

    /// <summary>Tổng phí vận chuyển của các đơn đã giao thành công.</summary>
    public decimal TotalShippingFee { get; set; }
}
