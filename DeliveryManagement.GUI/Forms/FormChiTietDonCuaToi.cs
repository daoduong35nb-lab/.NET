using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Chi tiết một đơn hàng của khách: thanh tiến trình trực quan, thông tin đơn và nhật ký hành trình.</summary>
public sealed class MyOrderDetailForm : Form
{
    private readonly CustomerPortalService _portal = new();
    private readonly int _orderId;

    private readonly Label _lblCode = new() { Font = FlatTheme.TitleFont, AutoSize = true };
    private readonly Label _lblStatus = new()
    {
        AutoSize = true, ForeColor = Color.White, Font = FlatTheme.BoldFont, Padding = new Padding(10, 4, 10, 4)
    };
    private readonly OrderProgressBar _progress = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel _info = new()
    {
        ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top
    };
    private readonly DataGridView _grid = new();
    private readonly Button _btnCancel = new() { Text = "Hủy đơn hàng", Visible = false };
    private readonly Button _btnClose = new() { Text = "Đóng" };

    /// <summary>true nếu khách đã hủy đơn trong cửa sổ này (để màn hình cha tải lại danh sách).</summary>
    public bool OrderChanged { get; private set; }

    public MyOrderDetailForm(int orderId)
    {
        _orderId = orderId;

        Text = "Chi tiết đơn hàng";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 680);
        MinimumSize = new Size(900, 600);
        BackColor = FlatTheme.Background;
        ShowInTaskbar = false;

        // Bố cục chính: tiêu đề | tiến trình | thân (thông tin + hành trình) | chân form
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildProgressCard(), 0, 1);
        root.Controls.Add(BuildBody(), 0, 2);
        root.Controls.Add(BuildFooter(), 0, 3);
        Controls.Add(root);

        CancelButton = _btnClose;
        _btnClose.Click += (_, _) => Close();
        _btnCancel.Click += async (_, _) => await CancelOrderAsync();
        Shown += async (_, _) => await LoadAsync();
    }

    private Control BuildHeader()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(20, 12, 20, 8) };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        _lblCode.Margin = new Padding(0, 2, 14, 0);
        _lblStatus.Margin = new Padding(0, 8, 0, 0);
        flow.Controls.Add(_lblCode);
        flow.Controls.Add(_lblStatus);
        card.Controls.Add(flow);
        return card;
    }

    private Control BuildProgressCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(16, 10, 16, 6) };
        card.Controls.Add(_progress);
        card.Controls.Add(new Label
        {
            Text = "Tiến trình đơn hàng", Dock = DockStyle.Top, Height = 28,
            Font = FlatTheme.HeadingFont, TextAlign = ContentAlignment.MiddleLeft
        });
        return card;
    }

    private Control BuildBody()
    {
        _info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        _info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var infoCard = new CardPanel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0, 0, 8, 0) };
        infoCard.Controls.Add(_info);
        infoCard.Controls.Add(SectionTitle("Thông tin đơn hàng"));

        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.AddRange(
            GridColumns.Text("ChangedAt", "Thời gian", 140, "dd/MM/yyyy HH:mm"),
            GridColumns.Text("NewStatusName", "Trạng thái", 130),
            GridColumns.Text("Note", "Ghi chú"));

        var historyCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 16, 16, 8), Margin = new Padding(8, 0, 0, 0) };
        historyCard.Controls.Add(_grid);
        historyCard.Controls.Add(SectionTitle("Nhật ký hành trình"));

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(infoCard, 0, 0);
        body.Controls.Add(historyCard, 1, 0);
        return body;
    }

    private Control BuildFooter()
    {
        FlatTheme.StyleSecondaryButton(_btnClose);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        _btnCancel.ForeColor = FlatTheme.Danger;
        _btnClose.Size = new Size(120, 40);
        _btnCancel.Size = new Size(160, 40);

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 12, 0, 0)
        };
        flow.Controls.Add(_btnClose);
        flow.Controls.Add(_btnCancel);
        return flow;
    }

    private static Label SectionTitle(string text) => new()
    {
        Text = text, Dock = DockStyle.Top, Height = 32, Font = FlatTheme.HeadingFont,
        TextAlign = ContentAlignment.MiddleLeft, ForeColor = FlatTheme.TextPrimary
    };

    // ------------------------------------------------------------------
    // Dữ liệu
    // ------------------------------------------------------------------

    private async Task LoadAsync()
    {
        try
        {
            var order = await _portal.GetMyOrderAsync(_orderId);
            var history = await _portal.GetMyTrackingAsync(_orderId);
            if (IsDisposed) return;

            Render(order, history);
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            UiMessage.ShowError(this, ex);
            Close();
        }
    }

    private void Render(Order o, List<OrderTrackingHistory> history)
    {
        Text = $"Chi tiết đơn {o.TrackingCode}";
        _lblCode.Text = o.TrackingCode;
        _lblStatus.Text = o.StatusName;
        _lblStatus.BackColor = FlatTheme.StatusColor(o.Status);
        _progress.Status = o.Status;

        _info.Controls.Clear();
        _info.RowStyles.Clear();
        _info.RowCount = 0;

        AddInfo("Ngày tạo", $"{o.CreatedAt:dd/MM/yyyy HH:mm}");
        AddInfo("Người nhận", $"{o.ReceiverName}\r\n{o.ReceiverPhone}");
        AddInfo("Địa chỉ nhận", o.ReceiverAddress);
        AddInfo("Khu vực", o.ZoneName);
        AddInfo("Loại hàng", o.GoodsTypeName);
        AddInfo("Khối lượng", $"{o.WeightKg:0.##} kg");
        AddInfo("Phí vận chuyển", UiFormat.Money(o.ShippingFee));
        AddInfo("Tiền thu hộ (COD)", o.CodAmount > 0 ? UiFormat.Money(o.CodAmount) : "Không thu");
        AddInfo("Tài xế phụ trách", o.DriverName is null ? "Chưa phân công" : $"{o.DriverName}  •  {o.DriverPlate}");
        AddInfo("Ghi chú", o.Note);

        if (!string.IsNullOrWhiteSpace(o.FailReason))
            AddInfo("Lý do", o.FailReason, FlatTheme.Danger);

        if (o.DeliveredAt.HasValue)
            AddInfo("Giao lúc", $"{o.DeliveredAt:dd/MM/yyyy HH:mm}", FlatTheme.Success);

        _grid.DataSource = history;
        _btnCancel.Visible = o.Status == OrderStatus.Pending;
    }

    private void AddInfo(string key, string? value, Color? valueColor = null)
    {
        var row = _info.RowCount;
        _info.RowCount = row + 1;
        _info.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _info.Controls.Add(new Label
        {
            Text = key, AutoSize = true, ForeColor = FlatTheme.TextMuted,
            Margin = new Padding(0, 6, 8, 6), MaximumSize = new Size(120, 0)
        }, 0, row);

        _info.Controls.Add(new Label
        {
            Text = string.IsNullOrWhiteSpace(value) ? "—" : value,
            AutoSize = true, MaximumSize = new Size(270, 0), Margin = new Padding(0, 6, 0, 6),
            ForeColor = valueColor ?? FlatTheme.TextPrimary
        }, 1, row);
    }

    private async Task CancelOrderAsync()
    {
        var reason = ReasonInputForm.Ask(this, "Hủy đơn hàng", "Nhập lý do hủy đơn (bắt buộc):");
        if (reason is null) return;

        _btnCancel.Enabled = false;
        try
        {
            await _portal.CancelMyOrderAsync(_orderId, reason);
            OrderChanged = true;
            UiMessage.ShowInfo(this, "Đã hủy đơn hàng.");
            await LoadAsync();
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(this, ex);
        }
        finally
        {
            if (!IsDisposed) _btnCancel.Enabled = true;
        }
    }
}
