using SACObjects.Communications;
using System;

namespace SACObjects.Communications.Devices
{
    public interface ISMSDevice : IBaseDevice
    {
        DateTime MsgReceivedDateTime { get; }
        
        string Pdu { get; }
        
        SMSPduInfo getPduInfo();
        
        byte GetProfileFromPdu();
    }
}