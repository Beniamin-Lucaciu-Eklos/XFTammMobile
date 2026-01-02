using System.Text.RegularExpressions;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class SimDataHelper
    {
        //Espressione regolare per la verifica del numero di telefono secondo le regole del Drone e Next
        //Verifica che inizi per '+' (Come richiesto nel documento di protocollo) 
        //Verifica che sia composta da sole cifre, e che abbia un numero di cifre compreso tra 9 e 13
        //Faccio in modo che il totale dei caratteri (compreso il più) non superi le 14 cifre perchè nella 
        //struttura di configurazione modem (0x77) lo spazio riservato al numerio di telefono è di 14 bytes
        private static Regex telNumRegExp = new Regex("^\\+([0-9]){9,13}$");

        //Espressione regolare per la verifica del numero di telefono che non inizi con '+'
        //Verifica che sia composta da sole cifre, e che abbia un numero di cifre compreso tra 9 e 13
        private static Regex telNumRegExpNoPlus = new Regex("^([0-9]){9,13}$");

        private static Regex pinRegExp = new Regex("^([0-9]){4}$");

        //Per quanto ho potuto capire il codice di roaming è composto da 5 cifre. 
        //Non da 5 bytes come si dice nel protocollo. 
        private static Regex roamingCodeRegExp = new Regex("^([0-9]){5}$");


        public static bool IsAValidTelNumber(string telNum)
        {
            return telNumRegExp.IsMatch(telNum);
        }

        public static bool isAValidTelNumberNoPlus(string telNum)
        {
            return telNumRegExpNoPlus.IsMatch(telNum);
        }

        //Questo è valido per tutti i PIN posso portarlo fuori da EnigmaHelper
        public static bool IsAValidPIN(string pin)
        {
            return pinRegExp.IsMatch(pin);
        }

        //Questo è valido per tutti i PIN posso portarlo fuori da EnigmaHelper
        public static bool IsAValidRoamingCode(string roamingCode)
        {
            return roamingCodeRegExp.IsMatch(roamingCode);
        }

    }
}
