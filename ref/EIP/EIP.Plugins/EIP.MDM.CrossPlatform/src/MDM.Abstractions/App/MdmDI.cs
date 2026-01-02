using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public interface IMdmDI<TDependent> : ITrnDI<TDependent, IMdmUnitOfWork>
    where TDependent : ITrnDIDependent<IMdmUnitOfWork>
    {
    }

    [ExcludeFromCodeCoverage]
    public class MdmDI<TDependent> : TrnDI<TDependent, IMdmUnitOfWork>, IMdmDI<TDependent>
        where TDependent : ITrnDIDependent<IMdmUnitOfWork>
    {
        public MdmDI(ITrnDIServiceProvider provider)
            : base(provider)
        {
        }
    }

    [ExcludeFromCodeCoverage]
    public class MdmDIFunc<TDependent> : TrnDIFunc<TDependent, IMdmUnitOfWork>, IMdmDI<TDependent>
        where TDependent : ITrnDIDependent<IMdmUnitOfWork>
    {
        public MdmDIFunc(Func<TDependent> getDependent)
            : base(getDependent)
        {
        }
    }
}
