using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketCplG4RxStrategy : CtrV8SocketCplRxStrategy
    {
        public CtrV8SocketCplG4RxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8CplDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
        }


        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {pdr}: Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.StatoDispositivo);
            }

            ctrObjectList.Add(CtrObj.StatoSigilli);
            ctrObjectList.Add(CtrObj.WakeUp);
            ctrObjectList.Add(CtrObj.RifTelSAC1);
            ctrObjectList.Add(CtrObj.RifTelSAC2);
            ctrObjectList.Add(CtrObj.CfgSpontanee0);
            ctrObjectList.Add(CtrObj.CfgSpontanee1);
            ctrObjectList.Add(CtrObj.CfgSpontanee2);

            //Riferimenti del server
            ctrObjectList.Add(CtrObj.RifTelServer1);
            //ctrObjectList.Add(CTRObj.RifTelServer2);
            //ctrObjectList.Add(CTRObj.RifTelServer3);
            //ctrObjectList.Add(CTRObj.RifTelServer4);
            //Riferimenti del server

            //Stato della valvola
            ctrObjectList.Add(CtrObj.StatoValvola);
            //Stato della valvola

            return ctrObjectList;
        }

        protected override bool CustomExceptionCondition(CtrAckNackCodes AckNackCode)
        {
            //Suppongo di aver già recuperato il CIA dal misuratore nella risposta alla identification
            if (((CtrV8CplDataManager)BaseDataMan).meterInfo == null)
                LoggerManager.Debug($"Missing meterInfo in CPL DataManager. Can't access to meter CIA");
            if ((AckNackCode == CtrAckNackCodes.NACK) && (((CtrV8CplDataManager)BaseDataMan).meterInfo?.CIA == "ECOR4"))
            {
                //Se mi arriva un NACK generico da un ECOR4 non aggiungo la TraceMeasure con valore 0 e validità null.
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: ricevuto NACK generico da ECOR4");
                return true;
            }
            return false;
        }

        //questo comando viene usato per i misuratori di classe AA2 per fornirgli gli strumenti per fare il check del firmware. 
        //Ossia la chiave con cui l'apparato deve fare il test, ed il risultato atteso.
        //Per adesso li metto qui, ma sarebbe bene inserirli nel comando insieme alla identify, alla data di attivazione ed il resto.
        //Altrimenti si potrebbe fare un dizionario con il nome del file e la chiave ed il mac.
        protected override bool UpdateFirmwareDownloadDataStrong(IStrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            bool retVal = base.UpdateFirmwareDownloadDataStrong(sr, firmwareDownloadData);
            if (retVal)
            {
                firmwareDownloadData.Key = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F };
                firmwareDownloadData.MAC = new byte[] { 0x6F, 0xF8, 0x8E, 0x99, 0x71, 0x5B, 0x20, 0x66, 0x65, 0x6F, 0x9D, 0xEE, 0x92, 0x18, 0xC1, 0xD3 };
                //firmwareDownloadData.Durata = new byte[] { 0x00, 0x01 };
            }
            return retVal;
        }
    }
}
