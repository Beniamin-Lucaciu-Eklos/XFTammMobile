using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Landis
{
    public class EmhLZQJDeviceModel : DeviceModel
    {
        public EmhLZQJDeviceModel()
            : base(MdmServiceKind.Electric,
                  TMManufacturer.EMH,
                  DeviceModelKind.EmhLZQJ,
                  TammMobileDeviceKind.GdMEnergy,
                  DeviceModelVersionKind.Undefined,
                  TammMobileDeviceProtocolKind.Iec,
                  ProtocolVersion.IEC21_62056,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                    new TammDeviceFieldModelParam[]
                    {
                        TammDeviceFieldModelParam.SERIAL_NUMBER,
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.CLOCK_DATE,
                        TammDeviceFieldModelParam.CLOCK_TIME,
                        //TammDeviceFieldModelParam.ACTIVE_ENERGY_EXPORT_L1,
                        //TammDeviceFieldModelParam.ACTIVE_ENERGY_EXPORT_L2,
                        //TammDeviceFieldModelParam.ACTIVE_ENERGY_EXPORT_L3,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L1_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L2_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_L3_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        //TammDeviceFieldModelParam.APPARENT_ENERGY_EXPORT_TOT,
                        TammDeviceFieldModelParam.IMPORTED_APPARENT_ENERGY_TOTALIZER,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_CURRENT_L1,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_CURRENT_L2,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_CURRENT_L3,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_POWER_FACTOR_L1,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_POWER_FACTOR_L2,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_POWER_FACTOR_L3,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_POWER_FACTOR,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_VOLTAGE_L1,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_VOLTAGE_L2,
                        //TammDeviceFieldModelParam.INSTANTANEOUS_VOLTAGE_L3,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L1),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L2),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_L3),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L1),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L2),
                        //new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_L3),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        //new UIModelParamInfo(UIModelParam.APPARENT_ENERGY_EXPORT_TOT),
                        new UIModelParamInfo(UIModelParam.IMPORTED_APPARENT_ENERGY_TOTALIZER),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L1),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L2),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_CURRENT_L3),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L1),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L2),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR_L3),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_POWER_FACTOR),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L1),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L2),
                        //new UIModelParamInfo(UIModelParam.INSTANTANEOUS_VOLTAGE_L3),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L2_ANGLE_VALUE),
                        new UIModelParamInfo(UIModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L3_ANGLE_VALUE),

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
                        SequenceModelParam.SEQUENCE_IDENTIFICATION_IEC,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_GME_IEC,
                        SequenceModelParam.SEQUENCE_INSTALLATION_GME_IEC,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_IEC,
                        SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_EHM_IEC62056,
                        SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_EMH_IEC62056
                    },
                    new DeviceActivityCode[]
                    {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.CommunicationManagement,
                    },
                    TMSwFeatureCodes.Model_EmhLZQJ_X804,
                    new Calibro[]
                    {
                    },
                    new CcaCiaAssociations[]
                    {
                    },
                    KnownDeviceModels.ManufacturerEmh)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice);

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.BeforeBaudRateSwitchDelay = TimeSpan.FromMilliseconds(250);
            CommParameters.LongOperationResponseTimeout = TimeSpan.FromMinutes(GMEDefaultLongOperationResponseTimeout);

            User0Password = "22011920";
            User0PasswordTypeId = '1';

            SupportsVersioning = false;
        }
    }
}
