using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsItronIsmpStrategyTnv : DlmsItronStrategyTnv
    {
        public DlmsItronIsmpStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsItronIsmpDataManagerTnv();
            //Cambiamenti al protocollo base
            //dlmsProtocolTnv.ItronLastBlockBug = false; //Settaggio flag per ripararsi dal bug del LastBlock nelle comunicazioni a blocchi
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
            MAX_MONTHS_STORED = 3;
            CurrentDevice = ItronDevice.Ismp;
            AssociationReleaseRequest = ReleaseRequestReason.noreason;
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            ForceAskStatusValve = true;
        }

        protected override void DetectItronType()
        {
            //Non c'è bisogno di interrogare il dispositivo, sappiamo già da anagrafica che è un ISMP
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Converter Type identified as 'ISMP'");
        }

        #region Periodiche

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading configuration parameters");
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Skipping procedure for communication error ({executeResult})");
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
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading meter information");
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Skipping procedure for communication error ({executeResult})");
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

        //public bool test(int i)
        //{
        //    //Comandi di test 
        //    object ob;
        //    DataParametersBuilder methodParamList = new DataParametersBuilder();
        //    List<DlmsDataParameter> setParameters = new List<DlmsDataParameter>();
        //    switch (i)
        //    {
        //        case 1:     //Change Mode ACTIVE > MAINTEINANCE              
        //            methodParamList.Clear();
        //            methodParamList.AddLongUnsigned(2);
        //            MethodInvoke(anagrafica.IDTLT, DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, methodParamList.Lista);
        //            break;
        //        case 2:     //Script 2: Change Mode MAINTEINANCE > ACTIVE             
        //            methodParamList.Clear();
        //            methodParamList.AddLongUnsigned(3);
        //            MethodInvoke(anagrafica.IDTLT, DlmsObjectId.ItronFunctionChangeMode, DlmsMethodId.Method1, methodParamList.Lista);
        //            break;
        //        case 3:     //Diagnostiche
        //            AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out ob);
        //            AskValue(DlmsObjectId.Alarmregister, DlmsAttributeId.Attr2, out ob);
        //            AskValue(DlmsObjectId.Diagnostic_longformat, DlmsAttributeId.Attr2, out ob);
        //            break;
        //        case 4:     //Cambio Pb_reference (per vedere il log metrologico)
        //            setParameters.Clear();
        //            setParameters.Add(new DlmsDataParameter(DlmsDataType.NullData,"1"));
        //            SendSetRequest(anagrafica.IDTLT, DlmsObjectId.Pb_reference, DlmsAttributeId.Attr2, setParameters);
        //            break;
        //    }
        //    return true;
        //}
    }
}
