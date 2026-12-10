using System.Text.RegularExpressions;
using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>
/// Khách hàng tự đăng ký tài khoản. Tạo đồng thời tài khoản đăng nhập (vai trò Khách hàng) và hồ sơ khách hàng
/// trong một transaction. Chưa xác minh số điện thoại bằng OTP nên số điện thoại đã có hồ sơ tại bưu cục
/// KHÔNG được tự động liên kết (tránh lộ lịch sử đơn của người khác).
/// </summary>
public class RegistrationService
{
    private static readonly Regex UsernamePattern = new(@"^[A-Za-z0-9_.]{3,50}$", RegexOptions.Compiled);

    private readonly UserRepository _users;
    private readonly CustomerRepository _customers;
    private readonly AccountRepository _accounts;

    public RegistrationService(UserRepository? users = null, CustomerRepository? customers = null, AccountRepository? accounts = null)
    {
        _users = users ?? new UserRepository();
        _customers = customers ?? new CustomerRepository();
        _accounts = accounts ?? new AccountRepository();
    }

    /// <summary>Đăng ký tài khoản mới. Lỗi nhập liệu được ném dưới dạng ValidationException (khóa = tên thuộc tính của RegistrationRequest).</summary>
    public async Task<User> RegisterAsync(RegistrationRequest request)
    {
        request.FullName = (request.FullName ?? string.Empty).Trim();
        request.Phone = PhoneHelper.Normalize(request.Phone);
        request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        request.Address = (request.Address ?? string.Empty).Trim();
        request.Username = (request.Username ?? string.Empty).Trim();

        var strengthError = PasswordHasher.ValidateStrength(request.Password);

        new ValidationBuilder()
            .Required(nameof(RegistrationRequest.FullName), request.FullName, "Họ và tên", 100)
            .Phone(nameof(RegistrationRequest.Phone), request.Phone, "Số điện thoại")
            .Email(nameof(RegistrationRequest.Email), request.Email)
            .Required(nameof(RegistrationRequest.Address), request.Address, "Địa chỉ", 255)
            .Check(UsernamePattern.IsMatch(request.Username), nameof(RegistrationRequest.Username),
                "Tên đăng nhập gồm 3-50 ký tự: chữ, số, dấu chấm hoặc gạch dưới.")
            .Check(strengthError is null, nameof(RegistrationRequest.Password), strengthError ?? string.Empty)
            .Check(request.Password == request.ConfirmPassword, nameof(RegistrationRequest.ConfirmPassword),
                "Mật khẩu nhập lại không khớp.")
            .ThrowIfInvalid();

        if (await _users.UsernameExistsAsync(request.Username))
            throw new ValidationException(nameof(RegistrationRequest.Username), "Tên đăng nhập đã được sử dụng.");

        var existing = await _customers.GetByPhoneAsync(request.Phone);
        if (existing != null)
        {
            throw new ValidationException(nameof(RegistrationRequest.Phone), existing.UserId.HasValue
                ? "Số điện thoại này đã đăng ký tài khoản. Hãy đăng nhập hoặc dùng số khác."
                : "Số điện thoại này đã có hồ sơ khách hàng tại bưu cục. Vui lòng liên hệ bưu cục để liên kết tài khoản, hoặc dùng số khác.");
        }

        var salt = PasswordHasher.GenerateSalt();
        var user = new User
        {
            Username = request.Username,
            PasswordSalt = salt,
            PasswordHash = PasswordHasher.Hash(request.Password, salt),
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            Role = UserRole.Customer,
            IsActive = true
        };

        var customer = new Customer
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address
        };

        try
        {
            var result = await _accounts.RegisterCustomerAsync(user, customer);
            user.UserId = result.UserId;
            user.CustomerId = result.CustomerId;
        }
        catch (DataAccessException ex) when (ex.IsDuplicateKey)
        {
            // Hai người đăng ký cùng lúc với cùng tên đăng nhập.
            throw new ValidationException(nameof(RegistrationRequest.Username), "Tên đăng nhập đã được sử dụng.");
        }

        user.PasswordHash = string.Empty;
        user.PasswordSalt = string.Empty;
        return user;
    }
}
