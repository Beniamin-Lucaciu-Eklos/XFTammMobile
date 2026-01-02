using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketEgiconRxStrategy : CtrV8SocketBaseRxStrategy
    {
        public CtrV8SocketEgiconRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8EgiconDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
        }


        protected override List<CtrObj> GetMeterInformationObjectList(IStrategyResult sr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            //La ALL_PA che ho ricavato dalla identification era formata da tutto bytes a 0. 
            //In pratica il misuratore non manda la ALL_PA nella risposta alla identification percio' devo chiederla qui.
            //Potrei usare il metodo base e poi aggiungere la ALL_PA, ma così rispetto anche l'ordine di inserimento degli oggetti.
            //Anche se non è garantito gli oggetti vengono poi chiesti nello stesso ordine in cui sono inseriti nella lista.
            //La ALL_PA è richiesta per prima.
            ctrObjectList.Add(CtrObj.ALL_PA);
            ctrObjectList.Add(CtrObj.Indirizzo);
            ctrObjectList.Add(CtrObj.BatterieAutonomiaResidua);
            ctrObjectList.Add(CtrObj.GSM1);

            return ctrObjectList;
        }

    }
}
