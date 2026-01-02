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
    public class NonMetrologicalEventsForLandisGyrZMDDownloader : NonMetrologicalEventsForLandisDownloader
    {
        private NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute _attrLogbookEventsCaptureObjects;

        public NonMetrologicalEventsForLandisGyrZMDDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingStandardEvents");
            _attrLogbookEventsCaptureObjects = new NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute(Task.Adapter.Device);
            Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        //TODO: per leggere il numero di elementi totali da scaricare? 
        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute CaptureObjectsAttribute
        {
            get
            {
                return _attrLogbookEventsCaptureObjects;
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
            return Task.Activity.ValuesForWriting.Historical.NonMetrologicalEventsSearchResult.SearchCriteria;
        }

        protected override DeviceEventsSearchResult GetDeviceValue()
        {
            return Task.Activity.Device.Historical.NonMetrologicalEventsSearchResult;
        }

        protected override void SetSelector(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            /* TEST */
            //DlmsData fromValue = GMEHelper.BuildClockOctetString(new DateTime(2017, 12, 1, 0, 0, 0));
            //DlmsData toValue = GMEHelper.BuildClockOctetString(new DateTime(2017, 12, 31, 0, 0, 0));
            /* FINE */

            DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
            DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

            DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForLandisSelectiveAccess, fromValue, toValue, new DlmsArray() });

            _attrLogbookEventsCaptureObjects.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}
