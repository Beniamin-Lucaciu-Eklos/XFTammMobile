using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class MetrologicalEventForFiorentiniIcon250LteDLMSUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObject, DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObjectSearch>
    {
        private const int DefaultMetrologicalLogbookMaxBuffer = 5;
        private MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute _attrMetrologicalLogbookEntriesInUse;
        private MetrologicalEventCounterForUniTSAttribute _attrMetrologicalEventCounter;
        private MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute _attrMetrologicalLogbookCaptureObjects;
        private int _currentToIndex;

        public MetrologicalEventForFiorentiniIcon250LteDLMSUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogbookEntriesInUse = new MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute(Task.Adapter.Device);
            _attrMetrologicalEventCounter = new MetrologicalEventCounterForUniTSAttribute(Task.Adapter.Device);
            _attrMetrologicalLogbookCaptureObjects = new MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(Task.Adapter.Device);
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

            IDeviceOperation opeReadMetrologicalLogbookCounter = sequencePreLoad.Add(DeviceOperationKind.LMC_G);
            opeReadMetrologicalLogbookCounter.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadMetrologicalLogbookCounter, _attrMetrologicalEventCounter)
                .ConfigureAwait(false);
            if (opeReadMetrologicalLogbookCounter.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadMetrologicalLogbookCounter.ResultDescription);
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

        private void SetupSearchCriteriaCore(int toIndex)
        {
            _currentToIndex = toIndex;
            SearchSession.ToIndex = (ushort)_currentToIndex;

            int fromIndex = SearchSession.ToIndex - MaxEntriesPerRequest + 1;
            if (fromIndex < 0)
            {
                fromIndex = 0;
            }
            else if (fromIndex < _attrMetrologicalEventCounter.Value - Task.Activity.Device.Model.MetrologicalLogbookProfileEntriesMaxCount)
            {
                fromIndex = _attrMetrologicalEventCounter.Value - Task.Activity.Device.Model.MetrologicalLogbookProfileEntriesMaxCount;
            }

            SearchSession.FromIndex = (ushort)fromIndex;

            _attrMetrologicalLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(_attrMetrologicalEventCounter.Value);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(SearchSession.FromIndex - 1);
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.ToIndex >= 0 && SearchSession.Results is not null && SearchSession.Results.Count > 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.MetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Metrological, CollectedItems);
        }
    }
}
