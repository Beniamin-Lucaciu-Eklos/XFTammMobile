using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    public class TrnInvalidLicenseException : TrnException
    {
        public TrnInvalidLicenseException()
            : this(null, null, null, null, null) { }

        public TrnInvalidLicenseException(string message)
            : this(message, null, null, null, null) { }

        public TrnInvalidLicenseException(string message, Exception innerException)
            : this(message, null, null, null, innerException) { }

        public TrnInvalidLicenseException(ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : this(null, resources, additionalInformations, detailsMessage, innerException) { }

        public TrnInvalidLicenseException(string message, ITrnResourcesService resources, string additionalInformations, string detailsMessage, Exception innerException)
            : base(message, resources, TrnErrorCode.InvalidLicense, additionalInformations, detailsMessage, innerException)
        {
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public TrnInvalidLicenseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
