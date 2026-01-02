using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App
{
    public interface ITslDI<TDependent> : ITrnDI<TDependent, ITslUnitOfWorkStub>
        where TDependent : ITrnDIDependent<ITslUnitOfWorkStub>
    {
    }

    [ExcludeFromCodeCoverage]
    public class TlsDI<TDependent> : TrnDI<TDependent, ITslUnitOfWorkStub>, ITslDI<TDependent>
        where TDependent : ITrnDIDependent<ITslUnitOfWorkStub>
    {
        public TlsDI(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }
    }
}
