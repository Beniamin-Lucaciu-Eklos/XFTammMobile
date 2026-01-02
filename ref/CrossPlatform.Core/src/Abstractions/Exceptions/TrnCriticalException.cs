using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnCriticalException : TrnException
    {
        public TrnCriticalException()
            : this(null, null, null, null, null) { }

        public TrnCriticalException(string message)
            : this(message, null, null, null, null) { }

        public TrnCriticalException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                    Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnCriticalException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                        Exception innerException)
            : base(message, resources, TrnErrorCode.CriticalServerError, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnCriticalException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}