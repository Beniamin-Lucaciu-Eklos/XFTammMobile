using System;
using TammMobile.Comm.IEC21.Attributes.Emh;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.Emh
{
    public class QuarterHourlyForEmhDownloader : IEC62056QuarterHourlyDownloader<QuarterHourlyForEmhAttribute>
    {
        public QuarterHourlyForEmhDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation readOperation)
            : base(task, readOperation)
        {
        }

        protected override QuarterHourlyForEmhAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new QuarterHourlyForEmhAttribute(searchCriteria, Task.Activity.Device);
        }
    }
}
