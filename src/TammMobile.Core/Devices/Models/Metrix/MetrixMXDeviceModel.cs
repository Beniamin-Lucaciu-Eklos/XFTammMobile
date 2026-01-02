using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Metrix
{
    public class MetrixMXDeviceModel : DeviceModel
    {
        public MetrixMXDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.METRIX,
                  DeviceModelKind.MetrixMx3000,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Ctr,
                  ProtocolVersion.CTR_V8,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                        TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                        TammDeviceFieldModelParam.PDR,
                        TammDeviceFieldModelParam.FW_UPDATE,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.TIMEZONE,
                        TammDeviceFieldModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.REMAINING_BATTERY,
                        TammDeviceFieldModelParam.APN,
                        TammDeviceFieldModelParam.SERIAL_NUMBER_CORRECTOR,
                        TammDeviceFieldModelParam.PIN,
                        TammDeviceFieldModelParam.QB_INSTANTANEOUS,
                        TammDeviceFieldModelParam.QB_AVERAGE,
                        TammDeviceFieldModelParam.QM_INSTANTANEOUS,
                        TammDeviceFieldModelParam.QM_AVERAGE,
                        TammDeviceFieldModelParam.PRESSURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.PRESSURE_AVERAGE,
                        TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                        TammDeviceFieldModelParam.TEMPERATURE_AVERAGE,
                        TammDeviceFieldModelParam.VB_TOTALIZER,
                        TammDeviceFieldModelParam.VE_TOTALIZER,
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
                        TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST_RESULT_BY_MDM,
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
                        TammDeviceFieldModelParam.SIM_TEL,
                        TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                  },
                  new UIModelParamInfo[]
                  {
                       new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_M2_REMAINING_TIME_CTR),
                       new UIModelParamInfo(UIModelParam.BATTERY_M4_REMAINING_TIME_CTR),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.CROSS_CALL_SERVER),
                       new UIModelParamInfo(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),
                       new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                       new UIModelParamInfo(UIModelParam.FW),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),
                       new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                       new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                       new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                       new UIModelParamInfo(UIModelParam.AUTO_DLS),
                       new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                       new UIModelParamInfo(UIModelParam.GAS_HOD),
                       new UIModelParamInfo(UIModelParam.TRACE_QM_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QM_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_QB_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_P_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOAD_RECORDS),
                       new UIModelParamInfo(UIModelParam.TRACE_T_H_DOWNLOADED_RECORDS),
                       new UIModelParamInfo(UIModelParam.PDR),
                       new UIModelParamInfo(UIModelParam.SN),
                       new UIModelParamInfo(UIModelParam.QB),
                       new UIModelParamInfo(UIModelParam.QB_H),
                       new UIModelParamInfo(UIModelParam.QM),
                       new UIModelParamInfo(UIModelParam.QM_H),
                       new UIModelParamInfo(UIModelParam.P_H),
                       new UIModelParamInfo(UIModelParam.P),
                       new UIModelParamInfo(UIModelParam.T_H),
                       new UIModelParamInfo(UIModelParam.T),
                       new UIModelParamInfo(UIModelParam.TIMEZONE),
                       new UIModelParamInfo(UIModelParam.VB),
                       new UIModelParamInfo(UIModelParam.VM),
                       new UIModelParamInfo(UIModelParam.VE),
                       new UIModelParamInfo(UIModelParam.VME),
                       new UIModelParamInfo(UIModelParam.APN),
                       new UIModelParamInfo(UIModelParam.APN_USN),
                       new UIModelParamInfo(UIModelParam.APN_PWD),
                       new UIModelParamInfo(UIModelParam.SAC_IP),
                       new UIModelParamInfo(UIModelParam.SAC_PORT),
                       new UIModelParamInfo(UIModelParam.TEL),
                       new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                       new UIModelParamInfo(UIModelParam.PIN),
                       new UIModelParamInfo(UIModelParam.WAKE_UP1),
                       new UIModelParamInfo(UIModelParam.VM_S),
                       new UIModelParamInfo(UIModelParam.SIGILLO_HW_SWITCH_PROG_METRIX_MX3000),
                       new UIModelParamInfo(UIModelParam.SIM_TEL),
                       new UIModelParamInfo(UIModelParam.MDM_COMMUNICATION_TEST),
                       new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DB_INSTANT),
                       new UIModelParamInfo(UIModelParam.WARNING_STATUS_NC_DEPENDENT_SEQUENCE_MX3000),

                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                      SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                      SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_CTR,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR,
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
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.VolumesAlignment,
                      DeviceActivityCode.AdvancedSettings,
                  },
                  TMSwFeatureCodes.Model_MetrixMx3000_X046,
                  new Calibro[]
                  {
                      Calibro.G10,
                      Calibro.G16,
                      Calibro.G25,
                  },
                  KnownDeviceModels.ManufacturerMeterItalia)
        {

            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForCtrFromG6ToG40Device)
            .UseMetrologicalLogbookProfileEntriesMaxCount(10000)
            .UseType("03")
            .UseVersion("01")
            .UseAfterWritingDelay(TimeSpan.FromMilliseconds(3000))
            .UseAfterReadingDelay(TimeSpan.FromMilliseconds(200))
            .UseWakeUpDurationMinutes(5);

            KeyC = "F59DB842E6E71F5023CD89775ACACED8";
            User0Password = "801111";
            User0 = "0";

            CommParameters.BaudRates = new uint[] { 9600, 19200, 38400, 28800 };

            SupportsVersioning = true;

            VolumeIntegerDigits = 8;
            VolumeFractionDigits = 4;
        }

        internal class MetrixMX3000DeviceModel : MetrixMXDeviceModel
        {
            public MetrixMX3000DeviceModel()
            {
                SupportsVersioning = false;
                ModelVersion = DeviceModelVersionKind.MetrixMX3000;

                _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

                _supportedParams.Add(TammDeviceFieldModelParam.SAC_2);
                _supportedUIParams.Add(new(UIModelParam.CLIENT2));
            }
        }

        internal class MetrixMX3000SDeviceModel : MetrixMXDeviceModel
        {
            public MetrixMX3000SDeviceModel()
            {
                SupportsVersioning = false;
                ModelVersion = DeviceModelVersionKind.MetrixMX3000S;

                _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

                _supportedParams.Add(TammDeviceFieldModelParam.SAC_1);
                _supportedUIParams.Add(new(UIModelParam.CLIENT1));
            }
        }
    }
}
