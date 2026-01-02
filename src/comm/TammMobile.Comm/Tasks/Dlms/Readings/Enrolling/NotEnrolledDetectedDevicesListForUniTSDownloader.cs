using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling;
using TammMobile.Comm.DLMS.Types.Historical.Enrolling;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Readings.Enrolling
{
    public class NotEnrolledDetectedDevicesListForUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSEnrollingDetectedListCaptureObject, DLMSNotEnrolledDetectedListCaptureObjectSearch>
    {
        private const int DefaultNotEnrolledMaxBuffer = int.MaxValue;
        private NotEnrolledDetectedListEntriesInUseForUniTSGatewayAttribute _attrNotEnrolledDetectedListEntriesInUse;
        private NotEnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute _attrNotEnrolledDetectedListCaptureObjects;

        public NotEnrolledDetectedDevicesListForUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingNotEnrolledDetectedListReadingsMask");
            _attrNotEnrolledDetectedListEntriesInUse = new NotEnrolledDetectedListEntriesInUseForUniTSGatewayAttribute(Task.Adapter.Device);
            _attrNotEnrolledDetectedListCaptureObjects = new NotEnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadNotEnrolledEntries = sequencePreLoad.Add(DeviceOperationKind.NED_G);
            opeReadNotEnrolledEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadNotEnrolledEntries, _attrNotEnrolledDetectedListEntriesInUse)
                .ConfigureAwait(false);

            if (opeReadNotEnrolledEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadNotEnrolledEntries.ResultDescription);
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrNotEnrolledDetectedListEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrNotEnrolledDetectedListCaptureObjects;
            }
        }
        protected override int MaxEntriesPerRequest
        {
            get
            {
                return DefaultNotEnrolledMaxBuffer;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = (ushort)toIndex.ToUnixSeconds();
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (ushort)0;
            _attrNotEnrolledDetectedListCaptureObjects.SetValue(SearchSession);

            Task.Logger.WriteTrace(b => b.Add($"FromIndex: {SearchSession.FromIndex.ValueToString()}"));
            Task.Logger.WriteTrace(b => b.Add($"ToIndex: {SearchSession.ToIndex.ValueToString()}"));
        }

        protected override void SetupSearchCriteria()
        {
            SetupSearchCriteriaCore(DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            //nothing to do here
        }

        protected override bool IsSearchApplicable()
        {
            return SearchSession.ToIndex >= 0;
        }

        protected override void BuildOutcome()
        {
            Task.Activity.Device.Historical.NotEnrolledDetectedSearchResult.BuildEnrollingDevicesOutcome(CollectedItems);
        }
    }
}
