using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Reading;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Iskra
{
    public class LogbookEventsCaptureObjectsForIskraMT880Downloader : HistoricalEventLogbookDataDownloaderForIskra
    {
        private NonMetrologicalEventsCaptureObjectsForIskraAttribute _attrLogbookEventsCaptureObjects;

        public LogbookEventsCaptureObjectsForIskraMT880Downloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingStandardEvents");
            _attrLogbookEventsCaptureObjects = new NonMetrologicalEventsCaptureObjectsForIskraAttribute(Task.Adapter.Device);
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        //TODO: per leggere il numero di elementi totali da scaricare? 
        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override EventsCaptureObjectsAttribute CaptureObjectsAttribute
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
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
            DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

            DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForLandisSelectiveAccess, fromValue, toValue, new DlmsArray() });

            _attrLogbookEventsCaptureObjects.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
