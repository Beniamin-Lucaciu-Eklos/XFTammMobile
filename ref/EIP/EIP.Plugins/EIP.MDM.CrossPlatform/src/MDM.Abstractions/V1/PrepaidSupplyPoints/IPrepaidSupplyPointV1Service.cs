using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints
{
    public interface IPrepaidSupplyPointV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(PrepaidSupplyPointV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<PrepaidSupplyPointV1> Update(PrepaidSupplyPointV1 dto);
    }
}