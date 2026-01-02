using PersistentStore;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class FirmwareDBProxyFake : IFirmwareDB
{
    public IFRMW GetFirmware(string fln) => null;

    public List<byte[]> GetFirmwareBroadcastPackets(string fln, string disco, int BeginFrom, int EndTo) => new List<byte[]>();
}