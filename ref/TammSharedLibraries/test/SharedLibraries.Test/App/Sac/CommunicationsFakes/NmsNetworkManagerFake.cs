using SACObjects.Communications;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class NmsNetworkManagerFake : INmsNetworkManager
{
    public bool AllDetectionsRead => false;
    public bool ForceBlackListRead { get; set; } = false;

    public void GdM_Apply(string idtlt, int bufferByteSize)
    {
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

    public IEnumerable<string> GetBlackList(string tkt)
    {       
        return null;
    }
}
