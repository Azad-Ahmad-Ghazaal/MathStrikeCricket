using System.Drawing.Drawing2D;

namespace MathStrikeCricket.Controls;

/// <summary>
/// Draws a clean cricket-pitch illustration using shapes only.
/// No player avatars, human silhouettes, or character sprites are displayed.
/// </summary>
public sealed class CricketPitchPanel : Panel
{
    public CricketPitchPanel()
    {
        // Keep the illustration crisp when the window is resized.
        DoubleBuffered = true;
        BackColor = Color.FromArgb(245, 248, 250);
        ResizeRedraw = true;
    }

    /// <summary>
    /// Paints the field, pitch, bat, ball, and wickets without drawing any characters.
    /// </summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float width = ClientSize.Width;
        float height = ClientSize.Height;
        if (width < 80 || height < 50) return;

        // Draw a simple oval outfield and its boundary.
        using var fieldBrush = new SolidBrush(Color.FromArgb(190, 224, 207));
        using var boundaryPen = new Pen(Color.FromArgb(70, 140, 108), 2.2F);
        RectangleF field = new(8, 5, width - 16, height - 10);
        graphics.FillEllipse(fieldBrush, field);
        graphics.DrawEllipse(boundaryPen, field);

        // Draw the central strip as a lighter rectangular cricket pitch.
        float pitchWidth = Math.Min(width * 0.43F, 300F);
        float pitchHeight = height * 0.48F;
        RectangleF pitch = new((width - pitchWidth) / 2, (height - pitchHeight) / 2,
            pitchWidth, pitchHeight);
        using var pitchBrush = new SolidBrush(Color.FromArgb(226, 211, 177));
        using var pitchPen = new Pen(Color.FromArgb(164, 137, 91), 1.5F);
        graphics.FillRectangle(pitchBrush, pitch);
        graphics.DrawRectangle(pitchPen, pitch.X, pitch.Y, pitch.Width, pitch.Height);

        // Crease lines and stumps make the cricket layout recognizable.
        using var creasePen = new Pen(Color.WhiteSmoke, 2F);
        float creaseInset = pitchWidth * 0.12F;
        graphics.DrawLine(creasePen, pitch.Left + creaseInset, pitch.Top + 7,
            pitch.Right - creaseInset, pitch.Top + 7);
        graphics.DrawLine(creasePen, pitch.Left + creaseInset, pitch.Bottom - 7,
            pitch.Right - creaseInset, pitch.Bottom - 7);

        using var stumpPen = new Pen(Color.White, 3F);
        float stumpCenter = width / 2;
        float stumpBase = pitch.Bottom - 9;
        for (int i = -1; i <= 1; i++)
            graphics.DrawLine(stumpPen, stumpCenter + i * 7, stumpBase - 13,
                stumpCenter + i * 7, stumpBase);

        // Draw a stylized bat and ball as equipment only; no player is present.
        using var batBrush = new SolidBrush(Color.FromArgb(235, 220, 178));
        using var batPen = new Pen(Color.FromArgb(90, 68, 42), 1.4F);
        PointF[] bat = [
            new(width * 0.70F, height * 0.29F),
            new(width * 0.73F, height * 0.33F),
            new(width * 0.66F, height * 0.75F),
            new(width * 0.63F, height * 0.71F)
        ];
        graphics.FillPolygon(batBrush, bat);
        graphics.DrawPolygon(batPen, bat);

        using var ballBrush = new SolidBrush(Color.FromArgb(220, 55, 60));
        float ballSize = Math.Max(8F, height * 0.12F);
        graphics.FillEllipse(ballBrush, width * 0.28F, height * 0.34F, ballSize, ballSize);
    }
}
