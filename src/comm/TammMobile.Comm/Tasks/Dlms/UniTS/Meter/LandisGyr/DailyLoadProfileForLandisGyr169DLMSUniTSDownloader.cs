using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr
{
    public class DailyLoadProfileForLandisGyr169DLMSUniTSDownloader
        : DLMSHistoricalDataDownloader<uint, DLMSDailyLoadProfileCaptureObjects, DLMSDailyLoadProfileCaptureObjectsSearch>
    {
        private static DateTime MaxToIndex = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(1);
        private static DateTime MinFromIndex = new DateTime(1970, 1, 1, 0, 0, 0);
        private DateTime LastFromIndex = MinFromIndex;
        private const int DefaultDailyLoadProfileMaxBuffer = 5;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForUniTSAttribute _attrDailyLoadProfileCaptureObjects;

        public DailyLoadProfileForLandisGyr169DLMSUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileEntriesInUse = new DailyLoadProfileEntriesInUseForUniTSAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForUniTSAttribute(Task.Adapter.Device);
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

        private void SetupSearchCriteriaCore(DateTime fromIndex)
        {
            LastFromIndex = fromIndex;
            SearchSession.FromIndex = fromIndex.ToUnixSeconds();
            SearchSession.ToIndex = MaxToIndex.ToUnixSeconds();
            _attrDailyLoadProfileCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(MinFromIndex);
        }

        protected override void SetupNextSearchCriteria()
        {
            DateTime fromIndex = MaxToIndex;

            if (SearchSession.Results is not null
                && SearchSession.Results.Count > 0)
            {
                int lastIndex = SearchSession.Results.Count - 1;
                DateTime lastResult = SearchSession.Results[lastIndex].LocalDateTime;
                fromIndex = new DateTime(lastResult.Year, lastResult.Month, lastResult.Day, 0, 0, 0).AddDays(1);
            }

            SetupSearchCriteriaCore(fromIndex);
        }
                
        protected override bool IsSearchApplicable()
        {
            return SearchSession.Results is not null && SearchSession.Results.Count > 0 && LastFromIndex < MaxToIndex;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.DailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, CollectedItems);
            Task.Activity.Device.Historical.LastDailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, CollectedItems);
        }
    }
}