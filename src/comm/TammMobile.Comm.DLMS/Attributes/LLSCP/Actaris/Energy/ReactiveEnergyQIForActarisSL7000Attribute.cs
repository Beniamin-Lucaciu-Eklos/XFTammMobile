using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ReactiveEnergyQIForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ReactiveEnergyQIForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 5, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
