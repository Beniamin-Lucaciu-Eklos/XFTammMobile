using System;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;

namespace Terranova.Tamm.Protocols.MeterBus.Water
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOmsParser : Tsm.Oms.ITsmOmsParser
    {
        WaterMeterBusData GetWaterData(string serialNumber, DateTime? receivedTimestamp, byte[] clearOmsFrame);
    }
}
