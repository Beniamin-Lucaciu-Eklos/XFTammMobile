using System;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnErrorOutcome
    {
        public TrnErrorOutcome()
        {
        }

        public TrnErrorOutcome(Exception exception)
            : this(exception, null)
        {
        }

        public TrnErrorOutcome(Exception exception, string detailsMessage, params TrnPropertyKvp[] properties)
        {
            Exception = exception;
            var safeMessageException = exception as TrnException;

            if (safeMessageException is not null)
            {
                ErrorCode = safeMessageException.ErrorCode;
                ErrorMessage = safeMessageException.Message;
                DetailsMessage = safeMessageException.DetailsMessage;
            }
            else
            {
                ErrorCode = TrnErrorCode.CriticalServerError;
                ErrorMessage = exception?.Message;
                DetailsMessage = detailsMessage;
            }

            Properties = properties is not null && properties.Length > 0
                            ? properties.Select(x => x.Key).SafeJoin(TrnSeparators.PropertiesSeparator)
                            : null;
        }

        public Exception Exception { get; private set; }
        public string ErrorCode { get; set; }
        public string Properties { get; set; }
        public string ErrorMessage { get; set; }
        public string DetailsMessage { get; set; }
    }
}