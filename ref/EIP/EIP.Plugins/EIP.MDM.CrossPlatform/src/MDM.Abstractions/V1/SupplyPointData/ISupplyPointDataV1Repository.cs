using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData
{
    public interface ISupplyPointDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalSupplyPointDataV1 Load(string id);

        InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 item);

        SupplyPointTariffConfigurationV1 LoadTariffConfiguration(string supplyPointCode, SupplyPointTariffConfigurationPeriod period);

        int SendToMcdm(long marker, int maxItems);

        void Cleanup(long cleanupTag);
    }
}
