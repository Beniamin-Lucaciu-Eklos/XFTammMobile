using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ReactiveEnergyQIIForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ReactiveEnergyQIIForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 6, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIIForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
