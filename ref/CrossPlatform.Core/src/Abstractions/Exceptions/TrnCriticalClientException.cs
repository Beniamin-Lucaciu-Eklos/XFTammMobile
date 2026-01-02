using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnCriticalClientException : TrnException
    {
        public TrnCriticalClientException()
            : this(null, null, null, null, null) { }

        public TrnCriticalClientException(string message)
            : this(message, null, null, null, null) { }

        public TrnCriticalClientException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                    Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnCriticalClientException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                        Exception innerException)
            : base(message, resources, TrnErrorCode.CriticalServerError, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnCriticalClientException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}
