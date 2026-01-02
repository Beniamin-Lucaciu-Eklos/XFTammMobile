using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Readings.Events
{
    public class NonMetrologicalEventsForUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSEventLogbookCaptureObjects, DLMSEventLogbookCaptureObjectSearch>
    {
        private const int DefaultEventLogbookMaxBuffer = 7;
        private EventLogbookEntriesInUseForUniTSAttribute _attrEventLogbookEntriesInUse;
        private NonMetrologicalEventCounterForUniTSAttribute _attrEventCounter;
        private NonMetrologicalEventsCaptureObjectsForUniTSAttribute _attrEventLogbookCaptureObjects;
        private int _currentToIndex;
        private int _indexLowerLimit;

        public NonMetrologicalEventsForUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");

            _attrEventLogbookEntriesInUse = new EventLogbookEntriesInUseForUniTSAttribute(Task.Activity.Adapter.Device);
            _attrEventCounter = new NonMetrologicalEventCounterForUniTSAttribute(Task.Activity.Adapter.Device);
            _attrEventLogbookCaptureObjects = new NonMetrologicalEventsCaptureObjectsForUniTSAttribute(Task.Activity.Adapter.Device);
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
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultEventLogbookMaxBuffer;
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

        private void SetupSearchCriteriaCore(int toIndex)
        {
            _currentToIndex = toIndex;
            SearchSession.ToIndex = (ushort)_currentToIndex;

            int fromIndex = SearchSession.ToIndex - MaxEntriesPerRequest + 1;
            if (fromIndex < 0)
                fromIndex = 0;
            SearchSession.FromIndex = (ushort)fromIndex;

            if (SearchSession.FromIndex <= _indexLowerLimit && _indexLowerLimit <= SearchSession.ToIndex)
                SearchSession.FromIndex = (ushort)_indexLowerLimit;

            _attrEventLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            _indexLowerLimit = _attrEventCounter.Value - Task.Activity.Device.Model.EventLogbookProfileEntriesMaxCount;
            SetupSearchCriteriaCore(_attrEventCounter.Value);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(SearchSession.FromIndex - 1);
        }

        protected override bool IsSearchApplicable()
        {
            return _currentToIndex >= 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological, CollectedItems);
        }
    }
}