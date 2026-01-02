using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class APK_CTRV8_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<APK_CTRV8_DeviceEventsInfoMapper> _instance = new Lazy<APK_CTRV8_DeviceEventsInfoMapper>(() => new APK_CTRV8_DeviceEventsInfoMapper());
        public new static APK_CTRV8_DeviceEventsInfoMapper Instance => _instance.Value;

        public APK_CTRV8_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            //Rispetto al CTRV8 devo togliere gli eventi di valvola che vanno da 0x60 a 0x63
            Remove(0x60);
            Remove(0x61);
            Remove(0x62);
            Remove(0x63);

            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Perdita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.LeakageDetected, ResourceKeyPrefix = EventsResourcePrefixes.APK_CTRV8 });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Connessione Fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedCommunicationDriver, ResourceKeyPrefix = EventsResourcePrefixes.APK_CTRV8 });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Zero Impulsi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NoConsumptionDetected, ResourceKeyPrefix = EventsResourcePrefixes.APK_CTRV8 });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Comunicazione Centro Fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedCommunicationDriver, ResourceKeyPrefix = EventsResourcePrefixes.APK_CTRV8 });
            Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Comunicazione Centro Riuscita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.SuccessfulCommunicationDriver, ResourceKeyPrefix = EventsResourcePrefixes.APK_CTRV8 });
        }
    }
}
