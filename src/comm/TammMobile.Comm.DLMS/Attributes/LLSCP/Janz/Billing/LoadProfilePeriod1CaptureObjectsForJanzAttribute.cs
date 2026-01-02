using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Readings.Janz;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class LoadProfilePeriod1CaptureObjectsForJanzAttribute : LoadCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LOAD_PROFILE };

        protected List<DLMSLoadProfileCaptureObjectsForJanz> CaptureObjects;
        private DateTime MinDate = DateTime.Now;

        private DeviceReadingSamplingKind? SamplingKind;
        private uint? SamplingPeriod;

        public LoadProfilePeriod1CaptureObjectsForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 99, 1, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjects = new List<DLMSLoadProfileCaptureObjectsForJanz>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoadProfilePeriod1CaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DeviceSearchCriteria value, TammValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);


            const int selector = 1;

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                GMEHelper.ClockTypedValueForSelectiveAccess,
                                                GMEHelper.BuildClockOctetString(Value.From.Value),
                                                GMEHelper.BuildClockOctetString(Value.To.Value),
                                                new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public void SetSamplingParameters(DeviceReadingSamplingKind samplingKind, uint? samplingPeriod)
        {
            SamplingKind = samplingKind;
            SamplingPeriod = samplingPeriod;
        }


        protected override void OnAcquireValue(object value)
        {
            DeviceReadingSamplingKind samplingKind = SamplingKind.HasValue
                ? SamplingKind.Value
                : DeviceReadingSamplingKind.QuarterHourly;

            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjects.Add(new DLMSLoadProfileCaptureObjectsForJanz(record, samplingKind, SamplingPeriod));
                }
            }
        }

        protected override DeviceReadingsSearchResult BuildResult()
        {
            DeviceReadingsSearchResult searchResult = new DeviceReadingsSearchResult();
            searchResult.SearchCriteria.Acquire(Value);

            if (CaptureObjects != null && CaptureObjects.Count > 0)
            {
                foreach (DLMSLoadProfileCaptureObjectsForJanz objects in CaptureObjects)
                {
                    searchResult.Data.Add(objects.ToDeviceReading());
                }
            }

            return searchResult;
        }
    }
}
