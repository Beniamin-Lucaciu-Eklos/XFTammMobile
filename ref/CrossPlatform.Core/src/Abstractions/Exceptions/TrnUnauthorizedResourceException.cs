using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnUnauthorizedResourceException : TrnException
    {
        public TrnUnauthorizedResourceException()
            : this(null, null, null) { }

        public TrnUnauthorizedResourceException(ITrnResourcesService resources)
            : this(resources, null, null) { }

        public TrnUnauthorizedResourceException(ITrnResourcesService resources, string message)
            : base(message, resources, TrnErrorCode.UnauthorizedResource, null, null, null) { }

        public TrnUnauthorizedResourceException(ITrnResourcesService resources, string additionalInformations, string detailsMessage)
            : base(null, resources, TrnErrorCode.UnauthorizedResource, additionalInformations, detailsMessage, null) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnUnauthorizedResourceException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}