using System;
using TammMobile.Comm.IEC21.Attributes.Iskra;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.Iskra
{
    public class QuarterHourlyForIskraDownloader : IEC62056QuarterHourlyDownloader<QuarterHourlyForIskraAttribute>
    {
        public QuarterHourlyForIskraDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation readOperation)
            : base(task, readOperation)
        {
        }

        protected override QuarterHourlyForIskraAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new QuarterHourlyForIskraAttribute(Task.Activity.Device, searchCriteria);
        }
    }
}
