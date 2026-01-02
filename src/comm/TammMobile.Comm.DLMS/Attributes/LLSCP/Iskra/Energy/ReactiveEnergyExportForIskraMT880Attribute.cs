using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ReactiveEnergyExportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ReactiveEnergyExportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 4, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyExportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedReactiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
