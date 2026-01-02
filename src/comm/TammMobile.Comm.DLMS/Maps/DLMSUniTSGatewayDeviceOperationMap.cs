using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTSGatewayTiesse.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Methods.UniTS.Readings.Enrolling;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling;
using TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.Communication;
using TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.Firmware;
using TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.General;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms
{
    public sealed class DLMSUniTSGatewayDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTSGatewayDeviceOperationMap> _map = new Lazy<DLMSUniTSGatewayDeviceOperationMap>(() => new DLMSUniTSGatewayDeviceOperationMap());

        public static DLMSUniTSGatewayDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTSGatewayDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CHP_G, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan6ForUniTSGatewayTiesseAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CHP_S, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhysicalChannelInformationPlan6ForUniTSGatewayTiesseAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(),
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BI0_S, Battery0InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.BTA_G, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.BTA_S, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAL_G, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSGatewayDigicomAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAL_S, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSGatewayDigicomAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, UnixTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DCO_G, CurrentDiagnosticsForUniTSGatewaysAttribute.CreateInfo(),
                                                         CurrentDiagnosticsForUniTSDigicomGatewayAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(),
                                                         MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, ActivePackageForUniTSDigicomGatewaysAttribute.CreateInfo(),
                                                         ActivePackageForUniTSTiesseGatewayAttribute.CreateInfo(),
                                                         ActivePackageForUniTSMenowattGatewayAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.GSM_G, PP3CellInfoForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.COM_G, PP3StatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo(),
                                                         PhyTransmittingERPower2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhyTransmittingERPower3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhyTransmittingERPower4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhyTransmittingERPower5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                                                         PhyTransmittingERPower6ForUniTSGatewayTiesseAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectRepetitionDelayForUniTSAttribute.CreateInfo(),
                                                         AutoConnectRepetitionsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CAS_G, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeModeDependentForDLMSUniTSSamgasAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CAS_S, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeModeDependentForDLMSUniTSSamgasAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CST_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TCO_A, AutoConnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.NED_R, NotEnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.NED_G, NotEnrolledDetectedListEntriesInUseForUniTSGatewayAttribute.CreateInfo(),
                                                         NotEnrolledDetectedListProfileEntriesForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RNE_A, NotEnrolledDetectedListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.EDL_R, EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.EDL_G, EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute.CreateInfo(),
                                                         EnrolledDetectedListProfileEntriesForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RED_A, EnrolledDetectedListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.WHL_R, WhiteListDevicesCaptureObjectsForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.WHL_G, WhiteListDevicesEntriesInUseForUniTSGatewayAttribute.CreateInfo(),
                                                         WhiteListDevicesProfileEntriesForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.RWH_A, WhiteListResetMethod.CreateInfo());
        }
    }
}
