using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CPL_CTRV8_ECOR4_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<CPL_CTRV8_ECOR4_DeviceEventsInfoMapper> _instance = new Lazy<CPL_CTRV8_ECOR4_DeviceEventsInfoMapper>(() => new CPL_CTRV8_ECOR4_DeviceEventsInfoMapper());
        public static new CPL_CTRV8_ECOR4_DeviceEventsInfoMapper Instance => _instance.Value;

        public CPL_CTRV8_ECOR4_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Attivazione sigillo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.SealActivated, ResourceKeyPrefix = "CPL_CTRV8_ECOR4" });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Reset software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = "CPL_CTRV8_ECOR4" });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Modifica dell'attributo .acces", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChanged, ResourceKeyPrefix = "CPL_CTRV8_ECOR4" });
            //Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Riservato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = null, ResourceKeyPrefix = null });
            //Add(0x86, new DeviceEventInfoV1 { RawCode = "134", RawDescription = "Riservato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = null, ResourceKeyPrefix = null });
        }
    }
}
