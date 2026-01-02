using System;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Readings
{
    public class QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute : IECHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS };

        public QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute(int register, ITMDevice device)
            : base("550" + register.ToString("X3"), "40", '1', new DeviceSearchCriteria<DateTime>(), device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DeviceMeasuresSearchResult GetSearchResult()
        {
            throw new NotImplementedException();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }
    }
}

