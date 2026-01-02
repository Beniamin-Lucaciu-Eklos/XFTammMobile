using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TammMobile.Common.Security
{
    public static class SecurityHelper
    {
        private static readonly byte[] Key = Encoding.ASCII.GetBytes("hcxilkqbbhczfeultgbskdmaunivmfuo");
        private static readonly byte[] Vector = Encoding.ASCII.GetBytes("ryojvlzmdalyglrj");

        public static string EncryptString(string cleanText)
        {
            byte[] cleanBytes = Encoding.UTF8.GetBytes(cleanText);

            using (MemoryStream ms = new MemoryStream())
            {
                using (SymmetricAlgorithm algo = SymmetricAlgorithm.Create())
                using (CryptoStream cs = new CryptoStream(ms, algo.CreateEncryptor(Key, Vector), CryptoStreamMode.Write))
                    cs.Write(cleanBytes, 0, cleanBytes.Length);

                return Convert.ToBase64String(ms.ToArray());
            }
        }

        public static string DecryptString(string encryptedText)
        {
            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

            using (MemoryStream ms = new MemoryStream())
            {
                using (SymmetricAlgorithm algo = SymmetricAlgorithm.Create())
                using (CryptoStream cs = new CryptoStream(ms, algo.CreateDecryptor(Key, Vector), CryptoStreamMode.Write))
                    cs.Write(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        public static string GetCurrentUserAccountFullName()
        {
            return Environment.UserDomainName + "\\" + Environment.UserName;
        }
    }
}
