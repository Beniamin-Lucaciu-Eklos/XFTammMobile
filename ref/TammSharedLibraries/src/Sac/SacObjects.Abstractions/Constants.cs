using System.Collections.Generic;
using System.Text;

namespace SACObjects.Abstractions
{
    public class Constants
    {
        #region Valori Parametri di configurazione

        public const string emptyValue = "NOCONF";

        //public static readonly string chiaveFabbrica = new string('0', 32);
        //public static readonly string chiaveEsercizio = new string('0', 16);
        //public static readonly string chiaveCrittografia = new string('0', 32);
        //public const string passwordProfile = "Password01";

        public const int oraON = 12;
        public const int oraOFF = 24;
        public const int oraDutyCycleON = 1;
        public const int oraDutyCycleOFF = 1;
        public const string DayAttivi = "11111111111111111111111111111111";

        //public const string numTelSAC = "DEF";

        public static readonly byte[] password = Encoding.ASCII.GetBytes("helpdeskretiamm!");

        #endregion

        #region Nomi Parametri di configurazione

        //public const string chiaveKFParam = "KF";
        //public const string chiaveKEParam = "KE";
        //public const string chiaveKPParam = "KP";

        public const string oraONParam = "ORAON";
        public const string oraOFFParam = "ORAOFF";
        public const string oraDutyCycleONParam = "ORADON";
        public const string oraDutyCycleOFFParam = "ORADOFF";
        public const string DayAttiviParam = "ODAY";
        public const string PdrParam = "PDR";

        //public const string FinestraVirtuale = "FINV";
        //public const string FinestraModem = "FINM";

        #endregion

        //public static List<string> tablesWithKPDR = new List<string> { "PDR", "CFG", "PDRINFO", "CMD", "ALLM" }; // "CTO", "LET", "CTQ", "CTV", "EVE", "LOGGER"

        public const string MQTTSERVICE = "MQTTService";  //Essenziale per indicare al SacService di recuperare le info per i comandi (ARGS ...) inm aniera diversa 'dal solito'
    }
}
