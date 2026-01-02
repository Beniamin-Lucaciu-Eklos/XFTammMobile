using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Energy
{
    public class ActiveEnergyExportForIskraMT880Attribute : EnergyBaseUInt64Attribute
    {
        public ActiveEnergyExportForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 0, 2, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyExportForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedActiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
