using System;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Energy;
using TammMobile.Comm.IEC21.Attributes.Iskra;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21IskraDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21IskraDeviceOperationMap> _map = new Lazy<IEC21IskraDeviceOperationMap>(() => new IEC21IskraDeviceOperationMap());

        public static IEC21IskraDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21IskraDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, SerialNumberForIskraAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockForIskraAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockForIskraAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, IEC62056ActiveEnergyImportAttribute.CreateInfo(),
                                                         IEC62056ActiveEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIIIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIVAttribute.CreateInfo(),
                                                         IEC62056MaxDemandActivePowerImportAttribute.CreateInfo(),
                                                         IEC62056MaxDemandActivePowerExportAttribute.CreateInfo(),
                                                         IEC62056ApparentEnergyImportAttribute.CreateInfo(),
                                                         IEC62056ApparentEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyImportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL1Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL2Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL3Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyExportL1Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyExportL2Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyExportL3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, IEC62056InstantaneousVoltageL1Attribute.CreateInfo(),
                                                         IEC62056InstantaneousVoltageL2Attribute.CreateInfo(),
                                                         IEC62056InstantaneousVoltageL3Attribute.CreateInfo(),
                                                         IEC62056InstantaneousCurrentL1Attribute.CreateInfo(),
                                                         IEC62056InstantaneousCurrentL2Attribute.CreateInfo(),
                                                         IEC62056InstantaneousCurrentL3Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL1Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL2Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL3Attribute.CreateInfo(),
                                                         IEC62056InstantaneousPowerFactorAttribute.CreateInfo(),
                                                         IEC62056InstantaneousPowerFactorL1Attribute.CreateInfo(),
                                                         IEC62056InstantaneousPowerFactorL2Attribute.CreateInfo(),
                                                         IEC62056InstantaneousPowerFactorL3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyBillingAndCurrentValuesForIskraAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyForIskraAttribute.CreateInfo());
        }
    }
}
