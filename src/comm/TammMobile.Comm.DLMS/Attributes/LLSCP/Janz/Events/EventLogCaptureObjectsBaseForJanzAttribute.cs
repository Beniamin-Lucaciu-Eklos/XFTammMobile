using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Readings.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public abstract class EventLogCaptureObjectsBaseForJanzAttribute : DLMSAttribute<DeviceSearchCriteria>
    {
        protected List<DLMSEventLogCaptureObjectsBase> CaptureObjects;
        private DateTime MinDate = new DateTime(2015, 1, 1, 0, 0, 0);

        protected abstract DLMSEventLogCaptureObjectsBase ParseCaptureObject(object[] rawValue);

        public EventLogCaptureObjectsBaseForJanzAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            CaptureObjects = new List<DLMSEventLogCaptureObjectsBase>();
        }

        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjects.Add(ParseCaptureObject(record));
                }
            }
        }

        public override void SetValue(DeviceSearchCriteria value, TammValueException valueException, bool isExpected)
        {
            if (!value.To.HasValue)
                value.To = DateTime.Today;

            base.SetValue(value, valueException, isExpected);


            if (!Value.From.HasValue || Value.From.Value < MinDate)
                Value.From = MinDate;

            const int selector = 1;

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                GMEHelper.ClockTypedValueForSelectiveAccess,
                                                GMEHelper.BuildClockOctetString(Value.From.Value),
                                                GMEHelper.BuildClockOctetString(Value.To.Value),
                                                new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DeviceSearchCriteria Value { get; protected set; }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected DeviceEventsSearchResult BuildResult()
        {
            DeviceEventsSearchResult searchResult = new DeviceEventsSearchResult();
            searchResult.SearchCriteria.Acquire(Value);

            if (CaptureObjects != null && CaptureObjects.Count > 0)
            {
                foreach (DLMSEventLogCaptureObjectsBase objects in CaptureObjects)
                {
                    searchResult.Data.Add(objects.ToDeviceEvent());
                }
            }

            return searchResult;
        }
    }
}
