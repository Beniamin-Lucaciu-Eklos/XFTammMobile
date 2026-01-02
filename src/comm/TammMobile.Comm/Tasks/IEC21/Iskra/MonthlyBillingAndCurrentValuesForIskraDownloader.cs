using System;
using TammMobile.Comm.IEC21.Attributes.Iskra;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.Iskra
{
    public class MonthlyBillingAndCurrentValuesForIskraDownloader : IEC62056MonthlyBillingDownloader<MonthlyBillingAndCurrentValuesForIskraAttribute>
    {
        public MonthlyBillingAndCurrentValuesForIskraDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
            : base(task, ope)
        {
        }

        protected override MonthlyBillingAndCurrentValuesForIskraAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new MonthlyBillingAndCurrentValuesForIskraAttribute(searchCriteria, Task.Activity.Device);
        }
    }
}
