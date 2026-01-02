using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public abstract class ModbusWrapper
    {
        public UInt16 PacketCounter = 1; //Utilizzabile per funzionalità anti-replay

        public abstract int SendBytes(byte[] data);
        public abstract int ReceiveBytes(out byte[] message, int iExpectedLen, int iMillisecondsTimeOut);
        protected IBaseDevice CommunicationDevice;
        protected BaseProtocol.TraficMeter traficMeter;
        public ModbusWrapper(IBaseDevice Device, BaseProtocol.TraficMeter traficMeter)
        {
            this.CommunicationDevice = Device;
            this.traficMeter = traficMeter;
        }
    }
}
