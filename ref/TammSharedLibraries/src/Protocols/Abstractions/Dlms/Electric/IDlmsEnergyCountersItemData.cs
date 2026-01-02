using System;
using System.Collections.Generic;
using System.Text;

namespace Terranova.Tamm.Protocols.Abstractions.Dlms.Electric
{
    public interface IDlmsEnergyCountersItemData
    {
        DateTime Timestamp { get; set; }

        uint Validity { get; set; }
    }
}
