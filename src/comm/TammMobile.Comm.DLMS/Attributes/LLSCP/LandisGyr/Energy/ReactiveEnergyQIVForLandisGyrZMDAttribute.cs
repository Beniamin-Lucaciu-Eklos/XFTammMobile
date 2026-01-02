using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class ReactiveEnergyQIVForLandisGyrZMDAttribute : EnergyBaseLongAttribute
    {
        public ReactiveEnergyQIVForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 8, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIVForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
