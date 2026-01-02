using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace TammMobile.Contracts
{
    [Serializable]
    public abstract class ValueExceptionBase : Exception
    {
        public ValueExceptionBase() : base() { }

        public ValueExceptionBase(string message) : base(message) { }

        public ValueExceptionBase(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected ValueExceptionBase(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class MissingValueException : ValueExceptionBase
    {
        public MissingValueException() : base("Missing value") { }

        public MissingValueException(string message) : base(message) { }

        public MissingValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected MissingValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class WarningValueException : ValueExceptionBase
    {
        public static WarningValueException CreateOrNull(bool inError, string errorMessage)
        {
            return inError ? new WarningValueException(errorMessage) : null;
        }

        public WarningValueException() : base() { }

        public WarningValueException(string message) : base(message) { }

        public WarningValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected WarningValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class CriticalValueException : ValueExceptionBase
    {
        public static CriticalValueException CreateOrNull(bool inError, string errorMessage)
        {
            return inError ? new CriticalValueException(errorMessage) : null;
        }

        public CriticalValueException() : base() { }

        public CriticalValueException(string message) : base(message) { }

        public CriticalValueException(Exception innerException) : base(innerException.Message, innerException) { }

        public CriticalValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CriticalValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
