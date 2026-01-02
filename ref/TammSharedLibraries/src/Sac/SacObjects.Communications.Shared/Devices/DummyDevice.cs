using PersistentStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Devices
{
    public class DummyDevice : BaseDevice
    {
        public override void CloseComm()
        {
            ;
        }

        public override int Receive(out byte[] data, int expectedLen, int timeout)
        {
            data = new byte[0];
            return 0;
        }

        public override void Send(byte[] data)
        {
            ;
        }
    }
}
