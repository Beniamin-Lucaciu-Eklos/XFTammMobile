using System.IO;
using System.Security.Cryptography;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public class AES_CMAC
    {
        /// <summary>
        /// Classe con i metodi per la cifratura con l'algoritmo AES-CMAC (RFC 4493)
        /// </summary>
        RijndaelManaged symmetricKey;
        byte[] iv =         // vettore di inizializzazione (tutti zeri per CMAC) usato da AES-128
        {
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
        };
        byte[] lastKey = new byte[16];      // ultima chiave utilizzata
        byte[] K1 = new byte[16];           // sottochiave 1 (riferita a lastKey)
        byte[] K2 = new byte[16];           // sottochiave 2 (riferita a lastKey)

        public AES_CMAC()
        {
            symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;
            symmetricKey.Padding = PaddingMode.None;
        }

        ~AES_CMAC()
        {
            symmetricKey.Clear();
        }

        /// <summary>
        /// Cifra un messaggio con l'algoritmo AES-CMAC, utilizzando la chiave pubblica key (128 bit);
        /// se il messaggio non e' lungo un multiplo di 16 byte, prima della cifratura viene automati-
        /// camente eseguito un padding aggiungendo un bit a 1 e tanti bit a 0 quanti ne servono a rag-
        /// giungere il successivo multiplo di 16 byte
        /// </summary>
        /// <param name="key">chiave pubblica per la cifratura (128 bit)</param>
        /// <param name="msg">messaggio da cifrare</param>
        /// <param name="res">risultato della cifratura (128 bit)</param>
        public void CalcolaAES(byte[] key, byte[] msg, byte[] res)
        {
            int ix;
            bool bPaddingRequired = false;
            int len = msg.Length;
            int n = ((len + 15) / 16);  // numero di blocchi da 16 byte

            if (n == 0)
            {
                // messaggio vuoto: usa un blocco di solo padding
                n = 1;
                bPaddingRequired = true;
            }
            else
            {
                // padding richiesto se lungh. mess. non e' un multiplo di 16 byte
                bPaddingRequired = ((len % 16) != 0);
            }

            // calcola le subkeys K1 e K2, a meno che non siano ancora valide le precedenti
            ComputeSubkeys(key);

            // trasferisce il messaggio in un array di lavoro, con spazio per l'eventuale padding
            byte[] M = new byte[n * 16];
            for (ix = 0; ix < len; ++ix)
                M[ix] = msg[ix];

            if (bPaddingRequired)
            {
                // padding del messaggio: aggiunge un bit a 1 e poi tutti zeri
                for (ix = len + 1, M[len] = 0x80; ix % 16 != 0; ++ix)
                    M[ix] = 0;
                // XOR dell'ultimo blocco con la chiave K2
                for (ix = 0; ix < 16; ++ix)
                {
                    M[(n - 1) * 16 + ix] ^= K2[ix];
                }
            }
            else
            {
                // XOR dell'ultimo blocco con la chiave K1
                for (ix = 0; ix < 16; ++ix)
                {
                    M[(n - 1) * 16 + ix] ^= K1[ix];
                }
            }

            byte[] X = new byte[16];    // aree di lavoro
            byte[] Y = new byte[16];
            for (int nb = 0; nb < n; ++nb)
            {
                for (ix = 0; ix < 16; ++ix)
                    Y[ix] = (byte)(X[ix] ^ M[nb * 16 + ix]);
                AES128Crypt(key, Y, ref X);
            }
            X.CopyTo(res, 0);          // messaggio criptato
        }

        /// <summary>
        /// Calcola, applicando l'algoritmo AES-128 alla chiave key, le due sottochiavi
        /// necessarie per la cifratura con AES-CMAC, memorizzandole in due variabili
        /// private della classe. Se la chiave e' la stessa usata nella precedente invo-
        /// cazione il risultato non cambierebbe, per cui il calcolo non viene effettuato.
        /// </summary>
        /// <param name="key">chiave (128 bit)</param>
        private void ComputeSubkeys(byte[] key)
        {
            byte[] L = new byte[16];   // array di lavoro
            int ix;

            // evita il ricalcolo delle subkeys se key non e' cambiata
            // rispetto all'ultima chiamata della funzione (in tal ca-
            // so restano validi K1 e K2)
            if (lastKey.Equals(key))
                return;
            key.CopyTo(lastKey, 0);

            AES128Crypt(key, iv, ref L);

            byte msb = (byte)(L[0] & 0x80);
            for (ix = 0; ix < 16; ++ix)
            {
                L[ix] <<= 1;
                if (ix < 15 && ((L[ix + 1] & 0x80) != 0))
                    L[ix] |= 1;
            }
            if (msb != 0)
                L[15] ^= 0x87;
            L.CopyTo(K1, 0);        // subkey K1

            msb = (byte)(L[0] & 0x80);
            for (ix = 0; ix < 16; ++ix)
            {
                L[ix] <<= 1;
                if (ix < 15 && ((L[ix + 1] & 0x80) != 0))
                    L[ix] |= 1;
            }
            if (msb != 0)
                L[15] ^= 0x87;
            L.CopyTo(K2, 0);        // subkey K2
        }

        /// <summary>
        /// Codifica, con l'algoritmo AES-128 (CBC) il messaggio blk usando la chiave key
        /// e un vettore di inizializzazione costituito da tutti zeri
        /// </summary>
        /// <param name="key">chiave per la codifica (128 bit)</param>
        /// <param name="blk">blocco da codificare (128 bit)</param>
        /// <param name="result">blocco codificato (128 bit)</param>
        public void AES128Crypt(byte[] key, byte[] blk, ref byte[] result)
        {
            using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(key, iv))
            {
                using (MemoryStream memStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(blk, 0, blk.Length);
                        result = memStream.ToArray();
                        cryptoStream.Close();
                        memStream.Close();
                    }
                }
            }
        }

        /// <summary>
        /// Decodifica, con l'algoritmo AES-128 (CBC) il messaggio blk usando la chiave key
        /// e un vettore di inizializzazione costituito da tutti zeri
        /// </summary>
        /// <param name="key">chiave per la codifica (128 bit)</param>
        /// <param name="blk">blocco da decodificare (128 bit)</param>
        /// <param name="result">blocco decodificato (128 bit)</param>
        public void AES128Decrypt(byte[] key, byte[] blk, ref byte[] result)
        {
            using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(key, iv))
            {
                using (MemoryStream memStream = new MemoryStream(blk))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memStream, decryptor, CryptoStreamMode.Read))
                    {
                        int ByteCount = cryptoStream.Read(result, 0, result.Length);
                        cryptoStream.Close();
                        memStream.Close();
                    }
                }
            }
        }

        public void AES128CryptV8(byte[] key, byte[] blk, byte[] specificIv, ref byte[] result)
        {
            using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(key, specificIv))
            {
                using (MemoryStream memStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(blk, 0, blk.Length);
                        result = memStream.ToArray();
                        cryptoStream.Close();
                        memStream.Close();
                    }
                }
            }
        }

    }
}
