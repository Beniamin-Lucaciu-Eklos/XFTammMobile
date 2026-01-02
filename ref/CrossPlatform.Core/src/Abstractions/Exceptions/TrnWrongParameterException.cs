using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnWrongParameterException : TrnException
    {
        public TrnWrongParameterException()
            : this(null, null, null, new TrnPropertyKvp[] { }) { }

        public TrnWrongParameterException(ITrnResourcesService resources, params TrnPropertyKvp[] properties)
            : this(resources, null, null, properties) { }

        public TrnWrongParameterException(ITrnResourcesService resources, string additionalInformations, string detailsMessage,
                                            params TrnPropertyKvp[] properties)
        : base(null, resources, TrnErrorCode.WrongParameter, additionalInformations, detailsMessage, null, properties) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnWrongParameterException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}