using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwControlSettings
{
    public class SwControlSettingV1Service : MdmV1Service<IMdmUnitOfWork>, ISwControlSettingV1Service
    {
        private readonly ISwControlSettingV1Repository _repoSwControlSettings;

        public SwControlSettingV1Service(ISwControlSettingV1Repository repoSwControlSettings)
        {
            _repoSwControlSettings = repoSwControlSettings;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwControlSettings.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwControlSettingV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwControlSettingV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwControlSettingV1 item = _repoSwControlSettings.Load(id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwControlSettingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwControlSettingV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwControlSettingV1> Search(SwControlSettingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwControlSettingV1> items = _repoSwControlSettings.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwControlSettingV1Filters filters)
        {
            filters.ControlId?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwControlSettingV1> Create(SwControlSettingV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwControlSetting);

                if (dto.ControlId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ControlId);

                if (dto.ElementId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ElementId);

                if (dto.Key.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Key);

                dto = _repoSwControlSettings.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<SwControlSettingV1>> CreateForDataSet(List<SwControlSettingV1> dtoItems)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwControlSetting);

                List<SwControlSettingV1> items = new List<SwControlSettingV1>();

                foreach (SwControlSettingV1 dto in dtoItems)
                {
                    _repoSwControlSettings.DeleteBy(dto.ControlId, dto.ElementId, dto.Key);
                    var createdSettings = _repoSwControlSettings.Create(dto);
                    items.Add(createdSettings);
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

        public TrnDataOutcome<SwControlSettingV1> Update(SwControlSettingV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwControlSetting);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                dto = _repoSwControlSettings.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwControlSetting.ToKvp(dto?.Id));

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

                SwControlSettingV1 existing = _repoSwControlSettings.Load(id);
                if (existing == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwControlSetting.ToKvp(id));

                var result = 0;
                result = _repoSwControlSettings.Delete(id);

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