using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ReactiveEnergyImportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ReactiveEnergyImportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 3, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyImportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedReactiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
