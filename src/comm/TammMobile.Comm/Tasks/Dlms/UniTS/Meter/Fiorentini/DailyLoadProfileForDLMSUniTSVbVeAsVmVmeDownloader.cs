using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class DailyLoadProfileForDLMSUniTSVbVeAsVmVmeDownloader
        : DLMSHistoricalDataDownloader<uint, DLMSUniTSVbVeAsVmVmeDailyLoadProfileCaptureObjects, DLMSUniTSVbVeAsVmVmeDailyLoadProfileCaptureObjectsSearch>
    {
        private const int DefaultDailyLoadProfileMaxBuffer = 7;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForVbVeAsVmVmeUniTSAttribute _attrDailyLoadProfileCaptureObjects;

        public DailyLoadProfileForDLMSUniTSVbVeAsVmVmeDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileEntriesInUse = new DailyLoadProfileEntriesInUseForUniTSAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForVbVeAsVmVmeUniTSAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects.MustSaveOnDeviceValues = false;
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadDailyLoadProfileEntries = sequencePreLoad.Add(DeviceOperationKind.DLP_G);
            opeReadDailyLoadProfileEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadDailyLoadProfileEntries, _attrDailyLoadProfileEntriesInUse)
                .ConfigureAwait(false);
            if (opeReadDailyLoadProfileEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadDailyLoadProfileEntries.ResultDescription);
        }

        protected override int MaxEntriesPerRequest
        {
            get
            {
                int maxEntriesPerRequest = Task.Activity.Device.Model.DailyLoadProfileMaxEntriesPerRequest;
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultDailyLoadProfileMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrDailyLoadProfileEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrDailyLoadProfileCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = toIndex.ToUnixSeconds();
            SearchSession.FromIndex = (uint)(SearchSession.ToIndex - MaxEntriesPerRequest * 86400);
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (uint)0;
            _attrDailyLoadProfileCaptureObjects.SetValue(SearchSession);

            Task.Logger.WriteTrace(b => b.Add($"FromIndex: {SearchSession.FromIndex.ValueToString()}"));
            Task.Logger.WriteTrace(b => b.Add($"ToIndex: {SearchSession.ToIndex.ValueToString()}"));
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(DateTime.Now.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(SearchSession.FromIndex.UnixSecondsToUtcTime());
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.ToIndex >= 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.DailyTotalizersSearchResult.BuildDailyMeasureVmVmeOutcome(Task.Activity.Device.Model, CollectedItems);
            Task.Activity.Device.Historical.LastDailyTotalizersSearchResult.BuildDailyMeasureVmVmeOutcome(Task.Activity.Device.Model, CollectedItems);
        }
    }
}
