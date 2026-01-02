using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ApparentEnergyExportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ApparentEnergyExportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 10, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApparentEnergyExportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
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