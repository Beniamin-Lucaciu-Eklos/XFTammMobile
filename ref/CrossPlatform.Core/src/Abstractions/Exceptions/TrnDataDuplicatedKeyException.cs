using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnDataDuplicatedKeyException : TrnDataException
    {
        public TrnDataDuplicatedKeyException()
            : this(null, null, null, null, null) { }

        public TrnDataDuplicatedKeyException(string message)
            : this(message, null, null, null, null) { }

        public TrnDataDuplicatedKeyException(string message, Exception innerException)
            : this(message, null, null, null, innerException) { }

        public TrnDataDuplicatedKeyException(string message, ITrnResourcesService resources,
                                                string additionalInformations, string detailsMessage,
                                                Exception innerException)
            : base(message, resources, TrnErrorCode.DuplicateKey, additionalInformations, detailsMessage, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDataDuplicatedKeyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
    }
}