using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr
{
    [Serializable]
    public class CtrBeforeConversationException : TammDeviceValueException
    {
        public CtrBeforeConversationException() : base() { }

        public CtrBeforeConversationException(string message) : base(message) { }

        public CtrBeforeConversationException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CtrBeforeConversationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class CtrUpgradeFirmwareException : TammDeviceValueException
    {
        public CtrUpgradeFirmwareException() : base() { }

        public CtrUpgradeFirmwareException(string message) : base(message) { }

        public CtrUpgradeFirmwareException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CtrUpgradeFirmwareException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
