using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class IGS_CTRV8_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<IGS_CTRV8_DeviceEventsInfoMapper> _instance = new Lazy<IGS_CTRV8_DeviceEventsInfoMapper>(() => new IGS_CTRV8_DeviceEventsInfoMapper());
        public new static IGS_CTRV8_DeviceEventsInfoMapper Instance => _instance.Value;

        public IGS_CTRV8_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Restart apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ColdRestart, ResourceKeyPrefix = EventsResourcePrefixes.IGS_CTRV8 });
            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Rilevato nuovo correttore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.IGS_CTRV8 });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Errore di comunicazione con correttore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteCommunicationModuleError, ResourceKeyPrefix = EventsResourcePrefixes.IGS_CTRV8 });
        }
    }
}
