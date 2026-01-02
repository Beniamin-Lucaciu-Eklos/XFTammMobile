using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Landis
{
    public class LandisGyrZmdIecDeviceModel : DeviceModel
    {
        public LandisGyrZmdIecDeviceModel()
            : base(MdmServiceKind.Electric,
                   TMManufacturer.LANDISGYR,
                   DeviceModelKind.LandisGyrZmdIec,
                   TammMobileDeviceKind.GdMEnergy,
                   DeviceModelVersionKind.Undefined,
                   TammMobileDeviceProtocolKind.Iec,
                   ProtocolVersion.IEC21_LANDISGYR,
                   MdmSecurityKeyKind.Password.EnvelopInArray(),
                   CommunicationProfile.Gprs,
                   new TammDeviceFieldModelParam[]
                   {
                       TammDeviceFieldModelParam.SERIAL_NUMBER,
                       TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                       TammDeviceFieldModelParam.CLOCK_DATE,
                       TammDeviceFieldModelParam.CLOCK_TIME,
                       TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                       TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS,
                       TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS,
                   },
                   new UIModelParamInfo[]
                   {
                       new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY_TOTALIZER),
                        new UIModelParamInfo(UIModelParam.IMPORTED_ACTIVE_PEAK_POWER),
                        new UIModelParamInfo(UIModelParam.EXPORTED_ACTIVE_PEAK_POWER),

                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOADED_RECORDS),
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
                       SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_GME_IEC_READOUT,
                       SequenceModelParam.SEQUENCE_INSTALLATION_GME_IEC,
                       SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_IEC,
                       SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_LANDISGYR_IEC,
                       SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_LANDISGYR_IEC
                   },
                   new DeviceActivityCode[]
                   {
                       DeviceActivityCode.ReadDiagnostics,
                       DeviceActivityCode.Installation,
                       DeviceActivityCode.DataReadings,
                       DeviceActivityCode.CommunicationManagement,
                   },
                   TMSwFeatureCodes.Model_LandisGyrZmdIec_X810,
                   new Calibro[]
                   {
                   },
                   new CcaCiaAssociations[]
                   {
                   },
                   KnownDeviceModels.ManufacturerLandisGyr)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForIecEEMediumAndHighVoltageGmeDevice);

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.BeforeBaudRateSwitchDelay = TimeSpan.FromMilliseconds(250);
            CommParameters.LongOperationResponseTimeout = TimeSpan.FromMinutes(GMEDefaultLongOperationResponseTimeout);

            User0Password = KnownDeviceModels.LandisGyrIecDefaultPassword;
            User0PasswordTypeId = '1';
        }
    }
}
