using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwResources;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwResources
{
    public class SwResourcesV1Service : MdmV1Service<IMdmUnitOfWork>, ISwResourcesV1Service
    {
        private readonly ISwResourcesV1Repository _repoSwResources;

        public SwResourcesV1Service(ISwResourcesV1Repository repoSwResources)
        {
            _repoSwResources = repoSwResources;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwResources.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string key, TrnSearchSettingsV1 settings)
        {
            try
            {
                TrnSwResourceV1 item = Load(key);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TrnSwResourceV1 Load(string key)
        {
            try
            {
                if (key.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Key);

                TrnSwResourceV1 item = _repoSwResources.Load(key);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(key));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(TrnSwResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                IEnumerable<TrnSwResourceV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TrnSwResourceV1> Search(TrnSwResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);
                List<TrnSwResourceV1> items = _repoSwResources.Search(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateSearchFilters(TrnSwResourceV1Filters filters)
        {
            filters.Key?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.StartsWith, TrnFilterMode.EndsWith }, TrnFilterMode.Equal);

            filters.ResourceSetKey?.Validate(TrnFilterMode.Equal);

            filters.Language?.Validate(TrnFilterMode.Equal);
        }
    }
}