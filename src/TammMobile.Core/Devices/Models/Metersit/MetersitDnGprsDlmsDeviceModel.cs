using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitDnGprsDlmsDeviceModel : DeviceModel
    {
        public MetersitDnGprsDlmsDeviceModel()
            : base(MdmServiceKind.Gas,
                TMManufacturer.METERSIT,
                DeviceModelKind.MetersitDomusNextGprsDlms,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Dlms,
                ProtocolVersion.DLMS_UNITS_MG_METERSIT,
                MdmSecurityKeyKind.Management.EnvelopInArray(),
                CommunicationProfile.Gprs,
                new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.SERIAL_NUMBER,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.SAC_IP,
                    TammDeviceFieldModelParam.SAC_PORT,
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN_PWD,
                    TammDeviceFieldModelParam.APN_PWD,
                    TammDeviceFieldModelParam.WAKE_UP1,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.FW_M_ASCII,
                    TammDeviceFieldModelParam.FW_NM_ASCII,
                    TammDeviceFieldModelParam.UNITS_STATUS_METERSIT,
                    TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                    TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                    TammDeviceFieldModelParam.VB_TOTALIZER_METERSIT,
                    TammDeviceFieldModelParam.VE_TOTALIZER_METERSIT,
                    TammDeviceFieldModelParam.GAS_HOD,
                    TammDeviceFieldModelParam.VALVE_CLOSING,
                    TammDeviceFieldModelParam.VALVE_OPENING,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                    
                    TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,
                },
                new UIModelParamInfo[]
                {
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.AUTO_DLS),
                    new(UIModelParam.TIMEZONE),
                    new(UIModelParam.GAS_HOD),
                    new(UIModelParam.FW_METROLOGICAL),
                    new(UIModelParam.FW_NON_METROLOGICAL),
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.VALVE_STATE),
                    new(UIModelParam.VALVE_REMOTE_CONTROL),
                    new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new(UIModelParam.VALVE_REMOTE_RECONNECT),
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),
                    new(UIModelParam.SAC_IP),
                    new(UIModelParam.SAC_PORT),
                    new(UIModelParam.SAC_COMM_TEST_METERSIT_GPRS_DLMS),
                    new(UIModelParam.WAKE_UP1),
                    new(UIModelParam.APN),
                    new(UIModelParam.APN_USN),
                    new(UIModelParam.APN_PWD),
                    new(UIModelParam.PIN),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
		            new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
                },
                new SequenceModelParam[]
                {
                    SequenceModelParam.SEQUENCE_IDENTIFICATION,
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_DN_GPRS_NBIOT,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_DN_GPRS,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_METERSIT_DN,
	                SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS,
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
                TMSwFeatureCodes.Model_MetersitDomusNextGprsDlms_X039,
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
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
            .UseMetrologicalLogbookMaxEntriesPerRequest(5)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseMetrologicalLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(5)
            .UseDailyLoadProfileEntriesMaxCount(72)
            .UseDailyLoadProfileMaxEntriesPerRequest(5)
            .UseWakeUpDurationMinutes(3)
            .UseKeepAlive(
                interval: TimeSpan.FromMilliseconds(7000),
                exclusiveAccessDelay: TimeSpan.FromMilliseconds(2000),
                schedulerMaxExecutionTime: TimeSpan.FromMinutes(15),
                maxFailedJobRetries: 5);

            SupportsVersioning = true;

#if DEBUG_TEST_FEATURES
            //KeyC = KnownDeviceModels.MetersitTMTSB030501696345TestKeyC;
            //KeyT = KnownDeviceModels.MetersitTMTSB030501696345TestKeyT;
#endif

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class MetersitDnGprsDlmsFw399OrPreviousDeviceModel : MetersitDnGprsDlmsDeviceModel
    {
        public MetersitDnGprsDlmsFw399OrPreviousDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsDlmsFw399OrPrevious;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_STATE_METERSIT);

        }
    }

    internal class MetersitDnGprsDlmsFw400DeviceModel : MetersitDnGprsDlmsDeviceModel
    {
        public MetersitDnGprsDlmsFw400DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsDlmsFw400;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_STATE_METERSIT);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER_METERSIT_GPRS_DLMS);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS);

            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_METERSIT_DN_GPRS);

            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS));
            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS));
            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS));

        }
    }

    internal class MetersitDnGprsDlmsFw401OrLatestDeviceModel : MetersitDnGprsDlmsDeviceModel
    {
        public MetersitDnGprsDlmsFw401OrLatestDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnGprsDlmsFw401OrLatest;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_STATE);

            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH);
            _supportedParams.Add(TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS);

            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS));
            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS));
            _supportedUIParams.Add(new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS));

        }
    }

}
