using System.Drawing.Drawing2D;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>
/// Sơ đồ bưu cục tự vẽ (không cần bản đồ trực tuyến): vị trí của bạn ở tâm, các bưu cục đánh số theo khoảng cách,
/// vòng tròn khoảng cách (km), đường nối tới bưu cục đang chọn. Nhấp vào chấm đỏ để chọn bưu cục.
/// Đây là sơ đồ minh họa tương đối, không phải bản đồ đường phố.
/// </summary>
public class OfficeMapView : Control
{
    private static readonly float[] RingSteps = { 0.5f, 1f, 2f, 5f, 10f, 20f, 50f, 100f };

    private IReadOnlyList<PostOffice> _offices = Array.Empty<PostOffice>();
    private double _userLat;
    private double _userLon;
    private string _userLabel = "Bạn";
    private bool _hasData;
    private int _selected = -1;
    private int _hover = -1;
    private PointF _userPoint;
    private PointF[] _points = Array.Empty<PointF>();
    private float _pxPerKm;

    public event EventHandler<int>? OfficeClicked;

    public OfficeMapView()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.FromArgb(239, 246, 255);
        Font = FlatTheme.SmallFont;
    }

    public int SelectedIndex
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    public void SetData(double userLat, double userLon, string userLabel, IReadOnlyList<PostOffice> offices)
    {
        _userLat = userLat;
        _userLon = userLon;
        _userLabel = userLabel;
        _offices = offices;
        _hasData = true;
        _selected = offices.Count > 0 ? 0 : -1;
        _hover = -1;
        Invalidate();
    }

    // ------------------------------------------------------------------
    // Chiếu tọa độ địa lý lên khung vẽ (equirectangular, có hiệu chỉnh theo vĩ độ)
    // ------------------------------------------------------------------
    private void Project()
    {
        var area = new RectangleF(44, 40, Math.Max(10, Width - 88), Math.Max(10, Height - 96));

        double minLat = _userLat, maxLat = _userLat, minLon = _userLon, maxLon = _userLon;
        foreach (var o in _offices)
        {
            minLat = Math.Min(minLat, o.Latitude); maxLat = Math.Max(maxLat, o.Latitude);
            minLon = Math.Min(minLon, o.Longitude); maxLon = Math.Max(maxLon, o.Longitude);
        }

        const double minRange = 0.012;   // ~1,3 km: tránh phóng quá lớn khi chỉ có một điểm
        var latRange = Math.Max(maxLat - minLat, minRange);
        var lonRange = Math.Max(maxLon - minLon, minRange);
        var midLat = (minLat + maxLat) / 2;
        var midLon = (minLon + maxLon) / 2;
        var cos = Math.Cos(midLat * Math.PI / 180);

        var scale = (float)Math.Min(area.Width / (lonRange * cos), area.Height / latRange);   // px / độ vĩ
        _pxPerKm = scale / 111.32f;

        PointF Map(double lat, double lon) => new(
            (float)(area.X + area.Width / 2 + (lon - midLon) * cos * scale),
            (float)(area.Y + area.Height / 2 - (lat - midLat) * scale));

        _userPoint = Map(_userLat, _userLon);
        _points = _offices.Select(o => Map(o.Latitude, o.Longitude)).ToArray();
    }

    // ------------------------------------------------------------------
    // Vẽ
    // ------------------------------------------------------------------
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        DrawGrid(g);

        if (!_hasData)
        {
            using var hint = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chọn khu vực của bạn để xem sơ đồ bưu cục gần nhất",
                FlatTheme.BaseFont, Brushes.SlateGray, ClientRectangle, hint);
            return;
        }

        Project();
        DrawRings(g);

        if (_selected >= 0 && _selected < _points.Length)
        {
            using var link = new Pen(Color.FromArgb(160, FlatTheme.Primary), 2f) { DashStyle = DashStyle.Dash };
            g.DrawLine(link, _userPoint, _points[_selected]);
        }

        for (var i = _points.Length - 1; i >= 0; i--)
            if (i != _selected) DrawOffice(g, i);
        if (_selected >= 0 && _selected < _points.Length) DrawOffice(g, _selected);

        DrawUser(g);
        DrawCompassAndLegend(g);
        DrawHoverTooltip(g);
    }

    private void DrawGrid(Graphics g)
    {
        using var pen = new Pen(Color.FromArgb(219, 234, 254));
        for (var x = 0; x < Width; x += 36) g.DrawLine(pen, x, 0, x, Height);
        for (var y = 0; y < Height; y += 36) g.DrawLine(pen, 0, y, Width, y);
    }

    private void DrawRings(Graphics g)
    {
        // Chọn bước vòng tròn đủ lớn để các vòng không dính nhau, tối đa 3 vòng.
        var step = RingSteps.FirstOrDefault(s => s * _pxPerKm >= 55f);
        if (step <= 0) step = RingSteps[^1];

        using var pen = new Pen(Color.FromArgb(150, 147, 197, 253), 1.5f) { DashStyle = DashStyle.Dot };
        using var brush = new SolidBrush(Color.FromArgb(150, 100, 116, 139));

        for (var ring = 1; ring <= 3; ring++)
        {
            var r = step * ring * _pxPerKm;
            g.DrawEllipse(pen, _userPoint.X - r, _userPoint.Y - r, r * 2, r * 2);
            g.DrawString($"{step * ring:0.#} km", Font, brush, _userPoint.X + 4, _userPoint.Y - r - 14);
        }
    }

    private void DrawOffice(Graphics g, int index)
    {
        var p = _points[index];
        var selected = index == _selected;
        var radius = selected ? 15f : 12f;
        var color = index == 0 ? FlatTheme.Success : FlatTheme.Danger;

        if (selected)
        {
            using var halo = new SolidBrush(Color.FromArgb(70, color));
            g.FillEllipse(halo, p.X - radius - 6, p.Y - radius - 6, (radius + 6) * 2, (radius + 6) * 2);
        }

        using (var brush = new SolidBrush(color))
            g.FillEllipse(brush, p.X - radius, p.Y - radius, radius * 2, radius * 2);

        using (var border = new Pen(Color.White, 2f))
            g.DrawEllipse(border, p.X - radius, p.Y - radius, radius * 2, radius * 2);

        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString((index + 1).ToString(), FlatTheme.BoldFont, Brushes.White,
            new RectangleF(p.X - radius, p.Y - radius, radius * 2, radius * 2), format);
    }

    private void DrawUser(Graphics g)
    {
        using (var pulse = new SolidBrush(Color.FromArgb(60, FlatTheme.Primary)))
            g.FillEllipse(pulse, _userPoint.X - 20, _userPoint.Y - 20, 40, 40);

        using (var dot = new SolidBrush(FlatTheme.Primary))
            g.FillEllipse(dot, _userPoint.X - 9, _userPoint.Y - 9, 18, 18);

        using (var border = new Pen(Color.White, 3f))
            g.DrawEllipse(border, _userPoint.X - 9, _userPoint.Y - 9, 18, 18);

        using var format = new StringFormat { Alignment = StringAlignment.Center };
        using var textBrush = new SolidBrush(FlatTheme.PrimaryDark);
        g.DrawString(_userLabel, FlatTheme.BoldFont, textBrush, _userPoint.X, _userPoint.Y + 22, format);
    }

    private void DrawCompassAndLegend(Graphics g)
    {
        using var muted = new SolidBrush(FlatTheme.TextMuted);
        g.DrawString("B ↑", FlatTheme.BoldFont, muted, Width - 42, 10);

        var y = Height - 28f;
        float x = 14;
        foreach (var (color, text) in new[]
                 {
                     (FlatTheme.Primary, "Vị trí của bạn"),
                     (FlatTheme.Success, "Gần nhất"),
                     (FlatTheme.Danger, "Bưu cục khác")
                 })
        {
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, x, y + 4, 10, 10);
            g.DrawString(text, Font, muted, x + 14, y);
            x += 18 + g.MeasureString(text, Font).Width + 8;
        }
    }

    private void DrawHoverTooltip(Graphics g)
    {
        if (_hover < 0 || _hover >= _points.Length) return;

        var office = _offices[_hover];
        var text = $"{office.Name} • {office.DistanceText}";
        var size = g.MeasureString(text, Font);
        var w = size.Width + 16;
        var h = size.Height + 8;
        var p = _points[_hover];
        var x = Math.Clamp(p.X - w / 2, 4, Math.Max(4, Width - w - 4));
        var y = p.Y - 32 - h < 4 ? p.Y + 22 : p.Y - 24 - h;

        using var path = FlatTheme.RoundedRect(Rectangle.Round(new RectangleF(x, y, w, h)), 6);
        using var back = new SolidBrush(FlatTheme.TextPrimary);
        g.FillPath(back, path);
        g.DrawString(text, Font, Brushes.White, x + 8, y + 4);
    }

    // ------------------------------------------------------------------
    // Chuột
    // ------------------------------------------------------------------
    private int HitTest(Point location)
    {
        for (var i = 0; i < _points.Length; i++)
        {
            var dx = location.X - _points[i].X;
            var dy = location.Y - _points[i].Y;
            if (dx * dx + dy * dy <= 16 * 16) return i;
        }
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var hit = _hasData ? HitTest(e.Location) : -1;
        if (hit == _hover) return;

        _hover = hit;
        Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover == -1) return;
        _hover = -1;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        var hit = _hasData ? HitTest(e.Location) : -1;
        if (hit < 0) return;

        _selected = hit;
        Invalidate();
        OfficeClicked?.Invoke(this, hit);
    }
}
