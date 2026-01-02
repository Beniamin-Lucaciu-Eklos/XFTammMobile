using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmSupplyPointInformationsServices : IMdmSupplyPointInformationsServices
    {
        private Lazy<ISupplyPointDataV1Service> _svcSupplyPointDataV1;
        private Lazy<IInterruptionV1Service> _svcInterruptionV1;

        public InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 dto)
        {
            var item = _svcSupplyPointDataV1.Value.Create(dto);
            return item;
        }

        public List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> items)
        {
            var item = _svcInterruptionV1.Value.CreateForDataSet(items);
            return item;
        }

        public SupplyPointTariffConfigurationV1 Load(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool useDefaultConfigurationIfNeeded, bool? bidirectionalSupply)
        {
            var item = _svcSupplyPointDataV1.Value.Load(service, supplyPointCode, period, useDefaultConfigurationIfNeeded, bidirectionalSupply);
            return item;
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repositorySupplyPointData = new Lazy<ISupplyPointDataV1Repository>(() => new SupplyPointDataV1DbRepository());
            var repositoryInterruption = new Lazy<IInterruptionV1Repository>(() => new InterruptionV1DbRepository());

            _svcSupplyPointDataV1 = new Lazy<ISupplyPointDataV1Service>(() =>
            {
                var service = new SupplyPointDataV1Service(repositorySupplyPointData.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcInterruptionV1 = new Lazy<IInterruptionV1Service>(() =>
            {
                var service = new InterruptionV1Service(repositoryInterruption.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }
    }
}
