using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnResourceNotFoundException : TrnException
    {
        public TrnResourceNotFoundException()
            : this(null, TrnErrorCode.ResourceNotFound) { }

        public TrnResourceNotFoundException(ITrnResourcesService resources, string message, params TrnPropertyKvp[] properties)
            : this(resources, TrnErrorCode.ResourceNotFound, null, message, properties) { }

        public TrnResourceNotFoundException(ITrnResourcesService resources, params TrnPropertyKvp[] properties)
            : this(resources, TrnErrorCode.ResourceNotFound, null, null, properties) { }

        public TrnResourceNotFoundException(ITrnResourcesService resources, string errorCode)
            : this(resources, errorCode, null, null, (TrnPropertyKvp[])null) { }

        public TrnResourceNotFoundException(ITrnResourcesService resources, string errorCode, string additionalInformations, string detailsMessage,
                                        params TrnPropertyKvp[] properties)
            : base(null, resources, errorCode, additionalInformations, detailsMessage, null, properties) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnResourceNotFoundException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}