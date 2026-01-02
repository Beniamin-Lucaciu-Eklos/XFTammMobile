using TammMobile.Comm.IEC21.Attributes.Metersit.Clock;
using TammMobile.Comm.IEC21.Attributes.Metersit.Communication;
using TammMobile.Comm.IEC21.Attributes.Metersit.Firmware;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Comm.IEC21.Attributes.Metersit.Valve;
using TammMobile.Comm.IEC21.Methods;
using System;
using TammMobile.Core.Activities;
using TammMobile.Comm.IEC21.Attributes.Metersit.Readings;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21MetersitDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21MetersitDeviceOperationMap> _map = new Lazy<IEC21MetersitDeviceOperationMap>(() => new IEC21MetersitDeviceOperationMap());

        public static IEC21MetersitDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21MetersitDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.APM_G, IEC21MetersitStartWritingProcedureAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PNG_G, IEC21MetersitKeepAliveAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, IEC21MetersitSRNAttribute.CreateInfo(),
                                                         IEC21MetersitMbusSRNAttribute.CreateInfo(),
                                                         IEC21MetersitGprsNBIoTSRNAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.PDR_G, IEC21MetersitPDRAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PDR_S, IEC21MetersitPDRAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, IEC21MetersitDeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CST_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SNC_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCN_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, IEC21MetersitFirmwareMetrologicalVersionAttribute.CreateInfo(),
                                                         IEC21MetersitFirmwareNonMetrologicalVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, IEC21MetersitCurrentDiagnosticsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, IEC21MetersitResetCurrentDiagnosticsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, IEC21MetersitClockAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_S, IEC21MetersitClockAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, IEC21MetersitClockDaylightSavingsEnabledAttribute.CreateInfo(),
                                                         IEC21MetersitClockDaylightSavingsBeginAttribute.CreateInfo(),
                                                         IEC21MetersitClockDaylightSavingsEndAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_S, IEC21MetersitClockDaylightSavingsEnabledAttribute.CreateInfo(),
                                                         IEC21MetersitClockDaylightSavingsBeginAttribute.CreateInfo(),
                                                         IEC21MetersitClockDaylightSavingsEndAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TVA_G, IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TVB_G, IEC21MetersitCurrentIndexOfConvertedVolumeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CVL_G, IEC21MetersitValveControlStateAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SVL_G, IEC21MetersitValveOutputStateAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CSV_A, IEC21MetersitValveOutputStateAttributeMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_G, IEC21MetersitRFChannelAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CHP_S, IEC21MetersitRFChannelAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PS1_S, IEC21MetersitPM1PushSchedulerAttribute.CreateInfo(),
                                                         IEC21MetersitPM1RandomisationOffsetAttribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnOpenedAndClosedValveRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnClosedValveRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnOrphanStateRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnBillingRandomisationStartIntervalAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.PS1_G, IEC21MetersitPM1PushSchedulerAttribute.CreateInfo(),
                                                         IEC21MetersitPM1RandomisationOffsetAttribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSchedulerOrphanStateExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime1Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime2Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime3Attribute.CreateInfo(),
                                                         IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime4Attribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnOpenedAndClosedValveRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnClosedValveRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnOrphanStateRandomisationStartIntervalAttribute.CreateInfo(),
                                                         IEC21MetersitPushSetupOnBillingRandomisationStartIntervalAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, IEC21MetersitWakeUpSchedulerAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.CAL_S, IEC21MetersitWakeUpSchedulerAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_A, IEC21MetersitRadioModuleCommutationTMDeviceFieldMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAS_G, IEC21MetersitAutoConnectModeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAS_S, IEC21MetersitAutoConnectModeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, IEC21MetersitActiveAPNAttribute.CreateInfo(),
                                                         IEC21MetersitNBIoTAPNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_S, IEC21MetersitPassiveAPNAttribute.CreateInfo(),
                                                         IEC21MetersitNBIoTAPNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_G, IEC21MetersitPlmnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PLM_S, IEC21MetersitPlmnAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, IEC21MetersitActiveIpAttribute.CreateInfo(),
                                                         IEC21MetersitActivePortAttribute.CreateInfo(),
                                                         IEC21MetersitPassiveIpAttribute.CreateInfo(),
                                                         IEC21MetersitPassivePortAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_S, IEC21MetersitActiveIpAttribute.CreateInfo(),
                                                         IEC21MetersitActivePortAttribute.CreateInfo(),
                                                         IEC21MetersitPassiveIpAttribute.CreateInfo(),
                                                         IEC21MetersitPassivePortAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, IEC21MetersitActiveUsernameAttribute.CreateInfo(),
                                                         IEC21MetersitActivePasswordAttribute.CreateInfo(),
                                                         IEC21MetersitNbiotUsernameAttribute.CreateInfo(),
                                                         IEC21MetersitNbiotPasswordAttribute.CreateInfo());


            AddModelOpeParams(DeviceOperationKind.PPP_S, IEC21MetersitPassiveUsernameAttribute.CreateInfo(),
                                                         IEC21MetersitPassivePasswordAttribute.CreateInfo(),
                                                         IEC21MetersitNbiotUsernameAttribute.CreateInfo(),
                                                         IEC21MetersitNbiotPasswordAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, IEC21MetersitActivePinAttribute.CreateInfo(),
                                                         IEC21MetersitNBIoTPinAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_S, IEC21MetersitPassivePinAttribute.CreateInfo(),
                                                         IEC21MetersitNBIoTPinAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APG_A, IEC21MetersitPassiveGSMProfileActivationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLP_R, IEC21MetersitDailyLoadProfileAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DLE_R, IEC21MetersitEventLogbookAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.LBE_G, IEC21MetersitEventLogbookEntriesAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.COM_G, IEC21MetersitGsmStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_A, IEC21MetersitGsmActiveAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_G, IEC21MetersitPM1AffiliationStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MRF_S, IEC21MetersitPM1AffiliationStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.T69_G, IEC21MetersitVbVe269Attribute.CreateInfo());
        }
    }
}
