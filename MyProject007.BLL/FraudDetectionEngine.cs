using System;
using System.Collections.Generic;

namespace MyProject007.BLL
{
    public class RiskAnalysisResult
    {
        public int RiskScore { get; set; } // 0 - 100
        public string RiskLevel { get; set; } // DÜŞÜK, ORTA, YÜKSEK, KRİTİK
        public bool RequiresOtp { get; set; }
        public bool BlockTransaction { get; set; }
        public List<string> Reasons { get; set; } = new List<string>();
    }

    public static class FraudDetectionEngine
    {
        private static readonly Dictionary<int, List<DateTime>> _recentTransfers = new Dictionary<int, List<DateTime>>();

        public static RiskAnalysisResult EvaluateTransfer(int userId, decimal amount, decimal currentBalance)
        {
            RiskAnalysisResult result = new RiskAnalysisResult();
            int score = 0;

            // 1. Tutar Bazlı Risk Analizi
            if (amount >= 25000m)
            {
                score += 45;
                result.Reasons.Add("Çok yüksek tutarlı transfer (>= 25.000 TL).");
            }
            else if (amount >= 5000m)
            {
                score += 25;
                result.Reasons.Add("Yüksek tutarlı transfer (>= 5.000 TL).");
            }

            // 2. Bakiye Boşaltma (Account Drain) Tespiti
            if (currentBalance > 0 && (amount / currentBalance) >= 0.85m)
            {
                score += 25;
                result.Reasons.Add("Mevcut bakiyenin %85'inden fazlası tek seferde transfer ediliyor.");
            }

            // 3. Gece Yarısı Anomali Kontrolü (01:00 - 05:00 arası)
            int hour = DateTime.Now.Hour;
            if (hour >= 1 && hour <= 5)
            {
                score += 20;
                result.Reasons.Add("Olağandışı işlem saati (01:00 - 05:00).");
            }

            // 4. İşlem Sıklığı (Velocity / Bot Saldırısı Tespiti)
            DateTime now = DateTime.Now;
            if (!_recentTransfers.ContainsKey(userId))
                _recentTransfers[userId] = new List<DateTime>();

            _recentTransfers[userId].RemoveAll(t => (now - t).TotalMinutes > 2);
            if (_recentTransfers[userId].Count >= 3)
            {
                score += 35;
                result.Reasons.Add("Son 2 dakika içinde 3'ten fazla ardışık transfer denemesi.");
            }
            _recentTransfers[userId].Add(now);

            result.RiskScore = Math.Min(100, score);

            if (result.RiskScore >= 80)
            {
                result.RiskLevel = "KRİTİK";
                result.BlockTransaction = true;
                result.RequiresOtp = true;
            }
            else if (result.RiskScore >= 45)
            {
                result.RiskLevel = "YÜKSEK";
                result.RequiresOtp = true;
            }
            else if (result.RiskScore >= 20)
            {
                result.RiskLevel = "ORTA";
                result.RequiresOtp = (amount >= 5000m);
            }
            else
            {
                result.RiskLevel = "DÜŞÜK";
                result.RequiresOtp = false;
            }

            return result;
        }
    }
}