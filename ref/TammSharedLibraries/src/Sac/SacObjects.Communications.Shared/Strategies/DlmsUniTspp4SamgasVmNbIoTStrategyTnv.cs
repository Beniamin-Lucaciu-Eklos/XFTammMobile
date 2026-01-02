using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SamgasVmNbIoTStrategyTnv : DlmsUniTspp4SamgasNbIoTStrategyTnv
    {
        public DlmsUniTspp4SamgasVmNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTspp4SamgasVmDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            IsGetWithListSupported = true;  //In realtà è superfluo perchè nella base il test è stato condizionato dal COST (dovuto alla convivenza di RSE e SSM_ICON)
        }

        protected override void PreSetFirmwareUpdateParameters()
        {
            //Strategia a comune tra FIORENTINI_RSV_NBIOT e FIORENTINI_SSM_NTC_NBIOT

            //Supponiamo che la versione firmware sia stata chiesta in una comunicazione precedente perchè qui siamo nel costruttore
            if ((anagrafica.COST == Costruttore.FIORENTINI_RSV_NBIOT && DeviceFirmwareVersion.IsAtLeast(10, 4)) ||
                (anagrafica.COST == Costruttore.FIORENTINI_SSM_NTC_NBIOT && DeviceFirmwareVersion.IsAtLeast(4, 2)))
            {
                CreateParametersForSupercap();
            }
            else
            {   //Vecchie versioni, nessuna limitazione, pacchetto da 198
                CreateStandardParameters();
            }
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsSamgasxxxNbIoTCommandsFromMdmTnv(this);
            }
        }

        protected override DlmsObjectId GetCFToReadSnapshot()
        {
            return DlmsObjectId.CompactFrame49;
        }

        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vm_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }

        //Non c'è motivo di legare alla versione firmware la richiesta del DBase in quanto sicuramente NBIOT recenti
        protected override bool DBaseReadRequired { get { return true; } }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));  Sui meter di Nedgia il PDR non è programmato e quindi la comunicazione terminerebbe con NOK_WarningPDR
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
            //L'autoconnect esiste solo negli NB-IoT vecchi
            //if (DeviceFirmwareVersion.IsAtMax(10, 3))
            //    EntitiesToRead.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5));

            //Da un controllo su Nedgia si vede che: 
            // FIORENTINI_SSM_NTC_NBIOT VF=0201/0402
            // FIORENTINI_RSV_NBIOT VF=0303/1008
            // Quindi tolgo anche l'autoconnect perchè FIORENTINI_SSM_NTC_NBIOT spedisce le push
        }
    }
}