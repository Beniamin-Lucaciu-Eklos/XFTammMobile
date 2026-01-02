using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Actaris
{
    public class LogbookEventsCaptureObjectsForActarisSL7000Downloader : HistoricalEventLogbookDataDownloaderForActaris
    {
        private NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute _attrLogbookEventsCaptureObjects;

        public LogbookEventsCaptureObjectsForActarisSL7000Downloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingStandardEvents");
            _attrLogbookEventsCaptureObjects = new NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute(Task.Adapter.Device);
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        //TODO: per leggere il numero di elementi totali da scaricare? 
        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute CaptureObjectsAttribute
        {
            get
            {
                return _attrLogbookEventsCaptureObjects;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return uint.MaxValue;
            }
        }

        protected override DeviceSearchCriteria<DateTime> GetSearchCriteria()
        {
            return Task.Activity.ValuesForWriting.Historical.NonMetrologicalEventsSearchResult.SearchCriteria;
        }

        protected override DeviceEventsSearchResult GetDeviceValue()
        {
            return Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult;
        }

        protected override void SetSelector(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            const byte selector = (byte)DLMSSelectorMode.NONE;

            DlmsData parameter = new DlmsStruct(new DlmsData[]{GMEHelper.ClockTypedValueForSelectiveAccess,
                                                               GMEHelper.BuildClockOctetString(DateTime.Now.AddDays(-1)),
                                                               GMEHelper.BuildClockOctetString(DateTime.Now),
                                                               new DlmsArray()});

            _attrLogbookEventsCaptureObjects.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
