using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Reading;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Firmware;
using TammMobile.Core.Activities;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy;
using TammMobile.Comm.Dlms.Attributes.GME.Clock;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSIskraMT880DeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSIskraMT880DeviceOperationMap> _map = new Lazy<DLMSIskraMT880DeviceOperationMap>(() => new DLMSIskraMT880DeviceOperationMap());

        public static DLMSIskraMT880DeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSIskraMT880DeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForIskraMT880Attribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForIskraMT880Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForGmeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForGmeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.APN_G, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.APN_S, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PIN_S, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCL_G, DemandActiveEnergyImportScalerForIskraMT880.CreateInfo(),
                                                         MaxActiveEnergyImportScalerForIskraMT880.CreateInfo(),
                                                         TotalActiveEnergyImportScalerForIskraMT880.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, ActiveEnergyImportForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyExportForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyQIForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyQIIForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyQIIIForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyQIVForIskraMT880Attribute.CreateInfo(),
                                                         ApparentEnergyImportForIskraMT880Attribute.CreateInfo(),
                                                         ApparentEnergyExportForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyImportForIskraMT880Attribute.CreateInfo(),
                                                         ReactiveEnergyExportForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyImportL1ForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyImportL2ForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyImportL3ForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyExportL1ForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyExportL2ForIskraMT880Attribute.CreateInfo(),
                                                         ActiveEnergyExportL3ForIskraMT880Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, InstantaneousVoltageL1ForIskraMT880Attribute.CreateInfo(),
                                                         InstantaneousVoltageL2ForIskraMT880Attribute.CreateInfo(),
                                                         InstantaneousVoltageL3ForIskraMT880Attribute.CreateInfo(),
                                                         InstantaneousCurrentL1ForIskraMT880Attribute.CreateInfo(),
                                                         InstantaneousCurrentL2ForIskraMT880Attribute.CreateInfo(),
                                                         InstantaneousCurrentL3ForIskraMT880Attribute.CreateInfo(),
                                                         VoltageDisplacementL3L1ForIskraMT880Attribute.CreateInfo(),
                                                         VoltageDisplacementL3L2ForIskraMT880Attribute.CreateInfo(),
                                                         VoltageDisplacementL2L1ForIskraMT880Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyLoadProfileCaptureObjectsForIskraMT880Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForIskraAttribute.CreateInfo());
        }
    }
}
