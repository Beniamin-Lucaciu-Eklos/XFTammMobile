using System;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Clock;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Communication;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Methods.LLSCP.Janz;
using TammMobile.Comm.Dlms.Methods.UniTS.Firmware;
using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSJanzDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSJanzDeviceOperationMap> _map = new Lazy<DLMSJanzDeviceOperationMap>(() => new DLMSJanzDeviceOperationMap());

        public static DLMSJanzDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSJanzDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GDI_G, DeviceIdForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForJanzSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForJanzSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SPS_G, ValveOutputStateForUniTSAttribute.CreateInfo(), ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CSP_A, ValveDisconnectForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.OSP_A, ValveReconnectForJanzMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SPC_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(), ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.MPI_G, MeteringPointIdForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.MPI_S, MeteringPointIdForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, ActiveApplicationFirmwareVersionForJanzAttribute.CreateInfo(), ActiveCoreFirmwareVersionForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, ActiveEnergyImportTotForJanzAttribute.CreateInfo(),
                ActiveEnergyExportTotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIIITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIVTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerImportTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerImportTimestampForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerExportTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerExportTimestampForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SMO_G, ModemRadioStatusForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMO_S, ModemRadioStatusForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FAT_G, ImageTransferEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FAT_S, ImageTransferEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FIT_A, ImageTransferInitiateForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FBT_T, ImageTransferBlockForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FAI_A, ImageActivationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FVI_A, ImageVerifyForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.FST_G, ImageTransferStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo());
            //AddModelOpeParams(DeviceOperationKind.SAC_G, GPRSParametersForJanzAttribute.CreateInfo());
            //AddModelOpeParams(DeviceOperationKind.SAC_S, GPRSParametersForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_G, PushFrequency1ForJanzAttribute.CreateInfo(), PushFrequency2ForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, PushFrequency1ForJanzAttribute.CreateInfo(), PushFrequency2ForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.INR_G, TcpUdpPortForJanzAttribute.CreateInfo(), IPReferenceForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.INR_S, TcpUdpPortForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, InstantaneousActivePowerExportForJanzAttribute.CreateInfo(),
                InstantaneousActivePowerImportForJanzAttribute.CreateInfo());

            //Events
            AddModelOpeParams(DeviceOperationKind.DSE_R, StandardEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DPC_R, PowerContractEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DFE_R, FirmwareEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DSY_R, SynchronizationEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DCO_R, ConfigurationEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DDC_R, DisconnectControlEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DPQ_R, PowerQualityEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DFQ_R, FinishedPowerQualityEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DFD_R, FraudDetectionEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DDM_R, DemandManagementEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DCM_R, CommonEventLogCaptureObjectsForJanzAttribute.CreateInfo());

            //Billing
            AddModelOpeParams(DeviceOperationKind.DML_R, DataOfBillingPeriod1CaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLP_R, DataOfBillingPeriod2CaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LPS_G, LoadProfilePeriod1CapturePeriodForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.LPS_S, LoadProfilePeriod1CapturePeriodForJanzAttribute.CreateInfo());

            //Load
            AddModelOpeParams(DeviceOperationKind.DTL_R, LoadProfilePeriod1CaptureObjectsForJanzAttribute.CreateInfo());
        }
    }
}
