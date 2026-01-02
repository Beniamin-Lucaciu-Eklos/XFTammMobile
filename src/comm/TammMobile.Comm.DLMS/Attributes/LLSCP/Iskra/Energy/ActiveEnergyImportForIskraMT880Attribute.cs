using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ActiveEnergyImportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ActiveEnergyImportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedActiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;
            valuesForReading.ImportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
