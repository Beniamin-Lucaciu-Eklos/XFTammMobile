using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidBalance
{
    public class PrepaidBalanceV1Service : MdmV1Service<IMdmUnitOfWork>, IPrepaidBalanceV1Service
    {
        private readonly IPrepaidBalanceV1Repository _repoBalance;

        public PrepaidBalanceV1Service(IPrepaidBalanceV1Repository repoPrepaidMeter)
        {
            _repoBalance = repoPrepaidMeter;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoBalance.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(PrepaidBalanceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<PrepaidBalanceV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<PrepaidBalanceV1> Search(PrepaidBalanceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<PrepaidBalanceV1> items = _repoBalance.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateSearchFilters(PrepaidBalanceV1Filters filters)
        {
            filters.SerialNumber?.Validate(TrnFilterMode.Equal);

            filters.SupplyPointCode?.Validate(TrnFilterMode.Equal);
        }

    }
}