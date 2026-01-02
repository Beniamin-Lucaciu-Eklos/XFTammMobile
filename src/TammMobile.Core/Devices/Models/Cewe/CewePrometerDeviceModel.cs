//using TammMobile.Core.Activities;
//using Terranova.EIP.Plugin.MDM.Abstractions;
//using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
//using TammMobile.Core.Devices;
//using Terranova.Tamm.Abstractions;
//using TammMobile.Core.Devices;

//namespace TammMobile.Core.Devices.Models.Cewe
//{
//    public class CewePrometerDeviceModel : DeviceModel
//    {
//        public CewePrometerDeviceModel()
//            : base(MdmServiceKind.Electric,
//                  TMManufacturer.CEWE,
//                  DeviceModelKind.CewePrometer,
//                  TammMobileDeviceKind.GdMEnergy,
//                  TammMobileDeviceProtocolKind.Iec,
//                  ProtocolVersion.IEC21_CEWE,
//                  CommunicationProfile.Gprs,
//                    new TammDeviceFieldModelParam[]
//                    {
//                        TammDeviceFieldModelParam.SN,
//                        TammDeviceFieldModelParam.FW_M,
//                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
//                        TammDeviceFieldModelParam.ENERGY,
//                        TammDeviceFieldModelParam.ENERGY_INSTANT_VALUES,
//                        TammDeviceFieldModelParam.MAX_DEMAND_POWER,
//                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
//                        TammDeviceFieldModelParam.EVENT_PROFILE_LOGBOOK,
//                        TammDeviceFieldModelParam.TRACE_ENERGY,
//                        TammDeviceFieldModelParam.TRACE_ENERGY_CAPTURE_PERIOD,
//                        TammDeviceFieldModelParam.HISTORICAL_ENERGY,
//                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
//                    },
//                    new UIModelParamInfo[]
//                    {
//                        new UIModelParamInfo(UIModelParam.SN),
//                        new UIModelParamInfo(UIModelParam.FW_M),
//                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QI),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QII),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QIII),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QIV),
//                        new UIModelParamInfo(UIModelParam.APPARENT_ENERGY_IMPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.APPARENT_ENERGY_EXPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_IMPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_EXPORT_TOT),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_IND),
//                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_CAP),
//                        new UIModelParamInfo(UIModelParam.MAX_DEMAND_ACTIVE_POWER_IMPORT_WITH_TIMESTAMP),
//                        new UIModelParamInfo(UIModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_WITH_TIMESTAMP),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L1),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L2),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L3),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L1),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L2),
//                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L3),
//                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_VALUE),
//                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_VALUE),
//                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_VALUE),
//                        new UIModelParamInfo(UIModelParam.TRACE_PROFILE_DOWNLOAD_GME),
//                        new UIModelParamInfo(UIModelParam.ENERGY_PHASE_ANGLE_L3L1_L3L2_L2L1),
//                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_L2_L3_ANGLE_VALUE),
//                        new UIModelParamInfo(UIModelParam.ENERGY_PHASE_SEQUENCE_ORDER_FROM_PHASE_ANGLE_L3L1_L3L2_L2L1),

//                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST),
//                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GPRS),
//                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GSM),
//                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_ACCESS_SERVER),

//                        new UIModelParamInfo(UIModelParam.DEVICE_PASSWORD)
//                    },
//                    new SequenceModelParam[]
//                    {
//                        SequenceModelParam.SEQUENCE_IDENTIFICATION_IEC,
//                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_GME_IEC,
//                        SequenceModelParam.SEQUENCE_INSTALLATION_GME_IEC,
//                    },
//                    new DeviceActivityCode[]
//                    {
//                        DeviceActivityCode.ReadDiagnostics,
//                        DeviceActivityCode.Installation,
//                        DeviceActivityCode.CommunicationManagement,
//                    },
//                    TMSwFeatureCodes.Model_CewePrometer_X003
//                    new Calibro[]
//                    {
//                    },
//                    KnownDeviceModels.ManufacturerCewe)
//        {
//            SupportsVersioning = true;

//            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice);

//            BaudRate = 9600;
//            KeepConnectionOpened = true;

//            User0Password = "0000";
//            User0PasswordTypeId = '2';

//            VolumeIntegerDigits = 6;
//            VolumeFractionDigits = 3;
//        }
//    }

//    internal class CewePrometerV1DeviceModel : CewePrometerDeviceModel
//    {
//        public CewePrometerV1DeviceModel()
//            : base()
//        {
//            SupportsVersioning = false;
//            VolumeIntegerDigits = 7;
//            VolumeFractionDigits = 2;
//        }
//    }

//    internal class CewePrometerV2AndLatestDeviceModel : CewePrometerDeviceModel
//    {
//        public CewePrometerV2AndLatestDeviceModel()
//            : base()
//        {
//            SupportsVersioning = false;
//            VolumeIntegerDigits = 5;
//            VolumeFractionDigits = 4;
//        }
//    }
//}
