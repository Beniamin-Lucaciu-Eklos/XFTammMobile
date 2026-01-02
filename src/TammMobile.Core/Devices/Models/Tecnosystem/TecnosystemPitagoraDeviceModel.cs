using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Elgas
{
    public class TecnosystemPitagoraDeviceModel : DeviceModel
    {
        public TecnosystemPitagoraDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.TECNOSYSTEM,
                  DeviceModelKind.TecnosystemPitagora,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Ctr,
                  ProtocolVersion.CTR_V8_TS,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                        TammDeviceFieldModelParam.PDR,
                        TammDeviceFieldModelParam.FW,
                        TammDeviceFieldModelParam.FW_UPDATE,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.TIMEZONE,
                        TammDeviceFieldModelParam.REMAINING_BATTERY,
                        TammDeviceFieldModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.SAC_1,
                        TammDeviceFieldModelParam.SAC_2,
                        TammDeviceFieldModelParam.APN,
                        TammDeviceFieldModelParam.SERIAL_NUMBER_CORRECTOR,
                        TammDeviceFieldModelParam.SERIAL_NUMBER,
                        TammDeviceFieldModelParam.PIN,//PIN_NULL_IS_0000
                        TammDeviceFieldModelParam.QB_AVERAGE,
                        TammDeviceFieldModelParam.QM_AVERAGE,
                        TammDeviceFieldModelParam.PRESSURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.PRESSURE_AVERAGE,
                        TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.TEMPERATURE_AVERAGE,
                        TammDeviceFieldModelParam.VB_TOTALIZER,
                        TammDeviceFieldModelParam.VM_TOTALIZER,
                        TammDeviceFieldModelParam.VME_TOTALIZER,
                        TammDeviceFieldModelParam.CTR_ALL_PAR,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                        TammDeviceFieldModelParam.GAS_HOD,
                        TammDeviceFieldModelParam.WAKE_UP1,
                        TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                        TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                        TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                        TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.QM_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.PRESSURE_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.TEMPERATURE_TRACE_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.UNITS_STATUS,
                        TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                        TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                        TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                        TammDeviceFieldModelParam.BATTERY_CHANGE,
                        TammDeviceFieldModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA,
                  },
                  new UIModelParamInfo[]
                  {
                       new UIModelParamInfo(UIModelParam.PDR),
                       new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                       new UIModelParamInfo(UIModelParam.TIMEZONE),
                       new UIModelParamInfo(UIModelParam.BATTERY_M1_REMAINING_TIME_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_M4_REMAINING_TIME_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_M1_CHANGE_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_M4_CHANGE_CTR),
                       new UIModelParamInfo(UIModelParam.AUTO_DLS),
                       new UIModelParamInfo(UIModelParam.SAC_IP),
                       new UIModelParamInfo(UIModelParam.SAC_PORT),
                       new UIModelParamInfo(UIModelParam.TEL),
                       new UIModelParamInfo(UIModelParam.CLIENT1),
                       new UIModelParamInfo(UIModelParam.CLIENT2),
                       new UIModelParamInfo(UIModelParam.APN),
                       new UIModelParamInfo(UIModelParam.APN_USN),
                       new UIModelParamInfo(UIModelParam.APN_PWD),
                       new UIModelParamInfo(UIModelParam.SN),
                       new UIModelParamInfo(UIModelParam.PIN),
                       new UIModelParamInfo(UIModelParam.QB_H),
                       new UIModelParamInfo(UIModelParam.QM_H),
                       new UIModelParamInfo(UIModelParam.P),
                       new UIModelParamInfo(UIModelParam.P_H),
                       new UIModelParamInfo(UIModelParam.T),
                       new UIModelParamInfo(UIModelParam.T_H),
                       new UIModelParamInfo(UIModelParam.VB),
                       new UIModelParamInfo(UIModelParam.VM),
                       new UIModelParamInfo(UIModelParam.VME),
                       new UIModelParamInfo(UIModelParam.FW),
                       new UIModelParamInfo(UIModelParam.GAS_HOD),
                       new UIModelParamInfo(UIModelParam.WAKE_UP1),
                       new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                       new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                       new UIModelParamInfo(UIModelParam.TRACE_QM_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QM_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                       new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_CTR),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                       new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                       new UIModelParamInfo(UIModelParam.CROSS_CALL_SERVER),
                       new UIModelParamInfo(UIModelParam.VM_S),
                       new UIModelParamInfo(UIModelParam.VB_S),
                       new UIModelParamInfo(UIModelParam.SIGILLO_HW_SWITCH_PROG_TECNOSYSTEM_PITAGORA),
                       new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DB_INSTANT),
                       new UIModelParamInfo(UIModelParam.SN_CONT),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                      //SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                      SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_CTR,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_CTR,
                      SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_CTR,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DataReadings,
                      //DeviceActivityCauses.FirmwareUpdate,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.VolumesAlignment,
                  },
                  TMSwFeatureCodes.Model_TecnosystemPitagora_X050,
                  new Calibro[]
                  {
                      Calibro.G10,
                      Calibro.G16,
                      Calibro.G25,
                  },
                  KnownDeviceModels.ManufacturerFiorentini)
        {
            // to be checked
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForCtrFromG6ToG40Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG6ToG40FiorentiniDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForTecnosystemPitagoraDevice)
            .UseMetrologicalLogbookProfileEntriesMaxCount(10000)
            .UseType("03")
            .UseVersion("01")
            .UseAfterWritingDelay(TimeSpan.FromMilliseconds(3000))
            .UseAfterReadingDelay(TimeSpan.FromMilliseconds(200))
            .UseWakeUpDurationMinutes(5);

            KeyC = "5445434E4F53595354454D47524F5550";
            User0Password = "000001";
            User0 = "0";

            CommParameters.BaudRates = new uint[] { 9600 };

            SupportsVersioning = false;

            VolumeIntegerDigits = 8;
            VolumeFractionDigits = 1;
        }
    }
}
