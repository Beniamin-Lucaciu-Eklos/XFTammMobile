using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitDnNBIoTIecDeviceModel : DeviceModel
    {
        public MetersitDnNBIoTIecDeviceModel() :
            base(MdmServiceKind.Gas,
                TMManufacturer.METERSIT,
                DeviceModelKind.MetersitDomusNextNBIoTIec,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Iec,
                ProtocolVersion.IEC21_METERSIT,
                MdmSecurityKeyKind.Management.EnvelopInArray(),
                CommunicationProfile.NBIoT,
                new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SERIAL_NUMBER,
                    TammDeviceFieldModelParam.SERIAL_NUMBER_METERSIT_GPRSNBIOT,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.FW_NM,
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                    
                    // Valve management
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,

                    // Measures
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.VB_VE_269_METERSIT,

                    // Connection
                    TammDeviceFieldModelParam.APN_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.APN_USN_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.APN_PWD_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.PIN_NBIOT,
                    TammDeviceFieldModelParam.GPRS_PROFILE_METERSIT,
                    TammDeviceFieldModelParam.GPRS_STATUS_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.PLMN,

                    // Communication
                    TammDeviceFieldModelParam.SAC_IP_METERSIT_NBIOT_IEC,
                    TammDeviceFieldModelParam.SAC_PORT_METERSIT_NBIOT_IEC,
                    TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                    TammDeviceFieldModelParam.START_WRITING_PARAMETERS_METERSIT_NBIOT_IEC,

                    // Events
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,

                    TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,

                },
                new UIModelParamInfo[]
                {
                    // General
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.FW_NON_METROLOGICAL),
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Valve management
                    
                    new(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                    new(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                    new(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),

                    // Measures
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),

                    // Connection
                    new(UIModelParam.APN),
                    new(UIModelParam.APN_PWD),
                    new(UIModelParam.APN_USN),
                    new(UIModelParam.PIN),
                    new(UIModelParam.PLMN),

                    // Communication
                    new(UIModelParam.SAC_IP),
                    new(UIModelParam.SAC_PORT),

                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),

                    //warning
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),
                    new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                    new(UIModelParam.IS_EVENT_BUFFER_FULL_UI_IGNORE),
                },
                new SequenceModelParam[]
                {
                    SequenceModelParam.SEQUENCE_IDENTIFICATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_NBIOT_IEC,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC,
                    SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_METERSIT_IEC,
                },
                new DeviceActivityCode[]
                {
                    DeviceActivityCode.ReadDiagnostics,
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.CommunicationTest,
                    DeviceActivityCode.CommunicationManagement,
                    DeviceActivityCode.ValveStateManagement,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.TotalizersReadings,
                },
                TMSwFeatureCodes.Model_MetersitDomusNextNBIoTIec_X045,
                new Calibro[]
                {
                    Calibro.G1_6,
                    Calibro.G2_5,
                    Calibro.G4,
                    Calibro.C250_400,
                    Calibro.G6,
                    Calibro.G10,
                    Calibro.G16,
                    Calibro.G25,
                    Calibro.G40,
                    Calibro.G65,
                    Calibro.G100,
                    Calibro.G160,
                    Calibro.G250,
                    Calibro.G400,
                    Calibro.G650,
                    Calibro.G1000,
                    Calibro.G1600,
                    Calibro.G2500,
                    Calibro.G4000,
                    Calibro.G6500
                },
                KnownDeviceModels.ManufacturerMetersit)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice)
           //.UseEventLogbookMaxEntriesPerRequest(5)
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

            SupportsVersioning = true;

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;
            CommParameters.KeepConnectionOpened = true;
            CommParameters.InterCommandDelay = TimeSpan.FromMilliseconds(500);

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    public class MetersitDnNBIoTIecFWO701WithG6OrSmallerDeviceModel : MetersitDnNBIoTIecDeviceModel
    {
        public MetersitDnNBIoTIecFWO701WithG6OrSmallerDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnNBIoTFWO701WithG6OrSmaller;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.FW_M);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_CONTROL_STATE);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_STATE);

            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_CONTROL));
            _supportedUIParams.Add(new(UIModelParam.VALVE_STATE));
            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_DISCONNECT));
            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_RECONNECT));
            _supportedUIParams.Add(new(UIModelParam.FW_METROLOGICAL));

            _supportedActivityCodes.Add(DeviceActivityCode.ValveManagement);
            ;
        }
    }

    public class MetersitDnNBIoTIecFWO701WithG10OrGraterDeviceModel : MetersitDnNBIoTIecDeviceModel
    {
        public MetersitDnNBIoTIecFWO701WithG10OrGraterDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnNBIoTFWO701WithG10OrGrater;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.Add(TammDeviceFieldModelParam.FW_M);

            _supportedUIParams.Add(new(UIModelParam.FW_METROLOGICAL));
        }
    }

    public class MetersitDnNBIoTIecFWO702OrLatestWithG6OrSmallerDeviceModel : MetersitDnNBIoTIecDeviceModel
    {
        public MetersitDnNBIoTIecFWO702OrLatestWithG6OrSmallerDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnNBIoTFWO702OrLatestWithG6OrSmaller;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_CONTROL_STATE);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_STATE);

            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_CONTROL));
            _supportedUIParams.Add(new(UIModelParam.VALVE_STATE));
            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_DISCONNECT));
            _supportedUIParams.Add(new(UIModelParam.VALVE_REMOTE_RECONNECT));

            _supportedActivityCodes.Add(DeviceActivityCode.ValveManagement);
        }
    }

    public class MetersitDnNBIoTIecFWO702OrLatestWithG10OrGraterDeviceModel : MetersitDnNBIoTIecDeviceModel
    {
        public MetersitDnNBIoTIecFWO702OrLatestWithG10OrGraterDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.MetersitDnNBIoTFWO702OrLatestWithG10OrGrater;

            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

        }
    }
}
