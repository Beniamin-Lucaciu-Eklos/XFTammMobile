using System;
using TammMobile.Comm.Dlms.Attributes.ItronGallus.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Valve;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Batteries;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Batteries;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Valve;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Methods.LLSCP.Itron.Batteries;
using TammMobile.Comm.Dlms.Methods.LLSCP.ItronCommon.General;
using TammMobile.Comm.Dlms.Methods.LLSCP.ItronGallus.General;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSItronGallusSVGR2DeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSItronGallusSVGR2DeviceOperationMap> _map = new Lazy<DLMSItronGallusSVGR2DeviceOperationMap>(() => new DLMSItronGallusSVGR2DeviceOperationMap());

        public static DLMSItronGallusSVGR2DeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSItronGallusSVGR2DeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0RemainingUseTimeForItronRF1sVGAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForItronRF1sVGAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTA_G, BatteryChangeAuthorizationForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BTA_S, BatteryChangeAuthorizationForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BC0_A, Battery0InitializeForItronMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BC1_A, Battery1InitializeForItronMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, AutoConnectCallingWindow1ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow2ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow3ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow4ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow5ForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, AutoConnectCallingWindow1ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow2ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow3ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow4ForItronLLSCPAttribute.CreateInfo(),
                                                         AutoConnectCallingWindow5ForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.COM_G, ModemDiagnosticsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForItronGallusAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForItronRF1sVGAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PDRForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PDRForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, ApnUsernameForItronLLSCPAttribute.CreateInfo(), ApnPasswordForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, ApnUsernameForItronLLSCPAttribute.CreateInfo(), ApnPasswordForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         MetrologicalLogbookProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LBE_G, EventLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogbookProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LEC_G, NonMetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogbookCaptureObjectsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         DailyLoadProfileProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForItronLLSCPMethod.CreateInfo(),
                                                         ResetModemDiagnosticsForItronLLSCPMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RLM_A, ResetMetrologicalLogbookForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RLE_A, ResetNonMetrologicalLogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, SacIPForItronLLSCPAttribute.CreateInfo(), SacPortForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, SacIPForItronLLSCPAttribute.CreateInfo(), SacPortForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNC_A, DeviceStatusForItronGallusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_A, AutoConnectForItronGallusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVA_G, VEForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVForUniTSAttribute.CreateInfo(),
                                                         ValveConfigurationAdditionalSettingsForItronAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVForUniTSAttribute.CreateInfo(),
                                                         ValveConfigurationAdditionalSettingsForItronAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TAT_G, TamperingAttemptsThresholdForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VEP_G, ValveEnablePinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.VEP_S, ValveEnablePinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo(),
                                                         ValveOutputStateForItronRF1sVGAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VCC_G, ValveClosureCauseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_G, LeakageTestParametersForItronGallusAttribute.CreateInfo(),
                                                         LeakageTestParametersForItronRF1sVGAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LTP_S, LeakageTestParametersForItronGallusAttribute.CreateInfo(),
                                                         LeakageTestParametersForItronRF1sVGAttribute.CreateInfo());

        }
    }
}
