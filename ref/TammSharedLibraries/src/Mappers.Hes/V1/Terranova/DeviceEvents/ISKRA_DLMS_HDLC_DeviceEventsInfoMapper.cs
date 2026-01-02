using System;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ISKRA_DLMS_HDLC_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<ISKRA_DLMS_HDLC_DeviceEventsInfoMapper> _instance = new Lazy<ISKRA_DLMS_HDLC_DeviceEventsInfoMapper>(() => new ISKRA_DLMS_HDLC_DeviceEventsInfoMapper());
        public static ISKRA_DLMS_HDLC_DeviceEventsInfoMapper Instance => _instance.Value;

        public ISKRA_DLMS_HDLC_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            //_allEvents.Add("X", new DeviceEventInfoV1 { RawCode = "X", RawDescription = "XXXX", Timing = MdmDeviceEventTiming.XXXX, Value = MdmDeviceEvent.XXXX, ResourceKeyPrefix = null });
        }
    }
}
