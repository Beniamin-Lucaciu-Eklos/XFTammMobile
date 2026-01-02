using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using CommResources = TammMobile.Resources.Comm.Resources;

namespace TammMobile.Core
{
    [Serializable]
    public class CompanyNotAllowedToUserException : TrnUnauthorizedResourceException
    {
        public CompanyNotAllowedToUserException()
            : this(null) { }

        public CompanyNotAllowedToUserException(string message)
            : base(null, message, null) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CompanyNotAllowedToUserException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }

    [Serializable]
    public class LicenseException : TrnException
    {
        public LicenseException()
            : this(null, null, null) { }

        public LicenseException(string message)
            : this(null, message, null)
        {
        }

        public LicenseException(string message, Exception innerException)
            : this(null, message, innerException?.Message)
        {
        }

        public LicenseException(ITrnResourcesService rm, string message)
            : this(rm, message, null) { }

        public LicenseException(ITrnResourcesService rm, string additionalInformations, string detailsMessage)
            : base("WARNINGLicenseExceptionMessage".GetClientResource(), rm, TrnErrorCode.InvalidLicense, additionalInformations, detailsMessage, null) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected LicenseException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }

    [Serializable]
    public class NoDeviceDetectedException : TrnException
    {
        public NoDeviceDetectedException() : base(CommResources.NoDeviceDetected) { }

        public NoDeviceDetectedException(Exception innerException) : base(CommResources.NoDeviceDetected, innerException) { }

        public NoDeviceDetectedException(string message) : base(message) { }

        public NoDeviceDetectedException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected NoDeviceDetectedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class NoDeviceDetectedOrBaudRateException : NoDeviceDetectedException
    {
        public NoDeviceDetectedOrBaudRateException() : base(CommResources.NoDeviceDetectedOrWrongBaudRate) { }

        public NoDeviceDetectedOrBaudRateException(Exception innerException) : base(CommResources.NoDeviceDetectedOrWrongBaudRate, innerException) { }

        public NoDeviceDetectedOrBaudRateException(string message) : base(message) { }

        public NoDeviceDetectedOrBaudRateException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected NoDeviceDetectedOrBaudRateException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class UnableToFindComPortException : TrnException
    {
        public UnableToFindComPortException() 
        {
        }

        public UnableToFindComPortException(string message) 
            : base(message) { }

        public UnableToFindComPortException(string message, Exception innerException) 
            : base(message, innerException) { }

        public UnableToFindComPortException(Exception innerException, string portName) 
            : base(string.Format(CommResources.UnableToFindCOMPortMask, portName), innerException) { }

        public static UnableToFindComPortException Create(string portName)
        {
            return new UnableToFindComPortException(string.Format(CommResources.UnableToFindCOMPortMask, portName));
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected UnableToFindComPortException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class DeviceComPortIOException : TrnException
    {
        public DeviceComPortIOException() : base() { }

        public DeviceComPortIOException(string message) : base(message) { }

        public DeviceComPortIOException(string message, Exception innerException) : base(message, innerException) { }

        public DeviceComPortIOException(Exception innerException, string portName) : base(string.Format(CommResources.UnableToCommunicateThroughCOMPortMask, portName), innerException) { }

        public static DeviceComPortIOException Create(string portName)
        {
            return new DeviceComPortIOException(string.Format(CommResources.UnableToCommunicateThroughCOMPortMask, portName));
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DeviceComPortIOException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class UnableToWriteDeviceWhenNotCorrectlyReadException : TrnException
    {
        public UnableToWriteDeviceWhenNotCorrectlyReadException()
            : base(CommResources.UnableToWriteDeviceWhenItWasNotCorrectlyRead) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(string message)
            : base(message) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(string message, Exception innerException)
            : base(message, innerException) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(Exception innerException)
            : base(CommResources.UnableToWriteDeviceWhenItWasNotCorrectlyRead, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected UnableToWriteDeviceWhenNotCorrectlyReadException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class DeviceAuthenticationFailException : TrnException
    {
        public DeviceAuthenticationFailException() : base(CommResources.DeviceAuthenticationFailed) { }

        public DeviceAuthenticationFailException(Exception innerException) : base(CommResources.DeviceAuthenticationFailed, innerException) { }

        public DeviceAuthenticationFailException(string message) : base(message) { }

        public DeviceAuthenticationFailException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DeviceAuthenticationFailException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
