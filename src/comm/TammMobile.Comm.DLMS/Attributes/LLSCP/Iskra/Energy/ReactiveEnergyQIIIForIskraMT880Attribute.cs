using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ReactiveEnergyQIIIForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ReactiveEnergyQIIIForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 7, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIIIForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
