namespace SACObjects.Abstractions.SharedHelpers
{
    public static class BitHelper
    {
        /// <summary>
        /// Copia bit da un array di bytes ad un'altro. 
        /// L'ordine di copiatura dei bytes è dal meno significativo verso il più significativo.
        /// L'ordine di copiatura dei bit all'interno di un byte è dal meno significativo verso il più significativo.
        /// </summary>
        /// <param name="sourceArray">Byte array sorgente
        /// <param name="sourceBitIndex">Indice del bit, all'interno del byte array sorgente, da cui iniziare la copiatura</param>
        /// <param name="destinationArray">Byte array destinatario
        /// <param name="destinationBitIndex">Indice del bit, all'interno del byte array destinatario, da cui iniziare la copiatura</param>
        /// <param name="length">Numero di bit da copiare</param>
        /// <param name="bitBigEndian">Indica l'ordine di copiatura dei bit. True indica di copiare dal bit specificato verso il meno significativo</param>
        /// <returns>void</returns>
        public static void BitCopy(byte[] sourceArray, int sourceBitIndex, byte[] destinationArray, int destinationBitIndex, int length, bool bitBigEndian)
        {
            int sourceByteIndex = sourceBitIndex / 8;
            int sourceBitIndexInByte = sourceBitIndex % 8;
            int destinationByteIndex = destinationBitIndex / 8;
            int destinationBitIndexInByte = destinationBitIndex % 8;

            BitCopy(sourceArray, sourceByteIndex, sourceBitIndexInByte, destinationArray, destinationByteIndex, destinationBitIndexInByte, length, bitBigEndian);
            return;
        }


        /// <summary>
        /// Copia bit da un array di bytes ad un'altro
        /// L'ordine di copiatura dei bit all'interno di un byte è dal più significativo verso il meno significativo.
        /// </summary>
        /// <param name="sourceArray">Byte array sorgente
        /// <param name="sourceByteIndex">Indice del byte, all'interno del byte array sorgente, da cui iniziare la copiatura</param>
        /// <param name="sourceBitIndexInByte">Indice del bit, all'interno del byte dell'array di byte sorgente, da cui iniziare la copiatura</param>
        /// <param name="destinationArray">Byte array destinatario
        /// <param name="destinationByteIndex">Indice del byte, all'interno del byte array destinatario, da cui iniziare la copiatura</param>
        /// <param name="destinationBitIndexInByte">Indice del bit, all'interno del byte dell'array di byte destinatario, da cui iniziare la copiatura</param>
        /// <param name="length">Numero di bit da copiare</param>
        /// <param name="bitBigEndian">Indica l'ordine di copiatura dei bit. True indica di copiare dal bit specificato verso il meno significativo</param>
        /// <returns>void</returns>
        public static void BitCopy(byte[] sourceArray, int sourceByteIndex, int sourceBitIndexInByte, byte[] destinationArray, int destinationByteIndex, int destinationBitIndexInByte, int length, bool bitBigEndian)
        {
            //Qui inserire eventuali controlli che gli array non siano null, o che nonsiano vuoti o che gli indici non sforino.

            int sbyi = sourceByteIndex;
            int sbii = sourceBitIndexInByte;
            int dbyi = destinationByteIndex;
            int dbii = destinationBitIndexInByte;
            byte srcMask;
            byte dstMask;
            for (int i = 0; i < length; i++)
            {
                //preparo le maschere
                srcMask = (byte)(1 << sbii);
                dstMask = (byte)(1 << dbii);

                //Copio il bit
                if ((sourceArray[sbyi] & srcMask) > 0)
                {
                    //Il bit sorgente era 1
                    //Metto a 1 anche il bit destinatario
                    destinationArray[dbyi] = (byte)(destinationArray[dbyi] | dstMask);
                }
                else
                {
                    //Il bit sorgente era 0 
                    //Metto a 0 anche il bit destinatario
                    destinationArray[dbyi] = (byte)(destinationArray[dbyi] & ~dstMask);
                }

                if (bitBigEndian)
                {
                    //Faccio retrocedere gli indici di bit
                    sbii--;
                    dbii--;

                    //Verifico se dopo l'avanzamento non ho cambiato byte
                    if (sbii < 0)
                    {
                        sbyi++;
                        sbii = 7;
                    }

                    if (dbii < 0)
                    {
                        dbyi++;
                        dbii = 7;
                    }
                }
                else
                {
                    //Faccio avanzare gli indici di bit
                    sbii++;
                    dbii++;

                    //Verifico se dopo l'avanzamento non ho cambiato byte
                    if (sbii > 7)
                    {
                        sbyi++;
                        sbii = 0;
                    }

                    if (dbii > 7)
                    {
                        dbyi++;
                        dbii = 0;
                    }
                }
            }
        }

    }
}
