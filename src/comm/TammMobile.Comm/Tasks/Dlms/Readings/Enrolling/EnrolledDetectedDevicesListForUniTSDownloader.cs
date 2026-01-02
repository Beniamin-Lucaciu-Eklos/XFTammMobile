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
    public class EnrolledDetectedDevicesListForUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSEnrollingDetectedListCaptureObject, DLMSEnrolledDetectedListCaptureObjectSearch>
    {
        private const int DefaultEnrolledMaxBuffer = int.MaxValue;
        private EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute _attrEnrolledDetectedListEntriesInUse;
        private EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute _attrEnrolledDetectedListCaptureObjects;

        public EnrolledDetectedDevicesListForUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEnrolledDetectedListReadingsMask");
            _attrEnrolledDetectedListEntriesInUse = new EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute(Task.Adapter.Device);
            _attrEnrolledDetectedListCaptureObjects = new EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEnrolledEntries = sequencePreLoad.Add(DeviceOperationKind.EDL_G);
            opeReadEnrolledEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadEnrolledEntries, _attrEnrolledDetectedListEntriesInUse)
                .ConfigureAwait(false);

            if (opeReadEnrolledEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEnrolledEntries.ResultDescription);
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrEnrolledDetectedListEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrEnrolledDetectedListCaptureObjects;
            }
        }
        protected override int MaxEntriesPerRequest
        {
            get
            {
                return DefaultEnrolledMaxBuffer;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = (ushort)toIndex.ToUnixSeconds();
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (ushort)0;
            _attrEnrolledDetectedListCaptureObjects.SetValue(SearchSession);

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
            Task.Activity.Device.Historical.EnrolledDetectedSearchResult.BuildEnrollingDevicesOutcome(CollectedItems);
        }
    }
}
