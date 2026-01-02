using System;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CHINT_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<CHINT_DeviceEventsInfoMapper> _instance = new Lazy<CHINT_DeviceEventsInfoMapper>(() => new CHINT_DeviceEventsInfoMapper());
        public static CHINT_DeviceEventsInfoMapper Instance => _instance.Value;

        public CHINT_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)            
            //Events.Add("X", new DeviceEventInfoV1 { RawCode = "X", RawDescription = "XXXX", Timing = MdmDeviceEventTiming.XXXX, Value = MdmDeviceEvent.XXXX, ResourcePrefix=Costruttore.CHINT });
        }
    }
}
