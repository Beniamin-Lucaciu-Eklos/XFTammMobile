using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnInvalidOperationException : TrnException
    {
        public TrnInvalidOperationException()
            : this(null, null, null, null, null) { }

        public TrnInvalidOperationException(string message)
            : this(message, null, null, null, null) { }

        public TrnInvalidOperationException(string message, Exception innerException)
            : this(message, null, null, null, innerException) { }

        public TrnInvalidOperationException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnInvalidOperationException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(message, resources, TrnErrorCode.InvalidOperation, additionalInformations, detailsMessage, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnInvalidOperationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}