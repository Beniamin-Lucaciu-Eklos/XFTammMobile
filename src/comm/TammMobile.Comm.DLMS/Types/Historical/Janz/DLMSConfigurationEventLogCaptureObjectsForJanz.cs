using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Readings.Events;
using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSConfigurationEventLogCaptureObjectsForJanz : DLMSConfigurationEventLogCaptureObjects
    {
        public DLMSConfigurationEventLogCaptureObjectsForJanz(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).Value.ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            EventCode = (string)RawValues[1];
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.Configuration; } }

        protected override string RawDescription { get { return ""; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>(); }
        }
    }
}
