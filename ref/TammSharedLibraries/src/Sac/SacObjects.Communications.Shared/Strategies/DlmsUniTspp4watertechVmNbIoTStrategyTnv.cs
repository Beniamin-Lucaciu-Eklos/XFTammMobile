using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTsPp4WatertechVmNbiotStrategyTnv : DlmsUniTsPp4WatertechNbiotStrategyTnv
    {
        public DlmsUniTsPp4WatertechVmNbiotStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUNITSpp4WatertechVmDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vm_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));   Sui meter di Nedgia il PDR non è programmato e quindi la comunicazione terminerebbe con NOK_WarningPDR
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
        }

    }
}
