using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface ILoadProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchConstraints(LoadProfileInfoV1Constraints constraints);
        void ValidateSearchFilters(LoadProfileInfoV1Filters filters);
        TrnDataOutcome<TrnDto> LoadForApi(LoadProfileInfoV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchConstraints(VersionedLoadProfileInfoV1Constraints constraints);
        void ValidateSearchFilters(VersionedLoadProfileInfoV1Filters filters);
        TrnDataOutcome<TrnDto> LoadForApi(VersionedLoadProfileInfoV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchChartForApi(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnReportSettingsV1 settings);
        TrnDataOutcome<OperationInfoV1> EnqueueExport(LoadProfileExportRequestV1 request, MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, TrnSearchSettingsV1 settings);

    }
}