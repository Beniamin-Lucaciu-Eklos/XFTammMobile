using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnLogListener : TrnTraceListener
    {
        protected TrnLogListener(string name)
            : base(name)
        {
            AutoFlush = true;
        }

        protected sealed override void TraceCore(TrnTraceParameters parameters)
        {
            OnTraceCore(parameters);
            if (AutoFlush)
                FlushCore();
        }

        protected abstract void OnTraceCore(TrnTraceParameters parameters);

        public bool AutoFlush { get; set; }
    }
}
