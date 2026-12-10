using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views;

/// <summary>Hồ sơ của tôi: xem và cập nhật thông tin cá nhân, đổi mật khẩu.</summary>
public sealed class ucMyProfile : UserControl, IRefreshableView
{
    private readonly ProfileService _profile = new();
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly Dictionary<string, Control> _fieldMap = new();

    private readonly Label _lblCode = new() { AutoSize = true, Font = FlatTheme.BoldFont };
    private readonly Label _lblUsername = new() { AutoSize = true, Font = FlatTheme.BoldFont };
    private readonly Label _lblSince = new() { AutoSize = true, Font = FlatTheme.BoldFont };
    private readonly TextBox _txtName = new() { MaxLength = 100 };
    private readonly TextBox _txtPhone = new() { MaxLength = 20 };
    private readonly TextBox _txtEmail = new() { MaxLength = 100 };
    private readonly TextBox _txtAddress = new() { MaxLength = 255 };
    private readonly Button _btnSave = new() { Text = "Lưu thay đổi" };
    private readonly Button _btnPassword = new() { Text = "Đổi mật khẩu" };
    private readonly Label _lblMessage = new() { AutoSize = false };

    public ucMyProfile()
    {
        BackColor = FlatTheme.Background;
        _errors.ContainerControl = this;
        BuildLayout();

        _fieldMap["FullName"] = _txtName;
        _fieldMap["Phone"] = _txtPhone;
        _fieldMap["Email"] = _txtEmail;
        _fieldMap["Address"] = _txtAddress;

        _btnSave.Click += async (_, _) => await SaveAsync();
        _btnPassword.Click += (_, _) =>
        {
            using var dialog = new ChangePasswordForm();
            dialog.ShowDialog(FindForm());
        };
    }

    private void BuildLayout()
    {
        var card = new CardPanel { Location = new Point(0, 0), Size = new Size(660, 500), Padding = new Padding(0) };

        card.Controls.Add(new Label
        {
            Text = "Hồ sơ của tôi", Location = new Point(28, 20), AutoSize = true, Font = FlatTheme.TitleFont
        });
        card.Controls.Add(new Label
        {
            Text = "Thông tin này giúp bưu cục liên hệ với bạn khi giao nhận hàng.",
            Location = new Point(30, 62), AutoSize = true, ForeColor = FlatTheme.TextMuted
        });

        AddInfo(card, "Mã khách hàng", _lblCode, 28, 104);
        AddInfo(card, "Tên đăng nhập", _lblUsername, 230, 104);
        AddInfo(card, "Tham gia từ", _lblSince, 460, 104);

        AddField(card, "Họ và tên *", _txtName, 28, 158, 604);
        AddField(card, "Số điện thoại *", _txtPhone, 28, 224, 292);
        AddField(card, "Email", _txtEmail, 340, 224, 292);
        AddField(card, "Địa chỉ *", _txtAddress, 28, 290, 604);

        _btnSave.SetBounds(28, 366, 180, 46);
        _btnPassword.SetBounds(220, 366, 180, 46);
        FlatTheme.StylePrimaryButton(_btnSave);
        FlatTheme.StyleSecondaryButton(_btnPassword);
        card.Controls.Add(_btnSave);
        card.Controls.Add(_btnPassword);

        _lblMessage.SetBounds(28, 426, 604, 48);
        card.Controls.Add(_lblMessage);

        var host = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        host.Controls.Add(card);
        Controls.Add(host);
    }

    private static void AddInfo(Control parent, string caption, Label value, int x, int y)
    {
        parent.Controls.Add(new Label { Text = caption, Location = new Point(x, y), AutoSize = true, ForeColor = FlatTheme.TextMuted });
        value.Location = new Point(x, y + 22);
        parent.Controls.Add(value);
    }

    private static void AddField(Control parent, string caption, TextBox box, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = caption, Location = new Point(x, y), AutoSize = true, ForeColor = FlatTheme.TextMuted });
        FlatTheme.StyleInput(box);
        box.SetBounds(x, y + 24, width, 30);
        parent.Controls.Add(box);
    }

    // ------------------------------------------------------------------

    public async Task RefreshDataAsync()
    {
        _errors.Clear();
        _lblMessage.Text = string.Empty;

        try
        {
            var customer = await _profile.GetMyProfileAsync();
            if (IsDisposed) return;
            Fill(customer);
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
    }

    private void Fill(Customer customer)
    {
        _lblCode.Text = customer.CustomerCode;
        _lblUsername.Text = SessionContext.CurrentUser?.Username ?? "—";
        _lblSince.Text = customer.CreatedAt.ToString("dd/MM/yyyy");

        _txtName.Text = customer.FullName;
        _txtPhone.Text = customer.Phone;
        _txtEmail.Text = customer.Email ?? string.Empty;
        _txtAddress.Text = customer.Address;
    }

    private async Task SaveAsync()
    {
        _errors.Clear();
        _lblMessage.Text = string.Empty;
        _btnSave.Enabled = false;

        try
        {
            await _profile.UpdateMyProfileAsync(_txtName.Text, _txtPhone.Text, _txtEmail.Text, _txtAddress.Text);

            _lblMessage.ForeColor = FlatTheme.Success;
            _lblMessage.Text = "✓ Đã lưu thay đổi.";
            await RefreshDataAsync();
            _lblMessage.ForeColor = FlatTheme.Success;
            _lblMessage.Text = "✓ Đã lưu thay đổi.";
        }
        catch (ValidationException ex)
        {
            Control? first = null;
            foreach (var (field, message) in ex.Errors)
            {
                if (!_fieldMap.TryGetValue(field, out var control)) continue;
                _errors.SetError(control, message);
                first ??= control;
            }

            first?.Focus();
            if (first is null) UiMessage.ShowError(FindForm(), ex);
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (!IsDisposed) _btnSave.Enabled = true;
        }
    }
}
