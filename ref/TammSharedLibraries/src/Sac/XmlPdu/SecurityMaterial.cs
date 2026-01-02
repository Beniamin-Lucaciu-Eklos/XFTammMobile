using System;
using System.Text;
//using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace ICube.XmlPdu
{
    /// <summary>
    /// the security material relevant for the given security suite, including elements like block cipher keys,
    /// </summary>
    public class SecurityMaterial
    {
        /// <summary>
        /// Genaratore crittografico di numeri casuali con funzioni di supporto
        /// </summary>
        public static class SecureRandomGenerator
        {
            static readonly System.Security.Cryptography.RNGCryptoServiceProvider LocalGenerator = new System.Security.Cryptography.RNGCryptoServiceProvider();
            /// <summary>
            /// Generazione di un valore compreso tra gli estremi (inclusi)
            /// </summary>
            /// <param name="min">Valore più basso generabile</param>
            /// <param name="max">Valore più altro generabile</param>
            /// <returns>Numero casuale</returns>
            public static byte GetValueIn(byte min, byte max)
            {
                if (max == min)
                    return max;
                if (max < min)
                    throw new ArgumentException("Max value must be greater than Min value");
                byte x = GetValueBelow((byte)(max - min + 1));
                return (byte)(x + min);
            }
            //COMPROMESSO prestazioni/sicurezza:
            //se mi limito ad aspettare che venga generato un numero entro i limiti richiesti potrei perdere troppo tempo.
            //Una buona scorciatoia è applicare il modulo in modo da limitare il risultato
            //Con il calcolo immediato del modulo i numeri bassi avrebbero però maggiore probabiloità di essere generati.
            //Vengono quindi scartati i numeri generati che sono 'fuori limite'            
            /// <summary>
            /// Generazione di un valore inferiore al parametro (strettamente minore)
            /// </summary>
            /// <param name="limit">Limite superiore (non generabile)</param>
            /// <returns>Numero casuale</returns>
            public static byte GetValueBelow(byte limit)
            {
                if (limit == 1)
                    return 0;
                if (limit == 0)
                    throw new ArgumentException("Limit value must be greater than 0");
                byte[] number = new byte[1];
                int fair_divisor = 255 / limit;
                do LocalGenerator.GetBytes(number);
                while (number[0] / limit >= fair_divisor);
                return (byte)(number[0] % limit);
            }
            /// <summary>
            /// Riempimento dell'array con valori casuali. Esporta il metodo corrispondete dell'oggetto privato LocalGenerator
            /// </summary>
            /// <param name="buffer">array di byte da riempire</param>
            public static void GetBytes(byte[] buffer)
            {
                LocalGenerator.GetBytes(buffer);
            }
        }

        /// <summary>
        /// the local system title.
        /// </summary>
        public byte[] localSystemTitle;

        /// <summary>
        /// the remte system title.
        /// </summary>
        public byte[] remoteSystemTitle;

        /// <summary>
        /// the local frame counter.
        /// </summary>
        public uint localFrameCounter;

        /// <summary>
        /// the local frame counter as a byte array.
        /// </summary>
        private byte[] lfcba;

        /// <value>
        /// the public property of local frame counter as a byte array.
        /// </value>
        public byte[] localFrameCounterByteArray
        {
            get
            {
                if (lfcba == null)
                {
                    lfcba = new byte[4];
                }
                for (int i = 0; i < 4; i++)
                {
                    lfcba[3 - i] = (byte)((localFrameCounter & (0x000000FF << 8 * i)) >> 8 * i);
                }
                return lfcba;
            }
        }

        /// <summary>
        /// the remote frame counter.
        /// </summary>
        public uint remoteFrameCounter;

        /// <summary>
        /// the server to client challenge.
        /// </summary>
        public byte[] stoc;

        
        
        /// <summary>
        /// the client to server challenge.
        /// </summary>      
        private byte[] cToS;
        /// <value>The ctos property gets the value of the string field, cToS.</value> 
        public byte[] ctos
        {
            get { return cToS; }
        }


        /// <summary>
        /// the local initialize vector.
        /// </summary>
        public byte[] localInitializeVector
        {
            get
            {
                return initVector(localSystemTitle, localFrameCounter);
            }
        }

        /// <summary>
        /// the remote initialize vector.
        /// </summary>
        public byte[] remoteInitializeVector
        {
            get
            {
                return initVector(remoteSystemTitle, remoteFrameCounter);
            }
        }

        /// <summary>
        /// the initialize vector calculator.
        /// </summary>
        public byte[] initVector(byte[] sysTitle, uint frameCounter)
        {
            byte[] retVal = new byte[sysTitle.Length + 4];
            byte[] fc = new byte[4];

            for (int i = 0; i < 4; i++)
            {
                fc[3 - i] = (byte)((frameCounter & (0x000000FF << 8 * i)) >> 8 * i);
            }
            Array.Copy(sysTitle, 0, retVal, 0, sysTitle.Length);
            Array.Copy(fc, 0, retVal, sysTitle.Length, 4);

            return retVal;
        }

        /// <summary>
        /// the local initialize vector calculator.
        /// </summary>
        public byte[] localInitVector(byte[] fcba)
        {
            return initVector(localSystemTitle, fcba);
        }

        /// <summary>
        /// the remote initialize vector calculator.
        /// </summary>
        public byte[] remoteInitVector(byte[] fcba)
        {
            return initVector(remoteSystemTitle, fcba);
        }

        /// <summary>
        /// the initialize vector calculator.
        /// </summary>
        public byte[] initVector(byte[] sysTitle, byte[] fcba)
        {
            byte[] retVal = new byte[sysTitle.Length + 4];
            byte[] fc = new byte[4];
            Array.Copy(fcba, fc, Math.Min(4, fcba.Length));

            Array.Copy(sysTitle, 0, retVal, 0, sysTitle.Length);
            Array.Copy(fc, 0, retVal, sysTitle.Length, 4);

            return retVal;
        }

        /// <summary>
        /// create a new random dedicated key.
        /// </summary>
        public void createNewDedicatedKey()
        {
            //Mi devo creare un array di bytes casuali. Da 8 a 64
            dedicatedEncryptionKey = new byte[16];
            SecureRandomGenerator.GetBytes(dedicatedEncryptionKey);
        }

        /// <summary>
        /// the global encryption key.
        /// </summary>
        public byte[] globalEncryptionKey = null;

        /// <summary>
        /// the dedicated encryption key.
        /// </summary>
        public byte[] dedicatedEncryptionKey = null;

        /// <summary>
        /// the authentication key.
        /// </summary>
        public byte[] authenticationKey = null;

        /// <summary>
        /// the local security control.
        /// </summary>
        public byte localSecurityControl = (byte)SecurityControl.SC_AE;

        /// <summary>
        /// the remote security control.
        /// </summary>
        public byte remoteSecurityControl = (byte)SecurityControl.SC_AE;


        /// <summary>
        /// A delegate type for the ciphering method.
        /// </summary>
        /// <param name="message">the message to encrypt/authenticate title</param>
        /// <param name="encryptionKey">the encryption key</param>
        /// <param name="additionalAuthenticatedData">The Additional Authenticated Data</param>
        /// <param name="initializeVector">The initialize vector used in decryption</param>
        public delegate byte[] EncryptFunction(byte[] message, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector);

        /// <summary>
        /// A delegate type for the deciphering method.
        /// </summary>
        /// <param name="message">the message to decrypt/verify title</param>
        /// <param name="encryptionKey">the encryption key</param>
        /// <param name="additionalAuthenticatedData">The Additional Authenticated Data</param>
        /// <param name="initializeVector">The initialize vector used in decryption</param>
        public delegate byte[] DecryptFunction(byte[] message, byte[] encryptionKey, byte[] additionalAuthenticatedData, byte[] initializeVector);

        /// <summary>
        /// A delegate containing the ciphering method.
        /// </summary>
        public EncryptFunction encrypt;

        /// <summary>
        /// A delegate containing the deciphering method.
        /// </summary>
        public DecryptFunction decrypt;


        ///// <summary>
        ///// public constructor. It also renews the value of the random byte array CtoS.
        ///// </summary>
        ///// <param name="strSysTitle">the system title</param>
        //public SecurityMaterial(string strSysTitle)
        //{
        //    systemTitle = Encoding.ASCII.GetBytes(strSysTitle.ToCharArray());
        //}

        /// <summary>
        /// public constructor. It also renews the value of the random byte array CtoS.
        /// </summary>
        public SecurityMaterial()
        {
            renewCtoS();
        }

        /// <summary>
        /// renew the value of the random byte array CtoS
        /// </summary>
        public void renewCtoS()
        {
            //Mi devo creare un array di bytes casuali. Da 8 a 64
            int arrayLen = SecureRandomGenerator.GetValueIn(8, 30);
            cToS = new byte[arrayLen];
            SecureRandomGenerator.GetBytes(cToS);
        }

        /// <summary>
        /// Utility function to convert a byte array in a string showing bytes hexadecimal values
        /// </summary>
        /// <param name="ba">byte array to convert</param>
        /// <returns>string showing bytes hexadecimal values</returns>
        public static string ByteArrayToString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        /// <summary>
        /// Utility function to convert a string rappresenting an even numer of hexadecimal digits
        /// in a bytes array containing corresponding values.
        /// </summary>
        /// <param name="hex">the string to convert</param>
        /// <returns>the resulting bytes array</returns>
        public static byte[] StringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        /// <summary>
        /// Utility function to convert a sequence of bytes in the corresponding unsigned integer value
        /// </summary>
        /// <param name="b">The bytes array containing bytes to convert</param>
        /// <param name="off">The most significative byte index</param>
        /// <param name="nByte">Number of bytes to convert (must be lower or equal than the length o array b)</param>
        /// <returns>The converted value</returns>
        public static uint ByteArrayToUint(byte[] b, uint off, uint nByte)
        {
            uint i, val = 0;

            for (i = off; i < off + nByte; i++)
            {
                val *= 256;
                val += b[i];
            }
            return val;
        }


        /// <summary>
        /// This is a wrapper funcion for the delegate. It calculate the delegate parameters
        /// and calls the delegate.
        /// </summary>
        /// <param name="msgToCrypt">the message to be ciphered and/or authenticated</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] smEncrypt(byte[] msgToCrypt, KeyType keyType)
        {
            byte[] currentKey = null;
            switch (keyType)
            {
                case KeyType.Global:
                    currentKey = globalEncryptionKey;
                    break;

                case KeyType.Dedicated:
                    currentKey = dedicatedEncryptionKey;
                    break;
            }

            //if(string.IsNullOrEmpty(msgToCrypt))
            if (msgToCrypt == null)
            {
                throw new ArgumentException(String.Format("Encryption error: no message to encrypt"));
            }

            if ((encrypt == null) || (currentKey == null) || (authenticationKey == null))
            {
                //return "Encryption error";
                throw new ArgumentException(String.Format("Encryption error: invalid key or encryption mode"));
            }

            if ((currentKey.Length != 16) || (authenticationKey.Length != 16))
            {
                throw new ArgumentException(String.Format("Encryption error: invalid key length"));
            }

            //Suppongo di essere nel caso di autenticazione e cifratura e uso SC-AE.
            //Costituisco l'AAD come concatenazione dell'SC e dell'AK. non metto il plaintext
            //perchè in caso di autenticazione e cifratura non serve. Meno male perchè qui non ce l'ho.
            byte[] additionalAuthenticatedData = new byte[authenticationKey.Length + 1];
            additionalAuthenticatedData[0] = localSecurityControl;
            Array.Copy(authenticationKey, 0, additionalAuthenticatedData, 1, authenticationKey.Length);

            return encrypt(msgToCrypt, currentKey, additionalAuthenticatedData, localInitializeVector);
        }


        /// <summary>
        /// This is a wrapper funcion for the delegate. It calculate the delegate parameters
        /// and calls the delegate.
        /// </summary>
        /// <param name="msgToDecrypt">the message to be deciphered and/or verified</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] smDecrypt(byte[] msgToDecrypt, KeyType keyType)
        {
            byte[] currentKey = null;
            switch (keyType)
            {
                case KeyType.Global:
                    currentKey = globalEncryptionKey;
                    break;

                case KeyType.Dedicated:
                    currentKey = dedicatedEncryptionKey;
                    break;
            }

            //if(string.IsNullOrEmpty(msgToCrypt))
            if (msgToDecrypt == null)
            {
                throw new ArgumentException("no message to encrypt");
            }

            if (decrypt == null || currentKey == null || authenticationKey == null)
            {
                throw new CryptographicException("missing key or encryption mode");
            }

            if ((currentKey.Length != 16) || (authenticationKey.Length != 16))
            {
                throw new CryptographicException("invalid key length");
            }

            //Suppongo di essere nel caso di autenticazione e cifratura e uso SC-AE.
            //Costituisco l'AAD come concatenazione dell'SC e dell'AK. Non metto il plaintext
            //perchè in caso di autenticazione e cifratura non serve. Meno male perchè qui non ce l'ho.
            byte[] additionalAuthenticatedData = new byte[authenticationKey.Length + 1];
            additionalAuthenticatedData[0] = remoteSecurityControl;
            Array.Copy(authenticationKey, 0, additionalAuthenticatedData, 1, authenticationKey.Length);

            return decrypt(msgToDecrypt, currentKey, additionalAuthenticatedData, remoteInitializeVector);
        }

        /// <summary>
        /// This function calculates the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="fc">the frame counter used to calculate init vector</param>
        /// <param name="sysTitle">the system title used to calculate init vector</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        protected byte[] GMAC(byte[] dataToAuthenticate, byte[] fc, byte[] sysTitle, KeyType keyType)
        {
            byte[] currentKey = null;
            switch (keyType)
            {
                case KeyType.Global:
                    currentKey = globalEncryptionKey;
                    break;

                case KeyType.Dedicated:
                    currentKey = dedicatedEncryptionKey;
                    break;
            }
            return encrypt(null, currentKey, dataToAuthenticate, initVector(sysTitle, fc));
        }

        /// <summary>
        /// This function calculates the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="fc">the frame counter used to calculate init vector</param>
        /// <param name="sysTitle">the system title used to calculate init vector</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        protected byte[] GMAC(byte[] dataToAuthenticate, uint fc, byte[] sysTitle, KeyType keyType)
        {
            byte[] currentKey = null;
            switch (keyType)
            {
                case KeyType.Global:
                    currentKey = globalEncryptionKey;
                    break;

                case KeyType.Dedicated:
                    currentKey = dedicatedEncryptionKey;
                    break;
            }

            //LoggerManager.Debug($"Calcolato GMAC con dataToAuthenticate:{ByteArrayToString(dataToAuthenticate)} || KeyType:{keyType} || Key:{ByteArrayToString(currentKey)} || SystemTitle:{ByteArrayToString(sysTitle)} || FC:{fc}");
            return encrypt(null, currentKey, dataToAuthenticate, initVector(sysTitle, fc));
        }

        /// <summary>
        /// This function calculates the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] calculateGMAC(byte[] dataToAuthenticate, KeyType keyType)
        {
            return GMAC(dataToAuthenticate, localFrameCounter, localSystemTitle, keyType);
        }

        /// <summary>
        /// This function calculates the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="fc">the frame counter used to calculate init vector</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] calculateGMAC(byte[] dataToAuthenticate, byte[] fc, KeyType keyType)
        {
            return GMAC(dataToAuthenticate, fc, localSystemTitle, keyType);
        }

        /// <summary>
        /// This function calculates the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="fc">the frame counter used to calculate init vector</param>
        /// <param name="sysTitle">the system title used to calculate init vector</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] calculateGMAC(byte[] dataToAuthenticate, byte[] fc, byte[] sysTitle, KeyType keyType)
        {
            return GMAC(dataToAuthenticate, fc, localSystemTitle, keyType);
        }


        //Verifico il GMAC, il che significa che devo usare il systemTitle di chi ha creato il tag, ossia quello remoto
        /// <summary>
        /// This function verifies the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="fc">the frame counter used to calculate init vector</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] verifyGMAC(byte[] dataToAuthenticate, byte[] fc, KeyType keyType)
        {
            return GMAC(dataToAuthenticate, fc, remoteSystemTitle, keyType);
        }

        //Verifico il GMAC, il che significa che devo usare i parametri di chi ha creato il tag, ossia quello remoto
        /// <summary>
        /// This function verifies the GMAC
        /// </summary>
        /// <param name="dataToAuthenticate">the message to be authenticated without being ciphered</param>
        /// <param name="keyType">the key to use: global key or dedicated key</param>
        public byte[] verifyGMAC(byte[] dataToAuthenticate, KeyType keyType)
        {
            return GMAC(dataToAuthenticate, remoteFrameCounter, remoteSystemTitle, keyType);
        }
    }

    /// <summary>
    /// This enumeration contains possible values for Security control
    /// </summary>
    public enum SecurityControl
    {
        /// <summary>SC_A member: for authentication only</summary>
        SC_A = 0x10,
        /// <summary>SC_E member: for encryption only</summary>
        SC_E = 0x20,
        /// <summary>SC_AE member: for encryption and authentication only</summary>
        SC_AE = 0x30
    }

    /// <summary>
    /// This enumeration contains possible values for Key type
    /// </summary>
    public enum KeyType
    {
        /// <summary>global encryption key</summary>
        Global,
        /// <summary>dedicated encryption key</summary>
        Dedicated
    }
}
