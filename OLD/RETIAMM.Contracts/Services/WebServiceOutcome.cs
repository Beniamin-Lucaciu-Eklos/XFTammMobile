using TammMobile.Contracts.MDMServiceAMMReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Services
{
    public class WebServiceOutcome
    {
        public WebServiceOutcome(DataOutcomes outcome)
            : this(outcome, null)
        {
        }

        public WebServiceOutcome(DataOutcomes outcome, Exception ex)
        {
            Outcome = outcome;
            Exception = ex;
        }

        public DataOutcomes Outcome { get; private set; }

        public Exception Exception { get; private set; }

        public void GetValuesFrom(WebServiceOutcome other)
        {
            if (other == null)
                return;

            Outcome = other.Outcome;
            Exception = other.Exception;
        }
    }

    public class WebServiceOutcome<T> : WebServiceOutcome
    {
        public WebServiceOutcome(DataOutcomes outcome)
            : this(outcome, null, default(T))
        {
        }

        public WebServiceOutcome(DataOutcomes outcome, T result)
            : this(outcome, null, result)
        {
        }

        public WebServiceOutcome(DataOutcomes outcome, Exception ex)
            : this(outcome, ex, default(T))
        {
        }

        public WebServiceOutcome(DataOutcomes outcome, Exception ex, T result)
            : base(outcome, ex)
        {
            Result = result;
        }

        public T Result { get; private set; }
    }
}
