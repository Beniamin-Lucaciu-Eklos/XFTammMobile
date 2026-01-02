using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class LANDISGYR_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<LANDISGYR_DeviceEventsInfoMapper> _instance = new Lazy<LANDISGYR_DeviceEventsInfoMapper>(() => new LANDISGYR_DeviceEventsInfoMapper());
        public static LANDISGYR_DeviceEventsInfoMapper Instance => _instance.Value;

        public LANDISGYR_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno DEC
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x02, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "All energy registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x03, new DeviceEventInfoV1 { RawCode = "3", RawDescription = "Stored values and/or load profile cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x04, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Event log profile cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x05, new DeviceEventInfoV1 { RawCode = "5", RawDescription = "Battery voltage low", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x07, new DeviceEventInfoV1 { RawCode = "7", RawDescription = "Battery ok", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x08, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Billing period reset", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x09, new DeviceEventInfoV1 { RawCode = "9", RawDescription = "Daylight saving time enabled or disabled", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x0A, new DeviceEventInfoV1 { RawCode = "A", RawDescription = "Clock adjusted (old time/date)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x0B, new DeviceEventInfoV1 { RawCode = "B", RawDescription = "Clock adjusted (new time/date)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x0C, new DeviceEventInfoV1 { RawCode = "C", RawDescription = "Status of control input changed to OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x0D, new DeviceEventInfoV1 { RawCode = "D", RawDescription = "Status of control input changed to ON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x11, new DeviceEventInfoV1 { RawCode = "11", RawDescription = "Undervoltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x12, new DeviceEventInfoV1 { RawCode = "12", RawDescription = "Undervoltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x13, new DeviceEventInfoV1 { RawCode = "13", RawDescription = "Undervoltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x14, new DeviceEventInfoV1 { RawCode = "14", RawDescription = "Overvoltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x15, new DeviceEventInfoV1 { RawCode = "15", RawDescription = "Overvoltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x16, new DeviceEventInfoV1 { RawCode = "16", RawDescription = "Overvoltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x17, new DeviceEventInfoV1 { RawCode = "17", RawDescription = "Power down", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x18, new DeviceEventInfoV1 { RawCode = "18", RawDescription = "Power up", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x19, new DeviceEventInfoV1 { RawCode = "19", RawDescription = "Overcurrent L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x1A, new DeviceEventInfoV1 { RawCode = "1A", RawDescription = "Overcurrent L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x1B, new DeviceEventInfoV1 { RawCode = "1B", RawDescription = "Overcurrent L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x1C, new DeviceEventInfoV1 { RawCode = "1C", RawDescription = "Overcurrent neutral", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x1F, new DeviceEventInfoV1 { RawCode = "1F", RawDescription = "Power factor monitor 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x20, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Power factor monitor 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x21, new DeviceEventInfoV1 { RawCode = "21", RawDescription = "Demand monitor 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x22, new DeviceEventInfoV1 { RawCode = "22", RawDescription = "Demand monitor 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x23, new DeviceEventInfoV1 { RawCode = "23", RawDescription = "Demand monitor 3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x24, new DeviceEventInfoV1 { RawCode = "24", RawDescription = "Demand monitor 4", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x25, new DeviceEventInfoV1 { RawCode = "25", RawDescription = "Demand monitor 5", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x26, new DeviceEventInfoV1 { RawCode = "26", RawDescription = "Demand monitor 6", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x27, new DeviceEventInfoV1 { RawCode = "27", RawDescription = "Demand monitor 7", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x28, new DeviceEventInfoV1 { RawCode = "28", RawDescription = "Demand monitor 8", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x2D, new DeviceEventInfoV1 { RawCode = "2D", RawDescription = "Error register cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x31, new DeviceEventInfoV1 { RawCode = "31", RawDescription = "Missing voltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x32, new DeviceEventInfoV1 { RawCode = "32", RawDescription = "Missing voltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x33, new DeviceEventInfoV1 { RawCode = "33", RawDescription = "Missing voltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x37, new DeviceEventInfoV1 { RawCode = "37", RawDescription = "Current without voltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x38, new DeviceEventInfoV1 { RawCode = "38", RawDescription = "Current without voltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x39, new DeviceEventInfoV1 { RawCode = "39", RawDescription = "Current without voltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x3B, new DeviceEventInfoV1 { RawCode = "3B", RawDescription = "All registers and profiles cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x42, new DeviceEventInfoV1 { RawCode = "42", RawDescription = "Invalid clock", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x4A, new DeviceEventInfoV1 { RawCode = "4A", RawDescription = "Backup memory access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x4B, new DeviceEventInfoV1 { RawCode = "4B", RawDescription = "Measuring system access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x4C, new DeviceEventInfoV1 { RawCode = "4C", RawDescription = "Time device access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x4D, new DeviceEventInfoV1 { RawCode = "4D", RawDescription = "Load profile memory access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x4F, new DeviceEventInfoV1 { RawCode = "4F", RawDescription = "Communication unit access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteCommunicationModuleError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x50, new DeviceEventInfoV1 { RawCode = "50", RawDescription = "Display board access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x51, new DeviceEventInfoV1 { RawCode = "51", RawDescription = "Program checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x52, new DeviceEventInfoV1 { RawCode = "52", RawDescription = "Backup data checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x53, new DeviceEventInfoV1 { RawCode = "53", RawDescription = "Parameter checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x54, new DeviceEventInfoV1 { RawCode = "54", RawDescription = "Load profile checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x55, new DeviceEventInfoV1 { RawCode = "55", RawDescription = "Stored values checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x56, new DeviceEventInfoV1 { RawCode = "56", RawDescription = "Event log checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x59, new DeviceEventInfoV1 { RawCode = "59", RawDescription = "Invalid power down", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x5D, new DeviceEventInfoV1 { RawCode = "5D", RawDescription = "Expired watchdog", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x5E, new DeviceEventInfoV1 { RawCode = "5E", RawDescription = "Communication locked", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x60, new DeviceEventInfoV1 { RawCode = "60", RawDescription = "Wrong extension board identification", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x68, new DeviceEventInfoV1 { RawCode = "68", RawDescription = "Count registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x6A, new DeviceEventInfoV1 { RawCode = "6A", RawDescription = "Alert occurred", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x7C, new DeviceEventInfoV1 { RawCode = "7C", RawDescription = "Compensation values changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x80, new DeviceEventInfoV1 { RawCode = "80", RawDescription = "Energy total and rate register cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0x86, new DeviceEventInfoV1 { RawCode = "86", RawDescription = "DC Field detected ON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
            Add(0xBC, new DeviceEventInfoV1 { RawCode = "BC", RawDescription = "DC Field detected OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.LANDISGYR });
        }
    }
}
