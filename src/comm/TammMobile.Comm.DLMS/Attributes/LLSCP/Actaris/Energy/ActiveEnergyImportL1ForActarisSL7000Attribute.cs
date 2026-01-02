using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ActiveEnergyImportL1ForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ActiveEnergyImportL1ForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 21, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportL1ForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedActiveEnergyL1Totalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedActiveEnergyL1Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedActiveEnergyL1Totalizer.UnitMeasure = UnitMeasure.Wh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyL1Totalizer.Invalidate(exInvalidate);
        }
    }
}
