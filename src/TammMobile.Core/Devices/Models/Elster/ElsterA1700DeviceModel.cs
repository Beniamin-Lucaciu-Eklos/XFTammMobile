using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Elster
{
    public class ElsterA1700DeviceModel : DeviceModel
    {
        public ElsterA1700DeviceModel()
            : base(MdmServiceKind.Electric,
                   TMManufacturer.ELSTER,
                   DeviceModelKind.ElsterA1700,
                   TammMobileDeviceKind.GdMEnergy,
                   DeviceModelVersionKind.Undefined,
                   TammMobileDeviceProtocolKind.Iec,
                   ProtocolVersion.IEC21_ELSTER,
                   MdmSecurityKeyKind.Password.EnvelopInArray(),
                   CommunicationProfile.Gprs,
                    new TammDeviceFieldModelParam[]
                    {
                        TammDeviceFieldModelParam.SERIAL_NUMBER,
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS,
                        TammDeviceFieldModelParam.SCHEME_IDENTIFICATION_ELSTER,
                        TammDeviceFieldModelParam.TRACE_CONFIGURATION_ELSTER,
                        TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY,
                        TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY,
#if DEBUG_TEST_FEATURES
                        TammDeviceFieldModelParam.PEAK_POWER,
#endif
                        TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),

                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
#if DEBUG_TEST_FEATURES
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP),
#endif
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_TRACE_DOWNLOADED_RECORDS),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_WITH_RANGE),
                        //new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),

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
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_IEC,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_IEC,
                        SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ELSTER_EE_IEC,
                        SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ELSTER_EE_IEC,
                        SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_ELSTER_EE_IEC,
                    },
                    new DeviceActivityCode[]
                    {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.CommunicationManagement,
                    },
                    TMSwFeatureCodes.Model_ElsterA1700_X803,
                    new Calibro[]
                    {
                    },
                    new CcaCiaAssociations[]
                    {
                    },
                    KnownDeviceModels.ManufacturerElster)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice);

            CommParameters.BaudRates = new uint[] { 19200 };
            CommParameters.AfterWritingDelay = TimeSpan.FromMilliseconds(125);

            User0Password = KnownDeviceModels.ElsterA1700DefaultPWD;
            User0PasswordTypeId = '2';

            MinimumPasswordLegth = 8;
            MaximumPasswordLegth = 8;
        }
    }
}
