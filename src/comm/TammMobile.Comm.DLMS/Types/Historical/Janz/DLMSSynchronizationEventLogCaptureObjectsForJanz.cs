using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Readings.Events;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSSynchronizationEventLogCaptureObjectsForJanz : DLMSSynchronizationEventLogCaptureObjects
    {
        public DLMSSynchronizationEventLogCaptureObjectsForJanz(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).Value.ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            EventCode = (string)RawValues[1];

            try
            {
                FormerClock = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[2]).Value.ToDateTime();
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.Synchronization; } }

        protected override string RawDescription { get { return ""; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return BuildAdditionalData(); }
        }

        private Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> BuildAdditionalData()
        {
            var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

            if (FormerClock.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.FormerClock,
                                    new Tuple<object, object>(FormerClock.Value, null));

            return additionalData;
        }
    }
}
