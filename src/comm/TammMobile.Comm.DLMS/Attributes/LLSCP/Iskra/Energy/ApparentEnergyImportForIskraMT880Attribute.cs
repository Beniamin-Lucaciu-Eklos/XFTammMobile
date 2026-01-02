using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ApparentEnergyImportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ApparentEnergyImportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 9, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApparentEnergyImportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
