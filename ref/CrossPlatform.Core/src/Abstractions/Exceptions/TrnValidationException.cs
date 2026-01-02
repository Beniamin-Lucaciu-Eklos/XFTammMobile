using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnValidationException : TrnException
    {
        public TrnValidationException()
            : this(null)
        {
        }

        public TrnValidationException(string message)
            : base(message)
        {
        }

        public TrnValidationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnValidationException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}