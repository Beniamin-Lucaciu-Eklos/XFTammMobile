using System;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public abstract class IEC21MetersitClockDaylightSavingsAttribute : IEC21StringAttribute
    {
        protected IEC21MetersitClockDaylightSavingsAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo tzi = valuesForWriting.TimeZone.Value.ToTimeZoneInfo();
            string toSetValue = ValueFromTimeZoneIdentifier(tzi.Id);
            SetValue(toSetValue);
        }

        protected abstract string ValueFromTimeZoneIdentifier(string timezoneIdentifier);

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return IEC21DescriptionsHelper.GetValueAsString(true);
        }
    }
}
