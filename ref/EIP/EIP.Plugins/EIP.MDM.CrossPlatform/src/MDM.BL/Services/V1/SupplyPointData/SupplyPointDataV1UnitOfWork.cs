using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints
{
    public class SupplyPointDataV1UnitOfWork : MdmV1UnitOfWork, ISupplyPointDataV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointDataV1Service> _svcSupplyPointDataV1;

        public SupplyPointDataV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointDataV1 = InitializeSupplyPointDataService();
        }
        public SupplyPointDataV1UnitOfWork(IMdmUnitOfWork uow)
            : base(uow)
        {
            _svcSupplyPointDataV1 = InitializeSupplyPointDataService();
        }

        private Lazy<ISupplyPointDataV1Service> InitializeSupplyPointDataService()
        {
            var result = new Lazy<ISupplyPointDataV1Service>(() =>
            {
                var repoSupplyPoint = new SupplyPointDataV1DbRepository() { UnitOfWork = this };
                var service = new SupplyPointDataV1Service(repoSupplyPoint)
                { UnitOfWork = this };
                return service;
            });

            return result;
        }

        public ISupplyPointDataV1Service SupplyPointDataV1Service => _svcSupplyPointDataV1.Value;
    }
}
