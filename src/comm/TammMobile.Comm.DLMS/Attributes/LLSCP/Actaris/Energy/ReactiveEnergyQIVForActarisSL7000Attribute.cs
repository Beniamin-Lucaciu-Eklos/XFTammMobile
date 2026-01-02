using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ReactiveEnergyQIVForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ReactiveEnergyQIVForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 8, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIVForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
