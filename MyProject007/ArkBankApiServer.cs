using System;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MyProject007.BLL;
using MyProject007.Helpers;

namespace MyProject007
{
    public class ArkBankApiServer : IDisposable
    {
        private HttpListener _listener;
        private CancellationTokenSource _cts;
        public bool IsRunning { get; private set; }
        public string BaseUrl { get; } = "http://localhost:5055/";

        public void Start()
        {
            if (IsRunning) return;

            _listener = new HttpListener();
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();

            IsRunning = true;
            _cts = new CancellationTokenSource();
            Task.Run(() => ListenLoop(_cts.Token));
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;
            try
            {
                _cts?.Cancel();
                _listener?.Stop();
                _listener?.Close();
            }
            catch { }
        }

        public void OpenDocsInBrowser()
        {
            Process.Start(new ProcessStartInfo(BaseUrl) { UseShellExecute = true });
        }

        private async Task ListenLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener.IsListening)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context));
                }
                catch { break; }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            var req = context.Request;
            var res = context.Response;
            string path = req.Url.AbsolutePath.ToLowerInvariant();

            string body;
            string contentType = "application/json; charset=utf-8";

            if (path == "/" || path == "/docs")
            {
                contentType = "text/html; charset=utf-8";
                body = BuildMiniSwaggerHtml();
            }
            else if (path == "/api/status")
            {
                body = "{" +
                       "\"service\":\"ARK BANK Core API\"," +
                       "\"status\":\"ONLINE\"," +
                       "\"version\":\"4.0.0\"," +
                       $"\"activeRole\":\"{Session.Rol ?? "NONE"}\"," +
                       $"\"serverTime\":\"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\"" +
                       "}";
            }
            else if (path == "/api/totp")
            {
                string code = TotpAuthenticator.ComputeCode("ARKBANK2026GUVEN");
                int rem = TotpAuthenticator.GetRemainingSeconds();
                body = $"{{\"totpCode\":\"{code}\",\"remainingSeconds\":{rem},\"algorithm\":\"RFC-6238-HMAC-SHA1\"}}";
            }
            else if (path == "/api/risk")
            {
                decimal.TryParse(req.QueryString["amount"], out decimal amount);
                decimal.TryParse(req.QueryString["balance"], out decimal balance);
                if (amount <= 0) amount = 12000m;
                if (balance <= 0) balance = 15000m;

                var risk = FraudDetectionEngine.EvaluateTransfer(9999, amount, balance);
                body = "{" +
                       $"\"amount\":{amount.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
                       $"\"balance\":{balance.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
                       $"\"riskScore\":{risk.RiskScore}," +
                       $"\"riskLevel\":\"{risk.RiskLevel}\"," +
                       $"\"requiresOtp\":{risk.RequiresOtp.ToString().ToLower()}," +
                       $"\"blockTransaction\":{risk.BlockTransaction.ToString().ToLower()}" +
                       "}";
            }
            else
            {
                res.StatusCode = 404;
                body = "{\"error\":\"Endpoint bulunamadı. /docs adresini ziyaret edin.\"}";
            }

            byte[] buffer = Encoding.UTF8.GetBytes(body);
            res.ContentType = contentType;
            res.ContentLength64 = buffer.Length;
            res.OutputStream.Write(buffer, 0, buffer.Length);
            res.OutputStream.Close();
        }

        private string BuildMiniSwaggerHtml()
        {
            return "<!DOCTYPE html><html lang='tr'><head><meta charset='UTF-8'><title>ARK BANK REST API</title>" +
                   "<style>body{font-family:'Segoe UI',sans-serif;background:#0b1626;color:#f8fafc;padding:40px;}" +
                   ".box{max-width:760px;margin:auto;background:#132238;border:1px solid #f5c518;border-radius:14px;padding:28px;}" +
                   "h1{color:#f5c518;margin-top:0;} .ep{background:#0b1626;padding:14px;border-radius:8px;margin:12px 0;display:flex;justify-content:space-between;align-items:center;}" +
                   "a{color:#4ade80;text-decoration:none;font-family:Consolas;font-weight:bold;} .tag{background:#f5c518;color:#0b1626;padding:3px 8px;border-radius:4px;font-weight:bold;font-size:12px;}</style></head>" +
                   "<body><div class='box'><h1>ARK BANK • REST API v4.0</h1><p>N-Tier Masaüstü Çekirdeğine Bağlı Canlı HTTP Servisi</p>" +
                   "<div class='ep'><div><span class='tag'>GET</span> <b>Sistem Durumu</b></div><a href='/api/status' target='_blank'>/api/status</a></div>" +
                   "<div class='ep'><div><span class='tag'>GET</span> <b>Canlı 2FA TOTP Üretici</b></div><a href='/api/totp' target='_blank'>/api/totp</a></div>" +
                   "<div class='ep'><div><span class='tag'>GET</span> <b>Fraud Risk Motoru Testi</b></div><a href='/api/risk?amount=14000&balance=15000' target='_blank'>/api/risk?amount=14000&amp;balance=15000</a></div>" +
                   "</div></body></html>";
        }

        public void Dispose() => Stop();
    }
}