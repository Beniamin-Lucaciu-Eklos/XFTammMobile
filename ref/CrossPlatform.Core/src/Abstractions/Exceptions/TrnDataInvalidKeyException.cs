using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnDataInvalidKeyException : TrnDataException
    {
        public TrnDataInvalidKeyException()
            : this(null, null, null, new TrnPropertyKvp[] { }) { }

        public TrnDataInvalidKeyException(ITrnResourcesService resources, params string[] properties)
            : this(resources, null, null, properties.ToKvps()) { }

        public TrnDataInvalidKeyException(ITrnResourcesService resources, params TrnPropertyKvp[] properties)
            : this(resources, null, null, properties) { }

        public TrnDataInvalidKeyException(ITrnResourcesService resources, ITrnModelKey key)
            : this(resources, key.TrySerializeAsJsonForLog(), null) { }

        public TrnDataInvalidKeyException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                            params TrnPropertyKvp[] properties)
            : base(null, resources, TrnErrorCode.InvalidKey, additionalInformations, detailsMessage, null, properties) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDataInvalidKeyException(SerializationInfo info, StreamingContext context)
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