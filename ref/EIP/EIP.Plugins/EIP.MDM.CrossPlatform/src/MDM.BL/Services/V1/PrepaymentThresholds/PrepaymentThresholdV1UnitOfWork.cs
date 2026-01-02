using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaymentThresholds;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaymentThresholds
{
    public interface IPrepaymentThresholdV1UnitOfWork : IMdmUnitOfWork
    {
        IPrepaymentThresholdV1Service PrepaymentThresholdV1Service { get; }
    }

    public class PrepaymentThresholdV1UnitOfWork : MdmV1UnitOfWork, IPrepaymentThresholdV1UnitOfWork
    {
        private readonly Lazy<IPrepaymentThresholdV1Service> _svcThresholdV1;

        public PrepaymentThresholdV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcThresholdV1 = new Lazy<IPrepaymentThresholdV1Service>(() =>
             {
                 var repository = new PrepaymentThresholdV1DbRepository() { UnitOfWork = this };
                 var service = new PrepaymentThresholdV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public IPrepaymentThresholdV1Service PrepaymentThresholdV1Service => _svcThresholdV1.Value;
    }
}