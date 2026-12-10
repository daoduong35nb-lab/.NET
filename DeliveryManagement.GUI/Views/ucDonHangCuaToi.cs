using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views;

/// <summary>Đơn hàng của tôi: danh sách đơn của chính khách hàng, lọc theo mã / trạng thái / ngày, xem chi tiết, hủy đơn chưa xử lý.</summary>
public sealed class ucMyOrders : UserControl, IRefreshableView
{
    private const int PageSize = 15;

    private readonly CustomerPortalService _portal = new();

    private readonly TextBox _txtCode = new() { MaxLength = 20, PlaceholderText = "Nhập mã vận đơn..." };
    private readonly ComboBox _cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpFrom = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
    private readonly DateTimePicker _dtpTo = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
    private readonly Button _btnSearch = new() { Text = "Tìm kiếm", Size = new Size(100, 34) };
    private readonly Button _btnReset = new() { Text = "Đặt lại", Size = new Size(100, 34) };
    private readonly Button _btnDetail = new() { Text = "Xem chi tiết", Size = new Size(140, 36) };
    private readonly Button _btnCancel = new() { Text = "Hủy đơn", Size = new Size(110, 36) };
    private readonly Button _btnPrev = new() { Text = "‹", Size = new Size(40, 32) };
    private readonly Button _btnNext = new() { Text = "›", Size = new Size(40, 32) };
    private readonly Label _lblSummary = new() { Dock = DockStyle.Fill, ForeColor = FlatTheme.TextMuted, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _lblPage = new() { Text = "Trang 1/1", Size = new Size(100, 32), TextAlign = ContentAlignment.MiddleCenter };
    private readonly DataGridView _grid = new();

    private OrderStatus? _status;
    private string? _code;
    private DateTime? _from;
    private DateTime? _to;
    private int _pageIndex = 1;
    private int _totalPages = 1;
    private int _totalCount;
    private int _loadVersion;
    private int? _keepSelectionId;
    private bool _busy;
    private bool _suspendUi;
    private bool _suppressSearch;

    public ucMyOrders()
    {
        BackColor = FlatTheme.Background;
        BuildLayout();

        _cboStatus.Items.Add("Tất cả trạng thái");
        foreach (var status in Enum.GetValues<OrderStatus>())
            _cboStatus.Items.Add(status.ToDisplayName());
        _cboStatus.SelectedIndex = 0;

        _btnSearch.Click += async (_, _) => await SearchAsync();
        _btnReset.Click += async (_, _) => { ResetFilters(); await SearchAsync(); };
        _txtCode.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            _ = SearchAsync();
        };
        _cboStatus.SelectedIndexChanged += async (_, _) => { if (!_suppressSearch) await SearchAsync(); };

        _btnPrev.Click += async (_, _) => await LoadPageAsync(_pageIndex - 1);
        _btnNext.Click += async (_, _) => await LoadPageAsync(_pageIndex + 1);
        _btnDetail.Click += (_, _) => ShowDetail();
        _btnCancel.Click += async (_, _) => await CancelSelectedAsync();

        _grid.SelectionChanged += (_, _) => UpdateButtons();
        _grid.CellFormatting += Grid_CellFormatting;
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ShowDetail(); };

        UpdateButtons();
    }

    private Order? SelectedOrder => _grid.CurrentRow?.DataBoundItem as Order;

    // ------------------------------------------------------------------
    // Bố cục
    // ------------------------------------------------------------------

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        root.Controls.Add(BuildFilterCard(), 0, 0);
        root.Controls.Add(BuildToolbar(), 0, 1);
        root.Controls.Add(BuildGridCard(), 0, 2);
        root.Controls.Add(BuildPaging(), 0, 3);
        Controls.Add(root);
    }

    private Control BuildFilterCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(16, 10, 16, 10) };

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 2 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddField(table, 0, "Mã vận đơn", _txtCode);
        AddField(table, 1, "Trạng thái", _cboStatus);
        AddField(table, 2, "Từ ngày", _dtpFrom);
        AddField(table, 3, "Đến ngày", _dtpTo);

        FlatTheme.StylePrimaryButton(_btnSearch);
        FlatTheme.StyleSecondaryButton(_btnReset);
        _btnSearch.Margin = new Padding(0, 0, 8, 0);
        _btnReset.Margin = new Padding(0);

        var buttons = new FlowLayoutPanel { Anchor = AnchorStyles.Left, AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        buttons.Controls.Add(_btnSearch);
        buttons.Controls.Add(_btnReset);
        table.Controls.Add(buttons, 4, 1);

        card.Controls.Add(table);
        return card;
    }

    private static void AddField(TableLayoutPanel table, int column, string caption, Control control)
    {
        table.Controls.Add(new Label { Text = caption, AutoSize = true, ForeColor = FlatTheme.TextMuted }, column, 0);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 0, 10, 0);
        table.Controls.Add(control, column, 1);
    }

    private Control BuildToolbar()
    {
        FlatTheme.StylePrimaryButton(_btnDetail);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        _btnCancel.ForeColor = FlatTheme.Danger;
        _btnDetail.Margin = new Padding(0, 0, 8, 0);
        _btnCancel.Margin = new Padding(0, 0, 8, 0);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 8), WrapContents = false };
        flow.Controls.Add(_btnDetail);
        flow.Controls.Add(_btnCancel);
        flow.Controls.Add(new Label
        {
            Text = "Bạn chỉ có thể tự hủy đơn khi đơn còn ở trạng thái \"Chờ xác nhận\".",
            AutoSize = true, ForeColor = FlatTheme.TextMuted, Margin = new Padding(12, 9, 0, 0)
        });
        return flow;
    }

    private Control BuildGridCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(1) };

        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.AddRange(
            GridColumns.Text("TrackingCode", "Mã vận đơn", 140),
            GridColumns.Text("CreatedAt", "Ngày tạo", 140, "dd/MM/yyyy HH:mm"),
            GridColumns.Text("ReceiverName", "Người nhận", 150),
            GridColumns.Text("ReceiverAddress", "Địa chỉ nhận"),
            GridColumns.Text("ShippingFee", "Phí VC", 90, "N0", alignRight: true),
            GridColumns.Text("CodAmount", "COD", 100, "N0", alignRight: true),
            GridColumns.Text("StatusName", "Trạng thái", 130),
            GridColumns.Text("DriverName", "Tài xế", 140));

        card.Controls.Add(_grid);
        return card;
    }

    private Control BuildPaging()
    {
        FlatTheme.StyleSecondaryButton(_btnPrev);
        FlatTheme.StyleSecondaryButton(_btnNext);
        _btnPrev.Margin = new Padding(0, 0, 6, 0);
        _btnNext.Margin = new Padding(6, 0, 0, 0);
        _lblPage.Margin = new Padding(0);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        flow.Controls.Add(_btnPrev);
        flow.Controls.Add(_lblPage);
        flow.Controls.Add(_btnNext);

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        panel.Controls.Add(_lblSummary);
        panel.Controls.Add(flow);
        return panel;
    }

    // ------------------------------------------------------------------
    // Tìm kiếm & phân trang
    // ------------------------------------------------------------------

    private void ResetFilters()
    {
        _suppressSearch = true;
        _txtCode.Clear();
        _cboStatus.SelectedIndex = 0;
        _dtpFrom.Checked = false;
        _dtpTo.Checked = false;
        _suppressSearch = false;
    }

    private async Task SearchAsync()
    {
        _code = string.IsNullOrWhiteSpace(_txtCode.Text) ? null : _txtCode.Text.Trim();
        _status = _cboStatus.SelectedIndex > 0 ? (OrderStatus)(_cboStatus.SelectedIndex - 1) : null;
        _from = _dtpFrom.Checked ? _dtpFrom.Value.Date : null;
        _to = _dtpTo.Checked ? _dtpTo.Value.Date : null;
        _keepSelectionId = null;
        await LoadPageAsync(1);
    }

    public Task RefreshDataAsync()
    {
        _keepSelectionId = SelectedOrder?.OrderId;
        return LoadPageAsync(_pageIndex);
    }

    private async Task LoadPageAsync(int page)
    {
        var version = ++_loadVersion;
        SetBusy(true);

        try
        {
            var result = await _portal.GetMyOrdersAsync(_status, _code, _from, _to, Math.Max(1, page), PageSize);
            if (version != _loadVersion || IsDisposed) return;

            if (result.Items.Count == 0 && result.TotalCount > 0 && result.PageIndex > 1)
            {
                await LoadPageAsync(result.TotalPages);
                return;
            }

            _pageIndex = result.PageIndex;
            _totalCount = result.TotalCount;
            _totalPages = result.TotalPages;

            _suspendUi = true;
            try
            {
                _grid.DataSource = result.Items.ToList();
                RestoreSelection();
            }
            finally
            {
                _suspendUi = false;
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion && !IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (version == _loadVersion && !IsDisposed) SetBusy(false);
        }
    }

    private void RestoreSelection()
    {
        if (_grid.Rows.Count == 0) return;

        DataGridViewRow? row = null;
        if (_keepSelectionId.HasValue)
        {
            row = _grid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.DataBoundItem is Order o && o.OrderId == _keepSelectionId.Value);
        }

        row ??= _grid.Rows[0];
        _grid.CurrentCell = row.Cells[0];
        row.Selected = true;
        _keepSelectionId = null;
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy;

        if (_totalCount == 0)
        {
            _lblSummary.Text = "Bạn chưa có đơn hàng nào phù hợp.";
        }
        else
        {
            var first = (_pageIndex - 1) * PageSize + 1;
            var last = Math.Min(_totalCount, _pageIndex * PageSize);
            _lblSummary.Text = $"Hiển thị {first}–{last} / {UiFormat.Number(_totalCount)} đơn hàng";
        }

        _lblPage.Text = $"Trang {_pageIndex}/{_totalPages}";
        _btnPrev.Enabled = !busy && _pageIndex > 1;
        _btnNext.Enabled = !busy && _pageIndex < _totalPages;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        if (_suspendUi) return;

        var order = SelectedOrder;
        _btnDetail.Enabled = !_busy && order != null;
        _btnCancel.Enabled = !_busy && order is { Status: OrderStatus.Pending };
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not Order order) return;

        var name = _grid.Columns[e.ColumnIndex].Name;
        if (name == "col_StatusName")
        {
            e.CellStyle.ForeColor = FlatTheme.StatusColor(order.Status);
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
        else if (name == "col_DriverName" && string.IsNullOrEmpty(order.DriverName))
        {
            e.Value = "Chưa phân công";
            e.CellStyle.ForeColor = FlatTheme.TextMuted;
            e.FormattingApplied = true;
        }
    }

    // ------------------------------------------------------------------
    // Thao tác
    // ------------------------------------------------------------------

    private async void ShowDetail()
    {
        var order = SelectedOrder;
        if (order is null || _busy) return;

        using var form = new MyOrderDetailForm(order.OrderId);
        form.ShowDialog(FindForm());

        if (form.OrderChanged)
        {
            _keepSelectionId = order.OrderId;
            await LoadPageAsync(_pageIndex);
        }
    }

    private async Task CancelSelectedAsync()
    {
        var order = SelectedOrder;
        if (order is null) return;

        var reason = ReasonInputForm.Ask(FindForm(), $"Hủy đơn {order.TrackingCode}", "Nhập lý do hủy đơn (bắt buộc):");
        if (reason is null) return;

        try
        {
            await _portal.CancelMyOrderAsync(order.OrderId, reason);
            _keepSelectionId = order.OrderId;
            await LoadPageAsync(_pageIndex);
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
            _keepSelectionId = order.OrderId;
            await LoadPageAsync(_pageIndex);
        }
    }
}
