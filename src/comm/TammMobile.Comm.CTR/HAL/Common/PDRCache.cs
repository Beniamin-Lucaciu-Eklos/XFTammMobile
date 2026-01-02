using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class PDRCacheFilter
    {
        /// <summary>
        /// Delegato per consentire la rimozione di determinati elementi dalla PDRcache prima che carichino troppo la memoria
        /// Deve essere instanziato prima della prima chiamata alla PDRcache
        /// </summary>
        public static Func<StrategyRegistry, bool> RemoveCondition = null;
    }
    //TODO: il caricamento di una classe statica non è propriamente definito. L'attuale implementazione del C# prevede la chiamata del costruttore statico
    //immediatamente prima della prima chiamata ad uno dei suoi membri ma non è garantito che in futuro resti così
    //si potrebbe ovviare all'incoveniente ricorrendo ad un Singleton che consentirebbe
    //Il Singleton permetterebbe anche di gestirein maniera ottimanle il Refresh (condizionandolo all'avvenuto caricamento in memoria)
    public static class PDRCache
    {
        private static Dictionary<string, StrategyRegistry> AnagraficaByPDR;
        private static Dictionary<string, StrategyRegistry> AnagraficaByNumTel;
        private static Dictionary<string, StrategyRegistry> AnagraficaByIDTLT;      //Simone: preferisco memorizzare l'oggetto StrategyRegistry (puntatore) piuttosto che la stringa PDR  perchè spero di risparmiare memoria
        private static XmlSerializableDictionary<string, string> ftpUsers;

        public static List<StrategyRegistry> StrategyRegistries
        {
            get { return AnagraficaByPDR != null ? AnagraficaByPDR.Values.ToList() : null; }
        }

        // Costruttore statico eseguito alla prima invocazione di un metodo
        // statico della classe
        static PDRCache()
        {
            Rinnova();
        }

        private static void AggiungiAnagrafica(StrategyRegistry anagrafica)
        {
            AnagraficaByPDR.Add(anagrafica.CODUTE, anagrafica);
            AnagraficaByNumTel.Add(anagrafica.NFON, anagrafica);
            if ((anagrafica.COST == Costruttore.WebdynGW) && (!string.IsNullOrEmpty(anagrafica.Profiles[0].KEY_INSTALLER)) && (!string.IsNullOrEmpty(anagrafica.Profiles[0].KEY_MANAGEMENT)))
            {
                //string KEY_INSTALLER = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_INSTALLER), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));
                //string KEY_MANAGEMENT = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));
                //if (!ftpUsers.ContainsKey(KEY_INSTALLER))
                //{
                //    ftpUsers.Add(KEY_INSTALLER, KEY_MANAGEMENT);
                //}
            }
        }

        public static void Rinnova()
        {
            try
            {
                LoggerManager.Debug("Inizio!");

                AnagraficaByPDR = new Dictionary<string, StrategyRegistry>(); // TODO Store.RegistryReader.GetPDRStore();
                if (PDRCacheFilter.RemoveCondition != null)
                    ReleaseCacheUnderCondition(PDRCacheFilter.RemoveCondition);
                AnagraficaByNumTel = new XmlSerializableDictionary<string, StrategyRegistry>();
                AnagraficaByIDTLT = new XmlSerializableDictionary<string, StrategyRegistry>();
                ftpUsers = new XmlSerializableDictionary<string, string>();
                int DevicesWithoutPhoneNumber = 0;
                foreach (KeyValuePair<string, StrategyRegistry> anagrafica in AnagraficaByPDR)
                {
                    if (!string.IsNullOrEmpty(anagrafica.Value.NFON))
                    {
                        //LoggerManager.GetInstance().Write(string.Format("AnagraficaByNumTel: Key={0}", anagrafica.Key), LoggerLevel.Debug, LoggerType.TextFile);
                        //Simone: Inserisco un controllo per evidenziare i numeri di telefono doppi che altrimenti generano eccezione senza apparente motivo
                        try
                        {
                            AnagraficaByNumTel.Add(anagrafica.Value.NFON, anagrafica.Value);
                        }
                        catch (ArgumentException)
                        {
                            LoggerManager.Error("ID: {0}/{1} - Twin phone number", anagrafica.Key, AnagraficaByNumTel[anagrafica.Value.NFON].CODUTE);
                            //Rilanciando l'eccezione ottengo che i dispositivi fino a questo punto sono censiti in anagrafica, gli altri no.
                            //È una situazione strana che è stata difficile da tracciare, forse è meglio CANCELLARE l'intera anagrafica (non funzionando più nulla si alzano tutte le antenne)
                            //Oppure saltare semplicemente il secondo dispositivo e procedere normalmente. Mi pare di capire che questa seconda opzione sia la preferita,
                            //quindi procedo alla rimozione della riga seguente
                            //throw; //Rilancio l'eccezione perchè, in effetti è un errore da evitare!!!!
                        }
                    }
                    else
                    {
                        //PROLISSO! Commento questa riga perché ormai troppi device sono privi di PHONE NUMBER
                        //LoggerManager.Debug("AnagraficaByNumTel: Key={0} - Missing phone number", anagrafica.Key);
                        DevicesWithoutPhoneNumber++;
                    }
                    //Creazione della lista di coppie username e password per gli utenti ftp ammessi (Webdyn)
                    if ((anagrafica.Value.COST == Costruttore.WebdynGW) &&
                        (!string.IsNullOrEmpty(anagrafica.Value.Profiles[0].KEY_INSTALLER)) &&
                        (!string.IsNullOrEmpty(anagrafica.Value.Profiles[0].KEY_MANAGEMENT)))
                    {
                        //LoggerManager.GetInstance().Write(string.Format("username = *{0}*: pwd = *{1}*", AnagraficaByPDR[key].Profiles[0].KeyF.Trim(), AnagraficaByPDR[key].Profiles[0].KEY_MANAGEMENT.Trim()), LoggerLevel.Information, LoggerType.TextFile);
                        //string KEY_INSTALLER = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Value.Profiles[0].KEY_INSTALLER), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.Value.CODUTE.PadRight(16, '0'))));
                        //string KEY_MANAGEMENT = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Value.Profiles[0].KEY_MANAGEMENT), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.Value.CODUTE.PadRight(16, '0'))));
                        //if (!ftpUsers.ContainsKey(KEY_INSTALLER))
                        //{
                        //    ftpUsers.Add(KEY_INSTALLER, KEY_MANAGEMENT);
                        //}
                    }
                }
                LoggerManager.Info("AnagraficaByNumTel: {0} devices are without phone number", DevicesWithoutPhoneNumber);
                //Simone: ripeto l'iterazione duplicando e rallentando un po' per avere due log separati
                foreach (KeyValuePair<string, StrategyRegistry> anagrafica in AnagraficaByPDR)
                {
                    //IDTLT
                    if (!string.IsNullOrEmpty(anagrafica.Value.IDTLT))
                    {
                        //LoggerManager.GetInstance().Write(string.Format("AnagraficaByIDTLT: Key={0}", anagrafica.Key), LoggerLevel.Information, LoggerType.TextFile);
                        //LoggerManager.Debug("AnagraficaByIDTLT: Key={0}, IDTLT={1}", anagrafica.Key, anagrafica.Value.IDTLT);

                        try
                        {
                            AnagraficaByIDTLT.Add(anagrafica.Value.IDTLT, anagrafica.Value);
                        }
                        catch (ArgumentException)
                        {
                            LoggerManager.Warn("ID: {0}/{1} - possible twin IDTLT", anagrafica.Key, AnagraficaByIDTLT[anagrafica.Value.IDTLT].CODUTE);
                            //Rilanciando l'eccezione ottengo che i dispositivi fino a questo punto sono censiti in anagrafica, gli altri no.
                            //È una situazione strana che è stata difficile da tracciare, forse è meglio CANCELLARE l'intera anagrafica (non funzionando più nulla si alzano tutte le antenne)
                            //Oppure saltare semplicemente il secondo dispositivo e procedere normalmente. Mi pare di capire che questa seconda opzione sia la preferita,
                            //quindi procedo alla rimozione della riga seguente
                            //throw; //Rilancio l'eccezione perchè, in effetti è un errore da evitare!!!!
                        }
                    }
                    else
                    {
                        //PROLISSO! Simone: commento il codice seguente del ramo ELSE perché penso che i PDR senza IDTLT siamo molti ... troppi
                        //LoggerManager.GetInstance().Write(string.Format("AnagraficaByIDTLT: Key={0} - Missing IDTLT", anagrafica.Key), LoggerLevel.Information, LoggerType.TextFile);
                    }
                }
                LoggerManager.Debug("Items in AnagraficaByPDR:    {0}", AnagraficaByPDR.Count);
                LoggerManager.Debug("Items in AnagraficaByNumTel: {0}", AnagraficaByNumTel.Count);
                LoggerManager.Debug("Items in AnagraficaByIDTLT:  {0}", AnagraficaByIDTLT.Count);

                //foreach (string key in AnagraficaByPDR.Keys)
                //{                    
                //    LoggerManager.GetInstance().Write(string.Format("{0}: AnagraficaByPDR: Key={1}", LogHelper.CurrentMethodName(), key), LoggerLevel.Information, LoggerType.TextFile);
                //    if (!string.IsNullOrEmpty(AnagraficaByPDR[key].NFON))
                //    {
                //        AnagraficaByNumTel.Add(AnagraficaByPDR[key].NFON, AnagraficaByPDR[key]);
                //    }
                //    else
                //    {
                //        LoggerManager.GetInstance().Write(string.Format("{0}: AnagraficaByPDR: Key={1}: skipped", LogHelper.CurrentMethodName(), key), LoggerLevel.Information, LoggerType.TextFile);
                //    }

                //    //Creazione della lista di coppie username e password per gli utenti ftp ammessi (Webdyn)
                //    if ((AnagraficaByPDR[key].CODEXT == Estensione.Webdyn) && 
                //        (!string.IsNullOrEmpty(AnagraficaByPDR[key].Profiles[0].KeyF)) && 
                //        (!string.IsNullOrEmpty(AnagraficaByPDR[key].Profiles[0].KEY_MANAGEMENT)))
                //    {
                //        //LoggerManager.GetInstance().Write(string.Format("username = *{0}*: pwd = *{1}*", AnagraficaByPDR[key].Profiles[0].KeyF.Trim(), AnagraficaByPDR[key].Profiles[0].KEY_MANAGEMENT.Trim()), LoggerLevel.Information, LoggerType.TextFile);
                //        if (!ftpUsers.ContainsKey(AnagraficaByPDR[key].Profiles[0].KeyF.Trim()))
                //        {
                //            ftpUsers.Add(AnagraficaByPDR[key].Profiles[0].KeyF.Trim(), AnagraficaByPDR[key].Profiles[0].KEY_MANAGEMENT.Trim());
                //        }
                //    }
                //}

#if false       // @@@@@@@@@ TEST: popola i dizionari con alcune anagrafiche ridotte
            
                StrategyRegistry anagr = new StrategyRegistry();

                anagr.CODUTE = "12341234123412";       // misuratore PF
                anagr.NumTel = "+393468757024";
                anagr.Comandi = false;
                anagr.EstensioneProtocollo = Estensione.FIOTEC;
                anagr.CodiceSLA = 0;
                anagr.Utente = 0;
                anagr.Classe = Classe.A;
                anagr.Profiles = new XmlSerializableDictionary<int, ProfileEntry>();
                ProfileEntry pe = new ProfileEntry();
                pe.KEY_MANAGEMENT = "30313233343536373839414243444546";
                pe.KeyF = "000102030405060708090A0B0C0D0E0F";
                pe.KeyT = "30313233343536370000000000000000";
                pe.Passwords = new XmlSerializableDictionary<int, string>();
                pe.Passwords.Add(0, "303030303031");  // passw Amministratore
                pe.Passwords.Add(1, "303030303030");  // passw Utente #1
                pe.Passwords.Add(2, "303030303030");  // passw Utente #2
                pe.Passwords.Add(3, "303030303030");  // passw Utente #3
                pe.Passwords.Add(4, "303030303030");  // passw Utente #4
                pe.Passwords.Add(5, "303030303030");  // passw Utente #5
                pe.Passwords.Add(6, "303030303030");  // passw Utente #6
                pe.Passwords.Add(7, "303030303030");  // passw Utente #7
                pe.Passwords.Add(8, "303030303030");  // passw Utente #8
                pe.Passwords.Add(9, "303030303030");  // passw Utente #9
                anagr.Profiles.Add(0, pe);
                AggiungiAnagrafica(anagr.DeepCopy());

                anagr.EstensioneProtocollo = Estensione.NONE;
                anagr.CODUTE = "efefefefefefef";       // misuratore Concordia
                anagr.NumTel = "+393451505461";          
                AggiungiAnagrafica(anagr.DeepCopy());

                anagr.CODUTE = "0909001876efef";
                anagr.NumTel = "+3955987654";
                AggiungiAnagrafica(anagr.DeepCopy());

                anagr.CODUTE = "03030700220074";
                anagr.NumTel = "+3955222222";
                AggiungiAnagrafica(anagr.DeepCopy());
#endif
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception in PDRCache: {0}", ex, ex.Message);
                throw;
            }
        }

        public static void ReleaseCacheUnderCondition(Func<StrategyRegistry, bool> ReleaseCondition)
        {
            List<StrategyRegistry> lsNotSRT = AnagraficaByPDR.Values.Where(ReleaseCondition).ToList();
            int n = AnagraficaByPDR.Count;
            foreach (StrategyRegistry item in lsNotSRT)
            {
                AnagraficaByPDR.Remove(item.CODUTE);
            }
            LoggerManager.Info("PDRCache: {0} ID removed by condition request", n - AnagraficaByPDR.Count);
        }

        public static string GetDiscoByPDR(string codute)
        {
            if (AnagraficaByPDR.ContainsKey(codute))
                return AnagraficaByPDR[codute].DISCO;
            else
                return null;
        }

        public static string GetPhoneNumberByPDR(string codute)
        {
            if (AnagraficaByPDR.ContainsKey(codute))
                return AnagraficaByPDR[codute].NFON;
            else
                return null;
        }

        public static string GetDownloadStatusByPDR(string codute)
        {
            if (AnagraficaByPDR.ContainsKey(codute))
                return AnagraficaByPDR[codute].DLWFST;
            else
                return null;
        }

        public static bool IsPDRInCache(string codute)
        {
            return AnagraficaByPDR.ContainsKey(codute);
        }

        public static bool GetKeysByPDR(string sCODUTE, int prof, out byte[] KEY_MANAGEMENT, out byte[] KEY_GARANTE, out byte[] passw)
        {
            int ixProf = prof & 0x7;                // @@@@@@@@@@@@@@@@@@@@ define/macro???
            int ixUten = (prof & 0x78) >> 3;        // @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@            
            KEY_MANAGEMENT = KEY_GARANTE = passw = null;
            if (AnagraficaByPDR.ContainsKey(sCODUTE))
            {
                try
                {
                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_MANAGEMENT))
                    //    KEY_MANAGEMENT = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_MANAGEMENT), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));
                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_GARANTE))
                    //    KEY_GARANTE = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_GARANTE), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));
                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].PSW0))
                    //    passw = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByPDR[sCODUTE].Profiles[ixProf].PSW0), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));

                    //MEGLIO NON LOGGARE DELLE CHIAVI IN CHIARO
                    //LoggerManager.GetInstance().Write("KEY_MANAGEMENT:" + StringByteHelper.ByteArrayToString(KEY_MANAGEMENT) + "; KEY_GARANTE:" + StringByteHelper.ByteArrayToString(key), LoggerLevel.Debug, LoggerType.TextFile);
                }
                catch (Exception ex)                   //TODO: Aggiungere controlli se esiste ixProf e ixUten
                {
                    LoggerManager.Error("ID {0} - Eccezione {1}", ex, sCODUTE, ex.Message);
                    return false;
                }
                return true;
            }
            return false;
        }

        public static XmlSerializableDictionary<string, string> getFtpUnamePwdList()
        {
            return ftpUsers;
        }

        public static bool GetPDRCommunicationInfoByNumTel(string numTel, ref Costruttore cost)
        {
            if (AnagraficaByNumTel.ContainsKey(numTel))
            {
                cost = AnagraficaByNumTel[numTel].COST;
                return true;
            }
            return false;
        }

        public static bool GetCommunicationInfoByRadioAddress(string gwRadioAddress, ref Costruttore cost)
        {
            LoggerManager.Debug("gwRadioAddress = {0}", gwRadioAddress);
            if (AnagraficaByPDR.ContainsKey(gwRadioAddress))
            {
                cost = AnagraficaByPDR[gwRadioAddress].COST;
                LoggerManager.Debug("cost = {0}", cost);
                return true;
            }
            return false;
        }

        public static bool GetKeysByNumTel(string numTel, int prof, ref string sCODUTE, ref byte[] KEY_MANAGEMENT, ref byte[] KEY_GARANTE, ref byte[] passw)
        {
            int ixProf = prof & 0x7;                // @@@@@@@@@@@@@@@@@@@@ define/macro???
            int ixUten = (prof & 0x78) >> 3;        // @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
            if (AnagraficaByNumTel.ContainsKey(numTel))
            {
                sCODUTE = AnagraficaByNumTel[numTel].CODUTE;
                try
                {
                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_MANAGEMENT))
                    //    KEY_MANAGEMENT = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByNumTel[numTel].Profiles[ixProf].KEY_MANAGEMENT), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));

                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].KEY_GARANTE))
                    //    KEY_GARANTE = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByNumTel[numTel].Profiles[ixProf].KEY_GARANTE), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));

                    //if (!string.IsNullOrEmpty(AnagraficaByPDR[sCODUTE].Profiles[ixProf].PSW0))
                    //    passw = SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(AnagraficaByNumTel[numTel].Profiles[ixProf].PSW0), Constants.password, null, Encoding.UTF8.GetBytes(sCODUTE.PadRight(16, '0')));
                }
                catch (Exception ex)                   //TODO: Aggiungere controlli se esiste ixProf e ixUten
                {
                    LoggerManager.Error("Exception: {0}", ex, ex.Message);
                    return false;
                }
                return true;
            }
            return false;
        }

        public static bool CopyRegistryByPDR(string codute, out StrategyRegistry anagrafica)
        {
            StrategyRegistry tmp;

            if (AnagraficaByPDR.TryGetValue(codute, out tmp))
            {
                anagrafica = tmp.DeepCopy();
                return true;
            }
            anagrafica = new StrategyRegistry();  //Forse sarebbe meglio ritornare un null ma il codice precedente passava anagrafica per 'ref' anziché per 'out' quindi per mantenere la compatibilità è rimasto un oggetto istanziato
            return false;
        }

        public static bool CopyRegistryByRadioAddress(string gwRadioAddress, ref StrategyRegistry anagrafica)
        {
            StrategyRegistry tmp;

            if (AnagraficaByPDR.TryGetValue(gwRadioAddress, out tmp))
            {
                anagrafica = tmp.DeepCopy();
                return true;
            }
            return false;
        }

        public static bool CopyRegistryByNumTel(string numtel, ref StrategyRegistry anagrafica)
        {
            StrategyRegistry tmp;

            if (AnagraficaByNumTel.TryGetValue(numtel, out tmp))
            {
                anagrafica = tmp.DeepCopy();
                return true;
            }
            return false;
        }

        public static string GetPDRbyIDTLT(string sIDTLT)
        {
            if (string.IsNullOrEmpty(sIDTLT))
                return null;
            if (!AnagraficaByIDTLT.ContainsKey(sIDTLT))
            {
                //Prima di dichiarae il fallimento prevedo una ulteriore ricerca: il NM deduce il LDN dal MAC Address ma potrebbe sbagliare.
                //La decodifica da MAC_ADDRESS a LDN per i GdM domentici UNI/TS lascia libertà per il 4° carattere. Noi abbaimo previsto la 'R' ma a rigore c'è libertà
                //Prevedo quindi la possibilità che il fallimento sia dovto alla errata attribuzione di quel carattere ed effettuo una ricerca un po' più generica
                if (sIDTLT[3] != 'R' || sIDTLT.Length != 16)
                {
                    LoggerManager.Warn("ID {0} - unknown IDTLT", sIDTLT);
                    return null;
                }
                string sHead = sIDTLT.Substring(0, 3);
                string sTail = sIDTLT.Substring(4, 12);
                List<string> Risultati = AnagraficaByIDTLT.Keys.Where(r => r.StartsWith(sHead) && r.EndsWith(sTail) && r.Length == 16).ToList();
                if (Risultati.Count != 1)
                {
                    LoggerManager.Warn("ID {0} - unknown IDTLT", sIDTLT);
                    return null;
                }
                sIDTLT = Risultati[0];
            }
            return AnagraficaByIDTLT[sIDTLT].CODUTE;
        }

        //public static byte[] GetPSW0(StrategyRegistry anagrafica, int ixProf)
        //{
        //    if (anagrafica.Profiles[ixProf] == null || string.IsNullOrEmpty(anagrafica.Profiles[ixProf].PSW0))
        //        throw new NullReferenceException(string.Format("PDR{0}: PSW0 non presente in anagrafica", anagrafica.CODUTE));

        //    return SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[ixProf].PSW0), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0')));
        //}

        //public void Run()
        //{
        //    throw new NotImplementedException();
        //}
    }
}
