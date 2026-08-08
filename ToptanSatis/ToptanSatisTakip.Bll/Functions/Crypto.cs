using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ToptanSatisTakip.Bll.Functions
{
    public static class Crypto
    {
        private static readonly byte[] SaltBytes = { 1, 2, 3, 4, 5, 6, 7, 8 };

        public static string Encrypt(this string sifrelenecekVeri, string anahtar)
        {
            if (sifrelenecekVeri == null) return null;

            var veriBytes = Encoding.UTF8.GetBytes(sifrelenecekVeri);
            var anahtarHash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(anahtar));

            using (var ms = new MemoryStream())
            using (var aes = new RijndaelManaged())
            {
                var key = new Rfc2898DeriveBytes(anahtarHash, SaltBytes, 1000);
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Key = key.GetBytes(aes.KeySize / 8);
                aes.IV = key.GetBytes(aes.BlockSize / 8);
                aes.Mode = CipherMode.CBC;

                using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(veriBytes, 0, veriBytes.Length);
                    cs.Close();
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        public static string Decrypt(this string sifresiCozulecekVeri, string anahtar)
        {
            if (sifresiCozulecekVeri == null) return null;

            var veriBytes = Convert.FromBase64String(sifresiCozulecekVeri);
            var anahtarHash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(anahtar));

            using (var ms = new MemoryStream())
            using (var aes = new RijndaelManaged())
            {
                var key = new Rfc2898DeriveBytes(anahtarHash, SaltBytes, 1000);
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Key = key.GetBytes(aes.KeySize / 8);
                aes.IV = key.GetBytes(aes.BlockSize / 8);
                aes.Mode = CipherMode.CBC;

                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(veriBytes, 0, veriBytes.Length);
                    cs.Close();
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }
    }
}