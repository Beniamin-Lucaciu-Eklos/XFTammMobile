using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnMissingParameterException : TrnException
    {
        public TrnMissingParameterException()
            : this(null, null, null, new string[] { }) { }

        public TrnMissingParameterException(ITrnResourcesService resources, params string[] properties)
            : this(resources, null, null, properties) { }

        public TrnMissingParameterException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                            params string[] properties)
            : base(null, resources, TrnErrorCode.MissingParameter, additionalInformations, detailsMessage, null, properties.ToKvps()) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnMissingParameterException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}