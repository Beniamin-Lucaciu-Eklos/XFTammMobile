using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Alarms;
using TammMobile.Comm.Dlms.Types.Historical.Alarms;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class AlarmEventsForFiorentiniIcon250LteDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSAlarmLogbookCaptureObject, DLMSAlarmLogbookCaptureObjectSearch>
    {
        private const int DefaultAlarmLogbookMaxBuffer = 5;
        private AlarmLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute _attrAlarmLogbookEntriesInUse;
        private AlarmCounterForUniTSFiorentiniSSMIcon250LteAttribute _attrAlarmCounter;
        private AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute _attrAlarmLogbookCaptureObjects;
        private int _currentToIndex;

        public AlarmEventsForFiorentiniIcon250LteDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");

            _attrAlarmLogbookEntriesInUse = new AlarmLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute(Task.Activity.Adapter.Device);
            _attrAlarmCounter = new AlarmCounterForUniTSFiorentiniSSMIcon250LteAttribute(Task.Activity.Adapter.Device);
            _attrAlarmLogbookCaptureObjects = new AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(Task.Activity.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadAlarmLogbookEntries = sequencePreLoad.Add(DeviceOperationKind.LBE_G);
            opeReadAlarmLogbookEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadAlarmLogbookEntries, _attrAlarmLogbookEntriesInUse)
                .ConfigureAwait(false);
            if (opeReadAlarmLogbookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadAlarmLogbookEntries.ResultDescription);

            IDeviceOperation opeReadAlarmLogbookCounter = sequencePreLoad.Add(DeviceOperationKind.LEC_G);
            opeReadAlarmLogbookCounter.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadAlarmLogbookCounter, _attrAlarmCounter)
                .ConfigureAwait(false);
            if (opeReadAlarmLogbookCounter.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadAlarmLogbookCounter.ResultDescription);
        }

        protected override int MaxEntriesPerRequest
        {
            get
            {
                int maxEntriesPerRequest = Task.Activity.Device.Model.AlarmLogbookMaxEntriesPerRequest;
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultAlarmLogbookMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrAlarmLogbookEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrAlarmLogbookCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(int toIndex)
        {
            _currentToIndex = toIndex;
            SearchSession.ToIndex = (ushort)_currentToIndex;

            int fromIndex = SearchSession.ToIndex - MaxEntriesPerRequest + 1;
            if (fromIndex < 0)
                fromIndex = 0;
            else if (fromIndex < _attrAlarmCounter.Value - Task.Activity.Device.Model.AlarmLogbookProfileEntriesMaxCount)
                fromIndex = _attrAlarmCounter.Value - Task.Activity.Device.Model.AlarmLogbookProfileEntriesMaxCount;

            SearchSession.FromIndex = (ushort)fromIndex;

            _attrAlarmLogbookCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(_attrAlarmCounter.Value);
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
            Task.Activity.Device.Historical.AlarmEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Alarm, CollectedItems);
        }
    }
}
