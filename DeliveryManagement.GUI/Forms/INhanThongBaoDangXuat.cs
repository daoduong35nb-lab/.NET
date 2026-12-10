namespace DeliveryManagement.GUI.Forms;

/// <summary>Form "vỏ" của ứng dụng (màn hình nhân viên hoặc cổng khách hàng) cho biết người dùng có bấm Đăng xuất không.</summary>
public interface ILogoutAware
{
    bool LogoutRequested { get; }
}
