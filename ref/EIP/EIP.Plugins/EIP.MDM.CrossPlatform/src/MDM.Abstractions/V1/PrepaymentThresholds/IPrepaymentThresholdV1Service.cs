using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds
{
    public interface IPrepaymentThresholdV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(PrepaymentThresholdV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<PrepaymentThresholdV1> Update(PrepaymentThresholdV1 dto);

        TrnDataOutcome<PrepaymentThresholdV1> Create(PrepaymentThresholdV1 dto);
    }
}