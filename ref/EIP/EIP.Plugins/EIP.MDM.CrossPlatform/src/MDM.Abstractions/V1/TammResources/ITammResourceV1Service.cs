using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources
{
    public interface ITammResourceV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApiGeneralResources(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApiCompanyResources(MdmEnvironmentKind environment, string companyId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApiCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForWfm(TrnSearchSettingsV1 settings);

        AppDictionaryV1 SearchForHesProtocolCodeSuggestionEngine(TrnLanguage language);

        void ValidateSearchFilters(TammResourceV1Filters filters);

        AppDictionaryV1 SearchForMunicipalitySuggestionEngine();
    }
}