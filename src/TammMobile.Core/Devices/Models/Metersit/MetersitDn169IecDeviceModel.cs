using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitDn169IecDeviceModel : DeviceModel
    {
        public MetersitDn169IecDeviceModel() :
           base(MdmServiceKind.Gas,
               TMManufacturer.METERSIT,
               DeviceModelKind.MetersitDomusNext169Iec,
               TammMobileDeviceKind.GdM,
               TammMobileDeviceProtocolKind.Iec,
               ProtocolVersion.IEC21_METERSIT,
               MdmSecurityKeyKind.Management.EnvelopInArray(),
               CommunicationProfile.RF,
               new TammDeviceFieldModelParam[]
               {
                    TammDeviceFieldModelParam.SERIAL_NUMBER,
                    TammDeviceFieldModelParam.SERIAL_NUMBER_METERSIT_MBUS,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.FW_NM,
                    TammDeviceFieldModelParam.FW_M,
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                    
                    // Valve management
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CLOSING,
                    TammDeviceFieldModelParam.VALVE_OPENING,

                    //// Measures
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.VB_VE_269_METERSIT,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,

                    //// Communication
                    TammDeviceFieldModelParam.RADIO_MODULE,
                    TammDeviceFieldModelParam.RF_WAKE_UP1,
                    TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                    TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                    TammDeviceFieldModelParam.RF_AFFILIATION,

                    //// Events
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,

                   TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,
               },
               new UIModelParamInfo[]
               {
                    // General
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.AUTO_DLS),
                    new(UIModelParam.TIMEZONE_FOR_DLS),
                    new(UIModelParam.TIMEZONE),
                    new(UIModelParam.FW_NON_METROLOGICAL),
                    new(UIModelParam.FW_METROLOGICAL),
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Battery
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),

                    // Valve management
                    new(UIModelParam.VALVE_STATE),
                    new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new(UIModelParam.VALVE_REMOTE_RECONNECT),

                    // Measures
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                    // Communication
                    new(UIModelParam.PM1_CHANNEL),
                    new(UIModelParam.WAKE_UP1),
                    new(UIModelParam.WAKE_UP2),
                    new(UIModelParam.WAKE_UP3),
                    new(UIModelParam.WAKE_UP4),
                    new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                    new(UIModelParam.PM1_AFFILIATION_METERSIT),
                    new(UIModelParam.PM1_AFFILIATION_STATUS),
                    new(UIModelParam.PM1_PUSH_METERSIT),
                    new(UIModelParam.RADIO_MODULE),
                    new(UIModelParam.RADIO_MODULE_METERSIT),

                    // Events
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),

                    new(UIModelParam.IS_EVENT_BUFFER_FULL_UI_IGNORE),
               },
               new SequenceModelParam[]
               {
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_169_IEC,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC,
               },
               new DeviceActivityCode[]
               {
                    DeviceActivityCode.ReadDiagnostics,
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.CommunicationManagement,
                    DeviceActivityCode.CommunicationTest,
                    DeviceActivityCode.ValveManagement,
                    DeviceActivityCode.ValveStateManagement,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.PM1Affiliation,
                    DeviceActivityCode.TotalizersReadings,
               },
               TMSwFeatureCodes.Model_MetersitDomusNext169Iec_X037,
               new Calibro[]
               {
                    Calibro.G1_6,
                    Calibro.G2_5,
                    Calibro.G4
               },
               KnownDeviceModels.ManufacturerMetersit)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
           .UseDailyLoadProfileEntriesMaxCount(72)
           .UseWakeUpDurationMinutes(3)
           .UseAfterReadingDelay(TimeSpan.FromMilliseconds(1000))
           .UseKeepAlive(
                interval: TimeSpan.FromMilliseconds(7000),
                exclusiveAccessDelay: TimeSpan.FromMilliseconds(2000),
                schedulerMaxExecutionTime: TimeSpan.FromMinutes(15),
                maxFailedJobRetries: 5);

            User0Password = "0000";
            User0PasswordTypeId = '1';
            UseDefaultSecurityKeysOnly = true;

            SupportsVersioning = false;
            DefaultScaler = 0.001d;
            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;
            CommParameters.KeepConnectionOpened = true;
            CommParameters.InterCommandDelay = TimeSpan.FromMilliseconds(500);

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}
