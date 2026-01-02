using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnCommunicationException : TrnException
    {
        public TrnCommunicationException(string message)
            : base(message)
        {
        }

        public TrnCommunicationException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        public TrnCommunicationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnCommunicationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}