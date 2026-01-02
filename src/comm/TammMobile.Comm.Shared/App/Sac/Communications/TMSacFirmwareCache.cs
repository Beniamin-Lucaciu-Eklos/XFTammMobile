using SharedDataStore;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacFirmwareCache : IFirmwareCache
{
    public long GetSize(string sFileName)
    {
        throw new System.NotImplementedException();
    }

    public int Read(string sFileName, uint uiOffset, uint uiCount, out byte[] dataChunk)
    {
        throw new System.NotImplementedException();
    }
}
