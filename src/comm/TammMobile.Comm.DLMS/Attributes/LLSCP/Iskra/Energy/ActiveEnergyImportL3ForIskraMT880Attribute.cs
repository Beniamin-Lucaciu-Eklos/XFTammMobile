using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ActiveEnergyImportL3ForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ActiveEnergyImportL3ForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 61, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportL3ForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedActiveEnergyL3Totalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedActiveEnergyL3Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedActiveEnergyL3Totalizer.UnitMeasure = UnitMeasure.Wh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyL3Totalizer.Invalidate(exInvalidate);
        }


    }
}
