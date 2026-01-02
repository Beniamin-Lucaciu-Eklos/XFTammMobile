using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.HAL.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.Helpers
{
    public static class UnpackHelper
    {
        public static int Unpack(ref CtrPacket packetInfo, byte[] packetData, int nRxBytes, IDeviceModel model)
        {
            CTRBaseProtocol protocol = CtrHelper.GetProtocol(model);
            return protocol.Unpack(ref packetInfo, packetData, nRxBytes);
        }
    }
}
