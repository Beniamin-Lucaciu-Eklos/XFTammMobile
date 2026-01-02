using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Types.Historical.Events.ItronGallus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class MetrologicalEventsForItronGallusCellDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSItronGallusMetrologicalEventLogbookCaptureObject, DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch>
    {
        private const int DefaultMetrologicalLogbookMaxBuffer = 5;
        private MetrologicalLogbookEntriesInUseForUniTSAttribute _attrMetrologicalLogbookEntriesInUse;
        private MetrologicalLogbookCaptureObjectsForItronGallusAttribute _attrMetrologicalLogbookCaptureObjects;
        private int _currentToIndex;

        public MetrologicalEventsForItronGallusCellDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogbookEntriesInUse = new MetrologicalLogbookEntriesInUseForUniTSAttribute(Task.Activity.Adapter.Device);
            _attrMetrologicalLogbookCaptureObjects = new MetrologicalLogbookCaptureObjectsForItronGallusAttribute(Task.Activity.Adapter.Device);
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

        private void SetupSearchCriteriaCore(int toIndex)
        {
            _currentToIndex = toIndex;

            if (_currentToIndex < 0)
                _currentToIndex = 0;

            SearchSession.ToIndex = (ushort)_currentToIndex;
            SearchSession.FromIndex = 0;

            _attrMetrologicalLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(Task.Activity.Device.MetrologicalEventLogbookEntriesCount.IsValid ? (int)Task.Activity.Device.MetrologicalEventLogbookEntriesCount.Value : 65535);
        }

        protected override void SetupNextSearchCriteria()
        {
            int minEventCounter = _currentToIndex - 1;

            if (SearchSession.Results is not null && SearchSession.Results.Count > 0)
            {
                minEventCounter = SearchSession.Results.OrderByDescending(x => x.EventCounter).Last().EventCounter - 1;
            }

            SetupSearchCriteriaCore(minEventCounter);
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.Results is not null && SearchSession.Results.Count > 0 && _currentToIndex > 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.MetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Metrological, CollectedItems);
        }
    }
}