using System.Drawing.Drawing2D;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;

namespace BobaShop.ClientNetworkLogic.Theme;

public static class PosShape
{
    public static void Round(Control control, int radius)
    {
        int d = Math.Min(Px(radius * 2), Math.Min(control.Width, control.Height));
        if (d < 2) return;
        using var path = new GraphicsPath();
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(control.Width-d, 0, d, d, 270, 90);
        path.AddArc(control.Width-d, control.Height-d, d, d, 0, 90);
        path.AddArc(0, control.Height-d, d, d, 90, 90);
        path.CloseFigure();
        control.Region = new Region(path);
    }
}

public class PosCard : Panel
{
    public PosCard() { DoubleBuffered = true; BackColor = PosTheme.Surface; }
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        PosShape.Round(this, PosTheme.CardRadius);
    }
}

public class PosButton : Button
{
    private readonly System.Windows.Forms.Timer _fade = new() { Interval = 16 };
    private int _target, _amount;
    public PosButton()
    {
        DoubleBuffered = true;
        _fade.Tick += (_, _) => {
            _amount += Math.Sign(_target - _amount) * Math.Min(2, Math.Abs(_target - _amount));
            if (_amount == _target) _fade.Stop();
            Invalidate();
        };
        MouseEnter += (_, _) => { _target = 22; _fade.Start(); };
        MouseLeave += (_, _) => { _target = 0; _fade.Start(); };
    }
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        PosShape.Round(this, Parent is FlowLayoutPanel ? 32 : PosTheme.ButtonRadius);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var brush = new SolidBrush(Color.FromArgb(_amount, Color.White));
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
    protected override void Dispose(bool disposing) { if (disposing) _fade.Dispose(); base.Dispose(disposing); }
}

// Clip the native bar outside the viewport while retaining WinForms wheel and focus scrolling.
public sealed class DarkScrollHost : Panel
{
    private readonly Panel _content;
    private readonly Panel _thumb = new() { BackColor = PosTheme.InputBorder, Cursor = Cursors.Hand };
    public DarkScrollHost(Panel content)
    {
        DoubleBuffered = true;
        _content = content;
        Controls.AddRange([_thumb, content]);
        content.Scroll += (_, _) => Sync();
        content.MouseWheel += (_, _) => Sync();
        content.Layout += (_, _) => Sync();
        int start = 0, offset = 0;
        _thumb.MouseDown += (_, _) => { start = MousePosition.Y; offset = _thumb.Top; };
        _thumb.MouseMove += (_, e) => {
            if (e.Button != MouseButtons.Left) return;
            int range = Math.Max(1, Height - _thumb.Height);
            int y = Math.Clamp(offset + MousePosition.Y - start, 0, range);
            content.AutoScrollPosition = new Point(0, y * (content.DisplayRectangle.Height - Height) / range);
            Sync();
        };
        Resize += (_, _) => { content.SetBounds(0, 0, Width + SystemInformation.VerticalScrollBarWidth, Height); Sync(); };
    }
    public void Sync()
    {
        int total = _content.DisplayRectangle.Height;
        _thumb.Visible = total > Height && Height > 0;
        if (total <= Height || Height == 0) return;
        int length = Math.Min(Height, Math.Max(Px(32), Height * Height / total));
        _thumb.SetBounds(Width - Px(8), -_content.AutoScrollPosition.Y * (Height-length)/(total-Height), Px(4), length);
    }
}
