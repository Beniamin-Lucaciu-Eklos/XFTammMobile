using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.General;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Methods.UniTS.Metersit;
using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms
{
    public sealed class DLMSUniTSMetersitDomusNextDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTSMetersitDomusNextDeviceOperationMap> _map = new Lazy<DLMSUniTSMetersitDomusNextDeviceOperationMap>(() => new DLMSUniTSMetersitDomusNextDeviceOperationMap());

        public static DLMSUniTSMetersitDomusNextDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTSMetersitDomusNextDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSNBIoTAttribute.CreateInfo(),
                                                         ApnForMetersitDnGprsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSNBIoTAttribute.CreateInfo(),
                                                         ApnForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_G, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_S, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo(),
                                                         Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BI0_S, Battery0InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BI1_S, Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, AutoConnectCallingWindowForMetersitDnGprsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, AutoConnectCallingWindowForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_G, PM1PushScheduler1ForDLMSUniTSMetersitDn169Attribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOpenedAndClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_S, PM1PushScheduler1ForDLMSUniTSMetersitDn169Attribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute.CreateInfo(),
                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOpenedAndClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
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

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(),
                                                         MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSAttribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NTW_G, LTEMonitoringUniTSQoSAttribute.CreateInfo(),
                                                         LTEMonitoringUniTSEclAttribute.CreateInfo(),
                                                         PP4NetworkStatusUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_A, PM1CommutationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MRF_G, PM1NetworkStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MCO_A, PM1OrphanCommutationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PdrForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PdrForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo(),
                                                         PinForNBIoTUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo(),
                                                         PinForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_G, PLMNForMetersitDnNBIoTAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PLM_S, PLMNForMetersitDnNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         MetrologicalLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo(),
                                                         MetrologicalEventCounterForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, EventLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEC_G, NonMetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogbookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForMetersitDLMSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RLM_A, ResetMetrologicalLogbookForUniTSMethod.CreateInfo(), ResetMetrologicalLogbookForMetersitDLMSNBIoTMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RLE_A, ResetNonMetrologicalLogbookForUniTSMethod.CreateInfo(), ResetNonMetrologicalLogbookForMetersitDLMSNBIoTMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup2UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup3UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup4UniTS12Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAS_G, AutoConnectModeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAS_S, AutoConnectModeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForUniTSAttribute.CreateInfo(),
                                                         DeviceStatusForUniTSMetersitDnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_S, ManualCommunicationParametersForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TCO_A, AutoConnectForUniTSMethod.CreateInfo(),
                                                         ManualCommunicationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVA_G, VEForUniTSAttribute.CreateInfo(),
                                                         VEForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForUniTSAttribute.CreateInfo(),
                                                         VBForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVM_G, VMForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PSH_A, PM1PushSetupForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TAT_G, TamperingAttemptsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VEP_G, ValveEnablePinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.VEP_S, ValveEnablePinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo(),
                                                         ValveOutputStateForMetersitDnGprsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo(),
                                                         ValveOpeningCommandDurationValidityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VCC_G, ValveClosureCauseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEI_G, CurrentTemperatureForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_G, LeakageTestParametersForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_S, LeakageTestParametersForUniTSAttribute.CreateInfo());
        }
    }
}
