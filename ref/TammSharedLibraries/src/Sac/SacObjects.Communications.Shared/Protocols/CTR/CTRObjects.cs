using System;

namespace SACObjects.Communications.Protocols
{
    // ----- ACK/NACK -----

    public enum CtrAckNackCodes
    {
        ACK = 0x30,         // Ack generico
        NACK = 0x40,        // Nack generico
        ACC_DEN = 0x41,     // Accesso negato (password errata)
        F_NOT_IMPL = 0x42,  // Funzione non implementata
        WR_ERROR = 0x43,    // Scrittura su oggetto/attrib. non supportato
        S_NOT_IMPL = 0x44,  // Struttura dati non implementata
        OVERFLOW = 0x45,    // Troppi dati in risposta ad una query
        DATA_ERR = 0x46,    // Errore in un campo dati del comando ricevuto
        F_NOT_ALL = 0x47,   // Funzione richiesta non ammessa
        O_S_INCOMP = 0x48,  // Struttura e oggetto richiesti non compatibili
        UNAVAIL = 0x49,     // Client momentanemente non disponibile
        WR_FAIL = 0x4A,     // Scrittura fallita (errore di sessione)
        EX_FAIL = 0x4B,     // La funzione Execute richiesta non puo' essere eseguita
        CPA_ERR = 0x4C,     // Codice CPA errato (cifratura errata)
        DWL_FAIL = 0x4D,    // Download non riuscito
        WR_EXPIRED = 0x4E,  // Write rifiutata perche' scaduta
        EX_EXPIRED = 0x4F,  // Execute rifiutata perche' scaduta
        MAINTEN = 0x50      // Write/Exec rifiutata perche' in manutenzione
    }

    public enum CtrSacTermFlag
    {
        UNDEF = 0,          // Non definito
        SAC = 0x01,         // SAC
        TERM = 0x02         // Terminale
    }

    public enum CtrTrPeriod
    {
        UNDEF = 0,          // Non definito
        QUARTO = 1,         // 15 minuti
        ORA = 2,            // 1 ora
        GIORNO = 3,         // 1 giorno
        MESE = 4,           // 1 mese
        ANNO = 5            // 1 anno
    }



    public class SegmItem
    {
        public ushort orderNumber;
        public bool correctlyReceived;
        public byte[] segmData;

        public SegmItem(byte[] segmData, ushort orderNumber)
        {
            correctlyReceived = false;
            if (segmData.Length == 1000 || segmData.Length == 116)
            {
                this.segmData = new byte[segmData.Length];
                Array.Copy(segmData, this.segmData, segmData.Length);
                this.orderNumber = orderNumber;
            }
            else
            {
                throw (new Exception("Lunghezza errata " + segmData.Length + ". Valori possibili: 116 per trama corta e 1000 per trama lunga"));
            }
        }
    }

}
