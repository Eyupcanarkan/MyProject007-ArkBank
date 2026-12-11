using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MyProject007.Helpers;

namespace MyProject007
{
    public class WealthAndVaultForm : Form
    {
        private Button btnTabVault, btnTabCards, btnTabFx;
        private Ark3DPanel pnlVaultView, pnlCardsView, pnlFxView;

       
        private Ark3DVaultControl vault3D;
        private TextBox txtVaultAmount;
        private Label lblMainBalInfo;

        
        private ListBox lstVirtualCards;
        private TextBox txtCardLimit;
        private Label lblCardPreview;
        private readonly List<VirtualCardItem> _cards = new List<VirtualCardItem>();

        
        private readonly Random _rnd = new Random();
        private decimal _usdRate = 36.45m;
        private decimal _eurRate = 39.20m;
        private decimal _goldRate = 3180.50m;
        private decimal _ownedUsd = 0m, _ownedEur = 0m, _ownedGold = 0m;
        private Label lblUsdRate, lblEurRate, lblGoldRate, lblPortfolioSummary;
        private TextBox txtFxAmount;

        private class VirtualCardItem
        {
            public string CardNumber { get; set; }
            public string Cvv { get; set; }
            public string Expiry { get; set; }
            public decimal Limit { get; set; }
            public bool IsFrozen { get; set; }
            public bool IsGhost { get; set; }

            public override string ToString()
            {
                string type = IsGhost ? "[HAYALET]" : "[SANAL]";
                string state = IsFrozen ? "❄️ DONDURULDU" : "✅ AKTİF";
                return $"{type} {CardNumber} | Limit: ₺{Limit:N0} | {state}";
            }
        }

        public WealthAndVaultForm()
        {
            InitializeDesign();
            StartFxTicker();
        }

        private void InitializeDesign()
        {
            this.Text = "ARK BANK - 3D Kasa, Sanal Kart & Döviz Merkezi";
            this.Size = new Size(920, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = UiTheme.BgDark;

          
            btnTabVault = CreateTabButton("🔒 3D ZAMAN KİLİTLİ KASA", 25);
            btnTabCards = CreateTabButton("💳 SANAL KART FABRİKASI", 315);
            btnTabFx = CreateTabButton("📈 DÖVİZ & ALTIN PORTFÖYÜ", 605);

            btnTabVault.Click += (s, e) => SwitchTab(0);
            btnTabCards.Click += (s, e) => SwitchTab(1);
            btnTabFx.Click += (s, e) => SwitchTab(2);

            this.Controls.Add(btnTabVault);
            this.Controls.Add(btnTabCards);
            this.Controls.Add(btnTabFx);

            BuildVaultView();
            BuildCardsView();
            BuildFxView();

            SwitchTab(0);
        }

        private Button CreateTabButton(string text, int x)
        {
            Button btn = new Button { Text = text, Location = new Point(x, 18), Size = new Size(275, 42) };
            UiTheme.StyleButton(btn, UiTheme.CardLightBg, UiTheme.PureWhite);
            return btn;
        }

        private void SwitchTab(int index)
        {
            pnlVaultView.Visible = (index == 0);
            pnlCardsView.Visible = (index == 1);
            pnlFxView.Visible = (index == 2);

            UiTheme.StyleButton(btnTabVault, index == 0 ? UiTheme.VibrantGold : UiTheme.CardLightBg, index == 0 ? Color.FromArgb(10, 18, 36) : UiTheme.PureWhite);
            UiTheme.StyleButton(btnTabCards, index == 1 ? UiTheme.VibrantGold : UiTheme.CardLightBg, index == 1 ? Color.FromArgb(10, 18, 36) : UiTheme.PureWhite);
            UiTheme.StyleButton(btnTabFx, index == 2 ? UiTheme.VibrantGold : UiTheme.CardLightBg, index == 2 ? Color.FromArgb(10, 18, 36) : UiTheme.PureWhite);
        }

        private void BuildVaultView()
        {
            pnlVaultView = CreateMain3DPanel();

            vault3D = new Ark3DVaultControl
            {
                Location = new Point(35, 65),
                Size = new Size(330, 350),
                VaultBalance = Session.VaultBalance,
                IsLocked = true
            };
            vault3D.Click += (s, e) =>
            {
                vault3D.IsLocked = !vault3D.IsLocked;
                ArkToastNotification.ShowToast("KASA MEKANİZMASI", vault3D.IsLocked ? "Çelik sürgüler kilitlendi." : "Kasa kilidi açıldı.", vault3D.IsLocked ? ToastType.Warning : ToastType.Success);
            };

            Label lblTitle = new Label { Text = "3D MEKANİK KASA KONTROLÜ", ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(400, 45), AutoSize = true };
            lblMainBalInfo = new Label { Text = $"Vadesiz Bakiye: ₺{Session.Balance:N2}", ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(400, 88), AutoSize = true };
            Label lblHint = new Label { Text = "Kasa kapısına tıklayarak mekanik kilidi açıp kapatabilirsiniz.\nKilitli kasa bakiyesi transferlerde koruma altındadır.", ForeColor = UiTheme.LightIceBlue, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), Location = new Point(400, 122), Size = new Size(420, 45) };

            Label lblAmt = new Label { Text = "Kasaya Aktarılacak / Çekilecek Tutar (TL)", ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Location = new Point(400, 185), AutoSize = true };
            txtVaultAmount = new TextBox { Location = new Point(400, 210), Size = new Size(380, 30), Text = "1000" };
            UiTheme.StyleTextBox(txtVaultAmount);

            Button btnDepositVault = new Button { Text = "KASAYA KİLİTLE (+)", Location = new Point(400, 260), Size = new Size(185, 42) };
            UiTheme.StyleButton(btnDepositVault, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnDepositVault.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtVaultAmount.Text, out decimal amt) || amt <= 0 || amt > Session.Balance)
                {
                    ArkToastNotification.ShowToast("YETERSİZ BAKİYE", "Geçerli bir tutar giriniz.", ToastType.Error);
                    return;
                }
                Session.Balance -= amt;
                Session.VaultBalance += amt;
                vault3D.VaultBalance = Session.VaultBalance;
                vault3D.IsLocked = true;
                vault3D.Invalidate();
                lblMainBalInfo.Text = $"Vadesiz Bakiye: ₺{Session.Balance:N2}";
                ArkToastNotification.ShowToast("KASAYA AKTARILDI", $"₺{amt:N2} kasaya kilitlendi.", ToastType.Success);
            };

            Button btnWithdrawVault = new Button { Text = "KASADAN ÇEK (-)", Location = new Point(595, 260), Size = new Size(185, 42) };
            UiTheme.StyleButton(btnWithdrawVault, UiTheme.CrimsonRed, Color.White);
            btnWithdrawVault.Click += (s, e) =>
            {
                if (vault3D.IsLocked)
                {
                    ArkToastNotification.ShowToast("KASA KİLİTLİ", "Önce soldaki 3D kasa kapısına tıklayarak kilidi açın.", ToastType.Warning);
                    return;
                }
                if (!decimal.TryParse(txtVaultAmount.Text, out decimal amt) || amt <= 0 || amt > Session.VaultBalance)
                {
                    ArkToastNotification.ShowToast("HATA", "Kasada yeterli bakiye yok.", ToastType.Error);
                    return;
                }
                Session.VaultBalance -= amt;
                Session.Balance += amt;
                vault3D.VaultBalance = Session.VaultBalance;
                vault3D.Invalidate();
                lblMainBalInfo.Text = $"Vadesiz Bakiye: ₺{Session.Balance:N2}";
                ArkToastNotification.ShowToast("KASADAN ÇEKİLDİ", $"₺{amt:N2} vadesiz hesabınıza aktarıldı.", ToastType.Success);
            };

            pnlVaultView.Controls.AddRange(new Control[] { vault3D, lblTitle, lblMainBalInfo, lblHint, lblAmt, txtVaultAmount, btnDepositVault, btnWithdrawVault });
            this.Controls.Add(pnlVaultView);
        }

        private void BuildCardsView()
        {
            pnlCardsView = CreateMain3DPanel();

            Label lblTitle = new Label { Text = "SANAL & HAYALET KART FABRİKASI", ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(28, 24), AutoSize = true };
            Label lblLim = new Label { Text = "Kart Harcama Limiti (TL):", ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Location = new Point(28, 68), AutoSize = true };
            txtCardLimit = new TextBox { Location = new Point(195, 64), Size = new Size(150, 28), Text = "2500" };
            UiTheme.StyleTextBox(txtCardLimit);

            Button btnCreateNormal = new Button { Text = "+ SANAL KART ÜRET", Location = new Point(365, 60), Size = new Size(195, 36) };
            UiTheme.StyleButton(btnCreateNormal, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnCreateNormal.Click += (s, e) => CreateVirtualCard(false);

            Button btnCreateGhost = new Button { Text = "👻 HAYALET KART (TEK KULLANIM)", Location = new Point(575, 60), Size = new Size(250, 36) };
            UiTheme.StyleButton(btnCreateGhost, UiTheme.CrimsonRed, Color.White);
            btnCreateGhost.Click += (s, e) => CreateVirtualCard(true);

            lstVirtualCards = new ListBox
            {
                Location = new Point(28, 118),
                Size = new Size(798, 220),
                BackColor = Color.FromArgb(11, 20, 36),
                ForeColor = UiTheme.PureWhite,
                Font = new Font("Consolas", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
            lstVirtualCards.SelectedIndexChanged += (s, e) =>
            {
                if (lstVirtualCards.SelectedItem is VirtualCardItem c)
                {
                    lblCardPreview.Text = $"SEÇİLİ KART: {c.CardNumber}   |   SKT: {c.Expiry}   |   CVV: {c.Cvv}   |   LİMİT: ₺{c.Limit:N2}";
                }
            };

            lblCardPreview = new Label { Text = "Detayları görmek için listeden bir sanal kart seçin veya yeni kart üretin.", ForeColor = UiTheme.SoftGold, BackColor = Color.Transparent, Font = new Font("Consolas", 10F, FontStyle.Bold), Location = new Point(28, 355), AutoSize = true };

            Button btnFreeze = new Button { Text = "❄️ DONDUR / AKTİFLEŞTİR", Location = new Point(28, 395), Size = new Size(240, 40) };
            UiTheme.StyleButton(btnFreeze, UiTheme.CardLightBg, UiTheme.PureWhite);
            btnFreeze.Click += (s, e) =>
            {
                int idx = lstVirtualCards.SelectedIndex;
                if (idx < 0) return;
                _cards[idx].IsFrozen = !_cards[idx].IsFrozen;
                RefreshCardList();
                ArkToastNotification.ShowToast("KART DURUMU", _cards[idx].IsFrozen ? "Kart geçici olarak donduruldu." : "Kart tekrar aktif edildi.", ToastType.Info);
            };

            Button btnDelete = new Button { Text = "🗑️ KARTI İMHA ET", Location = new Point(285, 395), Size = new Size(200, 40) };
            UiTheme.StyleButton(btnDelete, UiTheme.CrimsonRed, Color.White);
            btnDelete.Click += (s, e) =>
            {
                int idx = lstVirtualCards.SelectedIndex;
                if (idx < 0) return;
                _cards.RemoveAt(idx);
                RefreshCardList();
                lblCardPreview.Text = "Kart kalıcı olarak imha edildi.";
                ArkToastNotification.ShowToast("KART İMHA EDİLDİ", "Sanal kart güvenlik nedeniyle silindi.", ToastType.Warning);
            };

            pnlCardsView.Controls.AddRange(new Control[] { lblTitle, lblLim, txtCardLimit, btnCreateNormal, btnCreateGhost, lstVirtualCards, lblCardPreview, btnFreeze, btnDelete });
            this.Controls.Add(pnlCardsView);
        }

        private void CreateVirtualCard(bool isGhost)
        {
            if (!decimal.TryParse(txtCardLimit.Text, out decimal lim) || lim <= 0) lim = 1000m;
            string num = $"4543 {_rnd.Next(1000, 9999)} {_rnd.Next(1000, 9999)} {_rnd.Next(1000, 9999)}";
            var card = new VirtualCardItem
            {
                CardNumber = num,
                Cvv = _rnd.Next(100, 999).ToString(),
                Expiry = $"{_rnd.Next(1, 13):00}/{DateTime.Now.Year % 100 + 3}",
                Limit = lim,
                IsGhost = isGhost
            };
            _cards.Add(card);
            RefreshCardList();
            ArkToastNotification.ShowToast("KART ÜRETİLDİ", isGhost ? "Tek kullanımlık Hayalet Kart hazır." : "Yeni sanal kartınız kullanıma hazır.", ToastType.Success);
        }

        private void RefreshCardList()
        {
            lstVirtualCards.Items.Clear();
            foreach (var c in _cards) lstVirtualCards.Items.Add(c);
        }

        private void BuildFxView()
        {
            pnlFxView = CreateMain3DPanel();

            Label lblTitle = new Label { Text = "CANLI DÖVİZ & ALTIN PİYASASI", ForeColor = UiTheme.VibrantGold, BackColor = Color.Transparent, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(28, 24), AutoSize = true };

            lblUsdRate = CreateRateLabel("USD / TRY: ₺36,45", 28, 80);
            lblEurRate = CreateRateLabel("EUR / TRY: ₺39,20", 300, 80);
            lblGoldRate = CreateRateLabel("GRAM ALTIN: ₺3.180,50", 570, 80);

            Label lblAmt = new Label { Text = "İşlem Miktarı (Adet / Gram):", ForeColor = UiTheme.PureWhite, BackColor = Color.Transparent, Location = new Point(28, 155), AutoSize = true };
            txtFxAmount = new TextBox { Location = new Point(220, 152), Size = new Size(160, 28), Text = "10" };
            UiTheme.StyleTextBox(txtFxAmount);

            Button btnBuyUsd = CreateFxBtn("USD AL", 28, 210, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnBuyUsd.Click += (s, e) => ExecuteFxTrade("USD", _usdRate, true);

            Button btnBuyEur = CreateFxBtn("EUR AL", 295, 210, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnBuyEur.Click += (s, e) => ExecuteFxTrade("EUR", _eurRate, true);

            Button btnBuyGold = CreateFxBtn("ALTIN AL", 562, 210, UiTheme.VibrantGold, Color.FromArgb(10, 18, 36));
            btnBuyGold.Click += (s, e) => ExecuteFxTrade("ALTIN", _goldRate, true);

            Button btnSellUsd = CreateFxBtn("USD SAT", 28, 265, UiTheme.CrimsonRed, Color.White);
            btnSellUsd.Click += (s, e) => ExecuteFxTrade("USD", _usdRate, false);

            Button btnSellEur = CreateFxBtn("EUR SAT", 295, 265, UiTheme.CrimsonRed, Color.White);
            btnSellEur.Click += (s, e) => ExecuteFxTrade("EUR", _eurRate, false);

            Button btnSellGold = CreateFxBtn("ALTIN SAT", 562, 265, UiTheme.CrimsonRed, Color.White);
            btnSellGold.Click += (s, e) => ExecuteFxTrade("ALTIN", _goldRate, false);

            lblPortfolioSummary = new Label
            {
                Location = new Point(28, 345),
                Size = new Size(790, 95),
                ForeColor = UiTheme.LightIceBlue,
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 11F, FontStyle.Bold)
            };
            UpdatePortfolioSummary();

            pnlFxView.Controls.AddRange(new Control[] { lblTitle, lblUsdRate, lblEurRate, lblGoldRate, lblAmt, txtFxAmount, btnBuyUsd, btnBuyEur, btnBuyGold, btnSellUsd, btnSellEur, btnSellGold, lblPortfolioSummary });
            this.Controls.Add(pnlFxView);
        }

        private Label CreateRateLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), ForeColor = Color.FromArgb(74, 222, 128), BackColor = Color.Transparent, Font = new Font("Consolas", 12.5F, FontStyle.Bold), AutoSize = true };
        }

        private Button CreateFxBtn(string text, int x, int y, Color bg, Color fg)
        {
            Button b = new Button { Text = text, Location = new Point(x, y), Size = new Size(245, 42) };
            UiTheme.StyleButton(b, bg, fg);
            return b;
        }

        private void ExecuteFxTrade(string asset, decimal rate, bool isBuy)
        {
            if (!decimal.TryParse(txtFxAmount.Text, out decimal qty) || qty <= 0) return;
            decimal totalCost = qty * rate;

            if (isBuy)
            {
                if (totalCost > Session.Balance)
                {
                    ArkToastNotification.ShowToast("YETERSİZ BAKİYE", $"Bu işlem için ₺{totalCost:N2} gerekiyor.", ToastType.Error);
                    return;
                }
                Session.Balance -= totalCost;
                if (asset == "USD") _ownedUsd += qty;
                else if (asset == "EUR") _ownedEur += qty;
                else _ownedGold += qty;
                ArkToastNotification.ShowToast("ALIM BAŞARILI", $"{qty} {asset} alındı (₺{totalCost:N2}).", ToastType.Success);
            }
            else
            {
                decimal owned = asset == "USD" ? _ownedUsd : (asset == "EUR" ? _ownedEur : _ownedGold);
                if (qty > owned)
                {
                    ArkToastNotification.ShowToast("YETERSİZ VARLIK", $"Portföyünüzde yeterli {asset} bulunmuyor.", ToastType.Warning);
                    return;
                }
                Session.Balance += totalCost;
                if (asset == "USD") _ownedUsd -= qty;
                else if (asset == "EUR") _ownedEur -= qty;
                else _ownedGold -= qty;
                ArkToastNotification.ShowToast("SATIŞ BAŞARILI", $"{qty} {asset} satıldı (+₺{totalCost:N2}).", ToastType.Success);
            }
            UpdatePortfolioSummary();
        }

        private void UpdatePortfolioSummary()
        {
            decimal totalFxTry = (_ownedUsd * _usdRate) + (_ownedEur * _eurRate) + (_ownedGold * _goldRate);
            lblPortfolioSummary.Text =
                $"VADESİZ TL BAKİYESİ : ₺{Session.Balance:N2}\n" +
                $"DÖVİZ & ALTIN VARLIK: {_ownedUsd:N2} USD  |  {_ownedEur:N2} EUR  |  {_ownedGold:N2} gr ALTIN\n" +
                $"TOPLAM PORTFÖY DEĞERİ: ₺{(Session.Balance + totalFxTry):N2}";
        }

        private void StartFxTicker()
        {
            _fxTimer = new Timer { Interval = 2500 };
            _fxTimer.Tick += (s, e) =>
            {
                _usdRate = Math.Round(_usdRate + (decimal)((_rnd.NextDouble() - 0.49) * 0.12), 2);
                _eurRate = Math.Round(_eurRate + (decimal)((_rnd.NextDouble() - 0.49) * 0.14), 2);
                _goldRate = Math.Round(_goldRate + (decimal)((_rnd.NextDouble() - 0.49) * 6.50), 2);

                lblUsdRate.Text = $"USD / TRY: ₺{_usdRate:N2}";
                lblEurRate.Text = $"EUR / TRY: ₺{_eurRate:N2}";
                lblGoldRate.Text = $"GRAM ALTIN: ₺{_goldRate:N2}";
                UpdatePortfolioSummary();
            };
            _fxTimer.Start();
        }

        private Ark3DPanel CreateMain3DPanel()
        {
            return new Ark3DPanel
            {
                Location = new Point(25, 75),
                Size = new Size(855, 470),
                CardTopColor = Color.FromArgb(22, 40, 66),
                CardBottomColor = Color.FromArgb(13, 24, 42),
                AccentBorderColor = UiTheme.VibrantGold,
                CornerRadius = 16
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fxTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}