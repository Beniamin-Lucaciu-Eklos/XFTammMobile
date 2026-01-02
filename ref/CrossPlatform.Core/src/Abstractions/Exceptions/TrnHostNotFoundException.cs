using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnHostNotFoundException : TrnException
    {
        public TrnHostNotFoundException()
            : this(null, null, null, new string[] { }) { }

        public TrnHostNotFoundException(ITrnResourcesService resources, params string[] properties)
            : this(resources, null, null, properties) { }

        public TrnHostNotFoundException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                            params string[] properties)
            : base(null, resources, TrnErrorCode.HostNotFound, additionalInformations, detailsMessage, null, properties.ToKvps()) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnHostNotFoundException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}
