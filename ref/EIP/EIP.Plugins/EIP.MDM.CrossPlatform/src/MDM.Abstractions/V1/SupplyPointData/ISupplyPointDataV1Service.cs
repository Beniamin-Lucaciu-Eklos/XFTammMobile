using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData
{
    public interface ISupplyPointDataV1Service : IMdmService<IMdmUnitOfWork>
    {
        InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 dto);

        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool? bidirectionality, TrnSearchSettingsV1 settings);

        SupplyPointTariffConfigurationV1 Load(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool useDefaultConfigurationIfNeeded, bool? bidirectionalSupply);

        Task SendToMCDMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        InternalSupplyPointDataV1 Load(string id);
    }
}