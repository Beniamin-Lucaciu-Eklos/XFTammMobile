using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    /// <summary>
    /// Mapper per ITRON_GALLUS modello R1, ovvero con versione firmware inferiore a 2.16
    /// </summary>
    public class ITRON_GALLUS_DeviceEventsInfoMapper : ITRON_COMPACT_DeviceEventsInfoMapper
    {
        //Facciamo derivare da ITRON_COMPACT_DeviceEventsInfoMapper per evitare di duplicare il codice, visto che i due modelli sono molto simili.
        //Sistemiamo solo gli eventi in aggiunta o che si differenziano

        private static readonly Lazy<ITRON_GALLUS_DeviceEventsInfoMapper> _instance = new Lazy<ITRON_GALLUS_DeviceEventsInfoMapper>(() => new ITRON_GALLUS_DeviceEventsInfoMapper());
        public new static ITRON_GALLUS_DeviceEventsInfoMapper Instance => _instance.Value;

        public ITRON_GALLUS_DeviceEventsInfoMapper()
            : base()
        {
            Add(0x4, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Oscillator failure in comm board", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x102, new DeviceEventInfoV1 { RawCode = "258", RawDescription = "Time synchronization applied", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x107, new DeviceEventInfoV1 { RawCode = "263", RawDescription = "Root block restored from mirror", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x116, new DeviceEventInfoV1 { RawCode = "278", RawDescription = "Unauthorized battery change event", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x117, new DeviceEventInfoV1 { RawCode = "279", RawDescription = "Battery Disconnection", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x146, new DeviceEventInfoV1 { RawCode = "326", RawDescription = "Non-MID event log 90%", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegister90, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x147, new DeviceEventInfoV1 { RawCode = "327", RawDescription = "Non-MID event log full", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x148, new DeviceEventInfoV1 { RawCode = "328", RawDescription = "Non-MID event log cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x172, new DeviceEventInfoV1 { RawCode = "370", RawDescription = "Time synchronization status overflow", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x173, new DeviceEventInfoV1 { RawCode = "371", RawDescription = "Meter Oscillator failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });
            Add(0x1F9, new DeviceEventInfoV1 { RawCode = "505", RawDescription = "Non authorized metrological battery disconnection event", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.ITRON_GALLUS });

            //I seguenti eventi non sono presenti nel modello ITRON_GALLUS
            Remove(0x103);
            Remove(0x14A);
            Remove(0x153);
            Remove(0x154);
            Remove(0x155);
            Remove(0x156);
        }
    }
}
