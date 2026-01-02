using System;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public class ReceivedMessagesInfo
    {
        public DateTime LastReceivedMessageDate { get; set; }
        public int ReceivedMessagesCount { get; set; }
    }
}
