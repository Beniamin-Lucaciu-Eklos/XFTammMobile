using System;
using System.Diagnostics.CodeAnalysis;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public interface ITMDI<TDependent> : ITrnDI<TDependent, ITMUnitOfWork>
        where TDependent : ITrnDIDependent<ITMUnitOfWork>
    {
    }

    [ExcludeFromCodeCoverage]
    public class TMDI<TDependent> : TrnDI<TDependent, ITMUnitOfWork>, ITMDI<TDependent>
        where TDependent : ITrnDIDependent<ITMUnitOfWork>
    {
        public TMDI(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }
    }
}
