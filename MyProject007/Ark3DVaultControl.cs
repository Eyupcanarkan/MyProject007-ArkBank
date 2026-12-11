using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public class Ark3DVaultControl : Control
    {
        private float _wheelAngle = 0f;
        private float _targetWheelAngle = 0f;
        private float _boltExtension = 1f; 
        private bool _isLocked = true;
        private readonly Timer _animTimer;

        public decimal VaultBalance { get; set; } = 0m;
        public string StatusText { get; set; } = "KASA KİLİTLİ";

        public bool IsLocked
        {
            get => _isLocked;
            set
            {
                if (_isLocked != value)
                {
                    _isLocked = value;
                    _targetWheelAngle += _isLocked ? -180f : 180f;
                    StatusText = _isLocked ? "KASA KİLİTLİ" : "KASA AÇIK";
                }
            }
        }

        public Ark3DVaultControl()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            this.Size = new Size(300, 320);
            this.BackColor = Color.FromArgb(14, 26, 44);
            this.Cursor = Cursors.Hand;

            _animTimer = new Timer { Interval = 16 };
            _animTimer.Tick += (s, e) =>
            {
                bool needsRedraw = false;

                if (Math.Abs(_targetWheelAngle - _wheelAngle) > 0.3f)
                {
                    _wheelAngle += (_targetWheelAngle - _wheelAngle) * 0.12f;
                    needsRedraw = true;
                }

                float targetBolt = _isLocked ? 1f : 0f;
                if (Math.Abs(targetBolt - _boltExtension) > 0.01f)
                {
                    _boltExtension += (targetBolt - _boltExtension) * 0.14f;
                    needsRedraw = true;
                }

                if (needsRedraw) this.Invalidate();
            };
            _animTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(this.Parent != null ? this.Parent.BackColor : this.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float cx = Width / 2f;
            float cy = Height / 2f - 18f;
            float r = Math.Min(Width, Height - 40) * 0.40f;

            Color ledColor = _isLocked ? Color.FromArgb(245, 197, 24) : Color.FromArgb(46, 204, 113);

            using (GraphicsPath glow = new GraphicsPath())
            {
                glow.AddEllipse(cx - r * 1.25f, cy - r * 1.25f, r * 2.5f, r * 2.5f);
                using (PathGradientBrush pgb = new PathGradientBrush(glow))
                {
                    pgb.CenterColor = Color.FromArgb(48, ledColor);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, glow);
                }
            }

            for (int i = 0; i < 6; i++)
            {
                double ang = (i * 60.0) * Math.PI / 180.0;
                float boltLen = 10f + (_boltExtension * 16f);
                float bx1 = cx + (float)Math.Cos(ang) * (r - 6f);
                float by1 = cy + (float)Math.Sin(ang) * (r - 6f);
                float bx2 = cx + (float)Math.Cos(ang) * (r + boltLen);
                float by2 = cy + (float)Math.Sin(ang) * (r + boltLen);

                using (Pen boltPen = new Pen(Color.FromArgb(180, 195, 215), 9f))
                {
                    boltPen.StartCap = LineCap.Round;
                    boltPen.EndCap = LineCap.Round;
                    g.DrawLine(boltPen, bx1, by1, bx2, by2);
                }
            }

            RectangleF doorRect = new RectangleF(cx - r, cy - r, r * 2, r * 2);
            using (LinearGradientBrush steelBrush = new LinearGradientBrush(doorRect, Color.FromArgb(52, 68, 94), Color.FromArgb(18, 28, 44), 45f))
            {
                g.FillEllipse(steelBrush, doorRect);
            }

            using (Pen ledPen = new Pen(ledColor, 3.2f))
            {
                g.DrawEllipse(ledPen, cx - r + 4, cy - r + 4, (r - 4) * 2, (r - 4) * 2);
            }

            float innerR = r * 0.68f;
            using (LinearGradientBrush innerBrush = new LinearGradientBrush(
                new RectangleF(cx - innerR, cy - innerR, innerR * 2, innerR * 2),
                Color.FromArgb(24, 38, 60), Color.FromArgb(12, 20, 34), 135f))
            {
                g.FillEllipse(innerBrush, cx - innerR, cy - innerR, innerR * 2, innerR * 2);
            }

            GraphicsState state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(_wheelAngle);

            for (int i = 0; i < 5; i++)
            {
                g.RotateTransform(72f);
                using (Pen spokePen = new Pen(Color.FromArgb(215, 225, 240), 6.5f))
                {
                    spokePen.EndCap = LineCap.Round;
                    g.DrawLine(spokePen, 0, 0, 0, -innerR * 0.85f);
                }
                using (SolidBrush knobBrush = new SolidBrush(ledColor))
                {
                    g.FillEllipse(knobBrush, -6, -innerR * 0.85f - 6, 12, 12);
                }
            }

            using (SolidBrush hubBrush = new SolidBrush(Color.FromArgb(30, 46, 70)))
            using (Pen hubPen = new Pen(ledColor, 2.5f))
            {
                g.FillEllipse(hubBrush, -22, -22, 44, 44);
                g.DrawEllipse(hubPen, -22, -22, 44, 44);
            }
            g.Restore(state);

            using (Font fStatus = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fVal = new Font("Consolas", 11F, FontStyle.Bold))
            using (SolidBrush bStatus = new SolidBrush(ledColor))
            using (SolidBrush bVal = new SolidBrush(Color.White))
            {
                SizeF s1 = g.MeasureString(StatusText, fStatus);
                string balStr = $"KASA: ₺{VaultBalance:N2}";
                SizeF s2 = g.MeasureString(balStr, fVal);

                g.DrawString(StatusText, fStatus, bStatus, cx - s1.Width / 2f, cy + r + 18);
                g.DrawString(balStr, fVal, bVal, cx - s2.Width / 2f, cy + r + 38);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}