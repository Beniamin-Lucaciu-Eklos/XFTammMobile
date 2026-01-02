using System;
using System.Linq;
using System.Security.Cryptography;

namespace SACObjects.Communications
{
    public class AES_CMAC : IDisposable
    {
        /// <summary>
        /// Classe con i metodi per la cifratura con l'algoritmo AES-CMAC (RFC 4493)
        /// </summary>
        readonly byte[] SK1, SK2;
        readonly AesCryptoSource aes;

        public AES_CMAC(byte[] key)
        {
            aes = new AesCryptoSource(key, new byte[16], CipherMode.CBC, PaddingMode.None);

            /// Calcola, applicando l'algoritmo AES-128 alla chiave key, le due sottochiavi
            /// necessarie per il calcolo dell'AES-CMAC, memorizzandole in due variabili
            /// private della classe. Se la chiave è la stessa usata nella precedente invocazione
            /// il risultato non cambierebbe, per cui il calcolo non viene effettuato.
            byte[] L = aes.Encrypt(new byte[16]);

            int ix;
            byte msb = (byte)(L[0] & 0x80);
            for (ix = 0; ix < 16; ++ix)
            {
                L[ix] <<= 1;
                if (ix < 15 && ((L[ix + 1] & 0x80) != 0))
                    L[ix] |= 1;
            }
            if (msb != 0)
                L[15] ^= 0x87;
            SK1 = L.ToArray();        // subkey K1

            msb = (byte)(L[0] & 0x80);
            for (ix = 0; ix < 16; ++ix)
            {
                L[ix] <<= 1;
                if (ix < 15 && ((L[ix + 1] & 0x80) != 0))
                    L[ix] |= 1;
            }
            if (msb != 0)
                L[15] ^= 0x87;
            SK2 = L.ToArray();        // subkey K2
        }

        #region Implementazione dell'IDisposable

        bool disposed = false;

        ~AES_CMAC()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern
        protected void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                // Free any other managed objects here
                for (int i = 0; i < 16; i++)
                    SK1[i] = SK2[i] = 0;
            }
            // Free any unmanaged objects here
            
            //
            disposed = true;
        }

        #endregion

        /// <summary>
        /// Genera il CMAC utilizzando la chiave key (128 bit); come previsto da NIST/SP 800-38B e RFC4493
        /// se il messaggio non è lungo un multiplo di 16 byte, prima della cifratura viene eseguito
        /// un padding aggiungendo un bit a 1 e tanti bit a 0 quanti ne servono a raggiungere il
        /// successivo multiplo di 16 byte
        /// </summary>
        /// <param name="key">chiave per la cifratura a 16 byte (128 bit)</param>
        /// <param name="msg">messaggio da cifrare</param>
        /// <returns>risultato su 16 byte (128 bit)</returns>
        public byte[] CalcolaAesCmac(byte[] msg)
        {
            int ix;
            bool bPaddingRequired;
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
                    M[(n - 1) * 16 + ix] ^= SK2[ix];
                }
            }
            else
            {
                // XOR dell'ultimo blocco con la chiave K1
                for (ix = 0; ix < 16; ++ix)
                {
                    M[(n - 1) * 16 + ix] ^= SK1[ix];
                }
            }

            byte[] X = new byte[16];    // aree di lavoro
            byte[] Y = new byte[16];
            for (int nb = 0; nb < n; ++nb)
            {
                for (ix = 0; ix < 16; ++ix)
                    Y[ix] = (byte)(X[ix] ^ M[nb * 16 + ix]);
                X = aes.Encrypt(Y, new byte[16]);
            }
            //X.CopyTo(res, 0);          // messaggio criptato
            return X;
        }

        /// <summary>
        /// Genera il CMAC limitatndo il numero di byte del risultato
        /// </summary>
        /// <param name="key">chiave per la cifratura a 16 byte (128 bit)</param>
        /// <param name="msg">messaggio da cifrare</param>
        /// <param name="limit">numero di byte del risultato</param>
        /// <returns>risultato troncato al numero indicato di byte</returns>
        public byte[] CalcolaAesCmac(byte[] msg, int limit)
        {
            return CalcolaAesCmac(msg).Take(limit).ToArray();
        }


        public static byte[] Calcola(byte[] msg, byte[] key)
        {
            using (AES_CMAC aes = new AES_CMAC(key))
            {
                return aes.CalcolaAesCmac(msg);
            }
        }
    }
}
