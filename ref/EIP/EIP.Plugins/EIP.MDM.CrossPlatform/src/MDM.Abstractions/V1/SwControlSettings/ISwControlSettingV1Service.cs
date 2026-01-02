using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings
{
    public interface ISwControlSettingV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwControlSettingV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(SwControlSettingV1Filters filters);

        TrnDataOutcome<SwControlSettingV1> Create(SwControlSettingV1 swControlSetting);

        TrnDataOutcome<List<SwControlSettingV1>> CreateForDataSet(List<SwControlSettingV1> swControlSettings);

        TrnDataOutcome<SwControlSettingV1> Update(SwControlSettingV1 swControlSetting);

        TrnDataOutcome<int> Delete(string id);
    }
}