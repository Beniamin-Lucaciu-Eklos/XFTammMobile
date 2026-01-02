using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMenuItems
{
    public class SwMenuItemV1Service : MdmV1Service<IMdmUnitOfWork>, ISwMenuItemV1Service
    {
        private readonly ISwMenuItemV1Repository _repoSwMenuItem;

        public SwMenuItemV1Service(ISwMenuItemV1Repository repoSwMenuItem)
        {
            _repoSwMenuItem = repoSwMenuItem;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwMenuItem.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForUserFavoritesApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwMenuItemV1 item = LoadForUserFavorites(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwMenuItemV1 LoadForUserFavorites(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwMenuItemV1 item = _repoSwMenuItem.LoadUserFavorite(UnitOfWork.Context.User.Id, id);

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                List<SwMenuItemV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwMenuItemV1> Search(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                if (filters.CompanyId.IsApplicable())
                    return UnitOfWork.Framework.SearchForCompanyAllowedMenus(filters, settings);
                else
                    return _repoSwMenuItem.Search(filters, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForUserApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                List<SwMenuItemV1> items = SearchForUser(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForUserFavoritesApi(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                List<SwMenuItemV1> items = SearchForUserFavorites(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMenuItemV1> SearchForUser(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                return UnitOfWork.Framework.SearchForLoggedUserEnabledSwMenuItems(filters, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwMenuItemV1> SearchForUserFavorites(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                return _repoSwMenuItem.SearchUserFavorites(UnitOfWork.Context.User.Id, filters, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwMenuItemV1Filters filters)
        {
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Application?.Validate(TrnFilterMode.Equal);

            filters.SmartMeteringApplicableServices?.Validate(TrnFilterMode.Equal);

            filters.SmartGridApplicableServices?.Validate(TrnFilterMode.Equal);

            filters.SmartThingsApplicableServices?.Validate(TrnFilterMode.Equal);

            filters.SmartLightingApplicableServices?.Validate(TrnFilterMode.Equal);

            filters.SmartNetworkApplicableServices?.Validate(TrnFilterMode.Equal);

            filters.CompanyId?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwMenuItemV1> CreateForUserFavorites(SwMenuItemV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwMenuItem);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwMenuItemV1 item = null;

                _repoSwMenuItem.DeleteUserFavorite(UnitOfWork.Context.User.Id, dto.Id);
                item = _repoSwMenuItem.CreateUserFavorite(UnitOfWork.Context.User.Id, dto);

                var outcome = item.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteForUserFavorites(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwMenuItemV1 existing = _repoSwMenuItem.LoadUserFavorite(UnitOfWork.Context.User.Id, id);
                if (existing == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwMenuItem.ToKvp(id));

                var result = _repoSwMenuItem.DeleteUserFavorite(UnitOfWork.Context.User.Id, id);

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AppDictionaryV1 SearchForSuggestionEngine(TrnLanguage language)
        {
            try
            {
                var dictionaryValues = new List<string>();

                var items = _repoSwMenuItem.Search(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());

                items?.ForEach(x =>
                {
                    var value = UnitOfWork.Resources.GetResource(x.Description, language.ToCultureInfo());
                    if (!value.IsNullOrEmpty())
                        dictionaryValues.Add(value);
                });

                var nextMonth = DateTime.Now.AddMonths(1);
                var dictionary = new AppDictionaryV1()
                {
                    Code = MdmConstants.AppDictionaryMenu,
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