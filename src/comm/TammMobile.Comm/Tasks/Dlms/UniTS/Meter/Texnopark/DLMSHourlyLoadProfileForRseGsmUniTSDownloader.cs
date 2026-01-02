using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTSTexnopark.Readings.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Texnopark
{
    public class DLMSHourlyLoadProfileForRseGsmUniTSDownloader
        : DLMSHistoricalDataDownloader<uint, DLMSFiorentiniRseHourlyLoadProfileCaptureObjects, DLMSFiorentiniRseHourlyLoadProfileCaptureObjectsSearch>
    {
        private const int DefaultHourlyLoadProfileMaxBuffer = 20;

        private HourlyLoadProfileEntriesInUseForRseGsmAttribute _attrHourlyLoadProfileEntriesInUse;
        private HourlyLoadProfileCaptureObjectsForRseGsmAttribute _attrHourlyLoadProfileCaptureObjects;

        public DLMSHourlyLoadProfileForRseGsmUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope) : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingHourlyLoadProfilesMask");
            _attrHourlyLoadProfileEntriesInUse = new HourlyLoadProfileEntriesInUseForRseGsmAttribute(Task.Adapter.Device);
            _attrHourlyLoadProfileCaptureObjects = new HourlyLoadProfileCaptureObjectsForRseGsmAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadHourlyLoadProfileEntries = sequencePreLoad.Add(DeviceOperationKind.HLP_G);

            opeReadHourlyLoadProfileEntries.IsMandatory = true;

            await Task.PerformOperationAsync(opeReadHourlyLoadProfileEntries, _attrHourlyLoadProfileEntriesInUse).ConfigureAwait(false);

            if (opeReadHourlyLoadProfileEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadHourlyLoadProfileEntries.ResultDescription);
        }

        protected override int MaxEntriesPerRequest
        {
            get
            {
                int maxEntriesPerRequest = Task.Activity.Device.Model.HourlyLoadProfileMaxEntriesPerRequest;
                return maxEntriesPerRequest > 0 ? maxEntriesPerRequest : DefaultHourlyLoadProfileMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrHourlyLoadProfileEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrHourlyLoadProfileCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = toIndex.ToUnixSeconds();
            SearchSession.FromIndex = (uint)(SearchSession.ToIndex - (MaxEntriesPerRequest * 3600));
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (uint)0;
            _attrHourlyLoadProfileCaptureObjects.SetValue(SearchSession);
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(SearchSession.FromIndex.UnixSecondsToUtcTime());
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.ToIndex >= 0 && SearchSession.Results is not null && SearchSession.Results.Count > 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.HourlyQbTracesSearchResult.BuildHourlyMeasureOutcome(Task.Activity.Device.Model, CollectedItems);
        }
    }
}
