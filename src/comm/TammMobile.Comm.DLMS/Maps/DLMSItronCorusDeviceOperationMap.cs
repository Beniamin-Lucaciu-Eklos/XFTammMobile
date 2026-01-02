using System;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Methods.LLSCP.ItroCorus.General;
using TammMobile.Comm.Dlms.Methods.LLSCP.ItronCorus.General;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms
{
    public sealed class DLMSItronCorusDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSItronCorusDeviceOperationMap> _map = new Lazy<DLMSItronCorusDeviceOperationMap>(() => new DLMSItronCorusDeviceOperationMap());

        public static DLMSItronCorusDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSItronCorusDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PDRForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PDRForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo(), ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo(), ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVM_G, VMForItronCorusAttribute.CreateInfo(),
                                                         VMEForItronCorusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVM_S, VMForItronCorusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.VME_S, VMEForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForItronCorusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForItronCorusAttribute.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForItronCorusAttribute.CreateInfo());
            //Battery1RemainingUseTimeForItronCorusAttribute.CreateInfo()); ;

            AddModelOpeParams(DeviceOperationKind.SAC_G, SacIPForItronLLSCPAttribute.CreateInfo(),
                                                         SacPortForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, SacIPForItronLLSCPAttribute.CreateInfo(),
                                                         SacPortForItronLLSCPAttribute.CreateInfo());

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

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, ApnUsernameForItronLLSCPAttribute.CreateInfo(), ApnPasswordForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, ApnUsernameForItronLLSCPAttribute.CreateInfo(), ApnPasswordForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForItronCorusAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogBookEntriesInUseForItronCorusAttribute.CreateInfo(),
                                                         MetrologicalLogBookProfileEntriesForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, EventLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEC_G, EventCounterForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogBookCaptureObjectsForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RLM_A, ResetMetrologicalLogForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForItronCorusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         DailyLoadProfileProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.HLP_G, HourlyLoadProfileEntriesInUseForItronCorusAttribute.CreateInfo(),
                                                         HourlyLoadProfileEntriesForItronCorusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.HLP_R, HourlyLoadProfileCaptureObjectsForItronCorusAttribute.CreateInfo());

        }
    }
}
