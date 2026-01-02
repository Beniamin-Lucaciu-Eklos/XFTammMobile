using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Actaris
{
    public class ActarisSL7000DeviceModel : DeviceModel
    {
        public ActarisSL7000DeviceModel()
            : base(MdmServiceKind.Electric,
                  TMManufacturer.ACTARIS,
                  DeviceModelKind.ActarisSL7000,
                  TammMobileDeviceKind.GdMEnergy,
                  DeviceModelVersionKind.Undefined,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ACTARIS,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                    {
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.FW_M,
                        TammDeviceFieldModelParam.FW_NM,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.DEMAND_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.LOGGED_MAX_DEMAND,
                        TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_APPARENT_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_APPARENT_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_L1_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_L2_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_L3_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L1_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L2_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L3_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    },
                  new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                        new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_APPARENT_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_APPARENT_ENERGY_TOTALIZER),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L1),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L2),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L3),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L1),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L2),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L3),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP),
                        new UIModelParamInfo(UIModelParam.PHASE_ANGLE_L3L1_L3L2_L2L1_INSTANTANEOUS),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_L3L2_L2L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_L2_L3_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.PHASE_SEQUENCE_ORDER_FROM_PHASE_ANGLE_L3L1_L3L2_L2L1),

                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS_WITH_RANGE),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOADED_RECORDS),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_WITH_RANGE),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),

                        new UIModelParamInfo(UIModelParam.WARNING_CONNECTION_TIMEOUT_ACTARIS_SL7000),

                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GPRS),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_GSM),
                        new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST_ACCESS_SERVER),

                        new UIModelParamInfo(UIModelParam.DEVICE_PASSWORD)
                    },
                  new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_ACTARIS_EE_DLMS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ACTARIS_EE_DLMS,
                        SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ACTARIS_EE_DLMS,
                        SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_ACTARIS_EE_DLMS
                    },
                  new DeviceActivityCode[]
                    {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.CommunicationManagement,
                    },
                  TMSwFeatureCodes.Model_ActarisSL7000_X800,
                  new Calibro[]
                  {
                  },
                  new CcaCiaAssociations[]
                  {
                  },
                  KnownDeviceModels.ManufacturerActaris)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice);

            User0Password = "4142434445464748";

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;
            CommParameters.AfterPublicAssociationDelay = TimeSpan.FromSeconds(30);
            CommParameters.LongOperationResponseTimeout = TimeSpan.FromMinutes(GMEDefaultLongOperationResponseTimeout);

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;

            Description = "ACTARIS SL7000";
        }
    }
}
