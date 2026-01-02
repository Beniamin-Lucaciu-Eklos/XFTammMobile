using PersistentStore;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacFirmwareDBProxy : IFirmwareDB
{
    public IFRMW GetFirmware(string fln) => null;

    public List<byte[]> GetFirmwareBroadcastPackets(string fln, string disco, int BeginFrom, int EndTo) => new List<byte[]>();
}