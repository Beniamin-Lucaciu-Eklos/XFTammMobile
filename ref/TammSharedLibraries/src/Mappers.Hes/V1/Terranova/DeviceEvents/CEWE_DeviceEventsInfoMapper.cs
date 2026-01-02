using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CEWE_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<CEWE_DeviceEventsInfoMapper> _instance = new Lazy<CEWE_DeviceEventsInfoMapper>(() => new CEWE_DeviceEventsInfoMapper());
        public static CEWE_DeviceEventsInfoMapper Instance => _instance.Value;

        public CEWE_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0001, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "Single phase reverse energy direction", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0002, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Time set", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0003, new DeviceEventInfoV1 { RawCode = "3", RawDescription = "Registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0004, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Logger has been reset", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0005, new DeviceEventInfoV1 { RawCode = "5", RawDescription = "Supply lost", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0006, new DeviceEventInfoV1 { RawCode = "6", RawDescription = "Historical registers cleared (all billing periods cleared)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ResetHistoricalData, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0007, new DeviceEventInfoV1 { RawCode = "7", RawDescription = "Historical period finished and MD-registers reset (Billing period reset)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ResetHistoricalData, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0008, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "All MD-registers cleared due to configuration changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0009, new DeviceEventInfoV1 { RawCode = "9", RawDescription = "Logger cleared due to configuration changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x000E, new DeviceEventInfoV1 { RawCode = "E", RawDescription = "Voltage interruption", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x000F, new DeviceEventInfoV1 { RawCode = "F", RawDescription = "Voltage sag", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0010, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Voltage swell", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0011, new DeviceEventInfoV1 { RawCode = "11", RawDescription = "Voltage below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0012, new DeviceEventInfoV1 { RawCode = "12", RawDescription = "Voltage exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0013, new DeviceEventInfoV1 { RawCode = "13", RawDescription = "Power factor below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0014, new DeviceEventInfoV1 { RawCode = "14", RawDescription = "Voltage unbalance", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0015, new DeviceEventInfoV1 { RawCode = "15", RawDescription = "Current unbalance", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0016, new DeviceEventInfoV1 { RawCode = "16", RawDescription = "Active power below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0017, new DeviceEventInfoV1 { RawCode = "17", RawDescription = "Active power exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0018, new DeviceEventInfoV1 { RawCode = "18", RawDescription = "Voltage THD exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x0019, new DeviceEventInfoV1 { RawCode = "19", RawDescription = "Current THD exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x001A, new DeviceEventInfoV1 { RawCode = "1A", RawDescription = "Single harmonic on voltage exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x001B, new DeviceEventInfoV1 { RawCode = "1B", RawDescription = "Single harmonic on current exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x001C, new DeviceEventInfoV1 { RawCode = "1C", RawDescription = "Digital input pulse length too long", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x001D, new DeviceEventInfoV1 { RawCode = "1D", RawDescription = "Digital input pulse length too short", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x001E, new DeviceEventInfoV1 { RawCode = "1E", RawDescription = "Voltage phase failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002A, new DeviceEventInfoV1 { RawCode = "2A", RawDescription = "Meter configuration altered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChange, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002B, new DeviceEventInfoV1 { RawCode = "2B", RawDescription = "Meter calibration altered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChange, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002C, new DeviceEventInfoV1 { RawCode = "2C", RawDescription = "Meter initialised", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002D, new DeviceEventInfoV1 { RawCode = "2D", RawDescription = "Reverse running", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002E, new DeviceEventInfoV1 { RawCode = "2E", RawDescription = "Meter firmware upgrade", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresUpdatingStart, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x002F, new DeviceEventInfoV1 { RawCode = "2F", RawDescription = "Time to change battery", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03E8, new DeviceEventInfoV1 { RawCode = "3E8", RawDescription = "Energy registers corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03E9, new DeviceEventInfoV1 { RawCode = "3E9", RawDescription = "Communication module config.corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03EA, new DeviceEventInfoV1 { RawCode = "3EA", RawDescription = "I/O module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03EB, new DeviceEventInfoV1 { RawCode = "3EB", RawDescription = "Measuring module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03EC, new DeviceEventInfoV1 { RawCode = "3EC", RawDescription = "Measuring module initialisation corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03ED, new DeviceEventInfoV1 { RawCode = "3ED", RawDescription = "Measuring module calibration corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03EE, new DeviceEventInfoV1 { RawCode = "3EE", RawDescription = "Main module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03EF, new DeviceEventInfoV1 { RawCode = "3EF", RawDescription = "Historical period corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03F0, new DeviceEventInfoV1 { RawCode = "3F0", RawDescription = "MD-register corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
            Add(0x03F1, new DeviceEventInfoV1 { RawCode = "3F1", RawDescription = "Measuring module faulty", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CEWE });
        }
    }
}
