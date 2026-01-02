using System;

namespace Terranova.Tamm.Protocols.Abstractions.Dlms.Electric
{
    public class DlmsEnergyCountersItemData : IDlmsEnergyCountersItemData
    {
        public DateTime Timestamp { get; set; }

        public uint Validity { get; set; }

        public int ActiveEnergyImport { get; set; }

        public int ActiveEnergyExport { get; set; }

        public int ReactiveEnergyQI { get; set; }

        public int ReactiveEnergyQII { get; set; }

        public int ReactiveEnergyQIII { get; set; }

        public int ReactiveEnergyQIV { get; set; }
    }
}
