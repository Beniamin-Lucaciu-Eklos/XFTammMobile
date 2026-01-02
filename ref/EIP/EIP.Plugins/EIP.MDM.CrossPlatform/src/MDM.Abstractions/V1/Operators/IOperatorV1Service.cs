using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    public interface IOperatorV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        OperatorV1 Load(string id);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(OperatorV1Filters filters, TrnSearchSettingsV1 settings);

        List<OperatorV1> Search(bool applyLoggedUserRules, OperatorV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(OperatorV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfm(string wfmId);

        TrnDataOutcome<TrnDtoCollection> SearchForUnlinkedForApi(string companyProfileId, string userId, UnlinkedOperatorV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(OperatorV1Filters filters);

        TrnDataOutcome<OperatorV1> Create(OperatorV1 dto);

        TrnDataOutcome<OperatorV1> Update(OperatorV1 dto);

        TrnDataOutcome<OperatorV1> UpdateForApi(OperatorEditV1 dto);

        TrnDataOutcome<int> Delete(string id);

        TrnDataOutcome<TrnDtoCollection> SearchAvailableOperatorsForLoggedUserApi(OperatorV1Filters filters, TrnSearchSettingsV1 settings);

        string LoadCompanyIdFromOperatorId(string operatorId);
    }
}