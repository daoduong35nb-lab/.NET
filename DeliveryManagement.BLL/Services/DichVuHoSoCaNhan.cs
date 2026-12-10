using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Hồ sơ cá nhân của khách hàng đang đăng nhập.</summary>
public class ProfileService
{
    private readonly CustomerRepository _customers;
    private readonly UserRepository _users;

    public ProfileService(CustomerRepository? customers = null, UserRepository? users = null)
    {
        _customers = customers ?? new CustomerRepository();
        _users = users ?? new UserRepository();
    }

    private static int RequireCustomerId()
    {
        SessionContext.Require(Permission.ManageMyProfile);
        return SessionContext.CustomerId
               ?? throw new PermissionDeniedException("Tài khoản của bạn chưa có hồ sơ khách hàng.");
    }

    public async Task<Customer> GetMyProfileAsync() =>
        await _customers.GetByIdAsync(RequireCustomerId()) ?? throw new BusinessException("Không tìm thấy hồ sơ khách hàng.");

    public async Task UpdateMyProfileAsync(string? fullName, string? phone, string? email, string? address)
    {
        var customerId = RequireCustomerId();

        fullName = (fullName ?? string.Empty).Trim();
        phone = PhoneHelper.Normalize(phone);
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        address = (address ?? string.Empty).Trim();

        new ValidationBuilder()
            .Required("FullName", fullName, "Họ và tên", 100)
            .Phone("Phone", phone, "Số điện thoại")
            .Email("Email", email)
            .Required("Address", address, "Địa chỉ", 255)
            .ThrowIfInvalid();

        var other = await _customers.GetByPhoneAsync(phone);
        if (other != null && other.CustomerId != customerId)
            throw new ValidationException("Phone", "Số điện thoại này đã được dùng cho hồ sơ khác.");

        var customer = await _customers.GetByIdAsync(customerId) ?? throw new BusinessException("Không tìm thấy hồ sơ khách hàng.");
        customer.FullName = fullName;
        customer.Phone = phone;
        customer.Email = email;
        customer.Address = address;
        await _customers.UpdateAsync(customer);

        var user = await _users.GetByIdAsync(SessionContext.UserId);
        if (user != null)
        {
            user.FullName = fullName;
            user.Phone = phone;
            user.Email = email;
            await _users.UpdateAsync(user);
        }

        SessionContext.UpdateCurrentProfile(fullName, phone, email);
    }
}
