namespace DeliveryManagement.DTO.Enums;

/// <summary>Vai trò người dùng. Giá trị khớp cột Roles.RoleId.</summary>
public enum UserRole
{
    Admin = 1,
    Dispatcher = 2,
    Driver = 3,
    Customer = 4   // Khách hàng tự đăng ký (giao diện người dùng)
}
