using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    public interface IInterruptionV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> items);

        List<WebElectricInterruptionV1> Search(ElectricInterruptionV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
