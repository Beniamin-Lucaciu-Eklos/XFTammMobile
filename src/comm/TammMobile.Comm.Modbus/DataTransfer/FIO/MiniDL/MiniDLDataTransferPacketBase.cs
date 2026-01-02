using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.DataTransfer.FIO.MiniDL
{
    public abstract class MiniDLDataTransferPacketBase
    {
        private const ushort slaveLength = 1;
        private const ushort protocolCodeLength = 1;
        private const ushort packetIDLength = 2;
        private const ushort sizeLength = 2;
        private const ushort operationCodeLength = 2;
        private const ushort crcLength = 2;
        protected const ushort FixedPartsLength = slaveLength + protocolCodeLength + packetIDLength + sizeLength + operationCodeLength + crcLength;

        public ushort PacketID { get; set; }

        public abstract ushort Size { get; protected set; }

        public abstract byte OperationCode { get; protected set; }

        public virtual void WriteTo(Stream stream)
        {
            stream.WriteBigEndian(BitConverter.GetBytes(PacketID));
            stream.WriteBigEndian(BitConverter.GetBytes(Size));
            stream.WriteByte(OperationCode);
        }
    }
}