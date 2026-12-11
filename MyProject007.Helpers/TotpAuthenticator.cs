using System;
using System.Security.Cryptography;
using System.Text;

namespace MyProject007.Helpers
{
    public static class TotpAuthenticator
    {
        private const string Base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        // Kullanıcıya özel Base32 gizli anahtar üretir (Google Authenticator kurulum anahtarı)
        public static string GenerateSecretKey(int length = 16)
        {
            byte[] bytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            StringBuilder sb = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                sb.Append(Base32Chars[bytes[i] % Base32Chars.Length]);
            }
            return sb.ToString();
        }

        // 30 saniyelik pencere için geçerli 6 haneli TOTP kodunu hesaplar
        public static string ComputeCode(string base32Secret, long? customTimeStep = null)
        {
            byte[] key = Base32Decode(base32Secret);
            long unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long timeStep = customTimeStep ?? (unixTime / 30);

            byte[] counterBytes = BitConverter.GetBytes(timeStep);
            if (BitConverter.IsLittleEndian) Array.Reverse(counterBytes);

            using (var hmac = new HMACSHA1(key))
            {
                byte[] hash = hmac.ComputeHash(counterBytes);
                int offset = hash[hash.Length - 1] & 0x0F;
                int binaryCode =
                    ((hash[offset] & 0x7F) << 24) |
                    ((hash[offset + 1] & 0xFF) << 16) |
                    ((hash[offset + 2] & 0xFF) << 8) |
                    (hash[offset + 3] & 0xFF);

                int otp = binaryCode % 1000000;
                return otp.ToString("D6");
            }
        }

        // Kullanıcının girdiği kodu (+/- 30 saniye saat sapması toleransıyla) doğrular
        public static bool VerifyCode(string base32Secret, string userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode) || userCode.Trim().Length != 6)
                return false;

            long currentStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
            string cleanCode = userCode.Trim();

            for (long offset = -1; offset <= 1; offset++)
            {
                if (ComputeCode(base32Secret, currentStep + offset) == cleanCode)
                    return true;
            }
            return false;
        }

        public static int GetRemainingSeconds()
        {
            long unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return 30 - (int)(unixTime % 30);
        }

        private static byte[] Base32Decode(string input)
        {
            string clean = input.Trim().Replace(" ", "").ToUpperInvariant();
            int byteCount = clean.Length * 5 / 8;
            byte[] result = new byte[byteCount];

            int buffer = 0, bitsLeft = 0, index = 0;
            foreach (char c in clean)
            {
                int val = Base32Chars.IndexOf(c);
                if (val < 0) continue;

                buffer = (buffer << 5) | val;
                bitsLeft += 5;

                if (bitsLeft >= 8)
                {
                    result[index++] = (byte)(buffer >> (bitsLeft - 8));
                    bitsLeft -= 8;
                }
            }
            return result;
        }
    }
}