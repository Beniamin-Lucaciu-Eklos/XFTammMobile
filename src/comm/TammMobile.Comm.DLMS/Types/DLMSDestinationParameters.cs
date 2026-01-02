using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Dlms.Types
{
    public class DLMSDestinationParameters
    { 
        public static byte OriginalTransportService { get; set; }
        public static byte OriginalMessage { get; set; }

        public byte TransportService { get; set; }
        public byte Message { get; set; }
        public string IpAddress { get; set; }
        public string Port { get; set; }

        public override string ToString()
        {
            return string.Format("IP Address:{0}, Port:{1}", this.IpAddress, this.Port);
        }
    }
}

