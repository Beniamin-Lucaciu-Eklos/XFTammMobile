using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    public interface ICustomerV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(CustomerV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(CustomerV1Filters filters, TrnReportSettingsV1 settings);

        List<CustomerV1> Search(CustomerV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(CustomerV1Filters filters);

        TrnDataOutcome<CustomerV1> Create(CustomerV1 dto);

        TrnDataOutcome<CustomerExtendedV1> CreateForExtended(CustomerExtendedEditV1 dto);

        TrnDataOutcome<CustomerV1> Update(CustomerV1 dto);

        TrnDataOutcome<CustomerExtendedV1> UpdateForExtended(CustomerExtendedEditV1 dto);

        TrnDataOutcome<int> Delete(string id);

        TrnDataOutcome<int> DeleteForDataSet(List<string> idItems);
    }
}