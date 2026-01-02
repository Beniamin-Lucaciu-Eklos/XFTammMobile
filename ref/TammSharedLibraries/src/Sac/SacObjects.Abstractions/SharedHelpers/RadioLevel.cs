namespace SACObjects.Abstractions.SharedHelpers
{
    public static class RadioLevel
    {
        //Metodi per esportare vari formati in dbm

        /// <summary>
        /// Conversione del segnale GSM derivato da comando AT+CSQ (0..31)
        /// </summary>
        /// <param name="csqResult"></param>
        /// <returns></returns>
        public static int ConvertCSQ(byte csqResult)
        {
            if (csqResult >= 0 && csqResult <= 31)
            {
                return csqResult * 2 - 113;
            }
            return -113;
        }

        /// <summary>
        /// Come da: EN13757-3:2011 §5.11 (1..63)
        /// </summary>
        /// <param name="rssiResult"></param>
        /// <returns></returns>
        public static int ConvertRSSI(byte rssiResult)
        {
            if (rssiResult == 0)
                return 0;
            if (rssiResult > 63)
                return -5;
            return rssiResult * 2 - 130;   //In dbm come da 5.11 di EN13757-3:2011 (a parte i valori estremi)
        }                
    }
}
