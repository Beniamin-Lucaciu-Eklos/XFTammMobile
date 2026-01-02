using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Activities
{
    public class ProceedOutcome
    {
        public ProceedOutcome()
            : this(false)
        {
        }

        public ProceedOutcome(bool executed)
        {
            Executed = executed;
        }

        public bool Executed { get; set; }

        public bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get; set; }

        public bool IsValid{ get; set; }
    }
}
