using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnUnauthorizeException : TrnException
    {
        public TrnUnauthorizeException()
            : this(null, null, (ITrnResourcesService)null) { }

        public TrnUnauthorizeException(string message)
            : base(message, null, TrnErrorCode.Unauthorized, null, null, null) { }

        public TrnUnauthorizeException(string message, Exception innerException, ITrnResourcesService resources = null)
            : base(message, null, TrnErrorCode.Unauthorized,
                    resources?.CreateLogMessageBuilder()
                                ?.GetExceptionDetailsMessage(innerException), null, null)
        {
        }

        public TrnUnauthorizeException(ITrnResourcesService resources, string message)
            : base(message, resources, TrnErrorCode.Unauthorized, null, null, null) { }

        public TrnUnauthorizeException(ITrnResourcesService resources, string additionalInformations, string detailsMessage)
            : base(null, resources, TrnErrorCode.Unauthorized, additionalInformations, detailsMessage, null) { }

        public TrnUnauthorizeException(ITrnResourcesService resources, string message, string additionalInformations, string detailsMessage)
            : base(message, resources, TrnErrorCode.Unauthorized, additionalInformations, detailsMessage, null) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnUnauthorizeException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}