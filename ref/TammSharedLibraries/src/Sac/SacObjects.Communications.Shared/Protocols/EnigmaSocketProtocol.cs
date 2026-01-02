using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class EnigmaSocketProtocol : BaseProtocol
    {
        private readonly uint maxPdu = 2048;
        private readonly uint retryTimeout = 70000;
        private readonly uint maxRetries = 1;
        private IStrategyResult sr;
        public IStrategyResult sResult
        {
            get { return sr; }
        }

        EnigmaProtocol sharedEnigmaProtocol;

        public EnigmaSocketProtocol(ISocketDevice socketDev) : base(socketDev)
        {
            protoc = Protocolli.TECNOSYSTEM;
            if (socketDev != null)
            {
                ISocketDeviceWrapper sdw = SacApplication.Current.CreateSocketDeviceWrapper(socketDev.Sock, traficMeter);
                _device = sdw;
                sharedEnigmaProtocol = new EnigmaProtocol(sdw, maxPdu, retryTimeout, maxRetries);
            }
        }


        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone);//Questa per adesso la metto qui

            //In tutti gli altri casi la StrategyResult è creata nella Execute della strategia, ed il campo 
            //communication mode è popolato con il valore che viene da SessionManager. Tuttavia, in questo caso
            //era necessario memorizzare nella strategyResult i dati he vengono letti durante la identification,
            //perciò la strategyResult viene creata qui. Anche il campo  communication mode viene popolato qui, 
            //ma in questo punto non ho il valore passato dal SessionManager. Metti direttamente ilvalore primary
            //che è il valore per tutte le comunicazioni GPRS. 
            sr.CommMode = CommunicationMode.Primary;

            identifData = new IdentifyData(_device.RemoteAddress);

            AskForEnigmaStruct(EnigmaStructID.Anagraphic, sr);

            //Identifico il tipo di apparato (Drone o Next) in base alla parte iniziale del numero di matricola
            if (string.IsNullOrEmpty(sr.CurrentDeviceConfiguration.SerialNumber))
            {
                LoggerManager.Warn("ID {0} - Missing serial number can not identify device");
                return MeterCommunicationResult.KO_UnknownDevice;
            }

            sharedEnigmaProtocol.deviceType = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType;

            //Assegno adesso il valore a sr.CommunicationStartTime così posso calcolare il clockDisplacement
            sr.CommunicationStartTime = DateTime.Now;
            identifData.idtlt = sr.CurrentDeviceConfiguration.SerialNumber;
            sr.IDTLT = sr.CurrentDeviceConfiguration.SerialNumber;

            IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
            if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
            {
                // PDR non presente nel DB
                LoggerManager.Warn($"ID {identifData.idtlt} Can't identify device");
                //return MeterCommunicationResult.KO_UnknownDevice;
            }
            else
            {
                LoggerManager.Debug($"ID {identifData.idtlt} Device identified");
                //if (!string.IsNullOrEmpty(anagrafica.Profiles[0].KEY_MANAGEMENT))
                //{
                //    //Attenzione!!! Quando l'anagrafica conterrà le giuste chiavi per il Drone dovrò aggiornare la 
                //    //chiave dell'EnigmaProtocol con la chiave letta da anagrafica.
                //    sharedEnigmaProtocol.Key = StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT);
                //}
            }

            _device.sHeaderLog = identifData.idtlt;
            return MeterCommunicationResult.OK_OK;
        }

        public static bool GetCostruttoreFromDeviceID(string deviceID, out Costruttore cost)
        {
            if (deviceID.ToUpper().StartsWith("DK") || deviceID.ToUpper().StartsWith("TDK"))
            {
                cost = Costruttore.FIORENTINI_DK;
                return true;
            }
            else if (deviceID.ToUpper().StartsWith("NXT") || deviceID.ToUpper().StartsWith("NEW"))
            {
                cost = Costruttore.FIORENTINI_NEXT;
                return true;
            }
            cost = Costruttore.FIORENTINI_DK;
            return false;
        }

        public override void EndSession(bool waitForAnswer)
        {
            try
            {
                sharedEnigmaProtocol.AskForEndSession();
            }
            catch (Exception)
            {
                LoggerManager.Debug($"ID {_device.sHeaderLog} Error ending session");
            }
            sharedEnigmaProtocol.Dispose();
            _device.CloseComm();
        }


        public override bool AnagraficaDefault(out StrategyRegistryEnhanced anagrafica)
        {
            bool bRetVal = false;
            try
            {
                anagrafica = new StrategyRegistryEnhanced();
                anagrafica.Registry.KPDR = "DEFAULT";
                anagrafica.Registry.IDTLT = sr.CurrentDeviceConfiguration.SerialNumber;
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Creating default device registry");
                //anagrafica.CODUTE = CURRENT_DEVICE_CONNECTED_ANAG.SerialNumber.ToString().ToUpper();

                //Imposto come codute l'indirizzo IP del chiamante come richiesto da Alberto 02/02/2017
                //Il CODUTE in caso di cartolina può non essere univoco
                //In tutti gli altri contesti invece il CODUTE deve essere univoco!
                anagrafica.Registry.IDTLT = RemoteAddress;
                anagrafica.Registry.NFON = RemoteAddress;

                if (sr.CurrentDeviceConfiguration.SerialNumber.ToUpper().StartsWith("DK") || sr.CurrentDeviceConfiguration.SerialNumber.ToUpper().StartsWith("TDK"))
                {
                    anagrafica.Registry.COST = Costruttore.FIORENTINI_DK;
                }
                else if (sr.CurrentDeviceConfiguration.SerialNumber.ToUpper().StartsWith("NXT") || sr.CurrentDeviceConfiguration.SerialNumber.ToUpper().StartsWith("NEW"))
                {
                    anagrafica.Registry.COST = Costruttore.FIORENTINI_NEXT;
                }

                anagrafica.Registry.DISCO = "LIMBO";
                anagrafica.Profile = new ProfileEntry
                {
                    KEY_INSTALLER = "",
                    KEY_MANAGEMENT = "",
                    KEY_GARANTE = ""
                };
                anagrafica.ADDR = "0";
                bRetVal = true;
            }
            catch (Exception ex)
            {
                anagrafica = null;
                bRetVal = false;
                LoggerManager.Error($"Error while creating default device registry\n Exception : {ex.Message}");
            }
            return bRetVal;
        }



        #region Letture e scritture

        public bool AskForEnigmaStruct(EnigmaStructID enigmaStructId, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForEnigmaStruct(enigmaStructId, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading Enigma struct: {enigmaStructId} message: {ex.Message}");
                return false;
            }
        }

        public bool AskForEnigmaObject(EnigmaObject enigmaObject, byte channel, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForEnigmaObject(enigmaObject, channel, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading Enigma object: {enigmaObject} channel: {channel} message: {ex.Message}");
                return false;
            }
        }

        public bool WriteEnigmaObject(EnigmaObject enigmaObject, byte channel, object value, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.WriteEnigmaObject(new EnigmaObjectChannelValueTriple(new EnigmaObjectChannelCouple(enigmaObject, channel), value), sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading Enigma object: {enigmaObject} channel: {channel} value: {value} message: {ex.Message}");
                return false;
            }
        }

        public bool AskForDailyLog(byte requestMode, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForDailyLog(requestMode, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading daily log: request mode: {requestMode} start date: {startDate} end date: {endDate} message: {ex.Message}");
                return false;
            }
        }

        public bool AskForStatLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForStatLog(channel, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading statistic log: channel:: {channel} start date: {startDate} end date: {endDate} message: {ex.Message}");
                return false;
            }
        }

        public bool AskForContLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForContLog(channel, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading continuous log: channel:: {channel} start date: {startDate} end date: {endDate} message: {ex.Message}");
                return false;
            }
        }

        //public bool AskForStatLogSummary(byte channel, DateTime? startDate, DateTime? endDate, StrategyResult sr)
        //{
        //    try
        //    {
        //        sharedEnigmaProtocol.AskForStatLogSummary(channel, startDate, endDate, sr);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error($"ID {sr.IDTLT} Error while reading statistic log summary : channel:: {channel} start date: {startDate} end date: {endDate} message: {ex.Message}");
        //        return false;
        //    }
        //}

        public bool AskForStatLogSummary(EnigmaStructID structId, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForStatLogSummary(structId, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading statistic log summary: structId: {structId} start date: {startDate} end date: {endDate} message: {ex.Message}");
                return false;
            }
        }

        //public bool AskForContLogSummary(byte channel, DateTime? startDate, DateTime? endDate, StrategyResult sr)
        //{
        //    try
        //    {
        //        sharedEnigmaProtocol.AskForContLogSummary(channel, startDate, endDate, sr);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error($"ID {sr.IDTLT} Error while reading continuous log summary: structId: {structId} start date: {startDate} end date: {endDate} message: {ex.Message}");
        //        return false;
        //    }
        //}

        public bool AskForContLogSummary(EnigmaStructID structId, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForContLogSummary(structId, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading continuous log summary: structId: {structId} start date: {startDate} end date: {endDate} message: {ex.Message}");
                return false;
            }
        }


        public bool WriteEnigmaStructure(EnigmaStructure es, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.WriteEnigmaStructure(es, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while writing structure {es.structureID}: message: {ex.Message} ");
                return false;
            }
        }

        public bool ExecEnigmaAction(EnigmaStructure es, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.ExecEnigmaAction(es, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while executing action {es.structureID}: message: {ex.Message} ");
                return false;
            }
        }

        public bool AskForExtendedLog(byte requestMode, byte channel, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.AskForExtendedLog(requestMode, channel, startDate, endDate, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while reading extended logs: request mode: {requestMode}, channel: {channel}, start date (UTC): {startDate},  end date (UTC): {endDate} , message: {ex.Message}");
                return false;
            }
        }

        //public bool AskForExtendedLog(byte requestMode, byte channel, DateTime startDate, DateTime endDate, StrategyResult sr, DateTime missionStart, DateTime missionEnd)
        //{
        //    try
        //    {
        //        sharedEnigmaProtocol.AskForExtendedLog(requestMode, channel, startDate, endDate, sr, missionStart, missionEnd);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //         LoggerManager.Error($"ID {sr.IDTLT} Error while reading extended logs: request mode: {requestMode}, channel: {channel}, start date (UTC): {startDate},  end date (UTC): {endDate} , message: {ex.Message}");
        //        return false;
        //    }
        //}

        public bool ExecUploadFirmwareAction(EnigmaStructure es, IStrategyResult sr)
        {
            try
            {
                sharedEnigmaProtocol.ExecUploadFirmwareAction(es, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error while executing upload firmware action {es.structureID}: message: {ex.Message} ");
                return false;
            }
        }

        #endregion
    }
}
