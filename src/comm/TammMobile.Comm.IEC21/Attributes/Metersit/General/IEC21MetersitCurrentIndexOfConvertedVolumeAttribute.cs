using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitCurrentIndexOfConvertedVolumeAttribute : IEC21MetersitVolumeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VB_TOTALIZER };

        public IEC21MetersitCurrentIndexOfConvertedVolumeAttribute(ITMDevice device)
            : base("2000", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitCurrentIndexOfConvertedVolumeAttribute), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VB.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VB.SetValue(Value, ValueException);
            valuesForReading.VB.Timestamp = DateTime.Now;
            valuesForReading.VB.UnitMeasure = _unitMeasure;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VB.Invalidate(exInvalidate);
        }
    }
}