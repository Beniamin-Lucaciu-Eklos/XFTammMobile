using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitDnGprsIecDeviceModel : DeviceModel
    {
        public MetersitDnGprsIecDeviceModel()
            : base(MdmServiceKind.Gas,
                TMManufacturer.METERSIT,
                DeviceModelKind.MetersitDomusNextGprsIec,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Iec,
                ProtocolVersion.IEC21_METERSIT,
                MdmSecurityKeyKind.Management.EnvelopInArray(),
                CommunicationProfile.Gprs,
                new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SERIAL_NUMBER,
                    TammDeviceFieldModelParam.SERIAL_NUMBER_METERSIT_GPRSNBIOT,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.VB_VE_269_METERSIT,
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CLOSING,
                    TammDeviceFieldModelParam.VALVE_OPENING,
                    TammDeviceFieldModelParam.FW_M,
                    TammDeviceFieldModelParam.FW_NM,
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.WAKE_UP1,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN,
                    TammDeviceFieldModelParam.APN_PWD,
                    TammDeviceFieldModelParam.SAC_IP,
                    TammDeviceFieldModelParam.SAC_PORT,
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.GPRS_PROFILE_METERSIT,
                    TammDeviceFieldModelParam.GPRS_STATUS_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,

                    TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,
                },
                new UIModelParamInfo[]
                {
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.VALVE_STATE),
                    new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new(UIModelParam.VALVE_REMOTE_RECONNECT),
                    new(UIModelParam.FW_METROLOGICAL),
                    new(UIModelParam.FW_NON_METROLOGICAL),
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.WAKE_UP1),
                    new(UIModelParam.APN),
                    new(UIModelParam.APN_USN),
                    new(UIModelParam.APN_PWD),
                    new(UIModelParam.SAC_IP),
                    new(UIModelParam.SAC_PORT),
                    new(UIModelParam.SAC_COMM_TEST),
                    new(UIModelParam.PIN),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),
                    new(UIModelParam.IS_EVENT_BUFFER_FULL_UI_IGNORE),

                },
                new SequenceModelParam[]
                {
                    SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_METERSIT_IEC,
                },
                new DeviceActivityCode[]
                {
                    DeviceActivityCode.ReadDiagnostics,
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.CommunicationTest,
                    DeviceActivityCode.CommunicationManagement,
                    DeviceActivityCode.ValveManagement,
                    DeviceActivityCode.ValveStateManagement,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.TotalizersReadings,
                },
                TMSwFeatureCodes.Model_MetersitDomusNextGprsIec_X036,
                new Calibro[]
                {
                    Calibro.G4,
                    Calibro.G6,
                    Calibro.G10,
                    Calibro.G16,
                    Calibro.G25,
                },
                KnownDeviceModels.ManufacturerMetersit)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
            .UseDailyLoadProfileEntriesMaxCount(72)
            .UseWakeUpDurationMinutes(3)

            .UseKeepAlive(
                interval: TimeSpan.FromMilliseconds(7000),
                exclusiveAccessDelay: TimeSpan.FromMilliseconds(2000),
                schedulerMaxExecutionTime: TimeSpan.FromMinutes(15),
                maxFailedJobRetries: 5);

            SupportsVersioning = true;

            User0Password = "0000";
            User0PasswordTypeId = '1';
            UseDefaultSecurityKeysOnly = true;

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;
            CommParameters.KeepConnectionOpened = true;
            CommParameters.InterCommandDelay = TimeSpan.FromMilliseconds(500);

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;

        }
    }

    public class MetersitDnGprsIecFw190OrPreviousDeviceModel : MetersitDnGprsIecDeviceModel
    {
        public MetersitDnGprsIecFw190OrPreviousDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsIecFw190OrPrevious;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
        }
    }

    public class MetersitDnGprsIecFw191_399DeviceModel : MetersitDnGprsIecDeviceModel
    {
        public MetersitDnGprsIecFw191_399DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsIecFw191_399;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.AUTO_DLS);
            _supportedParams.Add(TammDeviceFieldModelParam.TIMEZONE);

            _supportedUIParams.Add(new(UIModelParam.AUTO_DLS));
            _supportedUIParams.Add(new(UIModelParam.TIMEZONE));
        }
    }

    public class MetersitDnGprsIecFw400OrLatestDeviceModel : MetersitDnGprsIecDeviceModel
    {
        public MetersitDnGprsIecFw400OrLatestDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsIecFw400OrLatest;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.AUTO_DLS);
            _supportedParams.Add(TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION);

            _supportedUIParams.Add(new(UIModelParam.AUTO_DLS));
            _supportedUIParams.Add(new(UIModelParam.TIMEZONE));
            _supportedUIParams.Add(new(UIModelParam.ENABLE_SAC_COMMUNICATION));

        }
    }
}
