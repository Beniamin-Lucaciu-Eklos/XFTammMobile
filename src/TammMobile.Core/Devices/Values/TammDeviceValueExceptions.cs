using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    [Serializable]
    public abstract class TammDeviceValueException : TrnException
    {
        protected TammDeviceValueException() : base() { }

        protected TammDeviceValueException(string message) : base(message) { }

        protected TammDeviceValueException(string message, string errorCode, string rawValue)
            : base(null, errorCode, message, null, null)
        {
            RawValue = rawValue;
        }

        protected TammDeviceValueException(string message, string errorCode, string rawValue, Exception innerException)
            : base(null, errorCode, message, null, innerException)
        {
            RawValue = rawValue;
        }

        protected TammDeviceValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TammDeviceValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            RawValue = (string)info.GetValue(nameof(RawValue), typeof(string));
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue(nameof(RawValue), RawValue);

            base.GetObjectData(info, context);
        }

        public string RawValue { get; protected set; }
    }

    [Serializable]
    public class TammMissingDeviceValueException : TammDeviceValueException
    {
        public TammMissingDeviceValueException() : base("Missing value") { }

        public TammMissingDeviceValueException(string message) : base(message) { }

        protected TammMissingDeviceValueException(string message, string errorCode, string rawValue)
            : base(message, errorCode, rawValue) { }

        protected TammMissingDeviceValueException(string message, string errorCode, string rawValue, Exception innerException)
            : base(message, errorCode, rawValue, innerException) { }

        public TammMissingDeviceValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TammMissingDeviceValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class TammWarningDeviceValueException : TammDeviceValueException
    {
        public static TammWarningDeviceValueException CreateOrNull(bool inError, string errorMessage)
        {
            return inError ? new TammWarningDeviceValueException(errorMessage) : null;
        }

        public TammWarningDeviceValueException() : base() { }

        public TammWarningDeviceValueException(string message) : base(message) { }

        public TammWarningDeviceValueException(string message, string errorCode, string rawValue)
            : base(message, errorCode, rawValue) { }

        public TammWarningDeviceValueException(string message, string errorCode, string rawValue, Exception innerException)
            : base(message, errorCode, rawValue, innerException) { }

        public TammWarningDeviceValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TammWarningDeviceValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class TammCriticalDeviceValueException : TammDeviceValueException
    {
        public static TammCriticalDeviceValueException CreateOrNull(bool inError, string errorMessage)
        {
            return inError ? new TammCriticalDeviceValueException(errorMessage) : null;
        }

        public TammCriticalDeviceValueException() : base() { }

        public TammCriticalDeviceValueException(string message) : base(message) { }

        public TammCriticalDeviceValueException(string message, string errorCode, string rawValue)
            : base(message, errorCode, rawValue) { }

        public TammCriticalDeviceValueException(string message, string errorCode, string rawValue, Exception innerException)
            : base(message, errorCode, rawValue, innerException) { }

        public TammCriticalDeviceValueException(Exception innerException) : base(innerException.Message, innerException) { }

        public TammCriticalDeviceValueException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TammCriticalDeviceValueException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}