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
    public class DLMSDemandManagementEventLogCaptureObjectsForJanz : DLMSDemandManagementEventLogCaptureObjects
    {
        public DLMSDemandManagementEventLogCaptureObjectsForJanz(object[] rawValues)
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
                DeviceReadingSample sample = new DeviceReadingSample(DeviceMeasureKind.ApparentPower);
                sample.Value = (uint)RawValues[2];
                sample.UnitMeasure = UnitMeasure.VA;
                sample.Representation = DeviceMeasureRepresentation.Demand;
                sample.ApplyDeviceValueConversionIfNeeded();

                CurrentlyApparentPowerThreshold = sample.Value;
                CurrentlyApparentPowerThresholdUnitMeasure = sample.UnitMeasure;
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.DemandManagement; } }

        protected override string RawDescription { get { return ""; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return BuildAdditionalData(); }
        }

        private Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> BuildAdditionalData()
        {
            var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

            if (CurrentlyApparentPowerThreshold.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.CurrentlyApparentPowerThreshold,
                                    new Tuple<object, object>(CurrentlyApparentPowerThreshold.Value,
                                                                CurrentlyApparentPowerThresholdUnitMeasure.HasValue
                                                                ? CurrentlyApparentPowerThresholdUnitMeasure.Value
                                                                : (UnitMeasure?)null));

            return additionalData;
        }
    }
}
