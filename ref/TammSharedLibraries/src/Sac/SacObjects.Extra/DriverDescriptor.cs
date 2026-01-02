using PersistentStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Extra
{
    public static class DriverDescriptor
    {
        public static Type GetStrategyType(string strategyID, Type protocolType, StrategyMode mode)
        {
            return null;
        }

        public static Type GetProtocolType(string protocolID)
        {
            return null;
        }

        public static Type GetPacketIdentifierType(string identifierID)
        {
            switch (identifierID.ToUpper())
            {
                default:
                    return null;
            }
        }

        //Per generalità nel DriverDescriptor i packetId sono interi anche se nei protocolli esterni possono essere bytes
        public static bool IsGoodbyePacketRequired(string externId, byte[] packet, int packetId)
        {
            return false;
        }

        //Per generalità nel DriverDescriptor i packetId sono interi anche se nei protocolli esterni possono essere bytes  
        public static byte[] GetGoodbyePacket(string externId, byte[] pushPacket, int packetId)
        {
            return null;
        }

        //Per generalità nel DriverDescriptor i packetId sono interi anche se nei protocolli esterni possono essere bytes
        public static bool IsWSPacketRequired(string externId, IEnumerable<byte[]> packets, int packetId)
        {
            return false;
        }

        //Per generalità nel DriverDescriptor i packetId sono interi anche se nei protocolli esterni possono essere bytes
        public static byte[][] GetWSPacket(string externId, byte[][] packets, int packetId)
        {
            return null;
        }
    }
}
