using System;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSItronGallusNet.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTSItronGallusNet.General;
using TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.General;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.General;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSTexnopark.Readings.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Readings;
using TammMobile.Comm.Dlms.Methods.UniTS.Batteries;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.DLMS.Attributes.UniTSWaterTech.Readings;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms
{
    public sealed class DLMSUniTS_11_12_DeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTS_11_12_DeviceOperationMap> _map = new Lazy<DLMSUniTS_11_12_DeviceOperationMap>(() => new DLMSUniTS_11_12_DeviceOperationMap());

        public static DLMSUniTS_11_12_DeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTS_11_12_DeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         ApnForUniTSNBIoTAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         ApnForUniTSNBIoTAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_G, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_S, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo(),
                                                         Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTA_G, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BTA_S, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BI0_S, Battery0InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BI1_S, Battery1InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BCR_A, BatteryChangeResetAuthorizationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_G, AwakeningTimeForUnitsAttribute.CreateInfo(),

                                                         PushScheduler1ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler2ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler3ForUniTSAttribute.CreateInfo(),

                                                         PM1PushScheduler1ForDLMSUniTSMeteritalia169ExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSMeteritalia169Attribute.CreateInfo(),

                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute.CreateInfo(),

                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),

                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOpenedAndClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),

                                                         PushSetup1RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup2RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup3RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),

                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo(),
                                                         PM1PushScheduler1NoBillingDateAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_S, AwakeningTimeForUnitsAttribute.CreateInfo(),

                                                         PushScheduler1ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler2ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler3ForUniTSAttribute.CreateInfo(),

                                                         PM1PushScheduler1ForDLMSUniTSMeteritalia169ExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSMeteritalia169Attribute.CreateInfo(),

                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute.CreateInfo(),

                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),

                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOpenedAndClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),

                                                         PushSetup1RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup2RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup3RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),

                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo(),
                                                         PM1PushScheduler1NoBillingDateAttribute.CreateInfo());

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
                                                         NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionForUniTSLandisGyr169Attribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSMeterItaliaAttribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionForUniTSMeterItaliaAttribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionForUniTSWaterTechAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSWaterTechAttribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionForItronGallusNetAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForItronGallusNetAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForUniTSAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForItronGallusNetHAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForItronGallusNetKAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForUniTSAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForItronGallusNetHAttribute.CreateInfo(),
                                                         StartOfConventionalGasDayForItronGallusNetKAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GSM_G, PP3CellInfoForUniTSAttribute.CreateInfo(), PP3CellInfoForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CPT_G, PP3CaptureTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.COM_G, PP3StatusForUniTSAttribute.CreateInfo(),
                                                         PP3StatusForUniTSMeterItaliaAttribute.CreateInfo(),
                                                         PP3StatusForUniTSSamgasRseNBIoTGen2Attribute.CreateInfo(),
                                                         PP3StatusForUniTSFiorentiniNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NTW_G, LTEMonitoringUniTSQoSAttribute.CreateInfo(),
                                                         LTEMonitoringUniTS13QoSAttribute.CreateInfo(),
                                                         LTEMonitoringUniTSEclAttribute.CreateInfo(),
                                                         PP4NetworkStatusUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MAP_G, PM1AffiliationParamsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MAP_S, PM1AffiliationParamsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MAS_A, PM1ActivateAffiliationMethod.CreateInfo(),
                                                         PM1ActivateAffiliationForItronGallusNetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LB1_G, PM1LogbookEntriesInUseForUniTSAttribute.CreateInfo());

            //EX999: verifica esito affiliazione
            //AddModelOpeParams(DeviceOperationKind.MAR_G, PM1LogbookEntriesInUseForUniTSAttribute.CreateInfo(), 
            //                                             DLMSUniTSPM1NetworkStatusDeviceField.createInfo(), 
            //                                             DLMSUniTSPM1LogbookCaptureObjectsDeviceField.createInfo());

            AddModelOpeParams(DeviceOperationKind.DL1_G, PM1LogbookCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DL1_R, PM1LogbookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_A, PM1CommutationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MRF_G, PM1NetworkStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MCO_A, PM1OrphanCommutationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PdrForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PdrForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo(),
                                                         PinForNBIoTUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo(),
                                                         PinForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_G, PLMNForNBioTUniTSAttribute.CreateInfo(),
                                                         PLMNForNBioTUniTS13Attribute.CreateInfo(),
                                                         PLMNForNBioTUniTSSamgasGen2Attribute.CreateInfo(),
                                                         PLMNForNBioTUniTSWatertechAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PLM_S, PLMNForNBioTUniTSAttribute.CreateInfo(),
                                                         PLMNForNBioTUniTS13Attribute.CreateInfo(),
                                                         PLMNForNBioTUniTSSamgasGen2Attribute.CreateInfo(),
                                                         PLMNForNBioTUniTSWatertechAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSFiorentiniNBIoTAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSWatertechNBIoTAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSFiorentiniNBIoTAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSWatertechNBIoTAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         MetrologicalLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, EventLogbookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogbookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LEC_G, NonMetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogbookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForUniTSAttribute.CreateInfo(),
                                                         DailyLoadProfileCaptureObjectsForVbVeAsVmVmeUniTSAttribute.CreateInfo(),
                                                         DailyLoadProfileCaptureObjectsForWaterTechUniTSAttribute.CreateInfo(),
                                                         DailyLoadProfileCaptureObjectsForWaterTechNtcVbVeAsVmVmeUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.HLP_G, HourlyLoadProfileEntriesInUseForRseGsmAttribute.CreateInfo(),
                                                         HourlyLoadProfileEntriesForRseGsmAttribute.CreateInfo(),
                                                         HourlyLoadProfileEntriesInUseForUniTS13Attribute.CreateInfo(),
                                                         HourlyLoadProfileEntriesForUniTS13Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.HLP_R, HourlyLoadProfileCaptureObjectsForRseGsmAttribute.CreateInfo(),
                                                         HourlyLoadProfileCaptureObjectsForUniTS13Attribute.CreateInfo(),
                                                         HourlyLoadProfileCaptureObjectsForMetersitCINBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RPL_A, ResetPM1LogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RLM_A, ResetMetrologicalLogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RLE_A, ResetNonMetrologicalLogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForMeterItaliaGsmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectRepetitionDelayForUniTSAttribute.CreateInfo(),
                                                         AutoConnectRepetitionsForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup2UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup3UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup4UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup2SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup3SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForMeterItaliaGsmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAS_G, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAS_S, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_S, ManualCommunicationParametersForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TCO_A, AutoConnectForUniTSMethod.CreateInfo(),
                                                         ManualCommunicationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVA_G, VEForUniTSAttribute.CreateInfo(),
                                                         VeAsVmeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVM_G, VMForUniTSAttribute.CreateInfo(),
                                                         VbAsVmForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PSH_A, PM1PushSetupForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TAT_G, TamperingAttemptsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VEP_G, ValveEnablePinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.VEP_S, ValveEnablePinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute.CreateInfo(),
                                                         ValveOpeningCommandDurationValidityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VCC_G, ValveClosureCauseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEI_G, CurrentTemperatureForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_G, LeakageTestParametersForUniTSAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSMeterItaliaAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_S, LeakageTestParametersForUniTSAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSMeterItaliaAttribute.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.DBG_G, EventLogbookCaptureObjectsForUniTSAttribute.CreateInfo());
            //AddModelOpeParams(DeviceOperationKind.DBG_A, ImageActivationForUniTSMethod.CreateInfo());

            //AddModelOpeParams(DeviceOperationKind.DGS_A, DLMSUniTSGlobalScriptDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationKind.MCO_A, DLMSUniTSPM1OrfanoCommutationDeviceFieldMethod.createInfo());

            //AddModelOpeParams(DeviceOperationKind.FAT_G, DLMSUniTSImageTransferEnabledDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FAT_S, DLMSUniTSImageTransferEnabledDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FIT_A, DLMSUniTSImageTransferInitiateDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FBT_T, DLMSUniTSImageBlockTransferDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FAI_A, DLMSUniTSImageActivateDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FVI_A, DLMSUniTSImageVerifyDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FST_G, DLMSUniTSImageTransferStatusDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationKind.FAT_P, DLMSUniTSImageTransferEnabledAndInitiatedDeviceField.createInfo());
        }
    }
}
