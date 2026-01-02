using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading
{
    public class NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute : DLMSAttribute<DeviceSearchCriteria<ushort>>
    {
        private static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        private static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        private const int EventDateTimeIndex = 2;
        private const int EventDeviceDataIndex = 0;
        private const int EventCodeNumberIndex = 0;

        protected List<EventCaptureObject> CaptureObjectsList;

        public NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 98, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            CaptureObjectsList = new List<EventCaptureObject>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            DateTime currentLocalTime = new DateTime(2000, 1, 1);

            if (records is not null && records.Length > 0)
            {
                for (int i = records.Length - 1; i >= 0; i--)
                {
                    var cobj = new EventCaptureObject();

                    DlmsData recordData = (DlmsData)records[i];

                    DlmsData[] eventObj = (DlmsData[])recordData.Value;
                    byte[] date = (byte[])eventObj[EventDateTimeIndex].Value;

                    cobj.LocalDateTime = GMEHelper.getTimestampEventForActaris(currentLocalTime, date);
                    currentLocalTime = cobj.LocalDateTime;

                    DlmsData[] eventData = (DlmsData[])eventObj[EventDeviceDataIndex].Value;
                    cobj.EventCode = Convert.ToInt32(eventData[EventCodeNumberIndex].Value, CultureInfo.InvariantCulture);

                    CaptureObjectsList.Insert(0, cobj);
                }
            }
        }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected DeviceEventsSearchResult BuildResult()
        {
            var searchResult = new DeviceEventsSearchResult();

            List<DeviceEvent> items = CaptureObjectsList.Map(Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological);

            searchResult.Data.AddRange(items);

            return searchResult;
        }

        public override DeviceSearchCriteria<ushort> Value { get; protected set; }
    }
}
