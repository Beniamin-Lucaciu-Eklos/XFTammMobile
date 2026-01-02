using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnInvalidKeyException : TrnException
    {
        public TrnInvalidKeyException()
            : this(null, null, null, null, null) { }

        public TrnInvalidKeyException(string message)
            : this(message, null, null, null, null) { }

        public TrnInvalidKeyException(string message, Exception innerException)
            : this(message, null, null, null, innerException) { }

        public TrnInvalidKeyException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnInvalidKeyException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(message, resources, TrnErrorCode.InvalidKey, additionalInformations, detailsMessage, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnInvalidKeyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
