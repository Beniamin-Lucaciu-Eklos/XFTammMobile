using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;
using SACObjects.Communications.Devices;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Protocols
{
    //Protocollo di ausilio alla creazione dei comandi. 
    //Siccome la PacketStrategy da cui deriva la Packet_G2_Strategy dipende dalla Dlms_UNITSpm1_Strategy
    //devo far derivare il LoraProtocol dal DlmsProtocol
    public class LoraProtocol : DlmsProtocol
    {
        public LoraProtocol(IBaseDevice Device) : base(Device, new NULL_Connector(), new DlmsLogicalNameReference())
        { }

        public bool CreatePacket(byte[] bpacket, byte port)
        {
            _device.Send(ByteArrayHelper.HeadInsert(port, bpacket));
            return true;
        }

        public override void EndSession(bool waitForAnswer)
        {
            return;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData();
            return MeterCommunicationResult.OK_OK;
        }
    }
}
