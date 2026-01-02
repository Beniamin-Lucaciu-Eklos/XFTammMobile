using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Reading;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Iskra
{
    public class MonthlyBillingProfileCaptureObjectsIskraMT880Downloader : HistoricalLoadProfileDataDownloaderForIskra
    {
        private MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute _attrBillingProfileCaptureObjects;

        public MonthlyBillingProfileCaptureObjectsIskraMT880Downloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMonthlyLoad");
            _attrBillingProfileCaptureObjects = new MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute(Task.Adapter.Device, task.Activity.ValuesForWriting);
            Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override LoadProfileCaptureObjectsAttribute CaptureObjectsAttribute
        {
            get
            {
                return _attrBillingProfileCaptureObjects;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return uint.MaxValue;
            }
        }

        protected override DeviceSearchCriteria<DateTime> GetSearchCriteria()
        {
            return Task.Activity.ValuesForWriting.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria;
        }

        protected override DeviceMeasuresSearchResult GetDeviceValue()
        {
            return Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult;
        }

        protected override void SetSelector(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
            DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

            DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForLandisSelectiveAccess, fromValue, toValue, new DlmsArray() });

            _attrBillingProfileCaptureObjects.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
