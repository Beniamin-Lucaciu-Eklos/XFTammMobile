using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidSupplyPoints;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidSupplyPoints
{
    public interface IPrepaidSupplyPointV1UnitOfWork : IMdmUnitOfWork
    {
        IPrepaidSupplyPointV1Service PrepaidSupplyPointV1Service { get; }
    }

    public class PrepaidSupplyPointV1UnitOfWork : MdmV1UnitOfWork, IPrepaidSupplyPointV1UnitOfWork
    {
        private readonly Lazy<IPrepaidSupplyPointV1Service> _svcThresholdV1;

        public PrepaidSupplyPointV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcThresholdV1 = new Lazy<IPrepaidSupplyPointV1Service>(() =>
             {
                 var repository = new PrepaidSupplyPointV1DbRepository() { UnitOfWork = this };
                 var service = new PrepaidSupplyPointV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public IPrepaidSupplyPointV1Service PrepaidSupplyPointV1Service => _svcThresholdV1.Value;
    }
}