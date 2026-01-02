using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus
{
    public class NonMetrologicalEventsForItronCorusDownloader
        : DLMSHistoricalDataDownloader<DateTime, DLMSItronCorusEventLogBookCaptureObjects, DLMSItronCorusEventLogbookCaptureObjectSearch>
    {
        private const int NonMetrologicalEventsMaxBuffer = 1;

        private EventLogbookEntriesInUseForUniTSAttribute _attrEventLogbookEntriesInUse;
        private EventCounterForItronCorusAttribute _attrEventCounter;
        private NonMetrologicalEventsCaptureObjectsForItronCorusAttribute _attrEventLogbookCaptureObjects;
        private DateTime _currentToIndex;
        private DateTime _indexLowerLimit;

        public NonMetrologicalEventsForItronCorusDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");

            _attrEventLogbookEntriesInUse = new EventLogbookEntriesInUseForUniTSAttribute(Task.Activity.Adapter.Device);
            _attrEventCounter = new EventCounterForItronCorusAttribute(Task.Activity.Adapter.Device);
            _attrEventLogbookCaptureObjects = new NonMetrologicalEventsCaptureObjectsForItronCorusAttribute(Task.Activity.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEventLogbookEntries = sequencePreLoad.Add(DeviceOperationKind.LBE_G);
            opeReadEventLogbookEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadEventLogbookEntries, _attrEventLogbookEntriesInUse)
                .ConfigureAwait(false);
            if (opeReadEventLogbookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogbookEntries.ResultDescription);

            IDeviceOperation opeReadEventLogbookCounter = sequencePreLoad.Add(DeviceOperationKind.LEC_G);
            opeReadEventLogbookCounter.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadEventLogbookCounter, _attrEventCounter)
                .ConfigureAwait(false);
            if (opeReadEventLogbookCounter.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogbookCounter.ResultDescription);
        }

        protected override int MaxEntriesPerRequest
        {
            get
            {
                int maxEntriesPerRequest = Task.Activity.Device.Model.EventLogbookMaxEntriesPerRequest;
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : NonMetrologicalEventsMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrEventLogbookEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrEventLogbookCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _currentToIndex = toIndex.Date.AddDays(1).AddSeconds(-1);
            SearchSession.ToIndex = _currentToIndex;

            SearchSession.FromIndex = ComputeNextFromIndex(_currentToIndex);

            _attrEventLogbookCaptureObjects.SetValue(SearchSession);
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
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological, CollectedItems);
        }
    }
}