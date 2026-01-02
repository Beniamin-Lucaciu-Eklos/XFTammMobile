using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4ZennerStrategy : DlmsUnits12Strategy  // Clyde CS
    {
        public DlmsUnitsPP4ZennerStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 7; // In attesa di risposta da mauro iacoveli
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 7;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTs12CommandsFromMdm(this, true, false, UNITSType.TCP_GPRS);
            }
        }

        protected override DlmsObjectId[] VfObjects => new DlmsObjectId[] { DlmsObjectId.Firmware_version };


        //C'è solo il firmware metrologico
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }
    }
}
