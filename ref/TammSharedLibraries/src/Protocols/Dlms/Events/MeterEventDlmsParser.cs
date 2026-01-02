using System;
using Terranova.Tamm.Protocols.Abstractions.TerranovaHes;

namespace Terranova.Tamm.Protocols.Dlms.Events
{
    public class MeterEventDlmsParser : IMeterEventDlmsParser
    {
        public IMeterEvent Parse(string hesProtocolCode, object[] rawData)
        {
            throw new NotImplementedException();
        }
    }
}
