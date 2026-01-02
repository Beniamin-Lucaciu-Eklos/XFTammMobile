using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Metersit
{
    public class MetrologicalEventsForMetersitDnGprsDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSMetrologicalEventLogbookCaptureObject, DLMSMetrologicalEventLogbookCaptureObjectSearch>
    {
        private const int DefaultMetrologicalLogbookMaxEntriesPerRequest = 7;
        private MetrologicalLogbookEntriesInUseForUniTSAttribute _attrMetrologicalLogbookEntriesInUse;
        private MetrologicalEventCounterForMetersitDnGprsAttribute _attrMetrologicalEventCounter;
        private MetrologicalLogbookCaptureObjectsForUniTSAttribute _attrMetrologicalLogbookCaptureObjects;
        private int _currentToIndex;
        private int _indexLowerLimit;

        public MetrologicalEventsForMetersitDnGprsDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogbookEntriesInUse = new MetrologicalLogbookEntriesInUseForUniTSAttribute(Task.Adapter.Device);
            _attrMetrologicalEventCounter = new MetrologicalEventCounterForMetersitDnGprsAttribute(Task.Adapter.Device);
            _attrMetrologicalLogbookCaptureObjects = new MetrologicalLogbookCaptureObjectsForUniTSAttribute(Task.Adapter.Device);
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
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultMetrologicalLogbookMaxEntriesPerRequest;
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
                fromIndex = 0;
            SearchSession.FromIndex = (ushort)fromIndex;

            if (SearchSession.FromIndex <= _indexLowerLimit && _indexLowerLimit <= SearchSession.ToIndex)
                SearchSession.FromIndex = (ushort)_indexLowerLimit;

            _attrMetrologicalLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            _indexLowerLimit = _attrMetrologicalEventCounter.Value - Task.Activity.Device.Model.MetrologicalLogbookProfileEntriesMaxCount;
            SetupSearchCriteriaCore(_attrMetrologicalEventCounter.Value);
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
            Task.Activity.Device.Historical.MetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Metrological, CollectedItems);
        }
    }
}