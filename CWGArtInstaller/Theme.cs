using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CWGArtInstaller
{
    /// <summary>
    /// Dark, modern look for the installer. Applied at runtime by <see cref="Apply"/>, so the
    /// Visual Studio designer keeps showing the plain layout and stays easy to edit.
    /// </summary>
    internal static class Theme
    {
        // Palette
        public static readonly Color Background = Color.FromArgb(20, 22, 27);
        public static readonly Color Surface = Color.FromArgb(30, 33, 41);
        public static readonly Color SurfaceHover = Color.FromArgb(40, 44, 54);
        public static readonly Color Border = Color.FromArgb(48, 53, 64);
        public static readonly Color Text = Color.FromArgb(232, 234, 237);
        public static readonly Color MutedText = Color.FromArgb(154, 160, 170);
        public static readonly Color Accent = Color.FromArgb(124, 92, 255);       // violet
        public static readonly Color AccentHover = Color.FromArgb(141, 114, 255);
        public static readonly Color AccentEnd = Color.FromArgb(79, 139, 255);    // blue (gradient end)
        public static readonly Color Danger = Color.FromArgb(229, 72, 77);
        public static readonly Color DangerHover = Color.FromArgb(240, 95, 100);
        public static readonly Color Success = Color.FromArgb(61, 214, 140);
        public static readonly Color Warning = Color.FromArgb(245, 165, 36);
        public static readonly Color Error = Color.FromArgb(255, 99, 105);

        public enum ButtonKind { Primary, Secondary, Danger }

        private const int ButtonRadius = 8;

        /// <summary>Styles the form and every control on it.</summary>
        public static void Apply(Form form, Func<Button, ButtonKind> buttonKind)
        {
            // Style children first: labels still report their original colors at this point.
            StyleChildren(form, buttonKind);
            form.BackColor = Background;
            form.ForeColor = Text;
        }

        private static void StyleChildren(Control parent, Func<Button, ButtonKind> buttonKind)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case TabPage page:
                        page.UseVisualStyleBackColor = false;
                        page.BackColor = Background;
                        AddLogoBadge(page);
                        break;

                    case Button button:
                        StyleButton(button, buttonKind(button));
                        break;

                    case TextBox textBox:
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                        textBox.BackColor = Surface;
                        textBox.ForeColor = Text;
                        break;

                    case Label label:
                        label.BackColor = Color.Transparent;
                        if (label.ForeColor == SystemColors.GrayText)
                            label.ForeColor = MutedText;
                        else if (label.ForeColor == SystemColors.ControlText)
                            label.ForeColor = label.Font.Size >= 11 ? Text : MutedText;

                        // Large titles get the semibold weight.
                        if (label.Font.Size >= 14 && !label.Font.Bold)
                            label.Font = new Font("Segoe UI Semibold", label.Font.Size);
                        break;
                }

                if (control.HasChildren)
                    StyleChildren(control, buttonKind);
            }
        }

        // ───────────────────────── Buttons ─────────────────────────

        /// <summary>Gives a standard Button a flat, rounded, colored look (keeps all its events).</summary>
        public static void StyleButton(Button button, ButtonKind kind)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", Math.Max(9.5f, button.Font.Size));
            button.Tag = kind;

            bool hover = false;
            bool keyboardFocus = false; // focus ring only when tabbed to, not when clicked
            button.MouseEnter += (s, e) => { hover = true; button.Invalidate(); };
            button.MouseLeave += (s, e) => { hover = false; button.Invalidate(); };
            button.EnabledChanged += (s, e) => button.Invalidate();
            button.KeyUp += (s, e) => { if (e.KeyCode == Keys.Tab) { keyboardFocus = true; button.Invalidate(); } };
            button.MouseDown += (s, e) => { keyboardFocus = false; button.Invalidate(); };
            button.LostFocus += (s, e) => { keyboardFocus = false; button.Invalidate(); };
            button.Paint += (s, e) => PaintButton(button, kind, hover, keyboardFocus, e.Graphics);
        }

        private static void PaintButton(Button button, ButtonKind kind, bool hover, bool keyboardFocus, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(button.Parent?.BackColor ?? Background);

            Color fill, text = Color.White;
            switch (kind)
            {
                case ButtonKind.Primary: fill = hover ? AccentHover : Accent; break;
                case ButtonKind.Danger: fill = hover ? DangerHover : Danger; break;
                default: fill = hover ? SurfaceHover : Surface; text = Text; break;
            }

            if (!button.Enabled)
            {
                fill = Surface;
                text = MutedText;
            }

            var rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
            using (GraphicsPath path = RoundedRect(rect, ButtonRadius))
            {
                if (kind == ButtonKind.Primary && button.Enabled)
                {
                    Color end = hover ? Color.FromArgb(100, 155, 255) : AccentEnd;
                    using (var brush = new LinearGradientBrush(rect, fill, end, LinearGradientMode.ForwardDiagonal))
                        g.FillPath(brush, path);
                }
                else
                {
                    using (var brush = new SolidBrush(fill))
                        g.FillPath(brush, path);
                }

                if (kind == ButtonKind.Secondary || !button.Enabled)
                {
                    using (var pen = new Pen(Border))
                        g.DrawPath(pen, path);
                }
            }

            if (button.Focused && keyboardFocus)
            {
                var focus = Rectangle.Inflate(rect, -3, -3);
                using (GraphicsPath path = RoundedRect(focus, ButtonRadius - 2))
                using (var pen = new Pen(Color.FromArgb(140, Color.White)) { DashStyle = DashStyle.Dot })
                    g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(g, button.Text, button.Font, rect, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        // ───────────────────────── Logo ─────────────────────────

        /// <summary>Draws the rounded violet-to-blue "CWG" logo (same design as assets\cwg.ico).</summary>
        public static Bitmap RenderLogo(int size)
        {
            var bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                var rect = new Rectangle(0, 0, size - 1, size - 1);
                using (GraphicsPath path = RoundedRect(rect, Math.Max(3, (int)(size * 0.22))))
                using (var brush = new LinearGradientBrush(rect, Accent, AccentEnd, LinearGradientMode.ForwardDiagonal))
                    g.FillPath(brush, path);

                // Shrink the font until "CWG" fits in ~80% of the width.
                float fontSize = size * 0.4f;
                Font font = null;
                SizeF textSize;
                do
                {
                    font?.Dispose();
                    font = new Font("Segoe UI Black", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                    textSize = g.MeasureString("CWG", font, PointF.Empty, StringFormat.GenericTypographic);
                    fontSize -= 0.5f;
                } while (textSize.Width > size * 0.80f && fontSize > 4);

                using (font)
                using (var format = new StringFormat(StringFormat.GenericTypographic)
                       { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("CWG", font, Brushes.White, new RectangleF(0, 0, size, size), format);
                }
            }
            return bmp;
        }

        /// <summary>Puts a small CWG logo in the top-left corner of a wizard page.</summary>
        private static void AddLogoBadge(TabPage page)
        {
            var badge = new PictureBox
            {
                Name = "picLogo_" + page.Name,
                Image = RenderLogo(34),
                SizeMode = PictureBoxSizeMode.AutoSize,
                Location = new Point(12, 10),
                BackColor = Color.Transparent
            };
            page.Controls.Add(badge);
            badge.BringToFront();
        }

        // ───────────────────────── Window chrome ─────────────────────────

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        /// <summary>Dark title bar on Windows 10 (1809+) / 11, and a matching caption color on Windows 11.</summary>
        public static void ApplyDarkTitleBar(IntPtr handle)
        {
            try
            {
                int on = 1;
                if (DwmSetWindowAttribute(handle, 20, ref on, sizeof(int)) != 0)   // DWMWA_USE_IMMERSIVE_DARK_MODE
                    DwmSetWindowAttribute(handle, 19, ref on, sizeof(int));        // older Windows 10 builds

                int caption = ColorTranslator.ToWin32(Background);                 // DWMWA_CAPTION_COLOR (Win 11)
                DwmSetWindowAttribute(handle, 35, ref caption, sizeof(int));
            }
            catch
            {
                // Older Windows: keep the default title bar.
            }
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            if (d <= 0) { path.AddRectangle(r); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
