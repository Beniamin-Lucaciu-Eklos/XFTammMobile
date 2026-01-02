using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.DLMS.Attributes.UniTSWaterTech.Readings;
using TammMobile.Comm.DLMS.Types.Historical.LoadProfile;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Watertech
{
    public class DailyLoadProfileForWatertechNtcDLMSUniTSVbVeAsVmVmeDownloader
        : DLMSHistoricalDataDownloader<uint, DLMSDailyLoadProfileWaterTechNtcVbVeAsVmVmeCaptureObjects, DLMSDailyLoadProfileWaterTechNtcVbVeAsVmVmeCaptureObjectsSearch>
    {
        private const int DefaultDailyLoadProfileMaxBuffer = 5;
        private DailyLoadProfileCaptureObjectsForWaterTechNtcVbVeAsVmVmeUniTSAttribute _attrDailyLoadProfileCaptureObjects;

        public DailyLoadProfileForWatertechNtcDLMSUniTSVbVeAsVmVmeDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForWaterTechNtcVbVeAsVmVmeUniTSAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects.MustSaveOnDeviceValues = false;
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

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
                return (uint)Task.Adapter.Device.Model.DailyLoadProfileEntriesMaxCount;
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
            SetupSearchCriteriaCore(DateTime.Now.Date);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(SearchSession.FromIndex.UnixSecondsToUtcTime().AddDays(-1));
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.ToIndex >= 0 && (IsFirstSearch || SearchSession.Results.Count > 0);
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.DailyTotalizersSearchResult.BuildDailyMeasureVmVmeOutcome(Task.Activity.Device.Model, CollectedItems);
            Task.Activity.Device.Historical.LastDailyTotalizersSearchResult.BuildDailyMeasureVmVmeOutcome(Task.Activity.Device.Model, CollectedItems);
        }
    }
}
