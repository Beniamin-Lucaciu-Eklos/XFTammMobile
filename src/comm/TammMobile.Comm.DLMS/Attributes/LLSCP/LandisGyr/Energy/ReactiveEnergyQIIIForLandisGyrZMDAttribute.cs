using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class ReactiveEnergyQIIIForLandisGyrZMDAttribute : EnergyBaseLongAttribute
    {
        public ReactiveEnergyQIIIForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 7, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIIIForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
