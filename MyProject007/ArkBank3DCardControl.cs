using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public class ArkBank3DCardControl : Control
    {
        private float _rotX = 0f;
        private float _rotY = 0f;
        private float _targetRotX = 0f;
        private float _targetRotY = 0f;
        private bool _isFlipped = false;
        private float _flipAngle = 0f;
        private readonly Timer _animTimer;

        public string CardHolder { get; set; } = "EYÜP CAN ARKAN";
        public string AccountNumber { get; set; } = "TR00 0000 0001";
        public string BalanceText { get; set; } = "₺9.000,00";
        public bool IsVaultLocked { get; set; } = true;
        public bool IsDuressMode { get; set; } = false;

        public ArkBank3DCardControl()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.SupportsTransparentBackColor, true);

            this.BackColor = Color.FromArgb(19, 34, 56);
            this.Size = new Size(265, 162);
            this.Cursor = Cursors.Hand;

            _animTimer = new Timer { Interval = 16 };
            _animTimer.Tick += (s, e) =>
            {
                _rotX += (_targetRotX - _rotX) * 0.18f;
                _rotY += (_targetRotY - _rotY) * 0.18f;

                float targetFlip = _isFlipped ? 180f : 0f;
                _flipAngle += (targetFlip - _flipAngle) * 0.15f;

                if (Math.Abs(_targetRotX - _rotX) > 0.05f ||
                    Math.Abs(_targetRotY - _rotY) > 0.05f ||
                    Math.Abs(targetFlip - _flipAngle) > 0.2f)
                {
                    this.Invalidate();
                }
            };
            _animTimer.Start();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (this.Parent != null) this.BackColor = this.Parent.BackColor;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            float cx = Width / 2f;
            float cy = Height / 2f;
            _targetRotY = ((e.X - cx) / cx) * 14f;
            _targetRotX = -((e.Y - cy) / cy) * 14f;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _targetRotX = 0f;
            _targetRotY = 0f;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            _isFlipped = !_isFlipped;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(this.Parent != null ? this.Parent.BackColor : this.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float totalYaw = _rotY + _flipAngle;
            double radY = totalYaw * Math.PI / 180.0;
            double radX = _rotX * Math.PI / 180.0;

            float scaleX = (float)Math.Cos(radY);
            float skewY = (float)Math.Sin(radY) * 0.10f;
            float scaleY = (float)Math.Cos(radX);

            bool showBack = Math.Cos(radY) < 0;
            float absScaleX = Math.Max(0.05f, Math.Abs(scaleX));

            float cardW = Width - 18;
            float cardH = Height - 18;
            float cx = Width / 2f;
            float cy = Height / 2f;

            // Derinlik Gölgesi
            using (GraphicsPath shadowPath = CreateRoundedRect(
                cx - (cardW * absScaleX) / 2f + (_rotY * 0.4f),
                cy - (cardH * scaleY) / 2f + 6 - (_rotX * 0.4f),
                cardW * absScaleX, cardH * scaleY, 15))
            using (PathGradientBrush shadowBrush = new PathGradientBrush(shadowPath))
            {
                shadowBrush.CenterColor = Color.FromArgb(100, 4, 8, 16);
                shadowBrush.SurroundColors = new[] { Color.Transparent };
                g.FillPath(shadowBrush, shadowPath);
            }

            Matrix m = new Matrix();
            m.Translate(cx, cy);
            m.Scale(absScaleX, scaleY);
            m.Shear(0, showBack ? -skewY : skewY);
            m.Translate(-cardW / 2f, -cardH / 2f);
            g.Transform = m;

            RectangleF rect = new RectangleF(0, 0, cardW, cardH);
            using (GraphicsPath cardPath = CreateRoundedRect(0, 0, cardW, cardH, 15))
            {
                Color c1 = IsDuressMode ? Color.FromArgb(115, 24, 34) : Color.FromArgb(26, 52, 86);
                Color c2 = IsDuressMode ? Color.FromArgb(48, 10, 16) : Color.FromArgb(11, 22, 40);

                using (LinearGradientBrush bgBrush = new LinearGradientBrush(rect, c1, c2, 35f))
                    g.FillPath(bgBrush, cardPath);

                // Kart İçi Dekoratif İnce Dalga / Katman
                g.SetClip(cardPath);
                using (SolidBrush decoBrush = new SolidBrush(Color.FromArgb(14, 245, 197, 24)))
                    g.FillEllipse(decoBrush, cardW - 110, -40, 160, 160);

                // Dinamik Işık Yansıması
                float lightX = cardW / 2f + (_rotY * 5f);
                float lightY = cardH / 2f - (_rotX * 3.5f);
                using (GraphicsPath lightPath = new GraphicsPath())
                {
                    lightPath.AddEllipse(lightX - 110, lightY - 110, 220, 220);
                    using (PathGradientBrush lightBrush = new PathGradientBrush(lightPath))
                    {
                        lightBrush.CenterColor = Color.FromArgb(42, 255, 255, 255);
                        lightBrush.SurroundColors = new[] { Color.Transparent };
                        g.FillPath(lightBrush, lightPath);
                    }
                }
                g.ResetClip();

                using (Pen borderPen = new Pen(Color.FromArgb(150, 245, 197, 24), 1.3f))
                    g.DrawPath(borderPen, cardPath);

                if (!showBack) DrawFrontFace(g, cardW, cardH);
                else DrawBackFace(g, cardW, cardH);
            }
        }

        private void DrawFrontFace(Graphics g, float w, float h)
        {
            using (Font brandFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font badgeFont = new Font("Segoe UI", 6.8f, FontStyle.Bold))
            using (Font numFont = new Font("Consolas", 11f, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 6.8f, FontStyle.Regular))
            using (Font nameFont = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (SolidBrush goldBrush = new SolidBrush(Color.FromArgb(245, 197, 24)))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            {
                // Sol Üst Marka
                g.DrawString("ARK BANK", brandFont, goldBrush, 14, 12);

                // Sağ Üst Vault Rozeti (Çakışmasız)
                string badgeText = IsVaultLocked ? "VAULT KİLİTLİ" : "VAULT AÇIK";
                SizeF badgeSize = g.MeasureString(badgeText, badgeFont);
                RectangleF badgeRect = new RectangleF(w - badgeSize.Width - 20, 11, badgeSize.Width + 10, 17);
                using (GraphicsPath bp = CreateRoundedRect(badgeRect.X, badgeRect.Y, badgeRect.Width, badgeRect.Height, 6))
                using (SolidBrush bb = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
                using (Pen bpen = new Pen(Color.FromArgb(90, 245, 197, 24), 0.8f))
                {
                    g.FillPath(bb, bp);
                    g.DrawPath(bpen, bp);
                }
                g.DrawString(badgeText, badgeFont, whiteBrush, badgeRect.X + 5, badgeRect.Y + 3);

                // Detaylı Altın EMV Çip
                RectangleF chip = new RectangleF(15, 40, 34, 24);
                using (GraphicsPath chipPath = CreateRoundedRect(chip.X, chip.Y, chip.Width, chip.Height, 4))
                using (LinearGradientBrush chipBrush = new LinearGradientBrush(chip, Color.FromArgb(255, 224, 102), Color.FromArgb(184, 134, 11), 45f))
                using (Pen chipLine = new Pen(Color.FromArgb(110, 90, 50, 0), 0.8f))
                {
                    g.FillPath(chipBrush, chipPath);
                    g.DrawLine(chipLine, chip.X + 11, chip.Y, chip.X + 11, chip.Bottom);
                    g.DrawLine(chipLine, chip.X + 23, chip.Y, chip.X + 23, chip.Bottom);
                    g.DrawLine(chipLine, chip.X, chip.Y + 12, chip.Right, chip.Y + 12);
                    g.DrawPath(chipLine, chipPath);
                }

                // Hesap Numarası
                g.DrawString(AccountNumber, numFont, whiteBrush, 14, 74);

                // Alt Kısım: Kart Sahibi ve Çevir İpucu
                g.DrawString("KART SAHİBİ", labelFont, Brushes.Silver, 14, 102);
                g.DrawString(CardHolder.ToUpper(), nameFont, whiteBrush, 14, 114);
                g.DrawString("Çevir ↻", labelFont, goldBrush, w - 48, 117);
            }
        }

        private void DrawBackFace(Graphics g, float w, float h)
        {
            using (Font titleFont = new Font("Segoe UI", 7.8f, FontStyle.Bold))
            using (Font valFont = new Font("Consolas", 9.5f, FontStyle.Bold))
            using (SolidBrush stripBrush = new SolidBrush(Color.FromArgb(8, 14, 24)))
            {
                g.FillRectangle(stripBrush, 0, 16, w, 26);
                g.FillRectangle(Brushes.WhiteSmoke, 14, 52, w - 28, 25);
                g.DrawString($"BAKİYE: {BalanceText}", valFont, Brushes.Black, 20, 57);

                g.DrawString("PROTOKOL: PBKDF2-SHA256", titleFont, Brushes.LightGray, 14, 88);
                g.DrawString(IsDuressMode ? "DURUM: SESSİZ ALARM AKTİF" : "DURUM: KORUMALI OTURUM", titleFont,
                    IsDuressMode ? Brushes.OrangeRed : Brushes.LightGreen, 14, 106);
            }
        }

        private GraphicsPath CreateRoundedRect(float x, float y, float w, float h, float r)
        {
            GraphicsPath path = new GraphicsPath();
            float d = r * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}