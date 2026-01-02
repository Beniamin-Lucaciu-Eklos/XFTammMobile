using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.Shared.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Reading
{
    public class NonMetrologicalEventsCaptureObjectsForIskraAttribute : EventsCaptureObjectsAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        protected List<EventCaptureObject> CaptureObjectsList;

        public NonMetrologicalEventsCaptureObjectsForIskraAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 98, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjectsList = new List<EventCaptureObject>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalEventsCaptureObjectsForIskraAttribute), SupportedMicroOpeParam, SupportedModelParams);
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

                    DLMSDateTime dlmsDateTime = new DLMSDateTime((byte[])recordData[GMEEventDateTime_Index].Value);
                    cobj.LocalDateTime = dlmsDateTime.Value;

                    cobj.EventCode = Convert.ToInt32(recordData[GMEEventCodeNumber_Index].Value, CultureInfo.InvariantCulture);

                    CaptureObjectsList.Add(cobj);
                }
            }
        }

        protected override DeviceEventsSearchResult BuildResult()
        {
            var searchResult = new DeviceEventsSearchResult();

            List<DeviceEvent> items = CaptureObjectsList.Map(Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.NonMetrological);

            searchResult.Data.AddRange(items);

            return searchResult;
        }
    }
}