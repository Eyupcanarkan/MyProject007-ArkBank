using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using MyProject007.BLL;
using MyProject007.Helpers;

namespace MyProject007
{
    public class UnitTestRunnerForm : Form
    {
        private DataGridView dgvTests;
        private Label lblSummary;

        private class TestCaseResult
        {
            public string TestAdi { get; set; }
            public string Modul { get; set; }
            public string Durum { get; set; }
            public string SureMs { get; set; }
            public string Detay { get; set; }
        }

        public UnitTestRunnerForm()
        {
            InitializeDesign();
            RunAllTests();
        }

        private void InitializeDesign()
        {
            this.Text = "ARK BANK - Otomatik Birim Test Konsolu (Unit Test Suite)";
            this.Size = new Size(880, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = UiTheme.BgDark;

            Ark3DPanel panel = new Ark3DPanel
            {
                Location = new Point(18, 16),
                Size = new Size(826, 428),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };

            Label lblTitle = new Label
            {
                Text = "OTOMATİK GÜVENLİK & BLL BİRİM TESTLERİ",
                ForeColor = UiTheme.VibrantGold,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true
            };

            lblSummary = new Label
            {
                Text = "Testler çalıştırılıyor...",
                ForeColor = Color.FromArgb(74, 222, 128),
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                Location = new Point(22, 48),
                AutoSize = true
            };

            Button btnRerun = new Button { Text = "TEKRAR ÇALIŞTIR", Location = new Point(645, 22), Size = new Size(160, 36) };
            UiTheme.StyleButton(btnRerun, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnRerun.Click += (s, e) => RunAllTests();

            dgvTests = new DataGridView
            {
                Location = new Point(20, 82),
                Size = new Size(785, 322),
                BackgroundColor = UiTheme.BgDark,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };
            dgvTests.DefaultCellStyle.BackColor = UiTheme.CardBg;
            dgvTests.DefaultCellStyle.ForeColor = UiTheme.PureWhite;
            dgvTests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 48, 88);
            dgvTests.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SoftGold;
            dgvTests.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvTests.EnableHeadersVisualStyles = false;

            panel.Controls.AddRange(new Control[] { lblTitle, lblSummary, btnRerun, dgvTests });
            this.Controls.Add(panel);
        }

        private void RunAllTests()
        {
            var results = new List<TestCaseResult>();

            results.Add(ExecuteTest("TOTP_SecretKey_Format", "Helpers.TotpAuthenticator", () =>
            {
                string key = TotpAuthenticator.GenerateSecretKey(16);
                if (string.IsNullOrEmpty(key) || key.Length != 16)
                    throw new Exception("Anahtar uzunluğu 16 karakter değil.");
                return $"Üretilen Anahtar: {key}";
            }));

            results.Add(ExecuteTest("TOTP_ValidCode_Verification", "Helpers.TotpAuthenticator", () =>
            {
                string secret = "ARKBANK2026GUVEN";
                string code = TotpAuthenticator.ComputeCode(secret);
                if (!TotpAuthenticator.VerifyCode(secret, code))
                    throw new Exception("Üretilen geçerli TOTP kodu doğrulanamadı.");
                return $"Kod: {code} başarıyla doğrulandı.";
            }));

            results.Add(ExecuteTest("TOTP_InvalidCode_Rejection", "Helpers.TotpAuthenticator", () =>
            {
                if (TotpAuthenticator.VerifyCode("ARKBANK2026GUVEN", "000000"))
                    throw new Exception("Hatalı kod sistem tarafından reddedilmedi.");
                return "Geçersiz kod (000000) güvenli şekilde reddedildi.";
            }));

            results.Add(ExecuteTest("Fraud_LowAmount_LowRisk", "BLL.FraudDetectionEngine", () =>
            {
                var r = FraudDetectionEngine.EvaluateTransfer(8001, 500m, 50000m);
                if (r.BlockTransaction)
                    throw new Exception("Düşük tutarlı işlem yanlışlıkla engellendi.");
                return $"Skor: {r.RiskScore}/100 ({r.RiskLevel})";
            }));

            results.Add(ExecuteTest("Fraud_AccountDrain_HighRisk", "BLL.FraudDetectionEngine", () =>
            {
                var r = FraudDetectionEngine.EvaluateTransfer(8002, 9500m, 10000m);
                if (!r.RequiresOtp || r.RiskScore < 45)
                    throw new Exception("Bakiye boşaltma girişimi yüksek risk olarak işaretlenmedi.");
                return $"Skor: {r.RiskScore}/100 ({r.RiskLevel}) - OTP Zorunlu";
            }));

            results.Add(ExecuteTest("Fraud_Velocity_CriticalBlock", "BLL.FraudDetectionEngine", () =>
            {
                int testUser = 8003;
                FraudDetectionEngine.EvaluateTransfer(testUser, 26000m, 27000m);
                FraudDetectionEngine.EvaluateTransfer(testUser, 26000m, 27000m);
                FraudDetectionEngine.EvaluateTransfer(testUser, 26000m, 27000m);
                var r = FraudDetectionEngine.EvaluateTransfer(testUser, 26000m, 27000m);
                if (!r.BlockTransaction)
                    throw new Exception("Ardışık yüksek tutarlı saldırı bloke edilmedi.");
                return $"Skor: {r.RiskScore}/100 ({r.RiskLevel}) - Bloke Edildi";
            }));

            dgvTests.DataSource = results;

            int passed = results.FindAll(x => x.Durum == "✅ PASS").Count;
            lblSummary.Text = $"SONUÇ: {passed} / {results.Count} TEST BAŞARILI  |  DURUM: {(passed == results.Count ? "TÜM SİSTEMLER SAĞLIKLI" : "HATA VAR")}";
            lblSummary.ForeColor = passed == results.Count ? Color.FromArgb(74, 222, 128) : UiTheme.CrimsonRed;
        }

        private TestCaseResult ExecuteTest(string name, string module, Func<string> testAction)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                string detail = testAction();
                sw.Stop();
                return new TestCaseResult
                {
                    TestAdi = name,
                    Modul = module,
                    Durum = "✅ PASS",
                    SureMs = $"{sw.ElapsedMilliseconds} ms",
                    Detay = detail
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new TestCaseResult
                {
                    TestAdi = name,
                    Modul = module,
                    Durum = "❌ FAIL",
                    SureMs = $"{sw.ElapsedMilliseconds} ms",
                    Detay = ex.Message
                };
            }
        }
    }
}