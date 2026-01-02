using System;
using System.Data;
using System.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork
{
    [DebuggerStepThrough]
    public class TransactionalBehaviours
    {
        public IsolationLevel? IsolationLevel { get; set; }
        public bool Cancel { get; set; }
        public bool IsRethrowDisabled { get; set; }
    }

    [DebuggerStepThrough]
    public class AfterRollbackBehaviours : TransactionalBehaviours
    {
        public new bool Cancel { get; protected set; }

        public AfterRollbackBehaviours()
        {
            Cancel = true;
        }
    }

    [DebuggerStepThrough]
    public class AfterRollbackByErrorBehaviours : AfterRollbackBehaviours
    {
        public Exception Exception { get; protected set; }

        public AfterRollbackByErrorBehaviours(Exception ex)
        {
            Exception = ex;
        }
    }
}