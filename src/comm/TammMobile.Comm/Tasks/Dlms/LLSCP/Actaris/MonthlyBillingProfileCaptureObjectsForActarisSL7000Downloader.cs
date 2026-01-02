using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Actaris
{
    public class MonthlyBillingProfileCaptureObjectsForActarisSL7000Downloader : HistoricalLoadProfileDataDownloaderForActaris
    {
        private MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute _attrBillingProfileCaptureObjects;

        public MonthlyBillingProfileCaptureObjectsForActarisSL7000Downloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMonthlyLoad");
            _attrBillingProfileCaptureObjects = new MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute(task.Activity.Device, task.Activity.ValuesForWriting);
            Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override LoadProfileCaptureObjectForActarisAttribute CaptureObjectsAttribute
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
            const byte selector = (byte)DLMSSelectorMode.NONE;

            DlmsData parameter = new DlmsStruct(new DlmsData[]{GMEHelper.ClockTypedValueForSelectiveAccess,
                                                               GMEHelper.BuildClockOctetString(DateTime.Now.AddDays(-1)),
                                                               GMEHelper.BuildClockOctetString(DateTime.Now),
                                                               new DlmsArray()});

            _attrBillingProfileCaptureObjects.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
