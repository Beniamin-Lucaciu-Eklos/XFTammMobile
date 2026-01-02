using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnDiagnosticObserver : TrnObserver<DiagnosticListener>
    {
        private readonly Func<TrnKeyValueObserver> _getObserver;

        public TrnDiagnosticObserver(string listenerToSubscribe, Func<TrnKeyValueObserver> getObserver)
        {
            ListenerToSubscribe = listenerToSubscribe;
            _getObserver = getObserver;
        }

        public override void OnNext(DiagnosticListener value)
        {
            if (value.Name == ListenerToSubscribe)
            {
                value.Subscribe(_getObserver());
            }
        }

        public string ListenerToSubscribe { get; }
    }
}
