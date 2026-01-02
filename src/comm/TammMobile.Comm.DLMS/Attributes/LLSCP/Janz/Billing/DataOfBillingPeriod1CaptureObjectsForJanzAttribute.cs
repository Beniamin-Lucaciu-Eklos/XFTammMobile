using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Readings.Janz;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class DataOfBillingPeriod1CaptureObjectsForJanzAttribute : LoadCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MONTHLY_LOAD_PROFILE };

        protected List<DLMSDataOfBillingPeriod1CaptureObjectsForJanz> CaptureObjectsList;
        private DateTime MinDate = new DateTime(2015, 1, 1, 0, 0, 0);

        public DataOfBillingPeriod1CaptureObjectsForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 98, 1, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjectsList = new List<DLMSDataOfBillingPeriod1CaptureObjectsForJanz>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DataOfBillingPeriod1CaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DeviceSearchCriteria value, TammValueException valueException, bool isExpected)
        {
            if (!value.To.HasValue)
                value.To = DateTime.Today;

            value.To = new DateTime(value.To.Value.Year, value.To.Value.Month, value.To.Value.Day, 23, 59, 59);

            base.SetValue(value, valueException, isExpected);


            if (!Value.From.HasValue || Value.From.Value < MinDate)
                Value.From = MinDate;


            const int selector = 1;

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                GMEHelper.ClockTypedValueForSelectiveAccess,
                                                GMEHelper.BuildClockOctetString(Value.From.Value),
                                                GMEHelper.BuildClockOctetString(Value.To.Value),
                                                new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }


        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjectsList.Add(new DLMSDataOfBillingPeriod1CaptureObjectsForJanz(record));
                }
            }
        }

        protected override DeviceReadingsSearchResult BuildResult()
        {
            var searchResult = new DeviceReadingsSearchResult();
            searchResult.SearchCriteria.Acquire(Value);

            if (CaptureObjectsList != null && CaptureObjectsList.Count > 0)
            {
                foreach (DLMSDataOfBillingPeriod1CaptureObjectsForJanz objects in CaptureObjectsList)
                {
                    searchResult.Data.Add(objects.ToDeviceReading());
                }
            }

            return searchResult;
        }
    }
}
