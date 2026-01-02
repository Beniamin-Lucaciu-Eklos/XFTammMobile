using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ActiveEnergyImportL2ForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ActiveEnergyImportL2ForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 41, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportL2ForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedActiveEnergyL2Totalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedActiveEnergyL2Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedActiveEnergyL2Totalizer.UnitMeasure = UnitMeasure.Wh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyL2Totalizer.Invalidate(exInvalidate);
        }
    }
}
