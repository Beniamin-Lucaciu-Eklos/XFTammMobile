using System;
using TammMobile.Comm.IEC21.Attributes.Siemens.Readings;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.Siemens
{
    public class MonthlyBillingAndCurrentValuesForSiemensDownloader : IEC62056MonthlyBillingDownloader<MonthlyBillingAndCurrentValuesForSiemensAttribute>
    {
        public MonthlyBillingAndCurrentValuesForSiemensDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
            : base(task, ope)
        {
        }

        protected override MonthlyBillingAndCurrentValuesForSiemensAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new MonthlyBillingAndCurrentValuesForSiemensAttribute(searchCriteria, Task.Activity.Device);
        }
    }
}
