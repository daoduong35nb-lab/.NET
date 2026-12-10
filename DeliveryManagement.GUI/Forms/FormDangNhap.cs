using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DAL;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>
/// Cửa vào của ứng dụng Tốc Hành Express: một cửa sổ có hai tab đồng bộ giao diện - Đăng nhập và Đăng ký.
/// Khách hàng có thể tự đăng ký rồi được đăng nhập luôn; nhân viên (Admin / Điều phối / Tài xế) đăng nhập ở tab đầu.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthService _auth = new();
    private readonly RegistrationService _registration = new();
    private readonly Dictionary<string, Control> _registerFields = new();

    private bool _isRegisterMode;
    private bool _dragging;
    private Point _dragCursorStart;
    private Point _dragFormStart;

    public LoginForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        FlatTheme.StylePrimaryButton(btnLogin);
        FlatTheme.StylePrimaryButton(btnRegister);
        btnLogin.Font = new Font("Segoe UI Semibold", 11F);
        btnRegister.Font = new Font("Segoe UI Semibold", 11F);

        foreach (var box in new[]
                 {
                     txtUsername, txtPassword, txtFullName, txtPhone, txtEmail,
                     txtAddress, txtRegUsername, txtRegPassword, txtConfirm
                 })
            FlatTheme.StyleInput(box);

        _registerFields["FullName"] = txtFullName;
        _registerFields["Phone"] = txtPhone;
        _registerFields["Email"] = txtEmail;
        _registerFields["Address"] = txtAddress;
        _registerFields["Username"] = txtRegUsername;
        _registerFields["Password"] = txtRegPassword;
        _registerFields["ConfirmPassword"] = txtConfirm;

        // Cửa sổ không có thanh tiêu đề: cho phép kéo bằng cách giữ chuột trên nền.
        foreach (var control in new Control[] { brandArt, pnlRight, lblTitle, lblSubtitle })
            EnableDrag(control);

        lblClose.Click += (_, _) => CancelAndClose();
        lblClose.MouseEnter += (_, _) => lblClose.ForeColor = FlatTheme.Danger;
        lblClose.MouseLeave += (_, _) => lblClose.ForeColor = FlatTheme.TextMuted;

        lblTabLogin.Click += (_, _) => ShowMode(false);
        lblTabRegister.Click += (_, _) => ShowMode(true);
        lblGoRegister.Click += (_, _) => ShowMode(true);
        lblGoLogin.Click += (_, _) => ShowMode(false);

        chkShowPassword.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        chkShowRegPassword.CheckedChanged += (_, _) =>
        {
            txtRegPassword.UseSystemPasswordChar = !chkShowRegPassword.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShowRegPassword.Checked;
        };
        txtRegPassword.TextChanged += (_, _) => UpdateStrength();

        btnLogin.Click += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) CancelAndClose(); };
        Shown += LoginForm_Shown;

        ShowMode(false);
    }

    private void CancelAndClose()
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ------------------------------------------------------------------
    // Chuyển giữa Đăng nhập / Đăng ký
    // ------------------------------------------------------------------

    private void ShowMode(bool register)
    {
        _isRegisterMode = register;
        errorProvider.Clear();
        lblError.Text = string.Empty;
        lblRegError.Text = string.Empty;

        pnlLogin.Visible = !register;
        pnlRegister.Visible = register;

        lblTitle.Text = register ? "Tạo tài khoản" : "Đăng nhập";
        lblSubtitle.Text = register
            ? "Đăng ký miễn phí để gửi hàng và theo dõi đơn hàng của bạn."
            : "Chào mừng bạn quay lại Tốc Hành Express.";

        lblTabLogin.ForeColor = register ? FlatTheme.TextMuted : FlatTheme.Primary;
        lblTabRegister.ForeColor = register ? FlatTheme.Primary : FlatTheme.TextMuted;
        pnlTabIndicator.Left = register ? lblTabRegister.Left : lblTabLogin.Left;
        pnlTabIndicator.Width = register ? lblTabRegister.Width : lblTabLogin.Width;

        AcceptButton = register ? btnRegister : btnLogin;
        (register ? txtFullName : txtUsername).Focus();
    }

    private void UpdateStrength()
    {
        var password = txtRegPassword.Text;
        if (password.Length == 0)
        {
            lblStrength.Text = string.Empty;
            return;
        }

        var score = 0;
        if (password.Length >= 8) score++;
        if (password.Any(char.IsLower)) score++;
        if (password.Any(char.IsUpper)) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(c => !char.IsLetterOrDigit(c))) score++;

        if (score <= 2)
        {
            lblStrength.Text = "Độ mạnh: Yếu";
            lblStrength.ForeColor = FlatTheme.Danger;
        }
        else if (score == 3)
        {
            lblStrength.Text = "Độ mạnh: Trung bình";
            lblStrength.ForeColor = FlatTheme.Warning;
        }
        else
        {
            lblStrength.Text = "Độ mạnh: Mạnh";
            lblStrength.ForeColor = FlatTheme.Success;
        }
    }

    private async void LoginForm_Shown(object? sender, EventArgs e)
    {
        txtUsername.Focus();

        var connected = await DbConnectionFactory.TestConnectionAsync();
        if (IsDisposed) return;

        lblDbStatus.ForeColor = connected ? FlatTheme.Success : FlatTheme.Danger;
        lblDbStatus.Text = connected
            ? "● Đã kết nối cơ sở dữ liệu"
            : "● Không kết nối được cơ sở dữ liệu. Hãy kiểm tra SQL Server và file appsettings.json.";
    }

    // ------------------------------------------------------------------
    // Đăng nhập
    // ------------------------------------------------------------------

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();
        lblError.Text = string.Empty;
        SetBusy(true);

        try
        {
            await _auth.LoginAsync(txtUsername.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ValidationException ex)
        {
            foreach (var (field, message) in ex.Errors)
                errorProvider.SetError(field == "Password" ? txtPassword : txtUsername, message);
        }
        catch (Exception ex)
        {
            if (!ErrorMessageHelper.IsExpected(ex)) Logger.Error(ex, "Đăng nhập");
            lblError.Text = ErrorMessageHelper.ToUserMessage(ex);

            txtPassword.Clear();
            txtPassword.Focus();
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    // ------------------------------------------------------------------
    // Đăng ký -> đăng nhập luôn
    // ------------------------------------------------------------------

    private async void BtnRegister_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();
        lblRegError.Text = string.Empty;
        SetBusy(true);

        try
        {
            var request = new RegistrationRequest
            {
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text,
                Username = txtRegUsername.Text,
                Password = txtRegPassword.Text,
                ConfirmPassword = txtConfirm.Text
            };

            await _registration.RegisterAsync(request);
            await _auth.LoginAsync(request.Username, request.Password);   // đăng ký xong vào luôn cổng khách hàng
            DialogResult = DialogResult.OK;
        }
        catch (ValidationException ex)
        {
            Control? first = null;
            foreach (var (field, message) in ex.Errors)
            {
                if (!_registerFields.TryGetValue(field, out var control)) continue;
                errorProvider.SetError(control, message);
                first ??= control;
            }

            first?.Focus();
            if (first is null) lblRegError.Text = ex.Message;
        }
        catch (Exception ex)
        {
            if (!ErrorMessageHelper.IsExpected(ex)) Logger.Error(ex, "Đăng ký");
            lblRegError.Text = ErrorMessageHelper.ToUserMessage(ex);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        pnlLogin.Enabled = !busy;
        pnlRegister.Enabled = !busy;
        lblTabLogin.Enabled = !busy;
        lblTabRegister.Enabled = !busy;

        btnLogin.Text = busy && !_isRegisterMode ? "ĐANG ĐĂNG NHẬP..." : "ĐĂNG NHẬP";
        btnRegister.Text = busy && _isRegisterMode ? "ĐANG TẠO TÀI KHOẢN..." : "ĐĂNG KÝ TÀI KHOẢN";
    }

    private void EnableDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            _dragCursorStart = Cursor.Position;
            _dragFormStart = Location;
        };

        control.MouseMove += (_, _) =>
        {
            if (!_dragging) return;
            var now = Cursor.Position;
            Location = new Point(_dragFormStart.X + now.X - _dragCursorStart.X,
                                 _dragFormStart.Y + now.Y - _dragCursorStart.Y);
        };

        control.MouseUp += (_, _) => _dragging = false;
    }
}
