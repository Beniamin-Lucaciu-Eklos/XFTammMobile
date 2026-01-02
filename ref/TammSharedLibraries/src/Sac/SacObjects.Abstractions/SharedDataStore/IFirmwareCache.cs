namespace SharedDataStore
{
    public interface IFirmwareCache
    {
        int Read(string sFileName, uint uiOffset, uint uiCount, out byte[] dataChunk);
        long GetSize(string sFileName);
    }
}
