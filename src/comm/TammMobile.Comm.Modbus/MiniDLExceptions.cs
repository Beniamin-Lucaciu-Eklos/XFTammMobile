using TammMobile.Comm.Modbus.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using CommResources = TammMobile.Resources.Comm.Resources;

namespace TammMobile.Comm.Modbus
{
    public enum MiniDLError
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
        * MiniDL connect remote specific results.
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
    public class MiniDLException : Exception
    {
        public static MiniDLException Create(string message, Exception innerException)
        {
            MiniDLError errorID = MiniDLError.Unknown;

            Regex rexMiniDLResult = new Regex(@"\(result=(\d+)\)$");

            Match MiniDLResult = rexMiniDLResult.Match(message);
            if (MiniDLResult.Success)
            {
                Enum.TryParse(MiniDLResult.Groups[1].Value, out errorID);
                string detailedMiniDLError = string.Format("(result={0} - {1})", MiniDLResult.Groups[1], errorID.ToString());
                message = message.Replace(MiniDLResult.ToString(), detailedMiniDLError);
            }

            MiniDLException ex = new MiniDLException(errorID, message, innerException);
            return ex;
        }

        public MiniDLException() : base() { }

        public MiniDLException(string message) : base(message) { }

        public MiniDLException(string message, Exception innerException) : base(message, innerException) { }

        public MiniDLException(MiniDLError errorID, string message)
            : this(errorID, message, null)
        {
        }

        public MiniDLException(MiniDLError errorID, string message, Exception innerException)
            : this(message, innerException)
        {
            this.ErrorID = errorID;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected MiniDLException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this.ErrorID = (MiniDLError)info.GetInt32("ErrorID");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("ErrorID", (int)this.ErrorID);
            base.GetObjectData(info, context);
        }

        public MiniDLError ErrorID { get; protected set; }
    }

    [Serializable]
    internal class NoDeviceDetectedException : MiniDLException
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
    public class MiniDLValueParseException : MiniDLException
    {
        public MiniDLValueParseException() : base() { }

        public MiniDLValueParseException(string message) : base(message) { }

        public MiniDLValueParseException(string message, Exception innerException) : base(message, innerException) { }

        public MiniDLValueParseException(MiniDLError errorID, string attributeInfo, string sourceName, string targetName)
            : this(errorID, attributeInfo, sourceName, targetName, null)
        {
        }

        public MiniDLValueParseException(MiniDLError errorID, string attributeInfo, string sourceName, string targetName, Exception innerException)
            : base(string.Format("Error on parsing {0} Source:{1}, Target:{2}", attributeInfo, sourceName, targetName), innerException)
        {
            this.AttributeInfo = attributeInfo;
            this.SourceName = sourceName;
            this.TargetName = targetName;
        }

        public static MiniDLValueParseException Create(MiniDLError errorID, string attributeInfo, object sourceObject, Type targetType, Exception innerException)
        {
            MiniDLValueParseException ex = new MiniDLValueParseException(errorID, attributeInfo,
                                                                    sourceObject != null ? sourceObject.GetType().Name : "null",
                                                                    targetType != null ? targetType.Name : "null",
                                                                    innerException);
            return ex;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected MiniDLValueParseException(SerializationInfo info, StreamingContext context)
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