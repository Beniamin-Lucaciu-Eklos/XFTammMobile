using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnDiagnosticSource : ITrnDiagnosticSource
    {
        public TrnDiagnosticSource(string name)
        {
            InnerDiagnosticSource = new DiagnosticListener(name);
        }

        protected DiagnosticSource InnerDiagnosticSource { get; }

        protected DiagnosticListener InnerDiagnosticListener => (DiagnosticListener)InnerDiagnosticSource;
    }
}