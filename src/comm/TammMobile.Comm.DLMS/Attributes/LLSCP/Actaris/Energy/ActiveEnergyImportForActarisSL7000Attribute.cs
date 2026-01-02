using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ActiveEnergyImportForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ActiveEnergyImportForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 1, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
