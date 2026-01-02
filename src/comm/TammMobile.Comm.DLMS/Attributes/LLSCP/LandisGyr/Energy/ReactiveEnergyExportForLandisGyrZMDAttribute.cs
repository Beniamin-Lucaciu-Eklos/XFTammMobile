using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class ReactiveEnergyExportForLandisGyrZMDAttribute : EnergyBaseLongAttribute
    {
        public ReactiveEnergyExportForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 4, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyExportForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedReactiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
