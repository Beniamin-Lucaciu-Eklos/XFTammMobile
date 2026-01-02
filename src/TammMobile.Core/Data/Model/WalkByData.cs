using System;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Tsm.Oms;

namespace TammMobile.Core.Data
{
    public class WalkByData
    {
        public byte[] RawFrame { get; set; }
        public OmsData OmsData { get; set; }
        public WaterMeterBusData WaterMeterBusData { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

