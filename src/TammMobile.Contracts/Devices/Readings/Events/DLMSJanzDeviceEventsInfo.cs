using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class DLMSJanzDeviceEventsInfo
    {
        public DeviceEventKind SubGroup { get; protected set; }

        public DLMSJanzEventCode EventCode { get; protected set; }

        public DLMSJanzDeviceEventsInfo(DeviceEventKind subGroup, DLMSJanzEventCode eventCode)
        {
            EventCode = eventCode;
            SubGroup = subGroup;
        }

        public static DLMSJanzDeviceEventsInfo GetDeviceEventsInfo(DeviceEventKind subGroup, byte eventCode)
        {
            DLMSJanzDeviceEventsInfo deviceEventsInfo = DLMSJanzDeviceEventsInfoStore.Instance.GetDLMSJanzEventList(subGroup, eventCode);

            return deviceEventsInfo;
        }

        private class DLMSJanzDeviceEventsInfoStore
        {
            private static readonly Lazy<DLMSJanzDeviceEventsInfoStore> _store = new Lazy<DLMSJanzDeviceEventsInfoStore>(() => new DLMSJanzDeviceEventsInfoStore());

            public static DLMSJanzDeviceEventsInfoStore Instance { get { return _store.Value; } }

            private DLMSJanzDeviceEventsInfoStore()
            {
                StandardEvents = GetEventsInfos(DeviceEventKind.Standard);
                PowerContractEvents = GetEventsInfos(DeviceEventKind.PowerContract);
                FirmwareEvents = GetEventsInfos(DeviceEventKind.Firmware);
                SynchronizationEvents = GetEventsInfos(DeviceEventKind.Synchronization);
                ConfigurationEvents = GetEventsInfos(DeviceEventKind.Configuration);
                DisconnectControlEvents = GetEventsInfos(DeviceEventKind.DisconnectControl);
                PowerFailuresEvents = GetEventsInfos(DeviceEventKind.PowerFailures);
                QualityOfServiceEvents = GetEventsInfos(DeviceEventKind.QualityOfService);
                FraudEvents = GetEventsInfos(DeviceEventKind.Fraud);
                DemandManagementEvents = GetEventsInfos(DeviceEventKind.DemandManagement);
                CommonEvents = GetEventsInfos(DeviceEventKind.Common);
            }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> StandardEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> PowerContractEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> FirmwareEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> SynchronizationEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> ConfigurationEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> DisconnectControlEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> PowerFailuresEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> QualityOfServiceEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> FraudEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> DemandManagementEvents { get; set; }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> CommonEvents { get; set; }

            public DLMSJanzDeviceEventsInfo GetDLMSJanzEventList(DeviceEventKind subGroup, byte eventCode)
            {
                DLMSJanzDeviceEventsInfo deviceEventsInfo = null;

                switch (subGroup)
                {
                    case DeviceEventKind.Standard:
                        StandardEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.PowerContract:
                        PowerContractEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.Firmware:
                        FirmwareEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.Synchronization:
                        SynchronizationEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.Configuration:
                        ConfigurationEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.DisconnectControl:
                        DisconnectControlEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.PowerFailures:
                        PowerFailuresEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.QualityOfService:
                        QualityOfServiceEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.Fraud:
                        FraudEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.DemandManagement:
                        DemandManagementEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                    case DeviceEventKind.Common:
                        CommonEvents.TryGetValue(eventCode, out deviceEventsInfo);
                        break;
                }

                return deviceEventsInfo;
            }

            private Dictionary<byte, DLMSJanzDeviceEventsInfo> GetEventsInfos(DeviceEventKind subGroup)
            {
                Dictionary<byte, DLMSJanzDeviceEventsInfo> eventsInfos = new Dictionary<byte, DLMSJanzDeviceEventsInfo>();

                var eventCodes = DBEnum.DBEnum<DLMSJanzEventCode>.GetConstantsWithDBDescription(subGroup.ToString())
                    .Select(x => x.Key);

                foreach (var eventCode in eventCodes)
                {
                    eventsInfos.Add((byte)eventCode, new DLMSJanzDeviceEventsInfo(subGroup, eventCode));
                }

                return eventsInfos;
            }
        }
    }
}
