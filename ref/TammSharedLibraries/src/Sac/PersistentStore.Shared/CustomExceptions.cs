using System;
using System.Runtime.Serialization;

namespace PersistentStore
{
    [Serializable]
    public sealed class TemporaryException : Exception
    {
        public TemporaryException(string message) : base(message) { }
        private TemporaryException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
            // ... Richiesta da SonarQube
        }
    }

    /// <summary>
    /// Eccezione da utilizzare nelle strategie per interromperne la normale esecuzione.
    /// Andrebbe gestita all'interno della Execute per non loggare eccessivamente (info level e no stack)
    /// </summary>
    [Serializable]
    public sealed class StrategyInterruptionException : Exception
    {
        public StrategyInterruptionException() : base("strategy execution interrupt request by internal code") { }
        public StrategyInterruptionException(string message) : base(message) { }

        private StrategyInterruptionException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
            // ... Richiesta da SonarQube
        }
    }
}
