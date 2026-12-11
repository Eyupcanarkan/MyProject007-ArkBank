using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace MyProject007.Helpers
{
    public static class ReceiptAndExportService
    {
        public static string GenerateCorporateReceipt(string senderName, string senderAccount, string receiverAccount, decimal amount, string description)
        {
            string txRef = "ARK-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string verifyHash = ComputeShortHash(txRef + senderAccount + receiverAccount + amount);

            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html lang='tr'><head><meta charset='UTF-8'><title>ARK BANK Dekont</title>");
            html.AppendLine("<style>");
            html.AppendLine("body{font-family:'Segoe UI',sans-serif;background:#0b1626;color:#111;padding:30px;}");
            html.AppendLine(".receipt{max-width:640px;margin:auto;background:#fff;border-radius:12px;overflow:hidden;box-shadow:0 12px 32px rgba(0,0,0,0.4);}");
            html.AppendLine(".header{background:#0f223d;color:#f5c518;padding:24px 30px;display:flex;justify-content:space-between;align-items:center;}");
            html.AppendLine(".header h1{margin:0;font-size:22px;letter-spacing:1px;} .header span{color:#cbd5e1;font-size:12px;}");
            html.AppendLine(".body{padding:28px 30px;} table{width:100%;border-collapse:collapse;}");
            html.AppendLine("td{padding:11px 4px;border-bottom:1px solid #e2e8f0;font-size:14px;} td.lbl{color:#64748b;font-weight:600;width:42%;}");
            html.AppendLine(".amount{font-size:24px;font-weight:700;color:#0f223d;margin:16px 0;}");
            html.AppendLine(".footer{background:#f8fafc;padding:18px 30px;font-size:11px;color:#475569;display:flex;justify-content:space-between;border-top:1px solid #e2e8f0;}");
            html.AppendLine(".print-btn{display:block;width:100%;padding:12px;background:#f5c518;color:#0f223d;font-weight:bold;border:none;cursor:pointer;font-size:14px;}");
            html.AppendLine("@media print{.print-btn{display:none;} body{background:#fff;padding:0;}}");
            html.AppendLine("</style></head><body><div class='receipt'>");
            html.AppendLine("<div class='header'><div><h1>ARK BANK</h1><span>Kurumsal & Özel Bankacılık Dekontu</span></div><div><span>Ref: " + txRef + "</span></div></div>");
            html.AppendLine("<div class='body'><div class='amount'>₺" + amount.ToString("N2") + "</div><table>");
            html.AppendLine("<tr><td class='lbl'>İşlem Tarihi</td><td>" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "</td></tr>");
            html.AppendLine("<tr><td class='lbl'>Gönderen</td><td>" + senderName + " (" + senderAccount + ")</td></tr>");
            html.AppendLine("<tr><td class='lbl'>Alıcı Hesap</td><td>" + receiverAccount + "</td></tr>");
            html.AppendLine("<tr><td class='lbl'>Açıklama</td><td>" + (string.IsNullOrWhiteSpace(description) ? "-" : description) + "</td></tr>");
            html.AppendLine("<tr><td class='lbl'>Doğrulama İmzası (SHA-256)</td><td style='font-family:Consolas;'>" + verifyHash + "</td></tr>");
            html.AppendLine("</table></div>");
            html.AppendLine("<div class='footer'><span>Bu belge elektronik olarak imzalanmıştır.</span><span>ARK BANK Güvenlik Protokolü</span></div>");
            html.AppendLine("<button class='print-btn' onclick='window.print()'>PDF OLARAK KAYDET / YAZDIR</button>");
            html.AppendLine("</div></body></html>");

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ARK_BANK_Dekontlar");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, txRef + ".html");
            File.WriteAllText(filePath, html.ToString(), Encoding.UTF8);
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            return filePath;
        }

        public static void ExportDataGridViewToCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv == null || dgv.Rows.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Uyumlu CSV (*.csv)|*.csv";
                sfd.FileName = defaultFileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    // Sütun başlıkları
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append("\"" + dgv.Columns[i].HeaderText + "\"");
                        if (i < dgv.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    // Satırlar
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            string val = row.Cells[i].Value != null ? row.Cells[i].Value.ToString().Replace("\"", "'") : "";
                            sb.Append("\"" + val + "\"");
                            if (i < dgv.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                }
            }
        }

        private static string ComputeShortHash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").Substring(0, 16);
            }
        }
    }
}