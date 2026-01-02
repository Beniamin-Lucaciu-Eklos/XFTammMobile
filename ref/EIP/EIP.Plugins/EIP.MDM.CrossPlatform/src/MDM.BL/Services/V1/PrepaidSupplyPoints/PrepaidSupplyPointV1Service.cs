using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidSupplyPoints
{
    public class PrepaidSupplyPointV1Service : MdmV1Service<IMdmUnitOfWork>, IPrepaidSupplyPointV1Service
    {
        private readonly IPrepaidSupplyPointV1Repository _repoPrepaidMeter;

        public PrepaidSupplyPointV1Service(IPrepaidSupplyPointV1Repository repoPrepaidMeter)
        {
            _repoPrepaidMeter = repoPrepaidMeter;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoPrepaidMeter.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                PrepaidSupplyPointV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private PrepaidSupplyPointV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                PrepaidSupplyPointV1 item = _repoPrepaidMeter.Load(id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(PrepaidSupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<PrepaidSupplyPointV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<PrepaidSupplyPointV1> Search(PrepaidSupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<PrepaidSupplyPointV1> items = _repoPrepaidMeter.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateSearchFilters(PrepaidSupplyPointV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.SerialNumber?.Validate(TrnFilterMode.Equal);

            filters.SupplyPointCode?.Validate(TrnFilterMode.Equal);

            filters.ExternalCompanyId?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<PrepaidSupplyPointV1> Update(PrepaidSupplyPointV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrepaidMeter);

                if (dto.SupplyPoint == null || dto.SupplyPoint.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);

                if (dto.TariffKind.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TariffKind);

                UnitOfWork.Transactional(inTransaction => dto = _repoPrepaidMeter.Update(dto));

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.PrepaidMeter.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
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