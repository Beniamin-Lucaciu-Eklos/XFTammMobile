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
    public class WhiteListDevicesForUniTSDownloader
        : DLMSHistoricalDataDownloader<ushort, DLMSWhiteListDevicesCaptureObjec, DLMSWhiteListDevicesCaptureObjectSearch>
    {
        private const int DefaultWhiteListMaxBuffer = int.MaxValue;
        private WhiteListDevicesEntriesInUseForUniTSGatewayAttribute _attrWhiteListDevicesEntriesInUse;
        private WhiteListDevicesCaptureObjectsForUniTSGatewayAttribute _attrWhiteListDevicesCaptureObjects;

        public WhiteListDevicesForUniTSDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingWhiteListReadingsMask");
            _attrWhiteListDevicesEntriesInUse = new WhiteListDevicesEntriesInUseForUniTSGatewayAttribute(Task.Adapter.Device);
            _attrWhiteListDevicesCaptureObjects = new WhiteListDevicesCaptureObjectsForUniTSGatewayAttribute(Task.Adapter.Device);
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override async Task PerformPreLoadSequenceAsync()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadWhiteListEntries = sequencePreLoad.Add(DeviceOperationKind.WHL_G);
            opeReadWhiteListEntries.IsMandatory = true;
            await Task.PerformOperationAsync(opeReadWhiteListEntries, _attrWhiteListDevicesEntriesInUse)
                .ConfigureAwait(false);

            if (opeReadWhiteListEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadWhiteListEntries.ResultDescription);
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrWhiteListDevicesEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrWhiteListDevicesCaptureObjects;
            }
        }
        protected override int MaxEntriesPerRequest
        {
            get
            {
                return DefaultWhiteListMaxBuffer;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            SearchSession.ToIndex = (ushort)toIndex.ToUnixSeconds();
            SearchSession.FromIndex = SearchSession.FromIndex >= 0 ? SearchSession.FromIndex : (ushort)0;
            _attrWhiteListDevicesCaptureObjects.SetValue(SearchSession);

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
            Task.Activity.Device.Historical.WhiteListDetectedSearchResult.BuildEnrollingDevicesOutcome(CollectedItems);
        }
    }
}
