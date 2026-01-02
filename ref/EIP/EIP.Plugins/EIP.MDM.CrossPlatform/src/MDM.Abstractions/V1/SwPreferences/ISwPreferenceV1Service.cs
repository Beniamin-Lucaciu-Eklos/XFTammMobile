using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences
{
    public interface ISwPreferenceV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwPreferenceV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SwPreferenceV1> Create(SwPreferenceV1 swPreference);

        TrnDataOutcome<List<SwPreferenceV1>> CreateForDataSet(List<SwPreferenceV1> swPreferences);

        TrnDataOutcome<SwPreferenceV1> Update(SwPreferenceV1 swPreference);

        TrnDataOutcome<int> Delete(string id);
    }
}