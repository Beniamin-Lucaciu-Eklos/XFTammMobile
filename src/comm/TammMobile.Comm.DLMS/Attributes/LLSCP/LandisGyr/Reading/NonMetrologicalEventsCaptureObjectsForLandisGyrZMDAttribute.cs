using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.Shared.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading
{
    public class NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute : DLMSAttribute<DeviceSearchCriteria<ushort>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        protected List<EventCaptureObject> CaptureObjectsList;

        public int EventDateTime_Index = 0;
        public int EventCodeNumber_Index = 2;

        public NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 99, 98, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            CaptureObjectsList = new List<EventCaptureObject>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalEventsCaptureObjectsForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            if (records is not null && records.Length > 0)
            {
                foreach (DlmsData record in records)
                {
                    var cobj = new EventCaptureObject();

                    DlmsData[] recordData = (DlmsData[])record.Value;

                    DLMSDateTime dlmsDateTime = new DLMSDateTime((byte[])recordData[EventDateTime_Index].Value);
                    cobj.LocalDateTime = dlmsDateTime.Value;

                    cobj.EventCode = Convert.ToInt32(recordData[EventCodeNumber_Index].Value, CultureInfo.InvariantCulture);

                    CaptureObjectsList.Add(cobj);
                }
            }
        }

        protected DeviceEventsSearchResult BuildResult()
        {
            var searchResult = new DeviceEventsSearchResult();

            List<DeviceEvent> items = CaptureObjectsList.Map(Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological);

            searchResult.Data.AddRange(items);

            return searchResult;
        }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        public override DeviceSearchCriteria<ushort> Value { get; protected set; }
    }
}
