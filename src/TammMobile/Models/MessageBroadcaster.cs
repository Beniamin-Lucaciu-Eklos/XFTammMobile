using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Models
{
    //TODO [CR]: Which use of it?
    public class MessageBroadcaster
    {
        private static readonly Lazy<MessageBroadcaster> _instance = new Lazy<MessageBroadcaster>(() => new MessageBroadcaster());
        
        public static MessageBroadcaster Instance { get { return _instance.Value; } }
        private MessageBroadcaster()
        {
        }
    }
}
