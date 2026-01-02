using System;
using System.Collections.Generic;
using System.Net;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Controllers
{
    public static class ControllerHelper
    {
        public static readonly IReadOnlyDictionary<Type, HttpStatusCode> ExceptionStatusCodes = new Dictionary<Type, HttpStatusCode>
        {
            {typeof(TrnAuthException), HttpStatusCode.Unauthorized },

            {typeof(TrnUnauthorizedResourceException), HttpStatusCode.Forbidden },

            {typeof(TrnResourceNotFoundException), HttpStatusCode.NotFound},

            {typeof(TrnMissingParameterException), HttpStatusCode.BadRequest},

            {typeof(TrnWrongParameterException), HttpStatusCode.BadRequest},

            {typeof(TrnDataInvalidKeyException), HttpStatusCode.BadRequest},

            {typeof(TrnDataDuplicatedKeyException), HttpStatusCode.BadRequest},

            {typeof(TrnTimeoutException), HttpStatusCode.GatewayTimeout},

            {typeof(TrnInvalidOperationException), HttpStatusCode.BadRequest},
        };
    }
}