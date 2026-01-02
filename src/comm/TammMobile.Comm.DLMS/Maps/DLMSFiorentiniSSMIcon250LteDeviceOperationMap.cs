using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Alarms;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.DLMS.Attributes.UniTSFiorentini.Reading.Alarms;
using TammMobile.Comm.DLMS.Attributes.UniTSFiorentini.Valve;
using TammMobile.Comm.DLMS.Methods.UniTSFiorentini.Security;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms
{
    public sealed class DLMSFiorentiniSSMIcon250LteDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSFiorentiniSSMIcon250LteDeviceOperationMap> _map = new Lazy<DLMSFiorentiniSSMIcon250LteDeviceOperationMap>(() => new DLMSFiorentiniSSMIcon250LteDeviceOperationMap());

        public static DLMSFiorentiniSSMIcon250LteDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSFiorentiniSSMIcon250LteDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSNBIoTAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo(),
                                                         Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BI0_S, Battery0InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BI1_S, Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_G, PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler3ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PushSetup1RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup2RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup3RandomisationStartIntervalForUniTS12Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PS1_S, PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PM1PushScheduler3ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute.CreateInfo(),
                                                         PushSetup1RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup2RandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetup3RandomisationStartIntervalForUniTS12Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, UnixTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(),
                                                         MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CMK_A, MGChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CIK_A, IMChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GAS_G, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.GAS_S, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.COM_G, PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.NTW_G, PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PDR_G, PdrForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, PdrForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForNBIoTUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_G, PLMNForNBioTUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PLM_S, PLMNForNBioTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBM_G, MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         MetrologicalLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, NonMetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         NonMetrologicalLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LEC_G, NonMetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLM_R, MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_G, DailyLoadProfileEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLP_R, DailyLoadProfileCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PRI_G, GasPressureForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PRT_G, GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PRT_S, GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FRT_G, FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.AMC_G, AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.AMC_S, AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBA_G, AlarmLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         AlarmLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LAC_G, AlarmCounterForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DAL_R, AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NBM_G, NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.NBM_S, NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PCM_G, ReadingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PCM_S, WritingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RLM_A, ResetMetrologicalLogbookForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RLE_A, ResetNonMetrologicalLogbookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PCN_G, PriorityCatMNBioTConfigurationForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PCN_S, PriorityCatMNBioTConfigurationForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CBS_G, CommunicationBandsSetupForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CBS_S, CommunicationBandsSetupForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.ACD_G, ReadingRemoteCommunicationActivationDateForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_A, ManualCommunicationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVA_G, VEForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVB_G, VBForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PGV_G, ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteGen3Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PGV_S, ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteGen3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TAT_G, TamperingAttemptsThresholdForUnitTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TAT_S, TamperingAttemptsThresholdForUnitTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo(),
                                                         ValveOpeningCommandDurationValidityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VCC_G, ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LTP_G, LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LTP_S, LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPC_G, ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute.CreateInfo(),
                                                         ProverPulseDurationForFiorentiniSSMIcon250LteAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPN_S, ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPD_S, ProverPulseDurationForFiorentiniSSMIcon250LteAttribute.CreateInfo());
        }
    }
}
