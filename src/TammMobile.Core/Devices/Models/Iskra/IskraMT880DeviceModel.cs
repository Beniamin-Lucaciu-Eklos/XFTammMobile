using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Iskra
{
    public class IskraMT880DeviceModel : DeviceModel
    {
        public IskraMT880DeviceModel()
            : base(MdmServiceKind.Electric,
                  TMManufacturer.ISKRA,
                  DeviceModelKind.IskraMT880,
                  TammMobileDeviceKind.GdMEnergy,
                  DeviceModelVersionKind.Undefined,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ISKRA,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                    new TammDeviceFieldModelParam[]
                    {
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.FW_M,
                        TammDeviceFieldModelParam.FW_NM,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.APN,
                        TammDeviceFieldModelParam.APN_USN_PWD,
                        TammDeviceFieldModelParam.APN_PWD,
                        TammDeviceFieldModelParam.PIN,
                        TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.DEMAND_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.TOTAL_ACTIVE_ENERGY_IMPORT_SCALER,
                        TammDeviceFieldModelParam.MAX_ACTIVE_ENERGY_IMPORT_SCALER,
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
                        TammDeviceFieldModelParam.CURRENT_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L1_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L2_INSTANTANEOUS,
                        TammDeviceFieldModelParam.CURRENT_L3_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_L1_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_L2_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_L3_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_INSTANTANEOUS,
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
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.PIN),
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
                        new UIModelParamInfo(UIModelParam.PHASE_ANGLE_L3L1_L3L2_L2L1_INSTANTANEOUS),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L1),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L2),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L3),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L1),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L2),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L3),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L2L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_DISPLACEMENT_L3L1_L3L2_L2L1_ANGLE_VALUE),

                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS_WITH_RANGE),
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_WITH_RANGE),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS_WITH_RANGE),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOADED_RECORDS),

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
                        SequenceModelParam.SEQUENCE_INSTALLATION_ISKRA_MT880_EE_DLMS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ISKRA_MT880_EE_DLMS2,
                        SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ISKRA_MT880_EE_DLMS2,
                        SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_ISKRA_MT880_EE_DLMS2
                    },
                    new DeviceActivityCode[]
                    {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.CommunicationManagement,
                    },
                    TMSwFeatureCodes.Model_IskraMT880_X808,
                    new Calibro[]
                    {
                    },
                    new CcaCiaAssociations[]
                    {
                    },
                    KnownDeviceModels.ManufacturerIskra)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecModeEAndDlmsEEMediumAndHighVoltageGmeDevice);

            User0Password = "3132333435363738";

            CommParameters.BaudRates = new uint[] { 19200 };
            CommParameters.BeforeBaudRateSwitchDelay = TimeSpan.FromMilliseconds(250);
            CommParameters.LongOperationResponseTimeout = TimeSpan.FromMinutes(GMEDefaultLongOperationResponseTimeout);
            CommParameters.SkipReleaseAssociation = true;
            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;

            SupportsVersioning = false;
        }
    }
}
