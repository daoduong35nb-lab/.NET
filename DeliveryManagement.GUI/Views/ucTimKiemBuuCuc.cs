using System.Diagnostics;
using System.Globalization;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Tìm bưu cục gần nhất để gửi hàng. Người dùng chọn tỉnh/thành và quận/huyện của mình; hệ thống sắp xếp các bưu cục
/// theo khoảng cách (đường chim bay), cho biết đang mở hay đóng cửa, hiển thị sơ đồ và mở Google Maps để chỉ đường.
/// </summary>
public sealed class ucPostOfficeFinder : UserControl, IRefreshableView
{
    private static readonly int[] TopValues = { 5, 8, 10 };

    private readonly PostOfficeService _service = new();

    private readonly ComboBox _cboProvince = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboDistrict = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboTop = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _chkOpenOnly = new() { Text = "Chỉ hiện bưu cục đang mở cửa", AutoSize = true };
    private readonly Button _btnSearch = new() { Text = "Tìm bưu cục gần nhất", Dock = DockStyle.Fill };

    private readonly Label _lblResult = new()
    {
        Dock = DockStyle.Top, Height = 32, ForeColor = FlatTheme.TextMuted, TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly DataGridView _grid = new();
    private readonly OfficeMapView _map = new() { Dock = DockStyle.Fill };

    private readonly Label _lblName = new() { Dock = DockStyle.Fill, Font = FlatTheme.HeadingFont, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _lblAddress = new() { Dock = DockStyle.Fill };
    private readonly Label _lblHours = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _lblStatus = new() { Dock = DockStyle.Fill, Font = FlatTheme.BoldFont, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _lblPhone = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _lblServices = new() { Dock = DockStyle.Fill, ForeColor = FlatTheme.TextMuted };
    private readonly Button _btnMap = new() { Text = "📍  Xem bản đồ", Size = new Size(140, 38) };
    private readonly Button _btnDirections = new() { Text = "🧭  Chỉ đường", Size = new Size(130, 38) };
    private readonly Button _btnCopy = new() { Text = "Sao chép địa chỉ", Size = new Size(150, 38) };

    private List<Area> _areas = new();
    private List<PostOffice> _offices = new();
    private bool _loaded;
    private bool _suppress;
    private bool _binding;
    private int _version;

    public ucPostOfficeFinder()
    {
        BackColor = FlatTheme.Background;
        BuildLayout();

        foreach (var value in TopValues) _cboTop.Items.Add($"{value} bưu cục gần nhất");
        _cboTop.SelectedIndex = 1;

        _cboProvince.SelectedIndexChanged += async (_, _) =>
        {
            if (_suppress) return;
            FillDistricts();
            await SearchAsync();
        };
        _cboDistrict.SelectedIndexChanged += async (_, _) => { if (!_suppress) await SearchAsync(); };
        _cboTop.SelectedIndexChanged += async (_, _) => { if (!_suppress) await SearchAsync(); };
        _chkOpenOnly.CheckedChanged += async (_, _) => { if (!_suppress) await SearchAsync(); };
        _btnSearch.Click += async (_, _) => await SearchAsync();

        _grid.SelectionChanged += (_, _) =>
        {
            if (!_binding) ShowOffice(_grid.CurrentRow?.Index ?? -1);
        };
        _grid.CellFormatting += Grid_CellFormatting;
        _map.OfficeClicked += (_, index) => SelectRow(index);

        _btnMap.Click += (_, _) => OpenInMaps(directions: false);
        _btnDirections.Click += (_, _) => OpenInMaps(directions: true);
        _btnCopy.Click += (_, _) => CopyAddress();

        ShowOffice(-1);
    }

    // ------------------------------------------------------------------
    // Bố cục
    // ------------------------------------------------------------------

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildFilterCard(), 0, 0);
        root.Controls.Add(BuildBody(), 0, 1);
        Controls.Add(root);
    }

    private Control BuildFilterCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(16, 10, 16, 10) };

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 2 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddField(table, 0, "Tỉnh / Thành phố của bạn", _cboProvince);
        AddField(table, 1, "Quận / Huyện của bạn", _cboDistrict);
        AddField(table, 2, "Hiển thị", _cboTop);

        _chkOpenOnly.Anchor = AnchorStyles.Left;
        _chkOpenOnly.ForeColor = FlatTheme.TextMuted;
        table.Controls.Add(_chkOpenOnly, 3, 1);

        FlatTheme.StylePrimaryButton(_btnSearch);
        _btnSearch.Margin = new Padding(0, 8, 0, 8);
        table.Controls.Add(_btnSearch, 4, 1);

        card.Controls.Add(table);
        return card;
    }

    private static void AddField(TableLayoutPanel table, int column, string caption, Control control)
    {
        table.Controls.Add(new Label { Text = caption, AutoSize = true, ForeColor = FlatTheme.TextMuted }, column, 0);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 0, 12, 0);
        table.Controls.Add(control, column, 1);
    }

    private Control BuildBody()
    {
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(BuildListCard(), 0, 0);
        body.Controls.Add(BuildRightColumn(), 1, 0);
        return body;
    }

    private Control BuildListCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(16, 12, 16, 8) };

        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.AddRange(
            GridColumns.Text("", "#", 46, center: true),
            GridColumns.Text("Name", "Bưu cục", 190),
            GridColumns.Text("FullAddress", "Địa chỉ"),
            GridColumns.Text("DistanceText", "Cách bạn", 90, alignRight: true),
            GridColumns.Text("StatusText", "Trạng thái", 112));

        card.Controls.Add(_grid);
        card.Controls.Add(_lblResult);
        return card;
    }

    private Control BuildRightColumn()
    {
        var column = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0) };
        column.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        column.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        column.RowStyles.Add(new RowStyle(SizeType.Percent, 44));

        var mapCard = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(1) };
        mapCard.Controls.Add(_map);

        column.Controls.Add(mapCard, 0, 0);
        column.Controls.Add(BuildDetailCard(), 0, 1);
        return column;
    }

    private Control BuildDetailCard()
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(18, 12, 18, 12) };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        layout.Controls.Add(_lblName, 0, 0);
        layout.Controls.Add(_lblAddress, 0, 1);
        layout.Controls.Add(_lblHours, 0, 2);
        layout.Controls.Add(_lblStatus, 0, 3);
        layout.Controls.Add(_lblPhone, 0, 4);
        layout.Controls.Add(_lblServices, 0, 5);

        FlatTheme.StylePrimaryButton(_btnMap);
        FlatTheme.StylePrimaryButton(_btnDirections);
        FlatTheme.StyleSecondaryButton(_btnCopy);
        _btnMap.Margin = new Padding(0, 0, 8, 0);
        _btnDirections.Margin = new Padding(0, 0, 8, 0);
        _btnCopy.Margin = new Padding(0);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0), Padding = new Padding(0, 6, 0, 0) };
        buttons.Controls.Add(_btnMap);
        buttons.Controls.Add(_btnDirections);
        buttons.Controls.Add(_btnCopy);
        layout.Controls.Add(buttons, 0, 6);

        card.Controls.Add(layout);
        return card;
    }

    // ------------------------------------------------------------------
    // Dữ liệu
    // ------------------------------------------------------------------

    public async Task RefreshDataAsync()
    {
        if (_loaded)
        {
            await SearchAsync();   // làm mới trạng thái mở / đóng cửa theo thời điểm hiện tại
            return;
        }

        try
        {
            _areas = await _service.GetAreasAsync();
            if (IsDisposed) return;

            _suppress = true;
            try
            {
                _cboProvince.Items.Clear();
                foreach (var province in _areas.Select(a => a.Province).Distinct())
                    _cboProvince.Items.Add(province);

                var hanoi = _cboProvince.Items.IndexOf("Hà Nội");
                _cboProvince.SelectedIndex = hanoi >= 0 ? hanoi : (_cboProvince.Items.Count > 0 ? 0 : -1);
                FillDistricts();
            }
            finally
            {
                _suppress = false;
            }

            _loaded = true;
            await SearchAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
    }

    private void FillDistricts()
    {
        var province = _cboProvince.SelectedItem as string;

        var wasSuppressed = _suppress;
        _suppress = true;
        try
        {
            _cboDistrict.Items.Clear();
            foreach (var area in _areas.Where(a => a.Province == province))
                _cboDistrict.Items.Add(area);

            if (_cboDistrict.Items.Count > 0) _cboDistrict.SelectedIndex = 0;
        }
        finally
        {
            _suppress = wasSuppressed;
        }
    }

    private async Task SearchAsync()
    {
        if (_suppress || _cboDistrict.SelectedItem is not Area area) return;

        var version = ++_version;
        _btnSearch.Enabled = false;

        try
        {
            var top = TopValues[Math.Max(0, _cboTop.SelectedIndex)];
            var offices = await _service.FindNearestAsync(area.AreaId, top, _chkOpenOnly.Checked);
            if (version != _version || IsDisposed) return;

            _offices = offices;

            _binding = true;
            try
            {
                _grid.DataSource = offices;
            }
            finally
            {
                _binding = false;
            }

            _map.SetData(area.Latitude, area.Longitude, area.District, offices);

            _lblResult.Text = offices.Count == 0
                ? "Không có bưu cục nào đang mở cửa. Hãy bỏ chọn \"Chỉ hiện bưu cục đang mở cửa\"."
                : $"{offices.Count} bưu cục gần {area.District}, {area.Province}  •  khoảng cách tính từ trung tâm quận/huyện, theo đường chim bay";

            if (offices.Count > 0) SelectRow(0);
            else ShowOffice(-1);
        }
        catch (Exception ex)
        {
            if (version == _version && !IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (!IsDisposed) _btnSearch.Enabled = true;
        }
    }

    // ------------------------------------------------------------------
    // Hiển thị
    // ------------------------------------------------------------------

    private void SelectRow(int index)
    {
        if (index < 0 || index >= _grid.Rows.Count) return;

        _grid.CurrentCell = _grid.Rows[index].Cells[1];
        _grid.Rows[index].Selected = true;
        ShowOffice(index);
    }

    private void ShowOffice(int index)
    {
        _map.SelectedIndex = index;

        if (index < 0 || index >= _offices.Count)
        {
            _lblName.Text = "Chưa chọn bưu cục";
            _lblAddress.Text = "Chọn một bưu cục trong danh sách hoặc trên sơ đồ để xem chi tiết.";
            _lblHours.Text = string.Empty;
            _lblStatus.Text = string.Empty;
            _lblPhone.Text = string.Empty;
            _lblServices.Text = string.Empty;
            _btnMap.Enabled = _btnDirections.Enabled = _btnCopy.Enabled = false;
            return;
        }

        var office = _offices[index];
        _lblName.Text = $"{index + 1}. {office.Name}";
        _lblAddress.Text = office.FullAddress;
        _lblHours.Text = "🕒  " + office.HoursText;
        _lblStatus.Text = $"●  {office.StatusText}   •   Cách bạn {office.DistanceText}";
        _lblStatus.ForeColor = office.IsOpenNow ? FlatTheme.Success : FlatTheme.Danger;
        _lblPhone.Text = "📞  " + (string.IsNullOrWhiteSpace(office.Phone) ? "—" : office.Phone);
        _lblServices.Text = string.IsNullOrWhiteSpace(office.Services) ? string.Empty : "Dịch vụ: " + office.Services;
        _btnMap.Enabled = _btnDirections.Enabled = _btnCopy.Enabled = true;
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var name = _grid.Columns[e.ColumnIndex].Name;
        if (name == "col_#")
        {
            e.Value = (e.RowIndex + 1).ToString();
            e.FormattingApplied = true;
            e.CellStyle.ForeColor = e.RowIndex == 0 ? FlatTheme.Success : FlatTheme.TextMuted;
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
        else if (name == "col_StatusText" && _grid.Rows[e.RowIndex].DataBoundItem is PostOffice office)
        {
            e.CellStyle.ForeColor = office.IsOpenNow ? FlatTheme.Success : FlatTheme.Danger;
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
    }

    // ------------------------------------------------------------------
    // Hành động
    // ------------------------------------------------------------------

    private PostOffice? SelectedOffice
    {
        get
        {
            var index = _grid.CurrentRow?.Index ?? -1;
            return index >= 0 && index < _offices.Count ? _offices[index] : null;
        }
    }

    private void OpenInMaps(bool directions)
    {
        var office = SelectedOffice;
        if (office is null) return;

        var lat = office.Latitude.ToString("F6", CultureInfo.InvariantCulture);
        var lon = office.Longitude.ToString("F6", CultureInfo.InvariantCulture);

        // Với "chỉ đường", Google Maps tự lấy vị trí hiện tại của bạn làm điểm xuất phát.
        var url = directions
            ? $"https://www.google.com/maps/dir/?api=1&destination={lat},{lon}"
            : $"https://www.google.com/maps/search/?api=1&query={lat},{lon}";

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
    }

    private void CopyAddress()
    {
        var office = SelectedOffice;
        if (office is null) return;

        try
        {
            Clipboard.SetText($"{office.Name} - {office.FullAddress}");
            UiMessage.ShowInfo(FindForm(), "Đã sao chép địa chỉ bưu cục.");
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
    }
}
