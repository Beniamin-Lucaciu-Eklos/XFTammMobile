using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Methods.UniTS.Batteries;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using TammMobile.Comm.DLMS.Attributes.UniTSAem.Clock;
using TammMobile.Comm.DLMS.Attributes.UniTSAem.Communication;
using TammMobile.Comm.DLMS.Attributes.UniTSAem.Firmware;
using TammMobile.Comm.DLMS.Attributes.UniTSAem.General;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSUniTSAemEusDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTSAemEusDeviceOperationMap> _map = new Lazy<DLMSUniTSAemEusDeviceOperationMap>(() => new DLMSUniTSAemEusDeviceOperationMap());

        public static DLMSUniTSAemEusDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTSAemEusDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSAemEusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSAemEusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_G, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CHP_S, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo(),
                                                         Battery1InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BTA_G, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BTA_S, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BCR_A, BatteryChangeResetAuthorizationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_G, AwakeningTimeForUnitsAttribute.CreateInfo(),
                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PS1_S, AwakeningTimeForUnitsAttribute.CreateInfo(),
                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, UnixTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DIS_G, RFModuleSecondaryDeviceAddressForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DIS_S, RFModuleSecondaryDeviceAddressForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSD_S, ClockDaylightSavingsDeviationForUniTSAemEusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(),
                                                         MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForUniTSAemEus169Attribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSAemEus169Attribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForUniTSAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForUniTSAemEusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForUniTSAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForUniTSAemEusAttribute.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.COM_G, ModemStateForUniTSAemEusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MAP_G, PM1AffiliationParamsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MAP_S, PM1AffiliationParamsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MAS_A, PM1ActivateAffiliationMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LB1_G, PM1LogbookEntriesInUseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DL1_G, PM1LogbookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_A, PM1CommutationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MRF_G, PM1NetworkStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MCO_A, PM1OrphanCommutationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PdrForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PdrForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         MetrologicalLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, EventLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEC_G, NonMetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogbookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RPL_A, ResetPM1LogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.TCO_S, PM1PushScheduler3ToForceSacCommunicationForUniTSAemEusAttribute.CreateInfo(),
            //                                             PushSetup3RandomisationStartIntervalForUniTSAemEusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PSH_A, PM1PushSetupForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VEP_G, ValveEnablePinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.VEP_S, ValveEnablePinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(),
                                                         ValveOpeningCommandDurationValidityForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VCC_G, ValveClosureCauseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_G, LeakageTestParametersForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LTP_S, LeakageTestParametersForUniTSAttribute.CreateInfo());
        }
    }
}