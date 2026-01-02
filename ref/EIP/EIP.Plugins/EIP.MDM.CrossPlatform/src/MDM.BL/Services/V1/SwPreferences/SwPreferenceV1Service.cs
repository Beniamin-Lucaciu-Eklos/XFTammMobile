using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwPreferences
{
    public class SwPreferenceV1Service : MdmV1Service<IMdmUnitOfWork>, ISwPreferenceV1Service
    {
        private readonly ISwPreferenceV1Repository _repoSwPreferences;

        public SwPreferenceV1Service(ISwPreferenceV1Repository repoSwPreferences)
        {
            _repoSwPreferences = repoSwPreferences;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwPreferences.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwPreferenceV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwPreferenceV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwPreferenceV1 item = _repoSwPreferences.Load(id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwPreferenceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwPreferenceV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwPreferenceV1> Search(SwPreferenceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwPreferenceV1> items = _repoSwPreferences.Search(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateSearchFilters(SwPreferenceV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Key?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwPreferenceV1> Create(SwPreferenceV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwPreference);

                if (dto.Key.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Key);

                dto = _repoSwPreferences.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<SwPreferenceV1>> CreateForDataSet(List<SwPreferenceV1> dtoItems)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwPreference);

                List<SwPreferenceV1> items = new List<SwPreferenceV1>();

                foreach (SwPreferenceV1 swPreference in dtoItems)
                {
                    if (swPreference.Key.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Key);

                    // in this case if the resource exists it is overwritten, otherwise creates it
                    _repoSwPreferences.DeleteByKey(swPreference.Key);
                    var createdItem = _repoSwPreferences.Create(swPreference);
                    items.Add(createdItem);
                }

                var outcome = items.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SwPreferenceV1> Update(SwPreferenceV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwPreference);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                dto = _repoSwPreferences.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwPreference.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwPreferenceV1 existing = _repoSwPreferences.Load(id);
                if (existing == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwPreference.ToKvp(id));

                var result = _repoSwPreferences.Delete(id);

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}