using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public class Ark3DPanel : Panel
    {
        private float _tiltX = 0f;
        private float _tiltY = 0f;
        private float _targetX = 0f;
        private float _targetY = 0f;
        private Point _mousePos = new Point(-500, -500);
        private readonly Timer _timer;

        public Color CardTopColor { get; set; } = Color.FromArgb(22, 40, 66);
        public Color CardBottomColor { get; set; } = Color.FromArgb(14, 26, 44);
        public Color AccentBorderColor { get; set; } = Color.FromArgb(245, 197, 24);
        public int CornerRadius { get; set; } = 16;

        public Ark3DPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            _timer = new Timer { Interval = 16 };
            _timer.Tick += (s, e) =>
            {
                _tiltX += (_targetX - _tiltX) * 0.15f;
                _tiltY += (_targetY - _tiltY) * 0.15f;
                if (Math.Abs(_targetX - _tiltX) > 0.05f || Math.Abs(_targetY - _tiltY) > 0.05f)
                    this.Invalidate();
            };
            _timer.Start();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mousePos = e.Location;
            _targetY = ((e.X - Width / 2f) / (Width / 2f)) * 5f;
            _targetX = -((e.Y - Height / 2f) / (Height / 2f)) * 5f;
            this.Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _targetX = 0f;
            _targetY = 0f;
            _mousePos = new Point(-500, -500);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(this.Parent != null ? this.Parent.BackColor : Color.FromArgb(11, 22, 38));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = 6;
            RectangleF rect = new RectangleF(pad + _tiltY * 0.5f, pad - _tiltX * 0.5f, Width - pad * 2, Height - pad * 2);

            using (GraphicsPath shadow = GetRoundedPath(new RectangleF(rect.X + 2, rect.Y + 5, rect.Width, rect.Height), CornerRadius))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(90, 4, 8, 16)))
            {
                g.FillPath(sb, shadow);
            }

            using (GraphicsPath path = GetRoundedPath(rect, CornerRadius))
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, CardTopColor, CardBottomColor, 60f))
            {
                g.FillPath(brush, path);

                if (_mousePos.X > 0)
                {
                    using (GraphicsPath glow = new GraphicsPath())
                    {
                        glow.AddEllipse(_mousePos.X - 130, _mousePos.Y - 130, 260, 260);
                        using (PathGradientBrush pgb = new PathGradientBrush(glow))
                        {
                            pgb.CenterColor = Color.FromArgb(28, AccentBorderColor);
                            pgb.SurroundColors = new[] { Color.Transparent };
                            g.SetClip(path);
                            g.FillPath(pgb, glow);
                            g.ResetClip();
                        }
                    }
                }

                using (Pen border = new Pen(Color.FromArgb(110, AccentBorderColor), 1.3f))
                {
                    g.DrawPath(border, path);
                }
            }
        }

        private GraphicsPath GetRoundedPath(RectangleF r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }
}