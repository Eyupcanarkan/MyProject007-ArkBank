using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public class Ark3DGlobeControl : Control
    {
        private float _angleY = 0f;
        private float _tiltX = 0.25f;
        private float _velY = 0.010f; 
        private float _velX = 0f;
        private bool _isDragging = false;
        private Point _lastMouse;

        private readonly Timer _timer;
        private readonly List<(float lat, float lon, bool isHub)> _nodes = new List<(float, float, bool)>();

        public Color HubColor { get; set; } = Color.FromArgb(245, 197, 24);

        public Ark3DGlobeControl()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            this.BackColor = UiTheme.BgDark;
            this.Size = new Size(380, 480);
            this.Cursor = Cursors.Hand;

            GenerateGlobeNodes();

            _timer = new Timer { Interval = 16 };
            _timer.Tick += (s, e) =>
            {
                if (!_isDragging)
                {
                    _angleY += _velY;
                    _tiltX += _velX;

                    _tiltX = Math.Max(-1.3f, Math.Min(1.3f, _tiltX));

                    _velY += (0.010f - _velY) * 0.04f;
                    _velX *= 0.92f;
                }
                this.Invalidate();
            };
            _timer.Start();
        }

        private void GenerateGlobeNodes()
        {
            Random rnd = new Random(42);
            for (int i = 0; i < 95; i++)
            {
                float lat = (float)(Math.Asin(2.0 * rnd.NextDouble() - 1.0));
                float lon = (float)(rnd.NextDouble() * Math.PI * 2.0);
                _nodes.Add((lat, lon, i % 6 == 0));
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _lastMouse = e.Location;
                _velX = 0f;
                _velY = 0f;
                this.Cursor = Cursors.SizeAll;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isDragging)
            {
                int dx = e.X - _lastMouse.X;
                int dy = e.Y - _lastMouse.Y;

                _velY = dx * 0.012f;
                _velX = dy * 0.012f;

                _angleY += _velY;
                _tiltX = Math.Max(-1.3f, Math.Min(1.3f, _tiltX + _velX));

                _lastMouse = e.Location;
                this.Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = false;
                this.Cursor = Cursors.Hand;
            }
        }

        private PointF Project(float x, float y, float z, float cx, float cy, float radius, out float zDepth)
        {
            float cosY = (float)Math.Cos(_angleY);
            float sinY = (float)Math.Sin(_angleY);
            float x1 = x * cosY - z * sinY;
            float z1 = x * sinY + z * cosY;

            float cosX = (float)Math.Cos(_tiltX);
            float sinX = (float)Math.Sin(_tiltX);
            float y2 = y * cosX - z1 * sinX;
            float z2 = y * sinX + z1 * cosX;

            zDepth = z2;
            float perspective = 3.2f / (3.2f - z2 * 0.65f);
            return new PointF(cx + x1 * radius * perspective, cy - y2 * radius * perspective);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(this.Parent != null ? this.Parent.BackColor : this.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cx = Width / 2f;
            float cy = Height / 2f - 18f;
            float radius = Math.Min(Width, Height) * 0.36f;


            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(cx - radius * 1.28f, cy - radius * 1.28f, radius * 2.56f, radius * 2.56f);
                using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                {
                    pgb.CenterColor = Color.FromArgb(44, 40, 120, 220);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, glowPath);
                }
            }

        
            using (GraphicsPath spherePath = new GraphicsPath())
            {
                spherePath.AddEllipse(cx - radius, cy - radius, radius * 2, radius * 2);
                using (PathGradientBrush sphereBrush = new PathGradientBrush(spherePath))
                {
                    sphereBrush.CenterPoint = new PointF(cx - radius * 0.3f, cy - radius * 0.3f);
                    sphereBrush.CenterColor = Color.FromArgb(26, 52, 92);
                    sphereBrush.SurroundColors = new[] { Color.FromArgb(10, 18, 34) };
                    g.FillPath(sphereBrush, spherePath);
                }
            }

         
            for (int latDeg = -60; latDeg <= 60; latDeg += 30)
            {
                float lat = latDeg * (float)Math.PI / 180f;
                float rLat = (float)Math.Cos(lat);
                float y = (float)Math.Sin(lat);

                PointF? prev = null;
                for (int lonDeg = 0; lonDeg <= 360; lonDeg += 10)
                {
                    float lon = lonDeg * (float)Math.PI / 180f;
                    PointF pt = Project(rLat * (float)Math.Cos(lon), y, rLat * (float)Math.Sin(lon), cx, cy, radius, out float zDepth);
                    if (prev.HasValue && zDepth > -0.15f)
                    {
                        int alpha = (int)Math.Max(18, Math.Min(115, (zDepth + 0.5f) * 85));
                        using (Pen p = new Pen(Color.FromArgb(alpha, 120, 190, 255), 1f))
                            g.DrawLine(p, prev.Value, pt);
                    }
                    prev = pt;
                }
            }

            
            for (int lonDeg = 0; lonDeg < 180; lonDeg += 30)
            {
                float lon = lonDeg * (float)Math.PI / 180f;
                PointF? prev = null;
                for (int latDeg = 0; latDeg <= 360; latDeg += 10)
                {
                    float lat = latDeg * (float)Math.PI / 180f;
                    PointF pt = Project((float)(Math.Cos(lat) * Math.Cos(lon)), (float)Math.Sin(lat), (float)(Math.Cos(lat) * Math.Sin(lon)), cx, cy, radius, out float zDepth);
                    if (prev.HasValue && zDepth > -0.15f)
                    {
                        int alpha = (int)Math.Max(18, Math.Min(115, (zDepth + 0.5f) * 85));
                        using (Pen p = new Pen(Color.FromArgb(alpha, 120, 190, 255), 1f))
                            g.DrawLine(p, prev.Value, pt);
                    }
                    prev = pt;
                }
            }

           
            foreach (var node in _nodes)
            {
                PointF pt = Project((float)(Math.Cos(node.lat) * Math.Cos(node.lon)), (float)Math.Sin(node.lat), (float)(Math.Cos(node.lat) * Math.Sin(node.lon)), cx, cy, radius, out float zDepth);
                if (zDepth > 0.05f)
                {
                    int alpha = (int)Math.Min(255, zDepth * 255);
                    float dotSize = node.isHub ? 5.5f : 2.8f;
                    Color dotCol = node.isHub
                        ? Color.FromArgb(alpha, HubColor.R, HubColor.G, HubColor.B)
                        : Color.FromArgb(alpha, 150, 220, 255);

                    using (SolidBrush b = new SolidBrush(dotCol))
                        g.FillEllipse(b, pt.X - dotSize / 2f, pt.Y - dotSize / 2f, dotSize, dotSize);
                }
            }

            using (Font fTitle = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8.2F, FontStyle.Regular))
            using (SolidBrush gold = new SolidBrush(HubColor))
            using (SolidBrush ice = new SolidBrush(Color.FromArgb(180, 210, 240)))
            {
                string t1 = "GLOBAL GÜVENLİ BANKACILIK AĞI";
                string t2 = "Döndürmek için küreyi sürükleyin • PBKDF2 & 2FA";
                SizeF s1 = g.MeasureString(t1, fTitle);
                SizeF s2 = g.MeasureString(t2, fSub);
                g.DrawString(t1, fTitle, gold, cx - s1.Width / 2f, cy + radius + 26);
                g.DrawString(t2, fSub, ice, cx - s2.Width / 2f, cy + radius + 48);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }
}