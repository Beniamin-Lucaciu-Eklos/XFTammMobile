using System;
using TammMobile.Comm.IEC21.Attributes.Emh;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.Emh
{
    public class MonthlyBillingAndCurrentValuesForEmhDownloader : IEC62056MonthlyBillingDownloader<MonthlyBillingAndCurrentValuesForEmhAttribute>
    {
        public MonthlyBillingAndCurrentValuesForEmhDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
            : base(task, ope)
        {
        }

        protected override MonthlyBillingAndCurrentValuesForEmhAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new MonthlyBillingAndCurrentValuesForEmhAttribute(searchCriteria, Task.Activity.Device);
        }
    }
}