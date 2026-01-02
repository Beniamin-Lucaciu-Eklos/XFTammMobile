using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources
{
    public class TammResourceV1Service : MdmV1Service<IMdmUnitOfWork>, ITammResourceV1Service
    {
        private readonly ITammGeneralResourceV1Repository _repoTammGeneralResources;
        private readonly ITammUserResourceV1Repository _repoTammUserResources;

        public TammResourceV1Service(ITammGeneralResourceV1Repository repoTammGeneralResources, ITammUserResourceV1Repository repoTammUserResources)
        {
            _repoTammGeneralResources = repoTammGeneralResources;
            _repoTammUserResources = repoTammUserResources;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoTammGeneralResources.UnitOfWork = UnitOfWork;
            _repoTammUserResources.UnitOfWork = UnitOfWork;
        }

        public List<TammResourceV1> SearchForGeneralResources(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<TammResourceV1> items = _repoTammGeneralResources.Search(environment, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TammResourceV1> SearchForCompanyResources(MdmEnvironmentKind environment, string companyId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                ValidateSearchFilters(filters);

                List<TammResourceV1> items = _repoTammUserResources.SearchForCompanyResources(environment, companyId, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TammResourceV1> SearchForCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyProfileId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                ValidateSearchFilters(filters);

                List<TammResourceV1> items = _repoTammUserResources.SearchForCompanyProfileResources(environment, companyProfileId, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TammMobileResourceV1> SearchWfm()
        {
            try
            {
                string companyId = Model.Common.EIPEnvironment.IDNs.First();
                string eipMode = Model.Common.EIPEnvironment.GetMode(companyId);

                List<TammMobileResourceV1> tammMobileResources = new List<TammMobileResourceV1>();
                tammMobileResources.Add(new TammMobileResourceV1 { Key = "EIPMODE", Value = eipMode });

                return tammMobileResources;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(TammResourceV1Filters filters)
        {
            filters.Kind?.Validate(TrnFilterMode.Equal);

            filters.Services?.Validate(TrnFilterMode.Equal);

            filters.ParentKind?.Validate(TrnFilterMode.Equal);

            filters.ParentValue?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApiGeneralResources(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<TammResourceV1> items = SearchForGeneralResources(environment, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApiCompanyResources(MdmEnvironmentKind environment, string companyId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<TammResourceV1> items = SearchForCompanyResources(environment, companyId, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApiCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<TammResourceV1> items = SearchForCompanyProfileResources(environment, companyProfileId, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfm(TrnSearchSettingsV1 settings)
        {
            try
            {
                IEnumerable<TammMobileResourceV1> items = SearchWfm();

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AppDictionaryV1 SearchForHesProtocolCodeSuggestionEngine(TrnLanguage language)
        {
            try
            {
                var dictionaryValues = new List<string>();

                var items = SearchForGeneralResources(MdmEnvironmentKind.SmartMetering, new TammResourceV1Filters() { Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.HesProtocolCode) }, new TrnSearchSettingsV1());

                items?.ForEach(x =>
                {
                    if (!x.Value.IsNullOrEmpty())
                        dictionaryValues.Add(x.Value);

                });

                var nextMonth = DateTime.Now.AddMonths(1);
                var dictionary = new AppDictionaryV1()
                {
                    Code = MdmConstants.AppDictionaryHesProtocols,
                    ExpirationDate = new DateTime(nextMonth.Year, nextMonth.Month, 1, 0, 0, 0),
                    Values = dictionaryValues,
                };
                return dictionary;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AppDictionaryV1 SearchForMunicipalitySuggestionEngine() 
        {
            try
            {
                var dictionaryValues = new List<string>();

                TammResourceV1Filters filters = new() { Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.City) };

                var companyResource = SearchForGeneralResources(MdmEnvironmentKind.SmartMetering, filters, new TrnSearchSettingsV1());

                dictionaryValues.AddRange(companyResource.Select(el => el.Value).ToList());
                
                var nextMonth = DateTime.Now.AddMonths(1);
                var dictionary = new AppDictionaryV1()
                {
                    Code = MdmConstants.AppDictionaryMunicipalities,
                    ExpirationDate = new DateTime(nextMonth.Year, nextMonth.Month, 1, 0, 0, 0),
                    Values = dictionaryValues,
                };
                return dictionary;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

        }
    }
}