using SACObjects.Abstractions.SharedHelpers;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class PacketWatertechADataManager : MBusDataManager  // Clyde CS
    {
        public PacketWatertechADataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) { }
    }
}
