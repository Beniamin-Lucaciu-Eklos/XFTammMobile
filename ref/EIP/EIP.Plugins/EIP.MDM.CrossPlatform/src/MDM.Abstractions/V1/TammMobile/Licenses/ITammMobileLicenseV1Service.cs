using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses
{
    public interface ITammMobileLicenseV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings);

        List<TammMobileLicenseExtendedV1> Search(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TammMobileLicenseExtendedV1> UpdateForApi(TammMobileLicenseEditV1 dto);

        TrnDataOutcome<TrnDto> CreateForWfmApi(TammMobileLicenseRequestV1 licenseRequest);

        TrnDataOutcome<TrnDto> SearchForWfmApi(TammMobileLicenseRequestV1 licenseRequest);

        Task LicenseManagerAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        uint GetAlreadyAssignedLicensesCountByWfmId(string wfmId);

        uint GetAlreadyAssignedLicensesCount(string companyId);
    }
}