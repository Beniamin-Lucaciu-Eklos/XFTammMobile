using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketZennerRxStrategy : CtrV8SocketBaseRxStrategy
    {
        public CtrV8SocketZennerRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8ZennerDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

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

            //Riferimenti del server
            ctrObjectList.Add(CtrObj.RifTelServer1);
            //ctrObjectList.Add(CTRObj.RifTelServer2);
            //ctrObjectList.Add(CTRObj.RifTelServer3);
            //ctrObjectList.Add(CTRObj.RifTelServer4);
            //Riferimenti del server

            return ctrObjectList;

        }

        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            //"BTS24" è il CIA degli ZENNER -- NON gestisce le trace_C giornaliere 
            //"BTF16" è il CIA degli ZENNER modello BK04F/R01 -- gestisce le trace_C giornaliere
            //"BTZ11" è il CIA degli ZENNER modello BK04ZENNER01 -- gestisce le trace_C giornaliere (email 20-06-2018 15:50) 
            //TODO: Quando il numero di Zenner in campo supererà quello degli ex-Alfacentauri potremmo invertire la scelta degli oggetti da chiedere
            //mettendo nella constructorBasedObjectSelection gli oggetti giornalieri e qui il Vb_g e la diagnostica
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CIA)))
            {
                switch (meterInfo.CIA.ToUpper())
                {
                    case "BTF16":
                    case "BTZ11":
                        objectListsToQuery.Remove(CtrObj.Vb_g);
                        objectListsToQuery.Remove(CtrObj.DiagRidStoricaDay);
                        objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vb_g);
                        objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vbe_g);
                        objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.StatoValvola);
                        break;
                    default:
                        break;
                }
            }
        }

        public override bool SetClock(byte[] passw, ClockValue currentDeviceClock)
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Clock update is not done for Zenner devices.");
            return true;
        }
    }
}
