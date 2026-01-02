using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class NotSupportedProtocol : BaseProtocol
    {
        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            protoc = Protocolli.UNSUPPORTED;
            identifData = new IdentifyData("EmptyPDR");
            //this.identifData = identifData;
            return MeterCommunicationResult.KO_UnknownDevice;
        }

        public NotSupportedProtocol() : base(null) { }

        public override void EndSession(bool waitForAnswer)
        {
            protoc = Protocolli.UNSUPPORTED;
        }
    }

    public class NotSupportedSMSProtocol : CtrSmsBaseProtocol
    {
        public NotSupportedSMSProtocol()
        {
            protoc = Protocolli.UNSUPPORTED;
        }

        public NotSupportedSMSProtocol(ISMSDevice device)
        {
            protoc = Protocolli.UNSUPPORTED;
            _device = device;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            identifData.cost = Costruttore.TERRANOVA_GW;

            if (_device != null && !string.IsNullOrEmpty(_device.RemoteAddress))
                identifData.idtlt = _device.RemoteAddress;
            else
                identifData.idtlt = "EmptyPDR";
            return MeterCommunicationResult.KO_UnknownDevice;
        }

        public override void EndSession(bool waitForAnswer)
        {
            //do nothing
        }

        public override void PackSend(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            LoggerManager.Warn("Meanless method was called");
        }

        public override int ReceiveUnpack(out CtrPacket packetInfo, int timeOut)
        {
            packetInfo = null;
            LoggerManager.Warn("Meanless method was called");
            return -1;
        }

        protected override bool VerifyChecksum(byte[] packedData, int packetSize)
        {
            throw new NotImplementedException();
        }

        protected override bool IsEncrypted(byte[] packedData)
        {
            throw new NotImplementedException();
        }

        protected override void PacketDecrypt(byte[] packedData)
        {
            throw new NotImplementedException();
        }

        protected override int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn)
        {
            throw new NotImplementedException();
        }

        public override CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            throw new NotImplementedException();
        }
    }
}
