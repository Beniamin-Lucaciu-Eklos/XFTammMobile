using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.ItronGallus.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Types.Historical.ItronGallus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class DailyLoadProfileForItronGallusCellDownloader
                : DLMSHistoricalDataDownloader<uint, DLMSItronGallusDailyLoadProfileCaptureObjects, DLMSItronGallusDailyLoadProfileCaptureObjectsSearch>
    {
        private DateTime lastToIndex = DateTime.Now;
        private const int DefaultDailyLoadProfileMaxBuffer = 5;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForItronGallusAttribute _attrDailyLoadProfileCaptureObjects;

        public DailyLoadProfileForItronGallusCellDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileEntriesInUse = new DailyLoadProfileEntriesInUseForUniTSAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForItronGallusAttribute(Task.Adapter.Device);
            _attrDailyLoadProfileCaptureObjects.MustSaveOnDeviceValues = false;
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadDailyLoadProfileEntries = sequencePreLoad.Add(DeviceOperationKind.DLP_G);
            opeReadDailyLoadProfileEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadDailyLoadProfileEntries, _attrDailyLoadProfileEntriesInUse).ConfigureAwait(false);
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
            lastToIndex = toIndex;
            SearchSession.ToIndex = toIndex.ToUnixSeconds();
            SearchSession.FromIndex = 0;
            _attrDailyLoadProfileCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(DateTime.Now.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            /*DateTime toIndex = _fldSearch.Results is not null 
                && _fldSearch.Results.Count > 0
                && (_fldSearch.Results[0].UnixTime.Year != 1970 && _fldSearch.Results[0].UnixTime.Month != 1 && _fldSearch.Results[0].UnixTime.Day != 1)
                ? _fldSearch.Results[0].UnixTime.AddDays(-1) : new DateTime(1970, 1, 1);*/

            //SetupSearchCriteriaCore(toIndex);
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.Results is not null && SearchSession.Results.Count > 0 && lastToIndex != DateTime.MinValue;
        }
        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.DailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, CollectedItems);
            Task.Activity.Device.Historical.LastDailyTotalizersSearchResult.BuildDailyMeasureOutcome(Task.Activity.Device.Model, CollectedItems);
        }
    }
}