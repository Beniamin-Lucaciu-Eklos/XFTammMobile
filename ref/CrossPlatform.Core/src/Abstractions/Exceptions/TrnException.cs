using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public abstract class TrnException : Exception
    {
        protected TrnException()
            : this(null, null, null, null, null, (Exception)null) { }

        protected TrnException(string message)
            : this(message, null, null, null, null, null) { }

        protected TrnException(string message, Exception innerException)
            : this(message, null, null, null, null, innerException) { }

        protected TrnException(ITrnResourcesService resources, string errorCode,
                                    string additionalInformations, string detailsMessage,
                                    Exception innerException, params TrnPropertyKvp[] properties)
            : this(null, resources, errorCode, additionalInformations, detailsMessage, innerException, properties) { }

        protected TrnException(string message, ITrnResourcesService resources, string errorCode,
                                     string additionalInformations, string detailsMessage,
                                     Exception innerException, params TrnPropertyKvp[] properties)
             : base(!message.IsNullOrEmpty()
                     ? message
                     : resources?.CreateLogMessageBuilder()
                                    ?.SetException(errorCode, additionalInformations,
                                        CultureInfo.CurrentCulture, innerException, properties)
                                    ?.ToString())
        {
            ErrorCode = !errorCode.IsNullOrEmpty() ? errorCode : TrnErrorCode.CriticalServerError;
            DetailsMessage = detailsMessage;
            Properties = properties;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            ErrorCode = (string)info.GetValue("ErrorCode", typeof(string));
            DetailsMessage = (string)info.GetValue("DetailsMessage", typeof(string));
            Properties = (TrnPropertyKvp[])info.GetValue("Properties", typeof(TrnPropertyKvp[]));
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("ErrorCode", ErrorCode);
            info.AddValue("DetailsMessage", DetailsMessage);
            info.AddValue("Properties", Properties);
            base.GetObjectData(info, context);
        }

        public string ErrorCode { get; protected set; }
        public string DetailsMessage { get; protected set; }
        public TrnPropertyKvp[] Properties { get; protected set; }
    }
}