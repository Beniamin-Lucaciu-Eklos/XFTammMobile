using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class ApparentEnergyExportForActarisSL7000Attribute : EnergyBaseUIntAttribute
    {
        public ApparentEnergyExportForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 10, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApparentEnergyExportForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedApparentEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedApparentEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedApparentEnergyTotalizer.UnitMeasure = UnitMeasure.VAh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedApparentEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
