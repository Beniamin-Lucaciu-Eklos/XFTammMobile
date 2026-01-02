using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.App
{
    public interface IDIStub<TDependent> : ITrnDI<TDependent, IUnitOfWorkStub>
        where TDependent : ITrnDIDependent<IUnitOfWorkStub>
    {
    }

    [ExcludeFromCodeCoverage]
    public class DIStub<TDependent> : TrnDI<TDependent, IUnitOfWorkStub>, IDIStub<TDependent>
        where TDependent : ITrnDIDependent<IUnitOfWorkStub>
    {
        public DIStub(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }
    }
}
