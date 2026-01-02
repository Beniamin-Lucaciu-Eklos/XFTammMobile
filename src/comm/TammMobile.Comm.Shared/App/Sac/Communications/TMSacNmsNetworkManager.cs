using SACObjects.Communications;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacNmsNetworkManager : INmsNetworkManager
{
    public bool AllDetectionsRead => false;

    public void GdM_Apply(string idtlt, int bufferByteSize)
    {
    }

    public IEnumerable<string> GetBlackList(string tkt)
    {
        return new string[] { };
    }

    public void Network_Apply()
    {
    }

    public void Network_Read(string idtlt, int capacity, bool readAll)
    {
    }

    public void SkipDetectionsRead(DetectionsList dl)
    {
    }

    public bool ForceBlackListRead { get; set; }
}