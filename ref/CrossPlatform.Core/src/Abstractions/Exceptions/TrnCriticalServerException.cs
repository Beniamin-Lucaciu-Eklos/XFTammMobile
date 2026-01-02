using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnCriticalServerException : TrnException
    {
        public TrnCriticalServerException()
            : this(null, null, null, null, null) { }

        public TrnCriticalServerException(string message)
            : this(message, null, null, null, null) { }

        public TrnCriticalServerException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                    Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnCriticalServerException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                        Exception innerException)
            : base(message, resources, TrnErrorCode.CriticalServerError, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnCriticalServerException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}