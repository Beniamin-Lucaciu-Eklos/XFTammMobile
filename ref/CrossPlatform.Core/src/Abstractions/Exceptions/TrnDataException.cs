using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public abstract class TrnDataException : TrnException
    {
        protected TrnDataException()
            : this(null, null, null, null, null, null) { }

        protected TrnDataException(string message)
            : this(message, null, null, null, null, null, null) { }

        protected TrnDataException(string message, Exception innerException)
            : this(message, null, null, null, null, innerException) { }

        protected TrnDataException(string message, ITrnResourcesService resources, string errorCode,
                                        string additionalInformations, string detailsMessage,
                                        Exception innerException, params TrnPropertyKvp[] properties)
            : base(message, resources, errorCode, additionalInformations, detailsMessage, innerException, properties) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDataException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }
}