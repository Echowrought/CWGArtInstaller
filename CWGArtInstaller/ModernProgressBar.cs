using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CWGArtInstaller
{
    /// <summary>
    /// A flat, rounded progress bar with a violet-to-blue fill. Works as a drop-in ProgressBar:
    /// Value, Maximum and Style (Blocks / Marquee) behave the same as before.
    /// </summary>
    public class ModernProgressBar : ProgressBar
    {
        private readonly Timer _timer = new Timer { Interval = 30 };
        private int _marqueeOffset;

        public ModernProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            // Repaint regularly so Value changes and the marquee animation always show.
            _timer.Tick += (s, e) =>
            {
                if (Style == ProgressBarStyle.Marquee)
                    _marqueeOffset = (_marqueeOffset + 6) % Math.Max(1, Width + Width / 3);
                Invalidate();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!DesignMode) _timer.Start();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _timer.Stop();
            base.OnHandleDestroyed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Theme.Background);

            var track = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;

            using (GraphicsPath trackPath = Theme.RoundedRect(track, radius))
            using (var trackBrush = new SolidBrush(Theme.Surface))
            using (var border = new Pen(Theme.Border))
            {
                g.FillPath(trackBrush, trackPath);
                g.DrawPath(border, trackPath);
                g.SetClip(trackPath);

                Rectangle fill;
                if (Style == ProgressBarStyle.Marquee)
                {
                    int segment = Math.Max(Width / 3, 20);
                    fill = new Rectangle(_marqueeOffset - segment, 0, segment, Height);
                }
                else
                {
                    int range = Math.Max(1, Maximum - Minimum);
                    int w = (int)((long)Width * (Value - Minimum) / range);
                    fill = new Rectangle(0, 0, w, Height);
                }

                if (fill.Width > 0)
                {
                    using (GraphicsPath fillPath = Theme.RoundedRect(fill, radius))
                    using (var brush = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Height),
                               Theme.Accent, Theme.AccentEnd, LinearGradientMode.Horizontal))
                        g.FillPath(brush, fillPath);
                }

                g.ResetClip();
            }
        }
    }
}
