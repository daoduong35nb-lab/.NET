namespace DeliveryManagement.DTO.Models;

/// <summary>Thông tin khách hàng nhập ở form Đăng ký tài khoản.</summary>
public class RegistrationRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
