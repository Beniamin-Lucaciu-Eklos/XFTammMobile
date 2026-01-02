using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;

namespace TammMobile.Contracts.WorkOrder
{
    public class ProceedResult
    {
        public ProceedResult()
            : this(false)
        {
        }

        public ProceedResult(bool executed)
        {
            Executed = executed;
        }

        public bool Executed { get; set; }

        public bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get; set; }

        public IValueInfoValidationStatus ValidationStatus { get; set; }
    }
}
