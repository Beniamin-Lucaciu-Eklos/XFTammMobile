using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class EGICON_CTR_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<EGICON_CTR_DeviceEventsInfoMapper> _instance = new Lazy<EGICON_CTR_DeviceEventsInfoMapper>(() => new EGICON_CTR_DeviceEventsInfoMapper());
        public static EGICON_CTR_DeviceEventsInfoMapper Instance => _instance.Value;

        public EGICON_CTR_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Programmazione fallita o mancata chiusura della stessa", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed, ResourceKeyPrefix = null });
            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Guasto apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = null });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Guasto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = null });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Guasto T", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = null });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Apparato da configurare", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationFailed, ResourceKeyPrefix = null });
            Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Apparato funzionante : stato Normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = null });
            Add(0x86, new DeviceEventInfoV1 { RawCode = "134", RawDescription = "Apparato in configurazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = null });
            Add(0x8D, new DeviceEventInfoV1 { RawCode = "141", RawDescription = "EGICON evento 8D", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = null });
            Add(0x8E, new DeviceEventInfoV1 { RawCode = "142", RawDescription = "EGICON evento 8E", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = null });
        }
    }
}
