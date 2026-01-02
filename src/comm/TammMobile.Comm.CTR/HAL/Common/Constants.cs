using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public class Constants
    {
        #region Valori Parametri di configurazione

        public const string emptyValue = "NOCONF";

        public static readonly string chiaveFabbrica = new string('0', 32);
        public static readonly string chiaveEsercizio = new string('0', 16);
        public static readonly string chiaveCrittografia = new string('0', 32);
        public const string passwordProfile = "Password01";

        public const string oraON = "12";
        public const string oraOFF = "24";
        public const string oraDutyCycleON = "1";
        public const string oraDutyCycleOFF = "1";
        public const string DayAttivi = "11111111111111111111111111111111";

        public const string numTelSAC = "DEF";

        public static readonly byte[] password = Encoding.ASCII.GetBytes("helpdeskretiamm!");

        #endregion

        #region Nomi Parametri di configurazione

        public const string chiaveKFParam = "KF";
        public const string chiaveKEParam = "KE";
        public const string chiaveKPParam = "KP";

        public const string oraONParam = "ORAON";
        public const string oraOFFParam = "ORAOFF";
        public const string oraDutyCycleONParam = "ORADON";
        public const string oraDutyCycleOFFParam = "ORADOFF";
        public const string DayAttiviParam = "ODAY";

        public const string FinestraVirtuale = "FINV";
        public const string FinestraModem = "FINM";

        #endregion

        #region Parametri della CFGNEG

        public const string PARAM_GGM = "GGM";          //PDR Mai comunicante
        public const string PARAM_GGT = "GGT";          //Problemi di comunicazione

        #endregion

        public static List<string> tablesWithCODUTE = new List<string> { "CTO", "LET", "EVE", "CFG", "DFA", "PDR", "CMD", "CTQ" };

    }
}
