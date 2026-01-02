using System;
using TammMobile.Comm.IEC21.Attributes.LandisGyrIec;
using TammMobile.Comm.Tasks.IEC21.IEC62056;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.LandisGyrIec
{
    public class MonthlyBillingAndCurrentValuesForLandisGyrIecDownloader : IEC62056MonthlyBillingDownloader<MonthlyBillingForLandisGyrIecAttribute>
    {
        public MonthlyBillingAndCurrentValuesForLandisGyrIecDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
            : base(task, ope)
        {
        }

        protected override MonthlyBillingForLandisGyrIecAttribute BuildHistoricalDataAttribute(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            return new MonthlyBillingForLandisGyrIecAttribute(searchCriteria, Task.Activity.Device);
        }
    }
}
