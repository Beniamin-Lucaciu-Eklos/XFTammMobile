using System.Diagnostics;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Security;

namespace Terranova.EIP.Plugin.MDM.Security
{
    [DebuggerStepThrough]
    public class MdmTextEncryptor : ITrnTextEncryptor
    {
        private const string Key = "MyDummyGlobalKey";

        public string Encrypt(string text)
        {
            if (!text.IsNullOrEmpty())
            {
                byte[] decrypted = Encoding.UTF8.GetBytes(text);
                byte[] encrypted = new byte[decrypted.Length];

                for (int i = 0; i < decrypted.Length; i++)
                {
                    encrypted[i] = (byte)(decrypted[i] ^ Key[i % Key.Length]);
                }
                string base64Url = encrypted.ToBase64Url();
                return base64Url;
            }
            else
                return text;
        }

        public string Decrypt(string text)
        {
            if (!text.IsNullOrEmpty())
            {
                byte[] decoded = text.FromBase64Url();
                byte[] result = new byte[decoded.Length];

                for (int c = 0; c < decoded.Length; c++)
                {
                    result[c] = (byte)((uint)decoded[c] ^ (uint)Key[c % Key.Length]);
                }
                string decrypted = Encoding.UTF8.GetString(result);
                return decrypted;
            }
            else
                return text;
        }

        public string RemoveSensitiveData(string text, ITrnContext context)
        {
            return RemoveSensitiveData(text, string.Empty, context);
        }

        public string RemoveSensitiveData(string text, string securitySafeText, ITrnContext context)
        {
#if DEBUG
            return text;
#else
            return securitySafeText;
#endif
        }
    }
}