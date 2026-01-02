using Terranova.Tamm.Protocols.Abstractions.TerranovaHes;

namespace Terranova.Tamm.Protocols.Dlms.Events
{
    public interface IMeterEventDlmsParser
    {
        IMeterEvent Parse(string hesProtocolCode, object[] rawData);
    }
}
