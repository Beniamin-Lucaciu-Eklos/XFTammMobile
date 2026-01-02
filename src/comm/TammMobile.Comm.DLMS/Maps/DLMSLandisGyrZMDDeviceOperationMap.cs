using System;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.GME.Clock;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Dlms.Maps
{
    public sealed class DLMSLandisGyrZMDDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSLandisGyrZMDDeviceOperationMap> _map = new Lazy<DLMSLandisGyrZMDDeviceOperationMap>(() => new DLMSLandisGyrZMDDeviceOperationMap());

        public static DLMSLandisGyrZMDDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSLandisGyrZMDDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.MOC_G, ShortNameListForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockTimeForGmeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockTimeForGmeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, FirmwareVersionForUniTSLandisGyrZMDAttribute.CreateInfo());
            
            AddModelOpeParams(DeviceOperationKind.SCL_G, DemandActiveEnergyImportScalerForLandis.CreateInfo(),
                                                         MaxActiveEnergyImportScalerForLandis.CreateInfo(),
                                                         TotalActiveEnergyImportScalerForLandis.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, ActiveEnergyImportForLandisGyrZMDAttribute.CreateInfo(),
                                                         ActiveEnergyExportForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyImportForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyExportForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyQIForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyQIIForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyQIIIForLandisGyrZMDAttribute.CreateInfo(),
                                                         ReactiveEnergyQIVForLandisGyrZMDAttribute.CreateInfo(),
                                                         MaxDemandActivePowerImportForLandisGyrZMDAttribute.CreateInfo(),
                                                         MaxDemandActivePowerExportForLandisGyrZMDAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, InstantaneousVoltageL1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousVoltageL2ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousVoltageL3ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousCurrentL1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousCurrentL2ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousCurrentL3ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousPowerFactorL1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousPowerFactorL2ForLandisGyrZMDAttribute.CreateInfo(),
                                                         InstantaneousPowerFactorL3ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageDisplacementL3L1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageDisplacementL3L2ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageDisplacementL2L1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageCurrentDisplacementL1ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageCurrentDisplacementL2ForLandisGyrZMDAttribute.CreateInfo(),
                                                         VoltageCurrentDisplacementL3ForLandisGyrZMDAttribute.CreateInfo());

            //TMBL [GME_CODE_REVIEW] to be checked (attributes are manually created
            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DLE_R, NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute.CreateInfo());
        }
    }
}
