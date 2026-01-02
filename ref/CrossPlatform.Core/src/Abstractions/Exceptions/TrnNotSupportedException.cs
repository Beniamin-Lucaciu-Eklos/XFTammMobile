using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnNotSupportedException : TrnException
    {
        public TrnNotSupportedException()
            : this(null) { }

        public TrnNotSupportedException(string message)
            : base(message) { }

        public TrnNotSupportedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public static TrnNotSupportedException Create<T>(T value)
        {
            return new TrnNotSupportedException($"Unsupported {value?.GetType()?.Name}: {value.ValueToString()}");
        }

        public static TrnNotSupportedException Create<T>(T value, Exception innerException)
        {
            return new TrnNotSupportedException($"Unsupported {value?.GetType()?.Name}: {value.ValueToString()}", innerException);
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnNotSupportedException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}