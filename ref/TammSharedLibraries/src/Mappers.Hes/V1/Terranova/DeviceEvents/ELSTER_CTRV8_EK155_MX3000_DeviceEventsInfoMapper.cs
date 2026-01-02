using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper> _instance = new Lazy<ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper>(() => new ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper());
        public static new ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper Instance => _instance.Value;

        public ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0xFD, new DeviceEventInfoV1 { RawCode = "253", RawDescription = "Setup Change: A value was written in setup archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChanged, ResourceKeyPrefix = "ELSTER_CTRV8_EK155_MX3000" });
            Add(0xFE, new DeviceEventInfoV1 { RawCode = "254", RawDescription = "Status Change: A value was written in status archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChanged, ResourceKeyPrefix = "ELSTER_CTRV8_EK155_MX3000" });
        }
    }
}
