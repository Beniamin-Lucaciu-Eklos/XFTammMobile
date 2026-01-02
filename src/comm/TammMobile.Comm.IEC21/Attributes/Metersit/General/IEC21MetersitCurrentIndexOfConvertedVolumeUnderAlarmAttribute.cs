using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute : IEC21MetersitVolumeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VE_TOTALIZER };

        public IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute(ITMDevice device)
            : base("2005", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VE.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VE.SetValue(Value, ValueException);
            valuesForReading.VE.Timestamp = DateTime.Now;
            valuesForReading.VE.UnitMeasure = _unitMeasure;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VE.Invalidate(exInvalidate);
        }
    }
}