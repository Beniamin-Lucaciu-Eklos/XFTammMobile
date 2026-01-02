using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class ReactiveEnergyImportForLandisGyrZMDAttribute : EnergyBaseLongAttribute
    {
        public ReactiveEnergyImportForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 3, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyImportForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            double Measure = ApplyScaler(Value, valuesForReading.TotalActiveEnergyImportScaler.Value);
            valuesForReading.ImportedReactiveEnergyTotalizer.SetValue(Measure, ValueException);
            valuesForReading.ImportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ImportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
        }

    }
}
