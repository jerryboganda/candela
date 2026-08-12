using System;
using System.Security.Cryptography;
using System.Text;

namespace CandelaLicenseGen.Gui
{
    // Same crypto as Candela's Utility.SymmetricEncryption (Rijndael/AES-128, CBC, PKCS7,
    // key "f", IV "%1Az=-@qT", hex output). Must match the app exactly.
    internal static class CandelaCrypto
    {
        private static readonly Encoding Enc1252 = Encoding.GetEncoding("Windows-1252");
        private static readonly byte[] KeyBytes = Pad(Enc1252.GetBytes("f"), 16);
        private static readonly byte[] IvBytes = Pad(Enc1252.GetBytes("%1Az=-@qT"), 16);

        public static string Encrypt(string plain)
        {
            if (string.IsNullOrEmpty(plain)) { return plain; }
            using (Aes aes = Aes.Create())
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = KeyBytes;
                aes.IV = IvBytes;
                using (ICryptoTransform enc = aes.CreateEncryptor())
                {
                    byte[] input = Enc1252.GetBytes(plain);
                    byte[] output = enc.TransformFinalBlock(input, 0, input.Length);
                    StringBuilder sb = new StringBuilder(output.Length * 2);
                    foreach (byte b in output) { sb.Append(b.ToString("X2")); }
                    return sb.ToString();
                }
            }
        }

        public static string Decrypt(string hex)
        {
            if (string.IsNullOrEmpty(hex)) { return string.Empty; }
            if (string.Equals(hex, "FALSE", StringComparison.OrdinalIgnoreCase)) { return "False"; }
            if (string.Equals(hex, "TRUE", StringComparison.OrdinalIgnoreCase)) { return "True"; }
            byte[] data = FromHex(hex);
            using (Aes aes = Aes.Create())
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = KeyBytes;
                aes.IV = IvBytes;
                using (ICryptoTransform dec = aes.CreateDecryptor())
                {
                    byte[] output = dec.TransformFinalBlock(data, 0, data.Length);
                    int len = Array.IndexOf(output, (byte)0);
                    if (len < 0) { len = output.Length; }
                    return Enc1252.GetString(output, 0, len);
                }
            }
        }

        private static byte[] FromHex(string hex)
        {
            hex = hex.Trim();
            if (hex.Length % 2 != 0) { throw new FormatException("Hex length must be even"); }
            byte[] r = new byte[hex.Length / 2];
            for (int i = 0; i < r.Length; i++) { r[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16); }
            return r;
        }

        private static byte[] Pad(byte[] b, int size)
        {
            byte[] r = new byte[size];
            Array.Copy(b, r, Math.Min(b.Length, size));
            return r;
        }
    }
}
