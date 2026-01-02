using System;
using System.Collections.Generic;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered
    public interface IFirmwareDB
    {
        List<byte[]> GetFirmwareBroadcastPackets(string fln, string disco, Int32 BeginFrom, Int32 EndTo);

        IFRMW GetFirmware(string fln);
    }
}
