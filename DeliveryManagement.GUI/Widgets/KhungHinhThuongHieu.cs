using System.Drawing.Drawing2D;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>
/// Ảnh nền thương hiệu "Tốc Hành Express" cho màn hình đăng nhập / đăng ký, vẽ hoàn toàn bằng GDI+
/// (không cần file ảnh): nền chuyển màu, logo tia chớp, khẩu hiệu, thành phố, tuyến đường, xe tải giao hàng.
/// Bản vẽ dùng hệ tọa độ tham chiếu 420x680 và tự co giãn theo kích thước control.
/// </summary>
public class BrandArtPanel : Control
{
    private const float RefWidth = 420f;
    private const float RefHeight = 680f;

    public BrandArtPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.FromArgb(37, 99, 235);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 20 || Height < 20) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using (var background = new LinearGradientBrush(ClientRectangle, Color.FromArgb(30, 58, 138), Color.FromArgb(14, 165, 233), 55f))
        {
            background.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(30, 58, 138), Color.FromArgb(37, 99, 235), Color.FromArgb(14, 165, 233) },
                Positions = new[] { 0f, 0.55f, 1f }
            };
            g.FillRectangle(background, ClientRectangle);
        }

        var scale = Math.Min(Width / RefWidth, Height / RefHeight);
        var saved = g.Save();
        g.TranslateTransform((Width - RefWidth * scale) / 2f, (Height - RefHeight * scale) / 2f);
        g.ScaleTransform(scale, scale);

        DrawDecor(g);
        DrawLogo(g);
        DrawHeadline(g);
        DrawRoute(g);
        DrawCity(g);
        DrawRoad(g);
        DrawParcels(g);
        DrawTruck(g, 92, 446);
        DrawFeatures(g);

        g.Restore(saved);
    }

    private static PointF[] Bolt(float x, float y, float s) => new PointF[]
    {
        new(x + 24 * s, y), new(x + 4 * s, y + 26 * s), new(x + 17 * s, y + 26 * s),
        new(x + 10 * s, y + 48 * s), new(x + 36 * s, y + 18 * s), new(x + 22 * s, y + 18 * s), new(x + 30 * s, y)
    };

    private static void DrawDecor(Graphics g)
    {
        using var big = new SolidBrush(Color.FromArgb(26, Color.White));
        using var small = new SolidBrush(Color.FromArgb(18, Color.White));
        g.FillEllipse(big, 240, -110, 330, 330);
        g.FillEllipse(small, -120, 380, 300, 300);
        g.FillEllipse(small, 322, 236, 70, 70);
    }

    private static void DrawLogo(Graphics g)
    {
        using (var badge = FlatTheme.RoundedRect(new Rectangle(36, 40, 56, 56), 14))
        using (var fill = new SolidBrush(Color.FromArgb(46, Color.White)))
            g.FillPath(fill, badge);

        using (var bolt = new SolidBrush(Color.FromArgb(250, 204, 21)))
            g.FillPolygon(bolt, Bolt(48, 44, 0.95f));

        using var title = new Font("Segoe UI", 21f, FontStyle.Bold);
        using var sub = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var subBrush = new SolidBrush(Color.FromArgb(186, 230, 253));
        g.DrawString("TỐC HÀNH", title, Brushes.White, 102, 38);
        g.DrawString("E X P R E S S", sub, subBrush, 105, 74);
    }

    private static void DrawHeadline(Graphics g)
    {
        using var headline = new Font("Segoe UI", 26f, FontStyle.Bold);
        using var accent = new SolidBrush(Color.FromArgb(253, 230, 138));
        using var body = new Font("Segoe UI", 11f);
        using var bodyBrush = new SolidBrush(Color.FromArgb(219, 234, 254));

        g.DrawString("Gửi hàng nhanh,", headline, Brushes.White, 34, 128);
        g.DrawString("nhận hàng chuẩn.", headline, accent, 34, 168);
        g.DrawString("Mạng lưới bưu cục toàn quốc, theo dõi hành trình đơn hàng theo thời gian thực.",
            body, bodyBrush, new RectangleF(36, 222, 340, 56));
    }

    private static void DrawRoute(Graphics g)
    {
        using var pen = new Pen(Color.FromArgb(190, Color.White), 2.5f)
        {
            DashStyle = DashStyle.Dash, StartCap = LineCap.Round, EndCap = LineCap.Round
        };
        g.DrawBezier(pen, 52, 376, 140, 298, 250, 432, 352, 338);

        g.FillEllipse(Brushes.White, 46, 370, 12, 12);

        using (var shadow = new SolidBrush(Color.FromArgb(60, Color.Black)))
            g.FillEllipse(shadow, 342, 346, 20, 7);

        using var orange = new SolidBrush(Color.FromArgb(249, 115, 22));
        g.FillPolygon(Brushes.White, new PointF[] { new(343, 330), new(361, 330), new(352, 346) });
        g.FillEllipse(Brushes.White, 340, 312, 24, 24);
        g.FillEllipse(orange, 346, 318, 12, 12);
    }

    private static void DrawCity(Graphics g)
    {
        var buildings = new (float X, float Y, float W, float H)[]
        {
            (6, 430, 52, 90), (64, 400, 46, 120), (116, 446, 40, 74), (162, 388, 58, 132),
            (226, 424, 48, 96), (280, 396, 54, 124), (340, 440, 66, 80)
        };

        using var body = new SolidBrush(Color.FromArgb(40, Color.White));
        using var window = new SolidBrush(Color.FromArgb(78, Color.White));

        foreach (var (x, y, w, h) in buildings)
        {
            g.FillRectangle(body, x, y, w, h);
            for (var wy = y + 10; wy < y + h - 8; wy += 14)
                for (var wx = x + 8; wx < x + w - 10; wx += 12)
                    g.FillRectangle(window, wx, wy, 5, 7);
        }
    }

    private static void DrawRoad(Graphics g)
    {
        using var road = new SolidBrush(Color.FromArgb(150, 11, 30, 74));
        using var dash = new SolidBrush(Color.FromArgb(170, Color.White));
        g.FillRectangle(road, 0, 520, RefWidth, 24);
        for (var x = 8f; x < RefWidth; x += 36) g.FillRectangle(dash, x, 531, 18, 3);
    }

    private static void DrawParcels(Graphics g)
    {
        using var box = new SolidBrush(Color.FromArgb(253, 230, 138));
        using var tape = new SolidBrush(Color.FromArgb(245, 158, 11));

        g.FillRectangle(box, 338, 492, 38, 28);
        g.FillRectangle(tape, 354, 492, 6, 28);
        g.FillRectangle(box, 348, 468, 28, 24);
        g.FillRectangle(tape, 359, 468, 6, 24);
    }

    private static void DrawTruck(Graphics g, float ox, float oy)
    {
        using (var shadow = new SolidBrush(Color.FromArgb(60, Color.Black)))
            g.FillEllipse(shadow, ox + 8, oy + 84, 216, 10);

        // Đường chạy nhanh phía sau xe
        using (var speed = new Pen(Color.FromArgb(150, Color.White), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawLine(speed, ox - 62, oy + 20, ox - 14, oy + 20);
            g.DrawLine(speed, ox - 80, oy + 38, ox - 26, oy + 38);
            g.DrawLine(speed, ox - 52, oy + 56, ox - 10, oy + 56);
        }

        // Thùng xe
        using (var cargo = FlatTheme.RoundedRect(new Rectangle((int)ox, (int)oy, 150, 68), 6))
            g.FillPath(Brushes.White, cargo);
        using (var bolt = new SolidBrush(Color.FromArgb(249, 115, 22)))
            g.FillPolygon(bolt, Bolt(ox + 22, oy + 12, 0.8f));
        using (var logoFont = new Font("Segoe UI", 10f, FontStyle.Bold))
        using (var logoBrush = new SolidBrush(Color.FromArgb(30, 64, 175)))
            g.DrawString("TỐC HÀNH", logoFont, logoBrush, ox + 56, oy + 20);

        // Cabin
        using (var cabin = new SolidBrush(Color.FromArgb(250, 204, 21)))
            g.FillPolygon(cabin, new PointF[]
            {
                new(ox + 156, oy + 14), new(ox + 196, oy + 14), new(ox + 222, oy + 42), new(ox + 222, oy + 68), new(ox + 156, oy + 68)
            });
        using (var glass = new SolidBrush(Color.FromArgb(191, 219, 254)))
            g.FillPolygon(glass, new PointF[]
            {
                new(ox + 164, oy + 22), new(ox + 190, oy + 22), new(ox + 208, oy + 42), new(ox + 164, oy + 42)
            });

        // Gầm + bánh xe
        using (var chassis = new SolidBrush(Color.FromArgb(30, 41, 59)))
            g.FillRectangle(chassis, ox, oy + 66, 222, 8);

        foreach (var cx in new[] { ox + 38, ox + 186 })
        {
            using var tire = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var hub = new SolidBrush(Color.FromArgb(203, 213, 225));
            g.FillEllipse(tire, cx - 16, oy + 56, 32, 32);
            g.FillEllipse(hub, cx - 6, oy + 66, 12, 12);
        }
    }

    private static void DrawFeatures(Graphics g)
    {
        var items = new[]
        {
            "Theo dõi hành trình đơn hàng theo thời gian thực",
            "Tìm bưu cục gần nhất chỉ với vài cú nhấp chuột",
            "Thu hộ COD và đối soát minh bạch"
        };

        using var font = new Font("Segoe UI", 10.5f);
        using var check = new Font("Segoe UI Symbol", 9f, FontStyle.Bold);
        using var circle = new SolidBrush(Color.FromArgb(60, Color.White));
        using var text = new SolidBrush(Color.FromArgb(235, 244, 255));
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        var y = 574f;
        foreach (var item in items)
        {
            g.FillEllipse(circle, 36, y, 22, 22);
            g.DrawString("✓", check, Brushes.White, new RectangleF(36, y, 22, 22), center);
            g.DrawString(item, font, text, 68, y + 1);
            y += 30;
        }
    }
}
