using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Itron_Ismp_Strategy : Dlms_Itron_Strategy
    {
        public Dlms_Itron_Ismp_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_Itron_Ismp_DataManager();
            //Cambiamenti al protocollo base
            _Protocol.ItronLastBlockBug = false; //Settaggio flag per ripararsi dal bug del LastBlock nelle comunicazioni a blocchi
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
            MAX_MONTHS_STORED = 3;
            CurrentDevice = ItronDevice.Ismp;
            AssociationReleaseRequest = DlmsObjectInfo.ReleaseRequestReason.noreason;
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            ForceAskStatusValve = true;
        }

        protected override void DetectItronType()
        {
            //Non c'è bisogno di interrogare il dispositivo, sappiamo già da anagrafica che è un ISMP
            LoggerManager.Info("ID {0} - Converter Type identified as 'ISMP'", anagrafica.IDTLT);
        }

        #region Periodiche

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Reading configuration parameters", anagrafica.IDTLT);
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>()
            {
                (DlmsObjectId.ListeningWindow1, DlmsAttributeId.Attr2),
                (DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2),
                (DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2),
                (DlmsObjectId.ModemFirmwareVersion, DlmsAttributeId.Attr2),
                (DlmsObjectId.Pb_reference, DlmsAttributeId.Attr2),
                (DlmsObjectId.Tb_reference, DlmsAttributeId.Attr2)
            };
            MultipleRequestLoad(Requests, sr);

            CheckAutomaticDST(sr);
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Reading meter information", anagrafica.IDTLT);
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>()
            {
                (DlmsObjectId.Diagnostic_shortformat, DlmsAttributeId.Attr2),
                (DlmsObjectId.CCbatteryremain, DlmsAttributeId.Attr2),
                (DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2)
                };
            MultipleRequestLoad(Requests, sr);
        }

        #endregion

    }
}
