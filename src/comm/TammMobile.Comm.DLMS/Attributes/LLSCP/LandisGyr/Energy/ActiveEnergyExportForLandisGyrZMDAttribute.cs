using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class ActiveEnergyExportForLandisGyrZMDAttribute : EnergyBaseLongAttribute
    {
        public ActiveEnergyExportForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 2, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyExportForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
