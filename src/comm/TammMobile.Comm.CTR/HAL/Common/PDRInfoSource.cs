using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Specialized;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public enum CallerService
    {
        ReceivingService,
        NetworkManager,
        GPSTrackerService
    }

    public static class PDRInfoSource
    {
        /* */
        public abstract class InfoSource
        {
            #region Anagrafica
            public virtual string GetPDRbyIDTLT(string sIDTLT)
            {
                LoggerManager.Info("Method not available");
                return string.Empty;
            }
            public virtual bool CopyRegistryByPDR(IdentifyData identifyData, out StrategyRegistry anagrafica)
            {
                LoggerManager.Info("Method not available");
                anagrafica = new StrategyRegistry();
                return false;
            }
            #endregion
            #region Commands
            public virtual CommandsContainer GetCommands(string sMisuratoreID)
            {
                LoggerManager.Info("Method not available");
                return null;
            }
            public virtual bool RejectCommand(string id, StrategyCommand[] scArray, bool RunningCommand)
            {
                LoggerManager.Info("Method not available");
                return false;
            }
            public virtual bool KeepCommand(string id, StrategyCommand[] scArray)
            {
                LoggerManager.Info("Method not available");
                return false;
            }
            public virtual bool CommitCommand(string pdr, StrategyCommand[] scArray, bool RunningCommand)
            {
                LoggerManager.Info("Method not available");
                return false;
            }
            #endregion
            #region Firmware
            public virtual byte[] GetFirmware(string FirmwareId)
            {
                LoggerManager.Info("Method not available");
                return null;
            }
            public virtual int GetFirmwareSize(string FirmwareId, out byte[] OptionalData)
            {
                LoggerManager.Info("Method not available");
                OptionalData = null;
                return 0;
            }
            #endregion
        }
        private class InfoSourceForGPSTrackerService : InfoSource
        {
            public InfoSourceForGPSTrackerService()
            {
                LoggerManager.Info("Setting PDR info source to NULL");
            }
        }

        private abstract class InfoSourceForRealData : InfoSource
        {
            #region Gestione chiavi

            protected static void DecodeKeys(StrategyRegistry anagrafica)
            {
                if ((anagrafica == null) || (anagrafica.Profiles == null))
                {
                    return;
                }

                for (int i = 0; i < anagrafica.Profiles.Count(); i++)
                {
                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].KEY_INSTALLER))
                    //    anagrafica.Profiles[i].KEY_INSTALLER = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].KEY_INSTALLER), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].KEY_NETWORK))
                    //    anagrafica.Profiles[i].KEY_NETWORK = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].KEY_NETWORK), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].KEY_MANAGEMENT))
                    //    anagrafica.Profiles[i].KEY_MANAGEMENT = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].KEY_MANAGEMENT), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].KEY_GARANTE))
                    //    anagrafica.Profiles[i].KEY_GARANTE = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].KEY_GARANTE), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    ////if (!string.IsNullOrEmpty(anagrafica.Profiles[i].KEY_BROADCAST))
                    ////    anagrafica.Profiles[i].KEY_BROADCAST = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].KEY_BROADCAST), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].PSW0))
                    //    anagrafica.Profiles[i].PSW0 = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].PSW0), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));

                    //if (!string.IsNullOrEmpty(anagrafica.Profiles[i].PSW1))
                    //    anagrafica.Profiles[i].PSW1 = StringByteHelper.ByteArrayToString(SlimCryptoLibInterface.SimpleDecrypt(StringByteHelper.StringToByteArray(anagrafica.Profiles[i].PSW1), Constants.password, null, Encoding.UTF8.GetBytes(anagrafica.CODUTE.PadRight(16, '0'))));
                }
            }

            #endregion Gestione chiavi
            #region Metodi per la ricerca della anagrafica nel web service

            protected static bool sacServiceControlAnagraficaLookup(IdentifyData identifData, out StrategyRegistry anagrafica)
            {
                bool userFound = false;
                bool keysFound = false;
                sacServiceControlAnagraficaLookup(identifData, out anagrafica, out userFound, out keysFound);
                return userFound && keysFound && (anagrafica != null);
            }
            private static void sacServiceControlAnagraficaLookup(IdentifyData identifData, out StrategyRegistry anagrafica, out bool userFound, out bool keysFound)
            {
                userFound = false;
                keysFound = false;
                //SACServiceControl.ProfileEntry sacProfile = new SACServiceControl.ProfileEntry();
                //try
                //{
                //    using (SACServiceControl.SACServiceControlClient sscClient = new SACServiceControl.SACServiceControlClient())
                //    {
                //        SACServiceControl.Costruttore? cost = (SACServiceControl.Costruttore?)identifData.cost;
                //        SACServiceControl.StrategyRegistry sacAnagrafica = sscClient.GlobalPDRLookup(identifData.idtlt, identifData.meterId, cost, out sacProfile, out userFound, out keysFound);
                //        if (sacAnagrafica == null)
                //        {
                anagrafica = null;
                //        }
                //        else
                //        {
                //            anagrafica = strategyRegistryMemeberCopy(sacAnagrafica, sacProfile);
                //        }
                //    }
                //}
                //catch (Exception e)
                //{
                //    anagrafica = null;
                //    LoggerManager.Error("ID {0} - Exception in searching registry: {1}", identifData.idtlt, e.ToString());
                //}
            }

            public static StrategyRegistry strategyRegistryMemeberCopy(StrategyRegistry sacAnagrafica, ProfileEntry sacProfile)
            {
                StrategyRegistry storeAnagrafica = new StrategyRegistry();
                storeAnagrafica.ADDR = sacAnagrafica.ADDR;
                storeAnagrafica.CAP = sacAnagrafica.CAP;
                storeAnagrafica.CLA = (Classe)sacAnagrafica.CLA;
                storeAnagrafica.CODEVE1 = sacAnagrafica.CODEVE1;
                storeAnagrafica.CODEVE2 = sacAnagrafica.CODEVE2;
                storeAnagrafica.CODEVE3 = sacAnagrafica.CODEVE3;
                storeAnagrafica.CODEVE4 = sacAnagrafica.CODEVE4;
                storeAnagrafica.CODEVE5 = sacAnagrafica.CODEVE5;
                storeAnagrafica.CODSLA = sacAnagrafica.CODSLA;
                storeAnagrafica.CODSLABK = sacAnagrafica.CODSLABK;
                storeAnagrafica.CODUTE = sacAnagrafica.CODUTE;
                storeAnagrafica.COST = (Costruttore)sacAnagrafica.COST;
                storeAnagrafica.DISCO = sacAnagrafica.DISCO;
                storeAnagrafica.DLWFST = sacAnagrafica.DLWFST;
                storeAnagrafica.DST = (DSTValue)sacAnagrafica.DST;
                storeAnagrafica.DTI = sacAnagrafica.DTI;
                storeAnagrafica.DTUPD = sacAnagrafica.DTUPD;
                storeAnagrafica.DTUPP = sacAnagrafica.DTUPP;
                storeAnagrafica.FST = sacAnagrafica.FST;
                storeAnagrafica.IDTLT = sacAnagrafica.IDTLT;
                storeAnagrafica.IIP = sacAnagrafica.IIP;
                storeAnagrafica.MCI = (InboundCommunicationMode)sacAnagrafica.MCI;
                storeAnagrafica.NDAT = sacAnagrafica.NDAT;
                storeAnagrafica.NFON = sacAnagrafica.NFON;
                storeAnagrafica.OUTPOLICY = (OutboundPolicyMode)sacAnagrafica.OUTPOLICY;
                storeAnagrafica.PER = sacAnagrafica.PER;
                profilesCopy(sacAnagrafica, storeAnagrafica, sacProfile);
                storeAnagrafica.PUPD = sacAnagrafica.PUPD;
                storeAnagrafica.PUPP = sacAnagrafica.PUPP;
                storeAnagrafica.RIFSAC = sacAnagrafica.RIFSAC;
                storeAnagrafica.TMZ = sacAnagrafica.TMZ;
                storeAnagrafica.VF = sacAnagrafica.VF;
                storeAnagrafica.WINDOW = new StrategyWindow();
                if (sacAnagrafica.VF != null)
                {
                    strategyWindowMemeberCopy(sacAnagrafica.WINDOW, storeAnagrafica.WINDOW);
                }
                return storeAnagrafica;
            }
            public static void profilesCopy(StrategyRegistry sacAnagrafica, StrategyRegistry storeAnagrafica, ProfileEntry sacProfile)
            {
                storeAnagrafica.Profiles = new XmlSerializableDictionary<int, ProfileEntry>();
                ProfileEntry storeProfile = new ProfileEntry();
                storeProfile.KEY_INSTALLER = sacProfile.KEY_INSTALLER;
                storeProfile.KeyMD = sacProfile.KeyMD;
                storeProfile.KEY_NETWORK = sacProfile.KEY_NETWORK;
                storeProfile.KeyND = sacProfile.KeyND;
                storeProfile.KEY_MANAGEMENT = sacProfile.KEY_MANAGEMENT;
                storeProfile.KeyCD = sacProfile.KeyCD;
                storeProfile.KEY_GARANTE = sacProfile.KEY_GARANTE;
                storeProfile.KeyGD = sacProfile.KeyGD;
                storeProfile.KEY_BROADCAST = sacProfile.KEY_BROADCAST;
                storeProfile.KeySD = sacProfile.KeySD;
                storeProfile.USN0 = sacProfile.USN0;
                storeProfile.PSW0 = sacProfile.PSW0;
                storeProfile.PSW0D = sacProfile.PSW0D;
                storeProfile.USN1 = sacProfile.USN1;
                storeProfile.PSW1 = sacProfile.PSW1;
                storeProfile.PSW1D = sacProfile.PSW1D;
                storeProfile.FCON = sacProfile.FCON;
                storeProfile.FCOFF = sacProfile.FCOFF;

                storeAnagrafica.Profiles.Add(0, storeProfile);
            }
            public static void strategyWindowMemeberCopy(StrategyWindow sacWindow, StrategyWindow storeWindow)
            {
                storeWindow.TimeON = sacWindow.TimeON;
                storeWindow.TimeOFF = sacWindow.TimeOFF;
                storeWindow.HTimeON = sacWindow.HTimeON;
                storeWindow.HTimeOFF = sacWindow.HTimeOFF;
                storeWindow.DON = sacWindow.DON;
                storeWindow.ODAY = sacWindow.ODAY;
            }

            #endregion
        }
        private class InfoSourceForReceivingService : InfoSourceForRealData     //Info recuperate da FileSystem
        {
            //Questo booleano serve per predisporre un InfoSource di default senza forzare le inizializzazioni.
            //Il valore di default rimane per compatibilità con il vecchio: non sono sicuro che tutti gli utilizzatori dell'InfoSource da FileSystem settino in maniera adeguata il CallerService
            private bool Confirmed = false;
            public InfoSourceForReceivingService(bool Confirmed)
            {
                if (Confirmed)
                    Init();
                else
                    LoggerManager.Info("Preloading Info Source system");
            }
            private void Init()
            {
                LoggerManager.Info("Setting Info Source to FS");
                //NameValueCollection section = (NameValueCollection)System.Configuration.ConfigurationManager.GetSection("NetworkManagers");
                //if (section != null)
                //    NetworkManagersDescriptor.Setup(section);
                //else
                //    LoggerManager.Warn("Section <NetworkManagers> not present in the configuration file");
                Confirmed = true;
            }

            #region Anagrafica
            public override string GetPDRbyIDTLT(string sIDTLT)
            {
                if (!Confirmed)
                {
                    Init();
                    LoggerManager.Warn("CallerService not initialized!");
                }
                return PDRCache.GetPDRbyIDTLT(sIDTLT);
            }
            public override bool CopyRegistryByPDR(IdentifyData identifData, out StrategyRegistry anagrafica)
            {
                if (!Confirmed)
                {
                    Init();
                    LoggerManager.Warn("CallerService not initialized!");
                }
                bool done = PDRCache.CopyRegistryByPDR(identifData.meterId, out anagrafica);
                if (!done)
                    done = NetworkManagersDescriptor.GetRegistry(identifData.meterId, out anagrafica);
                if (!done)
                    done = sacServiceControlAnagraficaLookup(identifData, out anagrafica);
                if (done)
                    DecodeKeys(anagrafica);
                return done;
            }
            #endregion
            #region Comandi
            public override CommandsContainer GetCommands(string sMisuratoreID)
            {
                CommandsContainer cc = new CommandsContainer();
                //Store.CommandReader.GetCommands(sMisuratoreID, out cc.News, out cc.Runnings);
                return cc;
            }
            public override bool RejectCommand(string id, StrategyCommand[] scArray, bool RunningCommand)
            {
                return false; // Store.CommandReader.RejectCommand(id, scArray, RunningCommand);
            }
            public override bool KeepCommand(string id, StrategyCommand[] scArray)
            {
                return false; // Store.CommandReader.KeepCommand(id, scArray);
            }
            public override bool CommitCommand(string id, StrategyCommand[] scArray, bool RunningCommand)
            {
                return false; // Store.CommandReader.CommitCommand(id, scArray, RunningCommand);
            }
            #endregion
            #region Firmware
            public override byte[] GetFirmware(string FirmwareId)
            {
                try
                {
                    string sCompletePathName = ConfigurationHelper.GetFirmwareCompletePathName(FirmwareId);
                    return System.IO.File.ReadAllBytes(sCompletePathName);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("EXCEPTION reading firmware file {0}: {1}", ex, FirmwareId, ex.Message);
                    return null;
                }
            }
            public override int GetFirmwareSize(string FirmwareId, out byte[] OptionalData)
            {
                OptionalData = null;
                return (int)(new System.IO.FileInfo(ConfigurationHelper.GetFirmwareCompletePathName(FirmwareId)).Length);
            }
            #endregion
            private static class NetworkManagersDescriptor
            {
                static NetworkManagersDescriptor()
                {
                    NetworkManager = new Dictionary<string, string>();
                }
                public static void Setup(System.Collections.Specialized.NameValueCollection NetworkManagersCollection)
                {
                    NetworkManager.Clear();
                    try
                    {
                        foreach (string key in NetworkManagersCollection.AllKeys)
                        {
                            NetworkManager.Add(key, NetworkManagersCollection[key]);
                        }
                    }
                    catch (Exception)
                    {
                        LoggerManager.Warn("Error reading <NetworkManagers> section in the config file *********************************************************************");
                    }
                }
                public static bool Contains(string IdTlt)
                {
                    return NetworkManager.ContainsKey(IdTlt);
                }

                private static Dictionary<string, string> NetworkManager;
                public static bool GetRegistry(string Id, out StrategyRegistry anagrafica)
                {
                    string config;
                    if (NetworkManager.TryGetValue(Id, out config))
                        anagrafica = BuildAnagraficaFrom(config);
                    else
                        anagrafica = null;
                    return anagrafica != null;
                }
                private static StrategyRegistry BuildAnagraficaFrom(string config)
                {
                    string[] parametro = config.Split(',');
                    StrategyRegistry anagrafica = new StrategyRegistry();
                    //Per ora è sufficiente fornire l'indicazione che permetterà la selezione della strategia corretta
                    anagrafica.COST = (Costruttore)Enum.Parse(typeof(Costruttore), parametro[0]);
                    anagrafica.CODUTE = Globals.NETWORK_MANAGERS_IDENTIFIER; //Nome unico per tutti i Network Managers per semplificare la vita al Writing Service
                    //Altre informazioni possono essere aggiunte in base alle esigenze della strategia che la andrà ad usare ed alla stringa di configurazione
                    return anagrafica;
                }
            }
        }
        private class InfoSourceForNetworkManager : InfoSourceForRealData       //Info recuperate da DataBase
        {
            public InfoSourceForNetworkManager()
            {
                LoggerManager.Info("Setting Info Source to DB");
            }

            #region Anagrafica
            public override string GetPDRbyIDTLT(string sIDTLT)
            {
                //return PdrDB.GetPDRbyIDTLT(sIDTLT);
                return PDRCache.GetPDRbyIDTLT(sIDTLT);
            }

            public override bool CopyRegistryByPDR(IdentifyData identifData, out StrategyRegistry anagrafica)
            {
                //if (PdrDB.CopyRegistryByPDR(identifData.meterId, out anagrafica))
                if (PDRCache.CopyRegistryByPDR(identifData.meterId, out anagrafica))
                    return true;
                if (!sacServiceControlAnagraficaLookup(identifData, out anagrafica))
                    return false;
                DecodeKeys(anagrafica);
                return true;
            }
            #endregion

            #region Comandi
            public override CommandsContainer GetCommands(string sMisuratoreID)
            {
                CommandsContainer cc = new CommandsContainer();
                cc.News = GetCommands(sMisuratoreID, StatoComando.Pendente);
                cc.Runnings = GetCommands(sMisuratoreID, StatoComando.InEsecuzione);
                return cc;
            }

            private List<StrategyCommand> GetCommands(string id, StatoComando tipo)
            {
                List<StrategyCommand> result = new List<StrategyCommand>();
                //List<Comando> elenco = ComandiDB.GetComandi("CODUTE", id, tipo);
                //if (elenco.Any())
                //{
                //    foreach (Comando item in elenco)
                //    {
                //        List<ComandoDetails> Comandi = ComandiDB.GetComandoDetails(item);
                //        foreach (ComandoDetails subitem in Comandi)
                //        {
                //            StrategyCommand sc = new StrategyCommand();
                //            sc.Command = item.TYP == TipoComando.ConfigurazionePDR ? CommandName.SetValue : CommandName.SetValue; //Simone//E per il download del firmware?
                //            sc.Ticket = item.TKT;
                //            sc.DataRichiesta = item.DTC;
                //            sc.Key = subitem.CMDK;
                //            sc.Value = subitem.ARGS;
                //            result.Add(sc);
                //        }
                //    }
                //}
                return result;
            }
            public override bool RejectCommand(string id, StrategyCommand[] scArray, bool unused)
            {
                return UpdateCommand(scArray, StatoComando.Ko);
            }
            public override bool KeepCommand(string id, StrategyCommand[] scArray)
            {
                return UpdateCommand(scArray, StatoComando.InEsecuzione);
            }
            public override bool CommitCommand(string pdr, StrategyCommand[] scArray, bool unused)
            {
                return UpdateCommand(scArray, StatoComando.Ok);
            }
            private bool UpdateCommand(StrategyCommand[] scArray, StatoComando stato)
            {
                bool esito = false;
                foreach (StrategyCommand item in scArray)
                {
                    //esito |= ComandiDB.UpdateStatoComando(item.Ticket, stato);
                }
                return esito;
            }
            #endregion
            #region Firmware
            public override byte[] GetFirmware(string FirmwareId)
            {
                try
                {
                    return null; // TODO ConfigurazioniDB.GetFirmwareDAT(FirmwareId);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("EXCEPTION reading firmware file {0}: {1}", ex, FirmwareId, ex.Message);
                    return null;
                }
            }
            public override int GetFirmwareSize(string FirmwareId, out byte[] OptionalData)
            {
                OptionalData = null;
                return 0;
                // TODO
                //OptionalData = ConfigurazioniDB.GetFirmwareDAT(FirmwareId);
                //return OptionalData.Length;
            }
            #endregion
        }

        public static InfoSource Instance = new InfoSourceForReceivingService(false);    //Per default c'era il FS, lo lascio
        public static CallerService callerService
        {
            get { return cService; }
            set
            {
                if (AlreadySet)
                {
                    if (cService == value)
                    {
                        LoggerManager.Debug("Info Source is already set to {0}", cService);
                        return;
                    }
                    else
                        throw new Exception("Tentativo di modificare un Info Source già settato");
                }
                AlreadySet = true;
                switch (value)
                {
                    case CallerService.ReceivingService:
                        Instance = new InfoSourceForReceivingService(true);
                        break;
                    case CallerService.NetworkManager:
                        Instance = new InfoSourceForNetworkManager();
                        break;
                    case CallerService.GPSTrackerService:
                        Instance = new InfoSourceForGPSTrackerService();
                        break;
                }
                cService = value;
                LoggerManager.Info("Info Source set to {0}", cService);
            }
        }

        //Come valore di default uso quelli del receiving service
        private static CallerService cService = CallerService.ReceivingService;
        private static bool AlreadySet = false; //flag inserito per impedire SET multipli diversi
    }
}
