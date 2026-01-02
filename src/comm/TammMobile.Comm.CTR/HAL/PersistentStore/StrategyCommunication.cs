using System;
using System.Collections.Generic;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore
{
    public class StrategyCommunication
    {
        public DateTime DataComunicazione { get; set; }
        public StrategyMode ModoComunicazione { get; set; }
        public string DatiComunicazione { get; set; }
    }
    public class StrategyCommunicationPush : StrategyCommunication
    {
        public List<PushData> Data { get; set; }
    }
}
