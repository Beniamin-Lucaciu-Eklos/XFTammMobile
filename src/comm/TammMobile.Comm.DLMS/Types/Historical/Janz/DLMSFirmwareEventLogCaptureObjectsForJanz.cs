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
    public class DLMSFirmwareEventLogCaptureObjectsForJanz : DLMSFirmwareEventLogCaptureObjects
    {
        public DLMSFirmwareEventLogCaptureObjectsForJanz(object[] rawValues)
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
                MetrologicalFirmwareVersion = ((byte[])RawValues[2]).ToASCIIDecodedStringEmptyIfNull();
            }
            catch
            {
                //nothing to do 
            }
            try
            {
                NonMetrologicalFirmwareVersion = ((byte[])RawValues[3]).ToASCIIDecodedStringEmptyIfNull();
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.Firmware; } }

        protected override string RawDescription { get { return ""; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get
            {
                var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

                if (!MetrologicalFirmwareVersion.IsNullOrWhiteSpace())
                    additionalData.Add(DeviceEventAdditionalInfoKind.MetrologicalFirmwareVersion,
                                        new Tuple<object, object>(MetrologicalFirmwareVersion, null));

                if (!NonMetrologicalFirmwareVersion.IsNullOrWhiteSpace())
                    additionalData.Add(DeviceEventAdditionalInfoKind.NonMetrologicalFirmwareVersion,
                                        new Tuple<object, object>(NonMetrologicalFirmwareVersion, null));

                return additionalData;
            }
        }
    }
}
