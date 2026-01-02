using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderLogs
{
    public partial class WorkOrderLogV1Service : MdmV1Service<IMdmUnitOfWork>, IWorkOrderLogV1Service
    {
        private readonly IWorkOrderLogV1Repository _repoLogs;

        public WorkOrderLogV1Service(IWorkOrderLogV1Repository repoLogs)
        {
            _repoLogs = repoLogs;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoLogs.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WorkOrderLogV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<WorkOrderLogV1> Search(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                ValidateSearchFilters(filters);

                List<WorkOrderLogV1> items = _repoLogs.Search(constraints, filters, settings).Cast<WorkOrderLogV1>().ToList();

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WorkOrderLogV1Constraints constraints)
        {
            if (constraints.WorkOrderId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrderId);
        }

        public void ValidateSearchFilters(WorkOrderLogV1Filters filters)
        {
            filters.MacroPhase?.Validate(TrnFilterMode.Equal);

            filters.SourceCode?.Validate(TrnFilterMode.Equal);

            filters.TargetCode?.Validate(TrnFilterMode.Equal);
        }

        public TrnDtoCollection SearchForReport(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WorkOrderLogV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
