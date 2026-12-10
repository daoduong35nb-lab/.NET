using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views;

/// <summary>Trang chủ của khách hàng: lời chào, tổng quan đơn hàng, đơn gần đây và tra cứu nhanh mã vận đơn.</summary>
public sealed class ucCustomerHome : UserControl, IRefreshableView
{
    private readonly CustomerPortalService _portal = new();

    private readonly Label _lblGreeting = new()
    {
        Dock = DockStyle.Top, Height = 46, BackColor = Color.Transparent, ForeColor = Color.White,
        Font = new Font("Segoe UI Semibold", 20F), TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly Label _lblSub = new()
    {
        Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent, ForeColor = Color.FromArgb(219, 234, 254),
        Font = new Font("Segoe UI", 11F), TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly KpiCard _kpiTotal = new() { Title = "Tổng số đơn", AccentColor = FlatTheme.Primary };
    private readonly KpiCard _kpiProgress = new() { Title = "Đang xử lý / vận chuyển", AccentColor = FlatTheme.Warning };
    private readonly KpiCard _kpiDelivered = new() { Title = "Đã giao thành công", AccentColor = FlatTheme.Success };
    private readonly KpiCard _kpiProblem = new() { Title = "Thất bại / hoàn / đã hủy", AccentColor = FlatTheme.Danger };

    private readonly DataGridView _grid = new();
    private readonly TextBox _txtTrack = new() { MaxLength = 20, PlaceholderText = "VD: DH20261201-001" };
    private readonly Button _btnTrack = new() { Text = "Tra cứu" };
    private readonly Button _btnTrackDetail = new() { Text = "Xem chi tiết & hành trình", Visible = false };
    private readonly Label _lblTrackResult = new() { Dock = DockStyle.Fill, ForeColor = FlatTheme.TextMuted };

    private Order? _trackedOrder;

    /// <summary>Yêu cầu chuyển sang màn hình khác ("orders", "offices"...). Form cha xử lý.</summary>
    public event Action<string>? NavigateRequested;

    public ucCustomerHome()
    {
        BackColor = FlatTheme.Background;
        BuildLayout();
    }

    // ------------------------------------------------------------------
    // Bố cục
    // ------------------------------------------------------------------

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildBanner(), 0, 0);
        root.Controls.Add(BuildKpiRow(), 0, 2);
        root.Controls.Add(BuildBottomRow(), 0, 4);
        Controls.Add(root);
    }

    private Control BuildBanner()
    {
        var banner = new GradientPanel
        {
            Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(32, 22, 32, 20),
            ColorStart = Color.FromArgb(30, 64, 175), ColorEnd = Color.FromArgb(14, 165, 233), Angle = 15f
        };

        var btnFind = new Button { Text = "📍  Tìm bưu cục gần nhất", Size = new Size(240, 44) };
        var btnOrders = new Button { Text = "📦  Đơn hàng của tôi", Size = new Size(210, 44) };
        StyleBannerButton(btnFind, filled: true);
        StyleBannerButton(btnOrders, filled: false);
        btnFind.Click += (_, _) => NavigateRequested?.Invoke("offices");
        btnOrders.Click += (_, _) => NavigateRequested?.Invoke("orders");

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 48, BackColor = Color.Transparent, WrapContents = false
        };
        actions.Controls.Add(btnFind);
        actions.Controls.Add(btnOrders);

        // Control thêm sau được dock trước: lời chào nằm trên cùng.
        banner.Controls.Add(actions);
        banner.Controls.Add(_lblSub);
        banner.Controls.Add(_lblGreeting);
        return banner;
    }

    private static void StyleBannerButton(Button button, bool filled)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.Cursor = Cursors.Hand;
        button.Font = FlatTheme.BoldFont;
        button.Margin = new Padding(0, 0, 12, 0);
        button.UseVisualStyleBackColor = false;

        if (filled)
        {
            button.BackColor = Color.White;
            button.ForeColor = FlatTheme.PrimaryDark;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
        }
        else
        {
            button.BackColor = Color.FromArgb(59, 130, 246);
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.White;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        }
    }

    private Control BuildKpiRow()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0) };
        for (var i = 0; i < 4; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var cards = new[] { _kpiTotal, _kpiProgress, _kpiDelivered, _kpiProblem };
        for (var i = 0; i < cards.Length; i++)
        {
            cards[i].Dock = DockStyle.Fill;
            cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 12, 0);
            cards[i].Value = "0";
            table.Controls.Add(cards[i], i, 0);
        }

        return table;
    }

    private Control BuildBottomRow()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.Controls.Add(BuildRecentCard(), 0, 0);
        table.Controls.Add(BuildTrackCard(), 1, 0);
        return table;
    }

    private Control BuildRecentCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(16, 14, 16, 8) };

        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.AddRange(
            GridColumns.Text("TrackingCode", "Mã vận đơn", 140),
            GridColumns.Text("CreatedAt", "Ngày tạo", 140, "dd/MM/yyyy HH:mm"),
            GridColumns.Text("ReceiverName", "Người nhận"),
            GridColumns.Text("ShippingFee", "Phí VC", 90, "N0", alignRight: true),
            GridColumns.Text("StatusName", "Trạng thái", 130));
        _grid.CellFormatting += Grid_CellFormatting;
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenDetail((_grid.Rows[e.RowIndex].DataBoundItem as Order)?.OrderId); };

        var title = new Label
        {
            Text = "Đơn hàng gần đây", Dock = DockStyle.Top, Height = 32,
            Font = FlatTheme.HeadingFont, TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(_grid);
        card.Controls.Add(title);
        return card;
    }

    private Control BuildTrackCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(12, 0, 0, 0), Padding = new Padding(18, 14, 18, 14) };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        layout.Controls.Add(new Label
        {
            Text = "Tra cứu hành trình", Dock = DockStyle.Fill, Font = FlatTheme.HeadingFont, TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text = "Nhập mã vận đơn để xem nhanh trạng thái đơn hàng của bạn.",
            Dock = DockStyle.Fill, ForeColor = FlatTheme.TextMuted
        }, 0, 1);

        _txtTrack.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        FlatTheme.StyleInput(_txtTrack);
        layout.Controls.Add(_txtTrack, 0, 2);

        _btnTrack.Dock = DockStyle.Fill;
        _btnTrack.Margin = new Padding(0, 6, 0, 6);
        FlatTheme.StylePrimaryButton(_btnTrack);
        layout.Controls.Add(_btnTrack, 0, 3);

        layout.Controls.Add(_lblTrackResult, 0, 4);

        _btnTrackDetail.Dock = DockStyle.Fill;
        _btnTrackDetail.Margin = new Padding(0, 4, 0, 0);
        FlatTheme.StyleSecondaryButton(_btnTrackDetail);
        layout.Controls.Add(_btnTrackDetail, 0, 5);

        _btnTrack.Click += async (_, _) => await TrackAsync();
        _btnTrackDetail.Click += (_, _) => OpenDetail(_trackedOrder?.OrderId);
        _txtTrack.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            await TrackAsync();
        };

        card.Controls.Add(layout);
        return card;
    }

    // ------------------------------------------------------------------
    // Dữ liệu
    // ------------------------------------------------------------------

    public async Task RefreshDataAsync()
    {
        var user = SessionContext.CurrentUser;
        _lblGreeting.Text = $"Xin chào, {user?.FullName}! 👋";
        _lblSub.Text = "Cần gửi hàng? Hãy tìm bưu cục gần bạn nhất, hoặc theo dõi đơn hàng của bạn ngay tại đây.";

        try
        {
            var summaryTask = _portal.GetMySummaryAsync();
            var recentTask = _portal.GetMyOrdersAsync(null, null, null, null, 1, 6);

            var summary = await summaryTask;
            var recent = await recentTask;
            if (IsDisposed) return;

            _kpiTotal.Value = UiFormat.Number(summary.TotalOrders);
            _kpiTotal.SubText = "Tất cả đơn bạn đã gửi";

            _kpiProgress.Value = UiFormat.Number(summary.InProgress);
            _kpiProgress.SubText = "Chờ xác nhận, đang lấy hoặc đang giao";

            _kpiDelivered.Value = UiFormat.Number(summary.Delivered);
            _kpiDelivered.SubText = $"Đã chi phí vận chuyển: {UiFormat.Money(summary.TotalShippingFee)}";

            _kpiProblem.Value = UiFormat.Number(summary.Problem);
            _kpiProblem.SubText = "Cần liên hệ bưu cục nếu chưa rõ lý do";

            _grid.DataSource = recent.Items.ToList();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "col_StatusName") return;
        if (_grid.Rows[e.RowIndex].DataBoundItem is not Order order) return;

        e.CellStyle.ForeColor = FlatTheme.StatusColor(order.Status);
        e.CellStyle.Font = FlatTheme.BoldFont;
    }

    private async Task TrackAsync()
    {
        _btnTrack.Enabled = false;
        try
        {
            var order = await _portal.TrackAsync(_txtTrack.Text);
            _trackedOrder = order;

            _lblTrackResult.ForeColor = FlatTheme.StatusColor(order.Status);
            _lblTrackResult.Text =
                $"{order.TrackingCode}\r\nTrạng thái: {order.StatusName}\r\n" +
                $"Người nhận: {order.ReceiverName}\r\nĐịa chỉ: {order.ReceiverAddress}";
            _btnTrackDetail.Visible = true;
        }
        catch (BusinessException ex)
        {
            _trackedOrder = null;
            _btnTrackDetail.Visible = false;
            _lblTrackResult.ForeColor = FlatTheme.Danger;
            _lblTrackResult.Text = ex.Message;
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (!IsDisposed) _btnTrack.Enabled = true;
        }
    }

    private async void OpenDetail(int? orderId)
    {
        if (orderId is null) return;

        using var form = new MyOrderDetailForm(orderId.Value);
        form.ShowDialog(FindForm());

        if (form.OrderChanged) await RefreshDataAsync();
    }
}
