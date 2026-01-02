using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnTimeoutException : TrnException
    {
        public TrnTimeoutException()
            : this(null, null, null) { }

        public TrnTimeoutException(Exception innerException)
            : this(null, null, null, innerException)
        {
        }

        public TrnTimeoutException(ITrnResourcesService resources, string message)
            : this(resources, message, null, null) { }

        public TrnTimeoutException(ITrnResourcesService resources, string additionalInformations, string detailsMessage)
            : this(resources, additionalInformations, detailsMessage, null) { }

        public TrnTimeoutException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(null, resources, TrnErrorCode.OperationTimeout, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnTimeoutException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}