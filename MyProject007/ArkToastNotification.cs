using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MyProject007
{
    public enum ToastType { Success, Warning, Error, Info }

    public class ArkToastNotification : Form
    {
        private readonly Timer _animTimer;
        private readonly Timer _stayTimer;
        private int _targetY;
        private bool _closing = false;
        private readonly Color _accentColor;

        private ArkToastNotification(string title, string message, ToastType type)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.Size = new Size(340, 82);
            this.BackColor = Color.FromArgb(18, 32, 54);
            this.Opacity = 0.0;

            switch (type)
            {
                case ToastType.Success: _accentColor = Color.FromArgb(46, 204, 113); break;
                case ToastType.Warning: _accentColor = Color.FromArgb(245, 197, 24); break;
                case ToastType.Error: _accentColor = Color.FromArgb(231, 76, 60); break;
                default: _accentColor = Color.FromArgb(52, 152, 219); break;
            }

            Label lblTitle = new Label
            {
                Text = title.ToUpper(),
                ForeColor = _accentColor,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(18, 12),
                AutoSize = true
            };

            Label lblMsg = new Label
            {
                Text = message,
                ForeColor = Color.WhiteSmoke,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Location = new Point(18, 34),
                Size = new Size(305, 38)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMsg);

            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            _targetY = workingArea.Bottom - this.Height - 18;
            this.Location = new Point(workingArea.Right - this.Width - 18, workingArea.Bottom + 10);

            _animTimer = new Timer { Interval = 15 };
            _animTimer.Tick += AnimTimer_Tick;

            _stayTimer = new Timer { Interval = 3200 };
            _stayTimer.Tick += (s, e) =>
            {
                _stayTimer.Stop();
                _closing = true;
                _animTimer.Start();
            };

            this.Click += (s, e) => { _closing = true; _animTimer.Start(); };
            _animTimer.Start();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (!_closing)
            {
                if (this.Top > _targetY) this.Top -= 6;
                if (this.Opacity < 0.96) this.Opacity += 0.08;
                if (this.Top <= _targetY && this.Opacity >= 0.96)
                {
                    this.Top = _targetY;
                    _animTimer.Stop();
                    _stayTimer.Start();
                }
            }
            else
            {
                this.Opacity -= 0.08;
                this.Top += 4;
                if (this.Opacity <= 0.05)
                {
                    _animTimer.Stop();
                    this.Close();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush bar = new SolidBrush(_accentColor))
                g.FillRectangle(bar, 0, 0, 6, this.Height);

            using (Pen border = new Pen(Color.FromArgb(90, _accentColor), 1.2f))
                g.DrawRectangle(border, 0, 0, this.Width - 1, this.Height - 1);
        }

        public static void ShowToast(string title, string message, ToastType type = ToastType.Info)
        {
            ArkToastNotification toast = new ArkToastNotification(title, message, type);
            toast.Show();
        }
    }
}