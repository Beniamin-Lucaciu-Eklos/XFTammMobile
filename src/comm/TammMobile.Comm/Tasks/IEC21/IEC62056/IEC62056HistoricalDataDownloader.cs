using System;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.IEC21.IEC62056
{
    public abstract class IEC62056HistoricalDataDownloader<THistoricalDataAttribute> : IEC21HistoricalDataDownloader<THistoricalDataAttribute>
        where THistoricalDataAttribute : IECHistoricalDataAttribute
    {
        public IEC62056HistoricalDataDownloader(DeviceActivityTaskForIEC21 task,
                                                IDeviceOperation readOperation,
                                                string readOperationDescriptionMask,
                                                DeviceSearchCriteria<DateTime> searchCriteria,
                                                DeviceMeasuresSearchResult searchResults)
            : base(task, readOperation, readOperationDescriptionMask, searchCriteria, searchResults)
        {
        }
    }
}
