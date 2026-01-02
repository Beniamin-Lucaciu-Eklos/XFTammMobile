using System;
using TammMobile.Core.Devices.Models;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace TammMobile.Core.Devices.Values.Historical.Logbooks.Events
{
    public class UIEvent
    {
        public UIEvent(DeviceEvent deviceEvent, string hesProtocolCode, DeviceModelKind modelKind)
        {
            DeviceEvent = deviceEvent;
            HesProtocolCode = hesProtocolCode;
            ModelKind = modelKind;

            Initialize();
        }

        private void Initialize()
        {
            LocalTimestamp = DeviceEvent.Timestamp;

            LocalizedEventDescription = BuildLocalizedEventDescription(HesProtocolCode, ModelKind, DeviceEvent);
        }

        protected DeviceEvent DeviceEvent { get; }

        protected string HesProtocolCode { get; }

        protected DeviceModelKind ModelKind { get; }

        public DateTime LocalTimestamp { get; set; }

        public string LocalizedEventDescription { get; set; }

        public string LocalTimeDescription
        {
            get
            {
                return LocalTimestamp.AsFormattedDateTimeString();
            }
        }

        public static string BuildLocalizedEventDescription(string hesProtocolCode, DeviceModelKind modelKind, DeviceEvent deviceEvent)
        {
            if (deviceEvent == null)
                return string.Empty;

            string localizedDescription = DeviceEventsMapper.GetLocalizedResourceOrDefault
            (
               hesProtocolCode,
               deviceEvent.Code,
               deviceEvent.Info.Queue ?? MdmDeviceEventQueue.NonMetrological
            );

            var timing = deviceEvent.Info.Timing;
            TrnStringBuilder sb = new TrnStringBuilder()
                                     .Separator(null)
                                     .Add(localizedDescription)
                                     .AddIf(condition: timing == MdmDeviceEventTiming.Start || timing == MdmDeviceEventTiming.End,
                                           value: () => $" {ResourcesHelper.GetLocalizedDBDescription(timing)}");
            var eventCode = deviceEvent.Info.RawCode;
            sb.AddLine().AddIf(!eventCode.IsNullOrWhiteSpace(), () => $"({eventCode})");
            return sb;
        }
    }
}
