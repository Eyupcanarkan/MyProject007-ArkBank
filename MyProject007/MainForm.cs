using System;
using System.Drawing;
using System.Windows.Forms;
using MyProject007.BLL;
using MyProject007.Helpers;

namespace MyProject007
{
    public partial class MainForm : Form
    {
        private readonly UserService _userService = new UserService();
        private readonly ArkBankApiServer _apiServer = new ArkBankApiServer();

        private Timer timerSession;
        private bool sessionUyarisiGosterildi = false;

        private const string HINT_TARGET_ACC = "Örn: TR1000000002";
        private const string HINT_AMOUNT = "Gönderilecek tutar (TL)";
        private const string HINT_DESC = "İşlem açıklaması (örn: Kira, Borç)";

        private Panel pnlHeader;
        private Label lblBankLogo;
        private Label lblUserTitle;
        private Label lblRole;
        private Label lblKalanSure;
        private Button btnUserManagement;
        private Button btnWealthCenter;
        private Button btnLogout;

        private Ark3DPanel pnlBalanceCard;
        private ArkBank3DCardControl card3D;
        private Label lblCardHead;
        private Label lblAccNo;
        private Label lblBalanceValue;
        private Button btnChangePassword;
        private Button btnChangeDuressPassword;

        private Ark3DPanel pnlTransfer;
        private TextBox txtTargetAcc;
        private TextBox txtTransferAmount;
        private TextBox txtTransferDesc;
        private Button btnSendMoney;

        private Ark3DPanel pnlHistory;
        private DataGridView dgvHistory;
        private Button btnExportCsv;

        private Ark3DPanel pnlAdminDashboard;
        private AdminSoc3DControl soc3D;

        public MainForm()
        {
            InitializeDesign();
            SetupSessionTimer();
        }

        private void InitializeDesign()
        {
            this.Text = "ARK BANK - Kurumsal Bankacılık Portalı";
            this.Size = new Size(1150, 730);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UiTheme.BgDark;

            // Üst Başlık Çubuğu
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = UiTheme.CardBg };

            lblBankLogo = new Label
            {
                Text = "ARK BANK",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = UiTheme.VibrantGold,
                Location = new Point(25, 18),
                AutoSize = true
            };

            lblUserTitle = new Label
            {
                Text = "Hoş Geldiniz, ...",
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = UiTheme.PureWhite,
                Location = new Point(28, 54),
                AutoSize = true
            };

            lblRole = new Label
            {
                Text = "Rol: ...",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.LightIceBlue,
                Location = new Point(320, 56),
                AutoSize = true
            };

            lblKalanSure = new Label
            {
                Text = "Kalan Süre: 10:00",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = UiTheme.SoftGold,
                Location = new Point(560, 32),
                AutoSize = true
            };

            btnUserManagement = new Button { Text = "KULLANICI YÖNETİMİ", Size = new Size(185, 42), Location = new Point(775, 26) };
            UiTheme.StyleButton(btnUserManagement, UiTheme.CardLightBg, UiTheme.PureWhite);
            btnUserManagement.Click += (s, e) =>
            {
                this.Hide();
                using (var form = new UserManagementForm())
                {
                    form.ShowDialog();
                }
                this.Show();
                BakiyeVeGecmisYukle();
            };

            btnWealthCenter = new Button { Text = "KASA & VARLIK", Size = new Size(185, 42), Location = new Point(775, 26) };
            UiTheme.StyleButton(btnWealthCenter, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnWealthCenter.Click += (s, e) =>
            {
                using (var form = new WealthAndVaultForm())
                {
                    form.ShowDialog();
                }
                BakiyeVeGecmisYukle();
            };

            btnLogout = new Button { Text = "ÇIKIŞ", Size = new Size(100, 42), Location = new Point(980, 26) };
            UiTheme.StyleButton(btnLogout, UiTheme.CrimsonRed, Color.White);
            btnLogout.Click += BtnLogout_Click;

            pnlHeader.Controls.Add(lblBankLogo);
            pnlHeader.Controls.Add(lblUserTitle);
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Controls.Add(lblKalanSure);
            pnlHeader.Controls.Add(btnUserManagement);
            pnlHeader.Controls.Add(btnWealthCenter);
            pnlHeader.Controls.Add(btnLogout);

            // 3D Bakiye Paneli
            pnlBalanceCard = new Ark3DPanel
            {
                Size = new Size(526, 205),
                Location = new Point(30, 115),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };

            lblCardHead = new Label { Text = "VADESİZ MEVDUAT HESABI", Location = new Point(22, 18), ForeColor = UiTheme.SoftGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true };
            lblAccNo = new Label { Text = "Hesap No: ...", Location = new Point(22, 48), ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Font = new Font("Segoe UI", 10.5F), AutoSize = true, Visible = false };
            lblBalanceValue = new Label { Text = "0.00 TL", Location = new Point(20, 85), ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 24F, FontStyle.Bold), AutoSize = true };

            btnChangePassword = new Button { Text = "Parola Değiştir", Location = new Point(220, 150), Size = new Size(115, 34) };
            UiTheme.StyleButton(btnChangePassword, UiTheme.CardLightBg, UiTheme.PureWhite);
            btnChangePassword.Click += (s, e) =>
            {
                this.Hide();
                using (var form = new ChangePasswordForm(Session.UserID))
                {
                    form.ShowDialog();
                }
                this.Show();
            };

            btnChangeDuressPassword = new Button { Text = "Panik Parolası", Location = new Point(345, 150), Size = new Size(115, 34) };
            UiTheme.StyleButton(btnChangeDuressPassword, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnChangeDuressPassword.Click += (s, e) =>
            {
                using (var form = new ChangeDuressPasswordForm())
                {
                    form.ShowDialog();
                }
            };

            pnlBalanceCard.Controls.Add(lblCardHead);
            pnlBalanceCard.Controls.Add(lblAccNo);
            pnlBalanceCard.Controls.Add(lblBalanceValue);
            pnlBalanceCard.Controls.Add(btnChangePassword);
            pnlBalanceCard.Controls.Add(btnChangeDuressPassword);

            // 3D Transfer Paneli
            pnlTransfer = new Ark3DPanel
            {
                Size = new Size(530, 205),
                Location = new Point(570, 115),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };

            Label lblTransHead = new Label { Text = "HIZLI HAVALE / EFT", Location = new Point(20, 15), ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true };

            Label lblTarget = new Label { Text = "Alıcı Hesap Numarası", Location = new Point(20, 42), ForeColor = UiTheme.LightIceBlue, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), AutoSize = true };
            txtTargetAcc = new TextBox { Location = new Point(20, 64), Size = new Size(230, 28) };
            UiTheme.StyleTextBox(txtTargetAcc);
            UiTheme.SetPlaceholder(txtTargetAcc, HINT_TARGET_ACC);

            Label lblAmount = new Label { Text = "Tutar (TL)", Location = new Point(270, 42), ForeColor = UiTheme.LightIceBlue, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), AutoSize = true };
            txtTransferAmount = new TextBox { Location = new Point(270, 64), Size = new Size(230, 28) };
            UiTheme.StyleTextBox(txtTransferAmount);
            UiTheme.SetPlaceholder(txtTransferAmount, HINT_AMOUNT);

            Label lblDesc = new Label { Text = "Açıklama", Location = new Point(20, 98), ForeColor = UiTheme.LightIceBlue, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), AutoSize = true };
            txtTransferDesc = new TextBox { Location = new Point(20, 120), Size = new Size(480, 28) };
            UiTheme.StyleTextBox(txtTransferDesc);
            UiTheme.SetPlaceholder(txtTransferDesc, HINT_DESC);

            btnSendMoney = new Button { Text = "ONAYLA VE GÖNDER", Location = new Point(20, 158), Size = new Size(480, 36) };
            UiTheme.StyleButton(btnSendMoney, UiTheme.CrimsonRed, Color.White);
            btnSendMoney.Click += BtnSendMoney_Click;

            pnlTransfer.Controls.Add(lblTransHead);
            pnlTransfer.Controls.Add(lblTarget);
            pnlTransfer.Controls.Add(txtTargetAcc);
            pnlTransfer.Controls.Add(lblAmount);
            pnlTransfer.Controls.Add(txtTransferAmount);
            pnlTransfer.Controls.Add(lblDesc);
            pnlTransfer.Controls.Add(txtTransferDesc);
            pnlTransfer.Controls.Add(btnSendMoney);

            // 3D Hesap Hareketleri Paneli
            pnlHistory = new Ark3DPanel
            {
                Size = new Size(1070, 340),
                Location = new Point(30, 335),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };

            Label lblHistoryTitle = new Label { Text = "HESAP HAREKETLERİ GEÇMİŞİ", Location = new Point(20, 16), ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11F, FontStyle.Bold), AutoSize = true };

            btnExportCsv = new Button { Text = "EXCEL / CSV AKTAR", Location = new Point(890, 12), Size = new Size(160, 30) };
            UiTheme.StyleButton(btnExportCsv, UiTheme.CardLightBg, UiTheme.VibrantGold);
            btnExportCsv.Click += (s, e) =>
            {
                if (dgvHistory.Rows.Count == 0)
                {
                    ArkToastNotification.ShowToast("DIŞA AKTARIM", "Aktarılacak hesap hareketi bulunamadı.", ToastType.Warning);
                    return;
                }
                ReceiptAndExportService.ExportDataGridViewToCsv(dgvHistory, "ARK_BANK_Hesap_Hareketleri");
                ArkToastNotification.ShowToast("RAPOR HAZIR", "Hesap hareketleri CSV/Excel formatında kaydedildi.", ToastType.Success);
            };

            dgvHistory = new DataGridView
            {
                Location = new Point(20, 50),
                Size = new Size(1030, 270),
                BackgroundColor = UiTheme.BgDark,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };
            dgvHistory.DefaultCellStyle.BackColor = UiTheme.CardBg;
            dgvHistory.DefaultCellStyle.ForeColor = UiTheme.PureWhite;
            dgvHistory.DefaultCellStyle.SelectionBackColor = UiTheme.VibrantGold;
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 18, 36);
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 48, 88);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SoftGold;
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHistory.EnableHeadersVisualStyles = false;

            pnlHistory.Controls.Add(lblHistoryTitle);
            pnlHistory.Controls.Add(btnExportCsv);
            pnlHistory.Controls.Add(dgvHistory);

            // 3D Admin Yönetim & SOC Merkezi Paneli
            pnlAdminDashboard = new Ark3DPanel
            {
                Size = new Size(1070, 560),
                Location = new Point(30, 115),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16,
                Visible = false
            };

            Label lblAdminHead = new Label { Text = "ARK BANK - SİBER GÜVENLİK OPERASYON MERKEZİ (SOC)", ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(25, 22), AutoSize = true };
            Label lblAdminInfo = new Label
            {
                Text = "Yönetici Hesabı Aktif.\n\n" +
                       "• Müşterileri yönetebilir, 2FA Google Authenticator eşleştirebilir, canlı REST API sunucusunu açabilir ve otomatik birim testlerini çalıştırabilirsiniz.\n" +
                       "• Güvenlik alarm ve işlem denetim kayıtları SQL AuditLogs tablosunda ve aşağıdaki 3D SOC telemetrisinde anlık izlenmektedir.",
                ForeColor = UiTheme.LightIceBlue,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(25, 62),
                Size = new Size(1015, 130)
            };

            Button btnGoUsers = new Button { Text = "MÜŞTERİ YÖNETİMİ", Location = new Point(25, 215), Size = new Size(190, 45) };
            UiTheme.StyleButton(btnGoUsers, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnGoUsers.Click += (s, e) => btnUserManagement.PerformClick();

            soc3D = new AdminSoc3DControl
            {
                Location = new Point(25, 278),
                Size = new Size(1015, 255)
            };

            Button btnSimAlert = new Button { Text = "⚠️ PANİK ALARMI", Location = new Point(225, 215), Size = new Size(190, 45) };
            UiTheme.StyleButton(btnSimAlert, UiTheme.CrimsonRed, Color.White);
            bool alertOn = false;
            btnSimAlert.Click += (s, e) =>
            {
                alertOn = !alertOn;
                soc3D.TriggerDuressAlert(alertOn);
                ArkToastNotification.ShowToast(
                    alertOn ? "DURESS ALARMI AKTİF" : "ALARM TEMİZLENDİ",
                    alertOn ? "Sistemde sessiz panik oturumu tespit edildi!" : "Güvenlik durumu normale döndü.",
                    alertOn ? ToastType.Error : ToastType.Success);
            };

            Button btnTotpSetup = new Button { Text = "🔐 2FA TOTP", Location = new Point(425, 215), Size = new Size(185, 45) };
            UiTheme.StyleButton(btnTotpSetup, UiTheme.CardLightBg, UiTheme.VibrantGold);
            btnTotpSetup.Click += (s, e) =>
            {
                using (var totpForm = new TotpSetupForm())
                {
                    totpForm.ShowDialog();
                }
            };

            Button btnApiToggle = new Button { Text = "🌐 REST API BAŞLAT", Location = new Point(620, 215), Size = new Size(205, 45) };
            UiTheme.StyleButton(btnApiToggle, UiTheme.CardLightBg, Color.FromArgb(74, 222, 128));
            btnApiToggle.Click += (s, e) =>
            {
                if (!_apiServer.IsRunning)
                {
                    try
                    {
                        _apiServer.Start();
                        btnApiToggle.Text = "🟢 API AÇIK (DURDUR)";
                        ArkToastNotification.ShowToast("REST API AKTİF", $"Sunucu {_apiServer.BaseUrl} adresinde çalışıyor.", ToastType.Success);
                        _apiServer.OpenDocsInBrowser();
                    }
                    catch (Exception ex)
                    {
                        ArkToastNotification.ShowToast("API HATASI", ex.Message, ToastType.Error);
                    }
                }
                else
                {
                    _apiServer.Stop();
                    btnApiToggle.Text = "🌐 REST API BAŞLAT";
                    ArkToastNotification.ShowToast("REST API DURDURULDU", "HTTP servisi güvenli şekilde kapatıldı.", ToastType.Info);
                }
            };

            Button btnRunTests = new Button { Text = "🧪 BİRİM TESTLERİ", Location = new Point(835, 215), Size = new Size(205, 45) };
            UiTheme.StyleButton(btnRunTests, UiTheme.CardLightBg, UiTheme.PureWhite);
            btnRunTests.Click += (s, e) =>
            {
                using (var testForm = new UnitTestRunnerForm())
                {
                    testForm.ShowDialog();
                }
            };

            pnlAdminDashboard.Controls.Add(lblAdminHead);
            pnlAdminDashboard.Controls.Add(lblAdminInfo);
            pnlAdminDashboard.Controls.Add(btnGoUsers);
            pnlAdminDashboard.Controls.Add(btnSimAlert);
            pnlAdminDashboard.Controls.Add(btnTotpSetup);
            pnlAdminDashboard.Controls.Add(btnApiToggle);
            pnlAdminDashboard.Controls.Add(btnRunTests);
            pnlAdminDashboard.Controls.Add(soc3D);

            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlBalanceCard);
            this.Controls.Add(pnlTransfer);
            this.Controls.Add(pnlHistory);
            this.Controls.Add(pnlAdminDashboard);

            this.Load += MainForm_Load;
            this.FormClosing += (s, e) =>
            {
                _apiServer.Stop();
                Application.Exit();
            };
        }

        private void SetupSessionTimer()
        {
            timerSession = new Timer { Interval = 1000 };
            timerSession.Tick += TimerSession_Tick;
            timerSession.Start();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserTitle.Text = $"Hoş Geldiniz, {Session.AdSoyad}";
            lblRole.Text = $"Rol: {Session.Rol} | Giriş: {Session.GirisZamani:dd.MM.yyyy HH:mm}";
            lblAccNo.Text = $"Hesap No: {Session.AccountNumber}";

            bool isAdmin = (Session.Rol == "Admin");
            btnUserManagement.Visible = isAdmin;
            btnWealthCenter.Visible = !isAdmin;

            if (isAdmin)
            {
                pnlBalanceCard.Visible = false;
                pnlTransfer.Visible = false;
                pnlHistory.Visible = false;
                pnlAdminDashboard.Visible = true;
                ArkToastNotification.ShowToast("YÖNETİCİ OTURUMU", "3D SOC, REST API ve Test Merkezi hazır.", ToastType.Info);
            }
            else
            {
                pnlBalanceCard.Visible = true;
                pnlTransfer.Visible = true;
                pnlHistory.Visible = true;
                pnlAdminDashboard.Visible = false;
                BakiyeVeGecmisYukle();

                var oldCard = pnlBalanceCard.Controls["card3D"];
                if (oldCard != null) pnlBalanceCard.Controls.Remove(oldCard);

                int maxBalanceWidth = pnlTransfer.Left - pnlBalanceCard.Left - 14;
                if (maxBalanceWidth > 420) pnlBalanceCard.Width = maxBalanceWidth;

                lblAccNo.Visible = false;

                card3D = new ArkBank3DCardControl
                {
                    Name = "card3D",
                    Location = new Point(14, 22),
                    Size = new Size(255, 158),
                    CardHolder = Session.AdSoyad,
                    AccountNumber = Session.AccountNumber,
                    BalanceText = $"₺{Session.Balance:N2}",
                    IsDuressMode = Session.IsDuressSession,
                    IsVaultLocked = Session.VaultBalance > 0
                };
                pnlBalanceCard.Controls.Add(card3D);
                card3D.BringToFront();

                int rightStartX = card3D.Right + 14;
                lblCardHead.Location = new Point(rightStartX, 24);
                lblBalanceValue.Location = new Point(rightStartX, 52);

                int availableBtnWidth = pnlBalanceCard.Width - rightStartX - 16;
                int singleBtnW = Math.Min(115, (availableBtnWidth - 8) / 2);

                btnChangePassword.Size = new Size(singleBtnW, 36);
                btnChangePassword.Location = new Point(rightStartX, 132);

                btnChangeDuressPassword.Size = new Size(singleBtnW, 36);
                btnChangeDuressPassword.Location = new Point(rightStartX + singleBtnW + 8, 132);

                ArkToastNotification.ShowToast("HOŞ GELDİNİZ", $"{Session.AdSoyad}, korumalı oturumunuz başlatıldı.", ToastType.Success);
            }
        }

        private void BakiyeVeGecmisYukle()
        {
            lblBalanceValue.Text = $"{Session.Balance:C2}";

            if (card3D != null)
            {
                card3D.BalanceText = $"₺{Session.Balance:N2}";
                card3D.IsVaultLocked = Session.VaultBalance > 0;
                card3D.Invalidate();
            }

            if (Session.IsDuressSession)
            {
                lblCardHead.Text = "VADESİZ MEVDUAT [KORUMALI]";
            }
            else if (Session.VaultBalance > 0 && Session.VaultUnlockDate.HasValue)
            {
                lblCardHead.Text = $"VADESİZ (Kasa: {Session.VaultBalance:C2})";
            }
            else
            {
                lblCardHead.Text = "VADESİZ MEVDUAT HESABI";
            }

            try
            {
                dgvHistory.DataSource = _userService.GetUserTransactions(Session.UserID, Session.AccountNumber);
            }
            catch { }
        }

        private void TimerSession_Tick(object sender, EventArgs e)
        {
            TimeSpan kalan = Session.KalanSure();

            if (kalan.TotalSeconds > 0)
            {
                lblKalanSure.Text = $"Kalan Süre: {kalan:mm\\:ss}";
            }

            if (kalan.TotalSeconds <= 60 && kalan.TotalSeconds > 0 && !sessionUyarisiGosterildi)
            {
                sessionUyarisiGosterildi = true;
                ArkToastNotification.ShowToast("OTURUM UYARISI", "Oturumunuz 1 dakika içinde sona erecektir.", ToastType.Warning);
            }

            if (Session.SessionSuresiDolduMu())
            {
                timerSession.Stop();
                _apiServer.Stop();
                MessageBox.Show("Uzun süre işlem yapılmadığı için oturumunuz sonlandırılmıştır.",
                    "Oturum Zaman Aşımı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Session.SessionTemizle();
                LoginForm login = new LoginForm();
                login.Show();
                this.Dispose();
            }
        }

        private void BtnSendMoney_Click(object sender, EventArgs e)
        {
            string targetAcc = (txtTargetAcc.Text == HINT_TARGET_ACC) ? "" : txtTargetAcc.Text.Trim();
            string amountStr = (txtTransferAmount.Text == HINT_AMOUNT) ? "" : txtTransferAmount.Text.Trim();
            string desc = (txtTransferDesc.Text == HINT_DESC) ? "" : txtTransferDesc.Text.Trim();

            if (string.IsNullOrEmpty(targetAcc) || !decimal.TryParse(amountStr, out decimal amount) || amount <= 0)
            {
                ArkToastNotification.ShowToast("GEÇERSİZ GİRİŞ", "Lütfen geçerli bir alıcı hesap numarası ve tutar giriniz.", ToastType.Warning);
                return;
            }

            var risk = FraudDetectionEngine.EvaluateTransfer(Session.UserID, amount, Session.Balance);

            if (risk.BlockTransaction)
            {
                ArkToastNotification.ShowToast("KRİTİK RİSK ENGELİ", $"Risk Skoru: {risk.RiskScore}/100 ({risk.RiskLevel}). İşlem durduruldu.", ToastType.Error);
                MessageBox.Show("İşlem güvenlik motoru tarafından engellendi:\n\n• " + string.Join("\n• ", risk.Reasons),
                    "Fraud Koruma Kalkanı", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (risk.RequiresOtp || _userService.IsHighRiskTransfer(Session.UserID, amount))
            {
                ArkToastNotification.ShowToast("2FA DOĞRULAMA GEREKLİ", $"Risk Skoru: {risk.RiskScore}/100 ({risk.RiskLevel}). OTP onayı bekleniyor.", ToastType.Warning);
                var otpForm = new OtpVerificationForm(amount);
                otpForm.ShowDialog();
                if (!otpForm.IsVerified)
                {
                    ArkToastNotification.ShowToast("İŞLEM REDDEDİLDİ", "Güvenlik onayı verilmediği için transfer iptal edildi.", ToastType.Error);
                    return;
                }
            }
            else
            {
                var dialog = MessageBox.Show(
                    $"{targetAcc} numaralı hesaba {amount:C2} tutarında para göndermek istediğinize emin misiniz?\n(Risk Skoru: {risk.RiskScore}/100 - {risk.RiskLevel})",
                    "Transfer Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dialog != DialogResult.Yes) return;
            }

            try
            {
                _userService.TransferMoney(Session.UserID, targetAcc, amount, desc);

                ArkToastNotification.ShowToast("TRANSFER BAŞARILI", $"{amount:C2} tutarındaki işlem onaylandı. Dekont hazırlanıyor...", ToastType.Success);
                ReceiptAndExportService.GenerateCorporateReceipt(Session.AdSoyad, Session.AccountNumber, targetAcc, amount, desc);

                UiTheme.SetPlaceholder(txtTargetAcc, HINT_TARGET_ACC);
                UiTheme.SetPlaceholder(txtTransferAmount, HINT_AMOUNT);
                UiTheme.SetPlaceholder(txtTransferDesc, HINT_DESC);
                this.ActiveControl = lblBankLogo;

                BakiyeVeGecmisYukle();
            }
            catch (Exception ex)
            {
                ArkToastNotification.ShowToast("GÜVENLİK ENGELİ", ex.Message, ToastType.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Oturumu Kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                timerSession.Stop();
                _apiServer.Stop();
                Session.SessionTemizle();
                LoginForm login = new LoginForm();
                login.Show();
                this.Dispose();
            }
        }
    }
}