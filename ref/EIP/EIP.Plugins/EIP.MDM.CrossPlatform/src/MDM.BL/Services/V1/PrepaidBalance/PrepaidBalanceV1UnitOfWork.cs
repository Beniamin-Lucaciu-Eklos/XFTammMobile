using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidBalance;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidBalance
{
    public interface IPrepaidBalanceV1UnitOfWork : IMdmUnitOfWork
    {
        IPrepaidBalanceV1Service PrepaidBalanceV1Service { get; }
    }

    public class PrepaidBalanceV1UnitOfWork : MdmV1UnitOfWork, IPrepaidBalanceV1UnitOfWork
    {
        private readonly Lazy<IPrepaidBalanceV1Service> _svcThresholdV1;

        public PrepaidBalanceV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcThresholdV1 = new Lazy<IPrepaidBalanceV1Service>(() =>
             {
                 var repository = new PrepaidBalanceV1DbRepository() { UnitOfWork = this };
                 var service = new PrepaidBalanceV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public IPrepaidBalanceV1Service PrepaidBalanceV1Service => _svcThresholdV1.Value;
    }
}