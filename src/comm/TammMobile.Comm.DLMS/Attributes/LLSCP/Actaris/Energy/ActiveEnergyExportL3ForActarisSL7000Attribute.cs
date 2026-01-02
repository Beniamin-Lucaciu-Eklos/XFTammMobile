using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ActiveEnergyExportL3ForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ActiveEnergyExportL3ForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 62, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyExportL3ForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedActiveEnergyL3Totalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedActiveEnergyL3Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedActiveEnergyL3Totalizer.UnitMeasure = UnitMeasure.Wh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActiveEnergyL3Totalizer.Invalidate(exInvalidate);
        }
    }
}
