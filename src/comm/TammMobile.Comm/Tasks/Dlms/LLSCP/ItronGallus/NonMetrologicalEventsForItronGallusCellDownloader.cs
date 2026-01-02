using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    public class NonMetrologicalEventsForItronGallusCellDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSItronGallusEventLogbookCaptureObjects, DLMSItronGallusEventLogbookCaptureObjectSearch>
    {
        private const int DefaultEventLogbookMaxBuffer = 5;
        private EventLogbookEntriesInUseForUniTSAttribute _attrEventLogbookEntriesInUse;
        private NonMetrologicalEventsCaptureObjectsForItronGallusAttribute _attrEventLogbookCaptureObjects;
        private int _currentToIndex;

        public NonMetrologicalEventsForItronGallusCellDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");
            _attrEventLogbookEntriesInUse = new EventLogbookEntriesInUseForUniTSAttribute(Task.Adapter.Device);
            _attrEventLogbookCaptureObjects = new NonMetrologicalEventsCaptureObjectsForItronGallusAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEventLogbookEntries = sequencePreLoad.Add(DeviceOperationKind.LBE_G);
            opeReadEventLogbookEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadEventLogbookEntries, _attrEventLogbookEntriesInUse).ConfigureAwait(false);
            if (opeReadEventLogbookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogbookEntries.ResultDescription);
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

            if (_currentToIndex < 0)
                _currentToIndex = 0;

            SearchSession.ToIndex = (ushort)_currentToIndex;
            SearchSession.FromIndex = 0;

            _attrEventLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(Task.Activity.Device.EventLogbookEntriesCount.IsValid ? (int)Task.Activity.Device.EventLogbookEntriesCount.Value : 65535);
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
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological, CollectedItems);
        }
    }
}