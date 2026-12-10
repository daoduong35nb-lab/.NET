using System.Drawing.Drawing2D;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Views;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Forms;

/// <summary>
/// Cổng KHÁCH HÀNG của Tốc Hành Express (khác giao diện sidebar tối của nhân viên): thanh điều hướng ngang
/// với Trang chủ, Đơn hàng của tôi, Tìm bưu cục, Hồ sơ của tôi. Các màn hình được tạo một lần rồi chỉ ẩn/hiện.
/// </summary>
public partial class CustomerPortalForm : Form, ILogoutAware
{
    private sealed record PortalModule(string Key, string Title, Func<Control> Factory);

    private readonly AuthService _auth = new();
    private readonly Dictionary<string, Control> _views = new();
    private readonly Dictionary<string, TopNavButton> _buttons = new();
    private readonly List<PortalModule> _modules;

    public bool LogoutRequested { get; private set; }

    public CustomerPortalForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) { _modules = new(); return; }

        _modules = new List<PortalModule>
        {
            new("home", "Trang chủ", CreateHome),
            new("orders", "Đơn hàng của tôi", () => new ucMyOrders()),
            new("offices", "Tìm bưu cục", () => new ucPostOfficeFinder()),
            new("profile", "Hồ sơ của tôi", () => new ucMyProfile())
        };

        MakeRound(lblAvatar);
        MakeRound(lblLogo);
        FlatTheme.StyleSecondaryButton(btnLogout);
        ApplyUserInfo();
        BuildNavigation();

        btnLogout.Click += BtnLogout_Click;
        FormClosing += CustomerPortalForm_FormClosing;
        FormClosed += (_, _) => SessionContext.SessionChanged -= OnSessionChanged;
        SessionContext.SessionChanged += OnSessionChanged;
        Shown += (_, _) => ShowModule("home");
    }

    private Control CreateHome()
    {
        var home = new ucCustomerHome();
        home.NavigateRequested += ShowModule;   // các nút nhanh trên Trang chủ chuyển sang màn hình khác
        return home;
    }

    // ------------------------------------------------------------------
    // Điều hướng
    // ------------------------------------------------------------------

    private void BuildNavigation()
    {
        foreach (var module in _modules)
        {
            var button = new TopNavButton { Text = module.Title, Margin = new Padding(0) };
            button.Click += (_, _) => ShowModule(module.Key);
            _buttons[module.Key] = button;
            flowNav.Controls.Add(button);
        }
    }

    private void ShowModule(string key)
    {
        var module = _modules.FirstOrDefault(m => m.Key == key);
        if (module is null) return;

        if (!_views.TryGetValue(key, out var view))
        {
            view = module.Factory();
            view.Dock = DockStyle.Fill;
            view.Visible = false;
            pnlContent.Controls.Add(view);
            _views[key] = view;
        }

        foreach (var (otherKey, other) in _views)
            other.Visible = otherKey == key;

        view.BringToFront();

        foreach (var (buttonKey, button) in _buttons)
            button.Selected = buttonKey == key;

        if (view is IRefreshableView refreshable)
            _ = RefreshSafeAsync(refreshable);
    }

    private async Task RefreshSafeAsync(IRefreshableView view)
    {
        try
        {
            await view.RefreshDataAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(this, ex);
        }
    }

    // ------------------------------------------------------------------
    // Người dùng
    // ------------------------------------------------------------------

    private void OnSessionChanged(object? sender, EventArgs e)
    {
        if (!IsDisposed && SessionContext.IsAuthenticated) ApplyUserInfo();
    }

    private void ApplyUserInfo()
    {
        var user = SessionContext.CurrentUser;
        if (user is null) return;

        lblUserName.Text = user.FullName;
        lblUserRole.Text = "Tài khoản khách hàng";

        var lastWord = user.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        lblAvatar.Text = string.IsNullOrEmpty(lastWord) ? "K" : lastWord[..1].ToUpperInvariant();
    }

    private static void MakeRound(Label label)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(0, 0, label.Width, label.Height);
        label.Region = new Region(path);
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (!UiMessage.Confirm(this, "Bạn có chắc muốn đăng xuất?")) return;

        _auth.Logout();
        LogoutRequested = true;
        Close();
    }

    private void CustomerPortalForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!LogoutRequested && e.CloseReason == CloseReason.UserClosing &&
            !UiMessage.Confirm(this, "Bạn có chắc muốn thoát ứng dụng?"))
        {
            e.Cancel = true;
        }
    }

    /// <summary>Đường kẻ mảnh dưới thanh header để tách khỏi nội dung.</summary>
    private void PnlHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(FlatTheme.Border);
        e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
    }
}
