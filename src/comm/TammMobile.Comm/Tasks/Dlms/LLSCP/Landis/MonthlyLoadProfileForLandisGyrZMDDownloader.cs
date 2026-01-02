using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Landis
{
    public class MonthlyLoadProfileForLandisGyrZMDDownloader : MonthlyLoadProfileForLandisDownloader
    {
        private MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute _attrBillingProfileCaptureObjects;

        public MonthlyLoadProfileForLandisGyrZMDDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMonthlyLoad");
            _attrBillingProfileCaptureObjects = new MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute(Task.Activity.Device, Task.Activity.ValuesForWriting);
            Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override LoadProfileCaptureObjectsBaseForLandisAttribute CaptureObjectsAttribute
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
