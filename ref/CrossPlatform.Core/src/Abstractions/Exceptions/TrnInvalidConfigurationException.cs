using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnInvalidConfigurationException : TrnException
    {
        public TrnInvalidConfigurationException()
            : this(null, null, null, null, null) { }

        public TrnInvalidConfigurationException(string message)
            : this(message, null, null, null, null) { }

        public TrnInvalidConfigurationException(string message, Exception innerException)
            : this(message, null, null, null, innerException) { }

        public TrnInvalidConfigurationException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnInvalidConfigurationException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(message, resources, TrnErrorCode.InvalidConfiguration, additionalInformations, detailsMessage, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnInvalidConfigurationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
