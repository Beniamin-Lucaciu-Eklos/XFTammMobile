using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ActiveEnergyExportL1ForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ActiveEnergyExportL1ForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 22, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyExportL1ForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedActiveEnergyL1Totalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedActiveEnergyL1Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedActiveEnergyL1Totalizer.UnitMeasure = UnitMeasure.Wh;

        }
        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActiveEnergyL1Totalizer.Invalidate(exInvalidate);
        }
    }
}
