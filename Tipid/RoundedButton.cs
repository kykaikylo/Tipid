using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tipid
{
    public class RoundedButton : Button
    {
        private int _borderRadius = 22;
        private int _borderSize = 0;
        private Color _borderColor = Color.Transparent;

        [Category("Tipid Appearance")]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        [Category("Tipid Appearance")]
        public int BorderSize
        {
            get => _borderSize;
            set { _borderSize = Math.Max(0, value); Invalidate(); }
        }

        [Category("Tipid Appearance")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Size = new Size(180, 44);
            BackColor = Color.FromArgb(17, 24, 39);
            ForeColor = Color.White;
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            RectangleF rectSurface = new RectangleF(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(_borderRadius, Math.Min(Width, Height) / 2);
            using GraphicsPath pathSurface = GetFigurePath(rectSurface, radius);
            Region = new Region(pathSurface);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rectSurface = new RectangleF(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(_borderRadius, Math.Min(Width, Height) / 2);

            using GraphicsPath pathSurface = GetFigurePath(rectSurface, radius);
            using var brushSurface = new SolidBrush(BackColor);
            pevent.Graphics.FillPath(brushSurface, pathSurface);

            if (_borderSize > 0)
            {
                using var penBorder = new Pen(_borderColor, _borderSize);
                pevent.Graphics.DrawPath(penBorder, pathSurface);
            }

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }

        private static GraphicsPath GetFigurePath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = radius * 2F;
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}