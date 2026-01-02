using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus
{
    public class MetrologicalEventsForItronCorusDownloader
        : DLMSHistoricalDataDownloader<DateTime, DLMSItronCorusMetrologicalEventLogBookCaptureObject, DLMSItronCorusMetrologicalEventLogbookCaptureObjectSearch>
    {
        private const int DefaultMetrologicalLogbookMaxBuffer = 5;
        private MetrologicalLogBookEntriesInUseForItronCorusAttribute _attrMetrologicalLogbookEntriesInUse;
        private MetrologicalLogBookCaptureObjectsForItronCorusAttribute _attrMetrologicalLogbookCaptureObjects;
        private DateTime _currentToIndex;
        private DateTime _indexLowerLimit;

        public MetrologicalEventsForItronCorusDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogbookEntriesInUse = new MetrologicalLogBookEntriesInUseForItronCorusAttribute(Task.Activity.Adapter.Device);
            _attrMetrologicalLogbookCaptureObjects = new MetrologicalLogBookCaptureObjectsForItronCorusAttribute(Task.Activity.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadMetrologicalLogbookEntries = sequencePreLoad.Add(DeviceOperationKind.LBM_G);
            opeReadMetrologicalLogbookEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadMetrologicalLogbookEntries, _attrMetrologicalLogbookEntriesInUse)
                .ConfigureAwait(false);
            if (opeReadMetrologicalLogbookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadMetrologicalLogbookEntries.ResultDescription);
        }

        protected override int MaxEntriesPerRequest
        {
            get
            {
                int maxEntriesPerRequest = Task.Activity.Device.Model.MetrologicalLogbookMaxEntriesPerRequest;
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultMetrologicalLogbookMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrMetrologicalLogbookEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrMetrologicalLogbookCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _currentToIndex = toIndex.Date.AddDays(1).AddSeconds(-1);
            SearchSession.ToIndex = _currentToIndex;

            SearchSession.FromIndex = ComputeNextFromIndex(_currentToIndex);

            _attrMetrologicalLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            var now = DateTime.Now.Date;
            _indexLowerLimit = now.AddYears(-1);
            SetupSearchCriteriaCore(now);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(ComputeNextFromIndex(SearchSession.FromIndex));
        }

        protected override bool IsSearchApplicable()
        {
            DateTime fromIndex = ComputeNextFromIndex(SearchSession.FromIndex);

            return fromIndex.Date >= _indexLowerLimit.Date;
        }

        private DateTime ComputeNextFromIndex(DateTime currentIndex)
        {
            DateTime nextFromIndex = currentIndex.Date.AddDays(-MaxEntriesPerRequest);
            return nextFromIndex;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.MetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Metrological, CollectedItems);
        }
    }
}