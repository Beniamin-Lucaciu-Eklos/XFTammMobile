using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ApparentEnergyImportForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ApparentEnergyImportForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 9, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApparentEnergyImportForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedApparentEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedApparentEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedApparentEnergyTotalizer.UnitMeasure = UnitMeasure.VAh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedApparentEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
