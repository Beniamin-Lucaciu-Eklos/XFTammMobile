using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers.DLMS;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SiconiaVmNbIoTStrategy : DlmsUnitsPP4SiconiaNbiotStrategy
    {
        public DlmsUniTspp4SiconiaVmNbIoTStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            DeviceFirmwareVersion = new SiconiaVmNbiotFirmwareVersion(anagrafica.VF);
            BaseDataMan = new DlmsUniTspp4SiconiaVmNbIoTDataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            HourlyLoadProfiles.IsImplemented = false;
        }

        protected override bool DBaseReadRequired { get { return true; } }

        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vm_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }

        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }

        #endregion

        public override List<DlmsDataParameter> SetDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            //// 5.4E.41.33
            // Per permettere la chiusura della valvola nel passato.
            return BaseDisconnectControl(Operation, ClosingWithSnapshot, ActivationDate, Password, OpenValidityTime);

        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTspp4SiconiaVmNbIoTCommandsFromMdm(this);
            }
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTspp4SiconiaVmNbIoTCommandsFromMdm : UniTsSiconiaNbiotCommandsFromMdm  // Clyde CS
        {
            public UniTspp4SiconiaVmNbIoTCommandsFromMdm(DlmsBaseStrategy strategy) : base(strategy)
            { }

            protected override DataParametersBuilder composePushSchedulerList(DlmsDateTime[] SchedulerExecutionTime)
            {
                // Il siconia ntc vuola una strutura di quantro execution time con octet string 000000 nel caso di non valorizzazione
                DataParametersBuilder parametersList = new DataParametersBuilder();
                parametersList.OpenArray();
                foreach (DlmsDateTime ExecutionTime in SchedulerExecutionTime)
                {
                    parametersList.OpenStructure();
                    parametersList.AddOctetString(ExecutionTime?.AsValueForTimeType ?? new byte[4]);
                    parametersList.AddOctetString(ExecutionTime?.AsValueForDateType ?? new byte[5]);
                    parametersList.CloseStructure();
                }
                parametersList.CloseArray();
                return parametersList;
            }

            protected override void UpdateDays(DlmsDateTime dt)
            {
                if (dt.day == 0xFF && dt.dayofweek == 0xFF)
                {
                    dt.day = 1;
                    dt.dayofweek = 0xD8;
                }
            }

        }

    }
}
