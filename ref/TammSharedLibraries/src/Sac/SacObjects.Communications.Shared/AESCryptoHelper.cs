using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace SACObjects.Communications
{
    public static class AESCryptoHelper
    {
        public enum CryptoSource
        {
            Watertech,
            SKTF_File,
            PaddingPKCS7,
            PaddingZeros,
            PaddingNone,
        }

        private static PaddingMode PaddingMapper(CryptoSource source)
        {
            switch (source)
            {
                case CryptoSource.SKTF_File:
                case CryptoSource.PaddingPKCS7:
                    return PaddingMode.PKCS7;
                case CryptoSource.PaddingNone:
                    return PaddingMode.None;
                case CryptoSource.Watertech:
                case CryptoSource.PaddingZeros:
                default:
                    return PaddingMode.Zeros;
            }
        }
        
        #region Metodi diretti
        //Metodi semplificativi x Modbus Fiorentini
        public static byte[] EncryptAes128Ecb(byte[] clearData, byte[] key)
        {
            return Encrypt_AES(clearData, key, new byte[16], 128, CipherMode.ECB, PaddingMode.Zeros);
        }
        public static byte[] DecryptAes128Ecb(byte[] cipherData, byte[] key)
        {
            return Decrypt_AES(cipherData, key, new byte[16], 128, CipherMode.ECB, PaddingMode.Zeros);
        }

        public static byte[] EncryptAes256Ecb(byte[] clearData, byte[] key)
        {
            return Encrypt_AES(clearData, key, new byte[16], 256, CipherMode.ECB, PaddingMode.Zeros);
        }
        public static byte[] DecryptAes256Ecb(byte[] cipherData, byte[] key)
        {
            return Decrypt_AES(cipherData, key, new byte[16], 256, CipherMode.ECB, PaddingMode.Zeros);
        }

        //Metodi per Watertech, Diehl e lettura file SKTF
        public static byte[] EncryptAes128Cbc(byte[] clearData, byte[] key, byte[] iv, CryptoSource src)
        {
            return Encrypt_AES(clearData, key, iv, 128, CipherMode.CBC, PaddingMapper(src));
        }

        public static byte[] DecryptAes128Cbc(byte[] cipherData, byte[] key, byte[] iv, CryptoSource src)
        {
            return Decrypt_AES(cipherData, key, iv, 128, CipherMode.CBC, PaddingMapper(src));
        }

        public static byte[] AesCtrTransform(IEnumerable<byte> text, byte[] key, byte[] cnt)
        {
            using (AesCryptoSource aes = new AesCryptoSource(key, new byte[16], CipherMode.ECB, PaddingMode.None))
            {
                return AesCtrTransform(text, aes, cnt);
            }
        }

        public static byte[] AesCtrTransform(IEnumerable<byte> text, AesCryptoSource aes, byte[] cnt)
        {
            int blockSize = 16;
            if (cnt.Length != blockSize)
            {
                throw new ArgumentException($"IV size must be same as block size (actual: {cnt.Length}, expected: {blockSize})");
            }
            byte[] counter = cnt.ToArray();
            List<byte> Result = new List<byte>();
            int cmbi = 16;
            byte[] counterModeBlock = new byte[blockSize];
            foreach (byte b in text)
            {
                if (cmbi == 16)
                {
                    cmbi = 0;
                    counterModeBlock = aes.Encrypt(counter);
                    for (int i2 = counter.Length - 1; i2 >= 0; i2--)
                    {
                        unchecked
                        {
                            if (++counter[i2] != 0)
                            {
                                break;
                            }
                        }
                    }
                }
                byte mask = counterModeBlock[cmbi++];
                Result.Add((byte)(b ^ mask));
            }
            return Result.ToArray();
        }
        
        #endregion

        #region Public methods

        //Metodi di codifica
        public static byte[] Encrypt_AES(byte[] ClearData, byte[] Key, byte[] IV, int KeySize, CipherMode CM, PaddingMode PM)
        {
            CheckKeys(Key, IV, KeySize);
            using (Aes encryptor = Aes.Create())
            {
                FillEncryptor(encryptor, Key, IV, CM, PM);
                return AES(encryptor, encryptor.CreateEncryptor(), ClearData);
            }
        }

        public static byte[] Decrypt_AES(byte[] cipherData, byte[] Key, byte[] IV, int KeySize, CipherMode CM, PaddingMode PM)
        {
            CheckKeys(Key, IV, KeySize);
            using (Aes encryptor = Aes.Create())
            {
                FillEncryptor(encryptor, Key, IV, CM, PM);
                return AES(encryptor, encryptor.CreateDecryptor(), cipherData);
            }
        }

        //Metodi di preparazione di chiave e IV

        public static byte[] PrepareSecureAES_Key(string password, string salt, int KeySize)
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, Encoding.ASCII.GetBytes(salt));
            return pdb.GetBytes(KeySize);
        }

        public static byte[] PrepareSecureAES_IV(string password, string salt)
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, Encoding.ASCII.GetBytes(salt));
            return pdb.GetBytes(16);
        }

        public static byte[] PrepareUnSecureAES_Key(string password, int KeySize)
        {
            return PrepareUnSecureAES_Key(Encoding.ASCII.GetBytes(password), KeySize);
        }

        public static byte[] PrepareUnSecureAES_Key(byte[] password, int KeySize)
        {
            byte[] result = new byte[KeySize];
            Array.Copy(password, result, Math.Min(password.Length, KeySize));
            return result;
        }

        public static byte[] PrepareUnSecureAES_IV(string password)
        {
            return PrepareUnSecureAES_IV(Encoding.ASCII.GetBytes(password));
        }

        public static byte[] PrepareUnSecureAES_IV(byte[] password)
        {
            byte[] result = new byte[16];
            Array.Copy(password, result, Math.Min(password.Length, 16));
            return result;
        }

        /// <summary>
        /// KeyWrap according to RFC3394 (AESKW)
        /// </summary>
        /// <param name="input">Chiave da cifrare</param>
        /// <param name="kek">Key Encryption Key</param>
        /// <returns>La chiave cifrata</returns>
        public static byte[] KeyWrap(byte[] input, byte[] kek)
        {
            byte[] b = new byte[16];
            byte[] result = new byte[input.Length + 8];
            for (int i = 0; i < 8; i++)
                result[i] = 0xA6;
            Array.Copy(input, 0, result, 8, input.Length);

            /* Compute intermediate values */
            int blks = input.Length >> 3;  /* Number of 64 bit (8 bytes) blocks */
            RijndaelManaged alg = new RijndaelManaged
            {
                Padding = PaddingMode.None,
                Mode = CipherMode.ECB,
                Key = kek
            };
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < blks; j++)
                {
                    Array.Copy(result, b, 8);
                    Array.Copy(result, j * 8 + 8, b, 8, 8);

                    using (MemoryStream ms = new MemoryStream(b))
                    {
                        using (ICryptoTransform xf = alg.CreateEncryptor())
                        {
                            using (CryptoStream cs = new CryptoStream(ms, xf, CryptoStreamMode.Read))
                                cs.Read(b, 0, alg.BlockSize / 8);
                        }
                    }

                    Array.Copy(b, result, 8);
                    Array.Copy(b, 8, result, j * 8 + 8, 8);
                    result[7] ^= (byte)(blks * i + j + 1);
                }
            }
            return result;
        }

        /// <summary>
        /// KeyUnwrap according to RFC3394 (AESKW)
        /// </summary>
        /// <param name="kek">Key decryption key</param>
        /// <param name="input">Testo (chiave) da decifrare</param>
        /// <returns>La chiave in chiaro</returns>
        public static byte[] KeyUnwrap(byte[] kek, byte[] input)
        {
            // 1) Initialize variables
            byte[] a = new byte[8], b = new byte[16];
            byte[] result = new byte[input.Length - 8];
            Array.Copy(input, a, 8);
            Array.Copy(input, 8, result, 0, result.Length);

            int blks = result.Length >> 3;  /* Number of 64 bit (8 bytes) blocks */

            // 2) Calculate intermediate values

            for (long j = 5; j >= 0; j--)
            {
                for (long i = blks - 1; i >= 0; i--)
                {
                    Array.Copy(a, b, 8);
                    b[7] ^= (byte)(blks * j + i + 1);
                    Array.Copy(result, i * 8, b, 8, 8);

                    RijndaelManaged alg = new RijndaelManaged()
                    {
                        Padding = PaddingMode.None,
                        Mode = CipherMode.ECB,
                        Key = kek
                    };

                    byte[] plaintext;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (ICryptoTransform xf = alg.CreateDecryptor())
                        {
                            using (CryptoStream cs = new CryptoStream(ms, xf, CryptoStreamMode.Write))
                            {
                                cs.Write(b, 0, alg.BlockSize / 8);
                                plaintext = ms.ToArray();
                            }
                        }
                    }
                    Array.Copy(plaintext, b, 16);

                    Array.Copy(b, a, 8);
                    Array.Copy(b, 8, result, i * 8, 8);
                }
            }

            // 3) Output the results
            return a.Take(8).All(t => t == 0xA6) ? result : null;
        }

        #endregion

        #region Private methods

        private static void CheckKeys(byte[] Key, byte[] IV, int KeySize)
        {
            if (IV.Length != 16)
                throw new ArgumentException("IV length must be 16");
            if (Key.Length * 8 != KeySize)
                throw new ArgumentException("Invalid Key length for KeySize of " + KeySize.ToString());
        }

        private static void FillEncryptor(Aes encryptor, byte[] Key, byte[] IV, CipherMode CM, PaddingMode PM)
        {
            encryptor.KeySize = Key.Length * 8;
            encryptor.Mode = CM;
            encryptor.Padding = PM;
            encryptor.Key = Key;
            encryptor.IV = IV;
        }

        private static byte[] AES(Aes encryptor, ICryptoTransform transform, byte[] Data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, transform, CryptoStreamMode.Write))
                {
                    cs.Write(Data, 0, Data.Length);
                    cs.Close();
                }
                return ms.ToArray();
            }
        }

        #endregion
    }

    public class AesCryptoSource : IDisposable  //Serve davvero questa interfaccia?
    {
        #region Implementazione dell'IDisposable

        bool disposed = false;

        ~AesCryptoSource()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                // Free any other managed objects here.
                //
                //aes.Dispose();
            }

            // Free any unmanaged objects here.
            //symmetricKey.Clear();
            disposed = true;
        }

        #endregion

        readonly Aes aes;
        ICryptoTransform Etransform;
        ICryptoTransform Dtransform;

        public void Reset()
        {
            aes.IV = new byte[16];
        }

        public AesCryptoSource(byte[] Key, byte[] IV, CipherMode CM, PaddingMode PM)
        {
            aes = Aes.Create();
            aes.KeySize = Key.Length * 8;
            aes.Mode = CM;
            aes.Padding = PM;
            aes.Key = Key;
            aes.IV = IV;
            Etransform = aes.CreateEncryptor();
            Dtransform = aes.CreateDecryptor();
        }

        public byte[] Encrypt(byte[] txt, byte[] iv)
        {
            if (iv != null)
            {
                aes.IV = iv;
                Etransform = aes.CreateEncryptor();
            }
            return Encrypt(txt);
        }

        public byte[] Encrypt(byte[] txt)
        {
            byte[] data = new byte[txt.Length];
            Etransform.TransformBlock(txt, 0, txt.Length, data, 0);
            return data;
        }
        public void InPlaceEncrypt(byte[] txt, int index, int size, byte[] iv)
        {
            if (iv != null)
            {
                aes.IV = iv;
                Etransform = aes.CreateEncryptor();
            }
            InPlaceEncrypt(txt, index, size);
        }

        public void InPlaceEncrypt(byte[] txt, int index, int size)
        {
            byte[] data = new byte[size];
            Etransform.TransformBlock(txt, index, size, data, 0);
            data.CopyTo(txt, index);
        }
        public byte[] Decrypt(byte[] txt)
        {
            byte[] data = new byte[txt.Length];
            Dtransform.TransformBlock(txt, 0, txt.Length, data, 0);
            return data;
        }
        public void InPlaceDecrypt(byte[] txt, int index, int size, byte[] iv)
        {
            if (iv != null)
            {
                aes.IV = iv;
                Dtransform = aes.CreateDecryptor();
            }
            InPlaceDecrypt(txt, index, size);
        }
        public void InPlaceDecrypt(byte[] txt, int index, int size)
        {
            byte[] data = new byte[size];
            Dtransform.TransformBlock(txt, index, size, data, 0);
            data.CopyTo(txt, index);
        }
    }
}
