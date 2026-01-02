using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaException : Exception
    {
        public EnigmaException() : base() { }

        public EnigmaException(string message) : base(message) { }

        public EnigmaException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected EnigmaException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
    }

    [Serializable]
    public class EnigmaValueParseException : EnigmaException
    {
        public EnigmaValueParseException() : base() { }

        public EnigmaValueParseException(string message) : base(message) { }

        public EnigmaValueParseException(string message, Exception innerException) : base(message, innerException) { }

        public EnigmaValueParseException(string attributeInfo, string sourceName, string targetName)
            : this(attributeInfo, sourceName, targetName, null)
        {
        }

        public EnigmaValueParseException(string attributeInfo, string sourceName, string targetName, Exception innerException)
            : base(string.Format("Error on parsing {0} Source:{1}, Target:{2}", attributeInfo, sourceName, targetName), innerException)
        {
            AttributeInfo = attributeInfo;
            SourceName = sourceName;
            TargetName = targetName;
        }

        public static EnigmaValueParseException Create(string attributeInfo, object sourceObject, Type targetType, Exception innerException)
        {
            EnigmaValueParseException ex = new EnigmaValueParseException(attributeInfo,
                                                                    sourceObject != null ? sourceObject.GetType().Name : "null",
                                                                    targetType != null ? targetType.Name : "null",
                                                                    innerException);
            return ex;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected EnigmaValueParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            AttributeInfo = info.GetString("AttributeInfo");
            SourceName = info.GetString("SourceName");
            TargetName = info.GetString("TargetName");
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