using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnCanceledException : TrnException
    {
        public TrnCanceledException()
            : this(null, null, null) { }

        public TrnCanceledException(Exception innerException)
            : this(null, null, null, innerException) { }

        public TrnCanceledException(ITrnResourcesService resources)
            : this(resources, null) { }

        public TrnCanceledException(ITrnResourcesService resources, string message)
            : this(resources, message, null) { }

        public TrnCanceledException(ITrnResourcesService resources, string additionalInformations, string detailsMessage)
            : this(resources, additionalInformations, detailsMessage, null) { }

        public TrnCanceledException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(null, resources, TrnErrorCode.CanceledOperation, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnCanceledException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}