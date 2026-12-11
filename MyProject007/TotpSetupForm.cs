using System;
using System.Drawing;
using System.Windows.Forms;
using MyProject007.Helpers;

namespace MyProject007
{
    public class TotpSetupForm : Form
    {
        private readonly string _secretKey;
        private Label lblLiveCode;
        private Label lblTimer;
        private TextBox txtVerifyCode;
        private readonly Timer _tickTimer;

        public TotpSetupForm()
        {
            // Oturum boyunca sabit kalması için deterministik veya yeni anahtar
            _secretKey = "ARKBANK2026GUVEN";
            InitializeDesign();

            _tickTimer = new Timer { Interval = 500 };
            _tickTimer.Tick += (s, e) => UpdateLiveTotp();
            _tickTimer.Start();
            UpdateLiveTotp();
        }

        private void InitializeDesign()
        {
            this.Text = "ARK BANK - Google Authenticator (RFC 6238 TOTP)";
            this.Size = new Size(490, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = UiTheme.BgDark;

            Ark3DPanel card = new Ark3DPanel
            {
                Location = new Point(20, 18),
                Size = new Size(432, 345),
                CardTopColor = Color.FromArgb(24, 44, 72),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };

            Label lblTitle = new Label
            {
                Text = "GOOGLE AUTHENTICATOR (2FA TOTP)",
                ForeColor = UiTheme.VibrantGold,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                Location = new Point(22, 18),
                AutoSize = true
            };

            Label lblInfo = new Label
            {
                Text = "Telefonunuzdaki Google Authenticator uygulamasında 'Kurulum anahtarı gir' seçeneğine aşağıdaki anahtarı ekleyin:",
                ForeColor = UiTheme.LightIceBlue,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(22, 48),
                Size = new Size(388, 36)
            };

            TextBox txtSecret = new TextBox
            {
                Text = _secretKey,
                ReadOnly = true,
                Location = new Point(22, 92),
                Size = new Size(275, 28),
                Font = new Font("Consolas", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(12, 22, 38),
                ForeColor = UiTheme.VibrantGold,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnCopy = new Button { Text = "KOPYALA", Location = new Point(305, 90), Size = new Size(105, 30) };
            UiTheme.StyleButton(btnCopy, UiTheme.CardLightBg, UiTheme.PureWhite);
            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(_secretKey);
                ArkToastNotification.ShowToast("KOPYALANDI", "Kurulum anahtarı panoya kopyalandı.", ToastType.Info);
            };

            lblLiveCode = new Label
            {
                Text = "000 000",
                ForeColor = Color.FromArgb(74, 222, 128),
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 22F, FontStyle.Bold),
                Location = new Point(22, 138),
                AutoSize = true
            };

            lblTimer = new Label
            {
                Text = "Kalan Süre: 30 sn",
                ForeColor = UiTheme.SoftGold,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(235, 152),
                AutoSize = true
            };

            Label lblTest = new Label
            {
                Text = "Doğrulama Kodu (6 Haneli):",
                ForeColor = UiTheme.PureWhite,
                BackColor = Color.Transparent,
                Location = new Point(22, 198),
                AutoSize = true
            };

            txtVerifyCode = new TextBox { Location = new Point(22, 222), Size = new Size(388, 28) };
            UiTheme.StyleTextBox(txtVerifyCode);

            Button btnVerify = new Button { Text = "KODU DOĞRULA", Location = new Point(22, 268), Size = new Size(388, 40) };
            UiTheme.StyleButton(btnVerify, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnVerify.Click += (s, e) =>
            {
                if (TotpAuthenticator.VerifyCode(_secretKey, txtVerifyCode.Text))
                {
                    ArkToastNotification.ShowToast("2FA DOĞRULANDI", "Google Authenticator eşleştirmesi başarılı!", ToastType.Success);
                }
                else
                {
                    ArkToastNotification.ShowToast("HATALI KOD", "Girilen 6 haneli kod geçersiz veya süresi dolmuş.", ToastType.Error);
                }
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblInfo, txtSecret, btnCopy, lblLiveCode, lblTimer, lblTest, txtVerifyCode, btnVerify });
            this.Controls.Add(card);
        }

        private void UpdateLiveTotp()
        {
            string code = TotpAuthenticator.ComputeCode(_secretKey);
            int rem = TotpAuthenticator.GetRemainingSeconds();
            lblLiveCode.Text = code.Insert(3, " ");
            lblTimer.Text = $"Yenilenme: {rem} sn";
            lblTimer.ForeColor = rem <= 5 ? UiTheme.CrimsonRed : UiTheme.SoftGold;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tickTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}