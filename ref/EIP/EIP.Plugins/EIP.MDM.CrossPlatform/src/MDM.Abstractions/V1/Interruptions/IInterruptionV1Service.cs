using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    public interface IInterruptionV1Service : IMdmService<IMdmUnitOfWork>
    {
        List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> items);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(ElectricInterruptionV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(InterruptionV1Constraints constraints, ElectricInterruptionV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchFilters(ElectricInterruptionV1Filters filters);
    }
}