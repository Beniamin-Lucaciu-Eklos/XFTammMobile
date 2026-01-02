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
    public class BlackListDevicesForUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSBlackListDevicesCaptureObjec, DLMSBlackListDevicesCaptureObjectSearch>
    {
        private const int DefaultBlackListMaxBuffer = int.MaxValue;
        private BlackListDevicesEntriesInUseForUniTSGatewayAttribute _attrBlackListDevicesEntriesInUse;
        private BlackListDevicesCaptureObjectsForUniTSGatewayAttribute _attrBlackListDevicesCaptureObjects;

        public BlackListDevicesForUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingBlackListReadingsMask");
            _attrBlackListDevicesEntriesInUse = new BlackListDevicesEntriesInUseForUniTSGatewayAttribute(Task.Adapter.Device);
            _attrBlackListDevicesCaptureObjects = new BlackListDevicesCaptureObjectsForUniTSGatewayAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadBlackListEntries = sequencePreLoad.Add(DeviceOperationKind.BLL_G);
            opeReadBlackListEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadBlackListEntries, _attrBlackListDevicesEntriesInUse)
                .ConfigureAwait(false);

            if (opeReadBlackListEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadBlackListEntries.ResultDescription);
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrBlackListDevicesEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrBlackListDevicesCaptureObjects;
            }
        }
        protected override int MaxEntriesPerRequest
        {
            get
            {
                return DefaultBlackListMaxBuffer;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = (ushort)toIndex.ToUnixSeconds();
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (ushort)0;
            _attrBlackListDevicesCaptureObjects.SetValue(SearchSession);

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
            Task.Activity.Device.Historical.BlackListDetectedSearchResult.BuildEnrollingDevicesOutcome(CollectedItems);
        }
    }
}
