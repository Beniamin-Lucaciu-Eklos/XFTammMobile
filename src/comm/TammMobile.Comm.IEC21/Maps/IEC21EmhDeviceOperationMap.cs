using System;
using TammMobile.Comm.IEC21.Attributes.Emh;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Energy;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21EmhDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21EmhDeviceOperationMap> _map = new Lazy<IEC21EmhDeviceOperationMap>(() => new IEC21EmhDeviceOperationMap());

        public static IEC21EmhDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21EmhDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, SerialNumberForEmhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockForEmhAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, ClockForEmhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, IEC62056ActiveEnergyImportAttribute.CreateInfo(),
                                                         IEC62056ActiveEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIIIAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyQIVAttribute.CreateInfo(),
                                                         IEC62056MaxDemandActivePowerImportAttribute.CreateInfo(),
                                                         IEC62056MaxDemandActivePowerExportAttribute.CreateInfo(),
                                                         IEC62056ApparentEnergyImportAttribute.CreateInfo(),
                                                         //IEC62056ApparentEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyImportAttribute.CreateInfo(),
                                                         IEC62056ReactiveEnergyExportAttribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL1Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL2Attribute.CreateInfo(),
                                                         IEC62056ActiveEnergyImportL3Attribute.CreateInfo()
                                                         //IEC62056ActiveEnergyExportL1Attribute.CreateInfo(),
                                                         //IEC62056ActiveEnergyExportL2Attribute.CreateInfo(),
                                                         /*IEC62056ActiveEnergyExportL3Attribute.CreateInfo()*/);

            AddModelOpeParams(DeviceOperationKind.VGI_G, /*IEC62056InstantaneousVoltageL1Attribute.CreateInfo(),*/
                                                         //IEC62056InstantaneousVoltageL2Attribute.CreateInfo(),
                                                         //IEC62056InstantaneousVoltageL3Attribute.CreateInfo(),
                                                         //IEC62056InstantaneousCurrentL1Attribute.CreateInfo(),
                                                         //IEC62056InstantaneousCurrentL2Attribute.CreateInfo(),
                                                         //IEC62056InstantaneousCurrentL3Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL1Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL2Attribute.CreateInfo(),
                                                         IEC62056VoltageCurrentDisplacementL3Attribute.CreateInfo()
                                                         /*IEC62056InstantaneousPowerFactorAttribute.CreateInfo(),*/
                                                         /*IEC62056InstantaneousPowerFactorL1Attribute.CreateInfo(),*/
                                                         /*IEC62056InstantaneousPowerFactorL2Attribute.CreateInfo(),*/
                                                         /*IEC62056InstantaneousPowerFactorL3Attribute.CreateInfo()*/);

            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyBillingAndCurrentValuesForEmhAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyForEmhAttribute.CreateInfo());
        }
    }
}
