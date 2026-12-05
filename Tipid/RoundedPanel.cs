using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tipid
{
    public class RoundedPanel : Panel
    {
        private int _borderRadius = 18;
        private int _borderSize = 1;
        private Color _borderColor = Color.FromArgb(229, 231, 235);
        private bool _useGradient = false;
        private Color _gradientLeft = Color.FromArgb(205, 232, 213);
        private Color _gradientRight = Color.FromArgb(248, 207, 150);

        [Category("Tipid Appearance")]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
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

        [Category("Tipid Appearance")]
        public bool UseGradient
        {
            get => _useGradient;
            set { _useGradient = value; Invalidate(); }
        }

        [Category("Tipid Appearance")]
        public Color GradientLeft
        {
            get => _gradientLeft;
            set { _gradientLeft = value; Invalidate(); }
        }

        [Category("Tipid Appearance")]
        public Color GradientRight
        {
            get => _gradientRight;
            set { _gradientRight = value; Invalidate(); }
        }

        public RoundedPanel()
        {
            BackColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(_borderRadius, Math.Min(Width, Height) / 2);

            using GraphicsPath path = CreateRoundedPath(rect, radius);

            if (_useGradient && Width > 0 && Height > 0)
            {
                using var brush = new LinearGradientBrush(ClientRectangle, _gradientLeft, _gradientRight, 25f);
                e.Graphics.FillPath(brush, path);
            }
            else
            {
                using var brush = new SolidBrush(BackColor);
                e.Graphics.FillPath(brush, path);
            }

            if (_borderSize > 0)
            {
                using var pen = new Pen(_borderColor, _borderSize);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = radius * 2f;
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