using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems
{
    public interface ISwMenuItemV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForUserFavoritesApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForUserApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForUserFavoritesApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForUser(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SwMenuItemV1> CreateForUserFavorites(SwMenuItemV1 dto);

        TrnDataOutcome<int> DeleteForUserFavorites(string id);

        AppDictionaryV1 SearchForSuggestionEngine(TrnLanguage language);
    }
}