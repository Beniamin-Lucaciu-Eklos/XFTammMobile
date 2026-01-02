using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    internal class FiorentiniHMDeviceModel : DeviceModel
    {
        public FiorentiniHMDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniHM,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Ctr,
                  ProtocolVersion.CTR_V8_PF,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                        TammDeviceFieldModelParam.PDR,
                        TammDeviceFieldModelParam.DISCO,
                        TammDeviceFieldModelParam.FW_UPDATE,
                        TammDeviceFieldModelParam.FW,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.TIMEZONE,
                        TammDeviceFieldModelParam.REMAINING_BATTERY,
                        TammDeviceFieldModelParam.BATTERY_CHANGE_FIORENTINI_HM,
                        TammDeviceFieldModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.SAC_IP,
                        TammDeviceFieldModelParam.SAC_PORT,
                        TammDeviceFieldModelParam.SAC_1,
                        TammDeviceFieldModelParam.SAC_2,
                        TammDeviceFieldModelParam.SERIAL_NUMBER_CORRECTOR,
                        TammDeviceFieldModelParam.PIN,
                        TammDeviceFieldModelParam.VB_TOTALIZER,
                        TammDeviceFieldModelParam.VE_TOTALIZER,
                        TammDeviceFieldModelParam.QB_AVERAGE,
                        TammDeviceFieldModelParam.PRESSURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.PRESSURE_AVERAGE,
                        TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.TEMPERATURE_AVERAGE,
                        TammDeviceFieldModelParam.CTR_ALL_PAR,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                        TammDeviceFieldModelParam.SIGILLO_METROLOGICAL_EVENT_RESET_CTR_V8,
                        TammDeviceFieldModelParam.GAS_HOD,
                        TammDeviceFieldModelParam.WAKE_UP1,
                        TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                        TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                        TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.PRESSURE_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.TEMPERATURE_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.UNITS_STATUS,
                        TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                        TammDeviceFieldModelParam.SIGILLO_CHANGE_UNITS_STATUS_CTR_V8,
                        TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                        TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                        TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                        TammDeviceFieldModelParam.APN,

                        //Gestione SIM On Chip
                        TammDeviceFieldModelParam.SIM_ON_CHIP,
                        TammDeviceFieldModelParam.SIM_TEL,
                        TammDeviceFieldModelParam.SIM_TEL2,
                        TammDeviceFieldModelParam.CCID_FIOTEC,
                        TammDeviceFieldModelParam.CCID2_FIOTEC,
                        TammDeviceFieldModelParam.APN_2,
                        TammDeviceFieldModelParam.PIN_2,

                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.DISCO_CTR),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TIMEZONE),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.QB_H),
                        new UIModelParamInfo(UIModelParam.P),
                        new UIModelParamInfo(UIModelParam.P_H),
                        new UIModelParamInfo(UIModelParam.T),
                        new UIModelParamInfo(UIModelParam.T_H),
                        new UIModelParamInfo(UIModelParam.BATTERY_M1_REMAINING_TIME_CTR),
                        new UIModelParamInfo(UIModelParam.BATTERY_M4_REMAINING_TIME_CTR),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_FIORENTINI_HM),
                        new UIModelParamInfo(UIModelParam.BATTERY_M4_CHANGE_CTR),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_CTR),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.TEL),
                        new UIModelParamInfo(UIModelParam.CLIENT1),
                        new UIModelParamInfo(UIModelParam.CLIENT2),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DB_INSTANT),
                        new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOAD_RECORDS),
                        new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOADED_RECORDS),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),

                        //Gestione SIM On Chip
                        new UIModelParamInfo(UIModelParam.SIM_ON_CHIP),
                        new UIModelParamInfo(UIModelParam.SIM_TEL),
                        new UIModelParamInfo(UIModelParam.SIM_ICCID),


                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                        SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_CTR,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_FIORENTINI_HM_CTR,
                    },
                    new DeviceActivityCode[]
{
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.CommunicationManagement,
                        DeviceActivityCode.CommunicationTest,
                        DeviceActivityCode.DataReadings,
                        //DeviceActivityCode.FirmwareUpdate,
                        DeviceActivityCode.DiagnosticsReset,
                        DeviceActivityCode.BatteryChange,
                        DeviceActivityCode.AdvancedSettings,
                    },
                     TMSwFeatureCodes.Model_FiorentiniHm_X015,
                     new Calibro[]
                     {
                         Calibro.G10,
                         Calibro.G16,
                         Calibro.G25,
                     },
                     KnownDeviceModels.ManufacturerFiorentini)
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForCtrFromG6ToG40Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG6ToG40FiorentiniDevice)
            .UseCommunicationTestAfterWritingDelaySecs(40)
            .UseWakeUpDurationMinutes(5);

            KeyC = "30313233343536373839414243444546";
            User0 = "0";
            User0Password = "000001";

            CommParameters.BaudRates = new uint[] { 9600 };

            SupportsVersioning = false;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 2;

        }
    }
}