using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text.RegularExpressions;

namespace TammMobile.Comm.Dlms
{
    public enum DLMSError
    {
        Unknown = 0,

        RequiredFeatureNotImplemented = 10,
        OutOfMemory = 11,
        ConstraintViolation = 12,
        SystemFailure = 13,
        Timeout = 14,
        OtherError = 15,

        /**
        * Buffer push/pop specific result values.
        */
        PullBufferEmpty = 20,
        PushBufferFull = 21,

        /**
        * Protocol services specific result.
        */
        MoreDataRequiredByProtocolPduIndication = 30,
        RequiredServiceCannotBeExecutedInThCurrentState = 31,
        DataIndicationForwardedToWrongContext = 32,
        BadDataDetectedViaChecksum = 33,

        /**
        * DLMS connect remote specific results.
        */
        UnsupportedRequestedTrafficSecurity = 40,
        AssociationSecurityRequired = 41,
        UnsupportedRequestedAssociationSecurity = 42,
        AuthenticationFailure = 43,
        AuthenticationRequired = 44,

        /**
        * Object access results.
        */
        ObjectNotFound = 50,
        ObjectMemberNotFound = 51,
        AccessDenied = 52,
    }

    [Serializable]
    public class DLMSException : Exception
    {
        public static DLMSException Create(string message, Exception innerException)
        {
            DLMSError errorID = DLMSError.Unknown;

            Regex rexDLMSResult = new Regex(@"\(result=(\d+)\)$");

            Match dlmsResult = rexDLMSResult.Match(message);
            if (dlmsResult.Success)
            {
                Enum.TryParse(dlmsResult.Groups[1].Value, out errorID);
                string detailedDLMSError = string.Format("(result={0} - {1})", dlmsResult.Groups[1], errorID.ToString());
                message = message.Replace(dlmsResult.ToString(), detailedDLMSError);
            }

            DLMSException ex = new DLMSException(errorID, message, innerException);
            return ex;
        }

        public DLMSException() : base() { }

        public DLMSException(string message) : base(message) { }

        public DLMSException(string message, Exception innerException) : base(message, innerException) { }

        public DLMSException(DLMSError errorID, string message)
            : this(errorID, message, null)
        {
        }

        public DLMSException(DLMSError errorID, string message, Exception innerException)
            : this(message, innerException)
        {
            this.ErrorID = errorID;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DLMSException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this.ErrorID = (DLMSError)info.GetInt32("ErrorID");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("ErrorID", (int)this.ErrorID);
            base.GetObjectData(info, context);
        }

        public DLMSError ErrorID { get; protected set; }
    }

    [Serializable]
    public class DLMSTemporaryException : DLMSException
    {
        public DLMSTemporaryException() : base() { }

        public DLMSTemporaryException(string message) : base(message) { }
        
        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DLMSTemporaryException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class DLMSValueParseException : DLMSException
    {
        public DLMSValueParseException() : base() { }

        public DLMSValueParseException(string message) : base(message) { }

        public DLMSValueParseException(string message, Exception innerException) : base(message, innerException) { }

        public DLMSValueParseException(DLMSError errorID, string attributeInfo, string sourceName, string targetName)
            : this(errorID, attributeInfo, sourceName, targetName, null)
        {
        }

        public DLMSValueParseException(DLMSError errorID, string attributeInfo, string sourceName, string targetName, Exception innerException)
            : base(string.Format("Error on parsing {0} Source:{1}, Target:{2}", attributeInfo, sourceName, targetName), innerException)
        {
            this.AttributeInfo = attributeInfo;
            this.SourceName = sourceName;
            this.TargetName = targetName;
        }

        public static DLMSValueParseException Create(DLMSError errorID, string attributeInfo, object sourceObject, Type targetType, Exception innerException)
        {
            DLMSValueParseException ex = new DLMSValueParseException(errorID, attributeInfo,
                                                                    sourceObject is not null ? sourceObject.GetType().Name : "null",
                                                                    targetType is not null ? targetType.Name : "null",
                                                                    innerException);
            return ex;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DLMSValueParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this.AttributeInfo = info.GetString("AttributeInfo");
            this.SourceName = info.GetString("SourceName");
            this.TargetName = info.GetString("TargetName");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("AttributeInfo", AttributeInfo);
            info.AddValue("SourceName", SourceName);
            info.AddValue("TargetName", TargetName);
            base.GetObjectData(info, context);
        }

        public string AttributeInfo { get; protected set; }

        public string SourceName { get; protected set; }

        public string TargetName { get; protected set; }
    }
}
