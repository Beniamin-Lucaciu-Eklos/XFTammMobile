using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.GME.Clock;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSActarisSL7000DeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSActarisSL7000DeviceOperationMap> _map = new Lazy<DLMSActarisSL7000DeviceOperationMap>(() => new DLMSActarisSL7000DeviceOperationMap());

        public static DLMSActarisSL7000DeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSActarisSL7000DeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, MetrologicalFirmwareVersionForActarisSL7000Attribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForActarisSL7000Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForGmeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForGmeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCL_G, DemandActiveEnergyImportScalerForActaris.CreateInfo(),
                                                         LoggedMaxDemand1ForActaris.CreateInfo(),
                                                         LoggedMaxDemand2ForActaris.CreateInfo(),
                                                         LoggedMaxDemand3ForActaris.CreateInfo(),
                                                         LoggedMaxDemand4ForActaris.CreateInfo(),
                                                         LoggedMaxDemand5ForActaris.CreateInfo(),
                                                         LoggedMaxDemand6ForActaris.CreateInfo());

                                                         

            AddModelOpeParams(DeviceOperationKind.TEN_G, ActiveEnergyImportForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyExportForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyQIForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyQIIForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyQIIIForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyQIVForActarisSL7000Attribute.CreateInfo(),
                                                         MaxDemandActivePowerImportWithTimestampForActarisSL7000Attribute.CreateInfo(),
                                                         MaxDemandActivePowerExportWithTimestampForActarisSL7000Attribute.CreateInfo(),
                                                         ApparentEnergyImportForActarisSL7000Attribute.CreateInfo(),
                                                         ApparentEnergyExportForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyImportForActarisSL7000Attribute.CreateInfo(),
                                                         ReactiveEnergyExportForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyImportL1ForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyImportL2ForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyImportL3ForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyExportL1ForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyExportL2ForActarisSL7000Attribute.CreateInfo(),
                                                         ActiveEnergyExportL3ForActarisSL7000Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, VoltageCurrentDisplacementL1ForActarisSL7000Attribute.CreateInfo(),
                                                         VoltageCurrentDisplacementL2ForActarisSL7000Attribute.CreateInfo(),
                                                         VoltageCurrentDisplacementL3ForActarisSL7000Attribute.CreateInfo(),
                                                         VoltageDisplacementL3L1ForActarisSL7000Attribute.CreateInfo(),
                                                         VoltageDisplacementL3L2ForActarisSL7000Attribute.CreateInfo(),
                                                         VoltageDisplacementL2L1ForActarisSL7000Attribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute.CreateInfo());
        }
    }
}
