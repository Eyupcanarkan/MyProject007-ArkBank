using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public class AdminSoc3DControl : Control
    {
        private float _angleY = 0f;
        private float _pulseRadius = 0f;
        private bool _alertActive = false;
        private readonly Timer _timer;
        private readonly Random _rnd = new Random();
        private readonly List<int> _trafficHistory = new List<int> { 22, 35, 28, 48, 40, 62, 55, 45, 70, 58, 65, 50 };

        public AdminSoc3DControl()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            this.Size = new Size(1010, 265);
            this.BackColor = Color.FromArgb(14, 26, 44);

            int tickCount = 0;
            _timer = new Timer { Interval = 25 };
            _timer.Tick += (s, e) =>
            {
                _angleY += 0.018f;
                _pulseRadius = (_pulseRadius + 1.4f) % 42f;

                tickCount++;
                if (tickCount % 35 == 0)
                {
                    _trafficHistory.RemoveAt(0);
                    int nextVal = _alertActive ? _rnd.Next(78, 99) : _rnd.Next(20, 68);
                    _trafficHistory.Add(nextVal);
                }
                this.Invalidate();
            };
            _timer.Start();
        }

        public void TriggerDuressAlert(bool active)
        {
            _alertActive = active;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(this.Parent != null ? this.Parent.BackColor : this.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color primaryCol = _alertActive ? Color.FromArgb(231, 76, 60) : Color.FromArgb(52, 152, 219);
            Color goldCol = Color.FromArgb(245, 197, 24);

            float cx = 145f, cy = Height / 2f, r = 95f;

            using (GraphicsPath glow = new GraphicsPath())
            {
                glow.AddEllipse(cx - r * 1.25f, cy - r * 1.25f, r * 2.5f, r * 2.5f);
                using (PathGradientBrush pgb = new PathGradientBrush(glow))
                {
                    pgb.CenterColor = Color.FromArgb(50, primaryCol);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, glow);
                }
            }

            using (Pen gridPen = new Pen(Color.FromArgb(85, primaryCol), 1f))
            {
                g.DrawEllipse(gridPen, cx - r, cy - r, r * 2, r * 2);
                for (int i = -60; i <= 60; i += 30)
                {
                    float yOff = (float)Math.Sin(i * Math.PI / 180.0) * r;
                    float xRad = (float)Math.Cos(i * Math.PI / 180.0) * r;
                    g.DrawEllipse(gridPen, cx - xRad, cy + yOff - xRad * 0.18f, xRad * 2, xRad * 0.36f);
                }

                for (int i = 0; i < 6; i++)
                {
                    double a = _angleY + (i * Math.PI / 6.0);
                    float rx = Math.Abs((float)Math.Cos(a)) * r;
                    if (rx > 2) g.DrawEllipse(gridPen, cx - rx, cy - r, rx * 2, r * 2);
                }
            }

            int pulseAlpha = (int)Math.Max(0, 220 - (_pulseRadius * 5f));
            using (Pen pulsePen = new Pen(Color.FromArgb(pulseAlpha, _alertActive ? Color.Red : goldCol), 2f))
            {
                g.DrawEllipse(pulsePen, cx - _pulseRadius, cy - _pulseRadius, _pulseRadius * 2, _pulseRadius * 2);
            }

            RectangleF chartRect = new RectangleF(300, 32, Width - 325, Height - 62);
            using (SolidBrush bgChart = new SolidBrush(Color.FromArgb(12, 20, 36)))
            using (Pen borderChart = new Pen(Color.FromArgb(70, primaryCol), 1.2f))
            {
                g.FillRectangle(bgChart, chartRect);
                g.DrawRectangle(borderChart, chartRect.X, chartRect.Y, chartRect.Width, chartRect.Height);
            }

            using (Font fHead = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (SolidBrush bHead = new SolidBrush(_alertActive ? Color.OrangeRed : goldCol))
            {
                string title = _alertActive
                    ? "⚠️ KRİTİK ALARM: PANİK PAROLASI / YÜKSEK RİSK TESPİT EDİLDİ!"
                    : "CANLI İŞLEM HACMİ & ANOMALİ TELEMETRİSİ (NORMAL)";
                g.DrawString(title, fHead, bHead, chartRect.X + 10, 10);
            }

            float barAreaW = chartRect.Width - 30;
            float stepX = barAreaW / _trafficHistory.Count;
            PointF[] linePts = new PointF[_trafficHistory.Count];

            for (int i = 0; i < _trafficHistory.Count; i++)
            {
                float val = _trafficHistory[i];
                float barH = (val / 100f) * (chartRect.Height - 25);
                float bx = chartRect.X + 15 + (i * stepX);
                float by = chartRect.Bottom - barH - 5;

                Color barCol = val > 75 ? Color.FromArgb(190, 231, 76, 60) : Color.FromArgb(150, 52, 152, 219);
                using (SolidBrush bb = new SolidBrush(barCol))
                    g.FillRectangle(bb, bx + 4, by, stepX - 12, barH);

                linePts[i] = new PointF(bx + stepX / 2f - 2, by);
            }

            using (Pen linePen = new Pen(goldCol, 2f))
                g.DrawLines(linePen, linePts);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }
}