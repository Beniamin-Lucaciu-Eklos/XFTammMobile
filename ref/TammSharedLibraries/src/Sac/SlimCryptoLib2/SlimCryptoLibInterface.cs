using SlimCryptoLib2.CipherInterfaces;
using SlimCryptoLib2.CipherObjects;
using System;

namespace SlimCryptoLib2
{
    public class SlimCryptoLibInterface
    {
        public static class GCM
        {
            #region encrypt

            const int AUTHENTICATION_TAG_BIT_SIZE = 96;

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, byte[] initializeVector)
            {
                return SimpleEncrypt(message, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, null, initializeVector);
            }

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                return SimpleEncrypt(message, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, additionalAuthenticatedData, initializeVector);
            }

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, int macSize, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                message ??= new byte[0];
                _ = encryptionKey ?? throw new ArgumentException("Encryption error: invalid key");
                if (encryptionKey.Length != 16 && encryptionKey.Length != 24 && encryptionKey.Length != 32)
                    throw new ArgumentException("Encryption error: invalid key length");

                GcmBlockCipher cipher = new GcmBlockCipher(new AesEngine());
                return Support.Act(true, cipher, message, encryptionKey, macSize, additionalAuthenticatedData, initializeVector);
            }

            #endregion

            #region decrypt

            public static byte[] SimpleDecrypt(byte[] encMessage, byte[] encryptionKey, byte[] initializeVector)
            {
                return SimpleDecrypt(encMessage, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, new byte[0], initializeVector);
            }

            public static byte[] SimpleDecrypt(byte[] encMessage, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                return SimpleDecrypt(encMessage, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, additionalAuthenticatedData, initializeVector);
            }

            public static byte[] SimpleDecrypt(byte[] encMessage, byte[] encryptionKey, int macSize, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                _ = encMessage ?? throw new ArgumentException("Encryption error: no message to decrypt");
                _ = encryptionKey ?? throw new ArgumentException("Encryption error: invalid key");
                if (encryptionKey.Length != 16 && encryptionKey.Length != 24 && encryptionKey.Length != 32)
                    throw new ArgumentException("Encryption error: invalid key length");

                GcmBlockCipher cipher = new GcmBlockCipher(new AesEngine());
                return Support.Act(false, cipher, encMessage, encryptionKey, macSize, additionalAuthenticatedData, initializeVector);
            }

            #endregion

        }

        public static class CCM
        {
            #region encrypt

            const int AUTHENTICATION_TAG_BIT_SIZE = 64;

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, byte[] initializeVector)
            {
                return SimpleEncrypt(message, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, null, initializeVector);
            }

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                return SimpleEncrypt(message, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, additionalAuthenticatedData, initializeVector);
            }

            public static byte[] SimpleEncrypt(byte[] message, byte[] encryptionKey, int macSize, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                if (encryptionKey is null)
                    throw new ArgumentException("Encryption error: invalid key");
                if (encryptionKey.Length != 16 && encryptionKey.Length != 24 && encryptionKey.Length != 32)
                    throw new ArgumentException("Encryption error: invalid key length");

                CcmBlockCipher cipher = new CcmBlockCipher(new AesEngine());
                return Support.Act(true, cipher, message, encryptionKey, macSize, additionalAuthenticatedData, initializeVector);
            }

            #endregion

            #region decrypt

            public static byte[] SimpleDecrypt(byte[] encMessage, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                return SimpleDecrypt(encMessage, encryptionKey, AUTHENTICATION_TAG_BIT_SIZE, additionalAuthenticatedData, initializeVector);
            }

            public static byte[] SimpleDecrypt(byte[] encMessage, byte[] encryptionKey, int macSize, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                if (initializeVector.Length != 13)
                    throw new Exception("Invalid nonce length");
                if (encryptionKey.Length != 16 && encryptionKey.Length != 24 && encryptionKey.Length != 32)
                    throw new Exception("Invalid decryption key length");

                CcmBlockCipher cipher = new CcmBlockCipher(new AesEngine());
                return Support.Act(false, cipher, encMessage, encryptionKey, macSize, additionalAuthenticatedData, initializeVector);
            }

            #endregion
        }

        private static class Support
        {
            public static byte[] Act(bool encode, IAeadBlockCipher cipher, byte[] message, byte[] encryptionKey, int macSize, byte[] additionalAuthenticatedData, byte[] initializeVector)
            {
                try
                {
                    AeadParameters parameters = new AeadParameters(new KeyParameter(encryptionKey), macSize, initializeVector, additionalAuthenticatedData);
                    cipher.Init(encode, parameters);
                    int MsgLen = (message?.Length > 0) ? message.Length : 0;
                    byte[] result = new byte[cipher.GetOutputSize(MsgLen)];
                    int len = cipher.ProcessBytes(message, 0, MsgLen, result, 0);
                    cipher.DoFinal(result, len);
                    return result;
                }
                catch (Exception e)
                {
                    throw new CryptographicDecodeException(e.Message);
                }
            }
        }
    }
    public class CryptographicDecodeException : Exception
    {
        public CryptographicDecodeException() : base() { }

        public CryptographicDecodeException(string message) : base(message) { }
    }
}
