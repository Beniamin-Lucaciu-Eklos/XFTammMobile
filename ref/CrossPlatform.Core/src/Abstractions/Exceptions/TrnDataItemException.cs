using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnDataItemException : TrnException
    {
        public TrnDataItemException()
            : this(null, null, null, null) { }

        public TrnDataItemException(string errorCode, string message)
            : this(message, null, errorCode, null, null) { }

        public TrnDataItemException(ITrnResourcesService resources, string errorCode)
            : this(null, resources, errorCode, null, null) { }

        public TrnDataItemException(ITrnResourcesService resources, string errorCode, string additionalInformations, string detailsMessage)
            : this(null, resources, errorCode, additionalInformations, detailsMessage) { }

        protected TrnDataItemException(string message, ITrnResourcesService resources, string errorCode, string additionalInformations, string detailsMessage)
            : base(message, resources, errorCode, additionalInformations, detailsMessage, null) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDataItemException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}