using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses
{
    public interface ITammMobileLicenseV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        TammMobileLicenseExtendedV1 LoadForExtended(string id);

        uint Count(string companyId, TrnEnumArrayFilter<TammMobileLicenseStatus> status);

        List<TammMobileLicenseV1> Search(string wfmId, string deviceId = null, string activationKey = null, TrnEnumArrayFilter<TammMobileLicenseStatus> status = null);

        List<TammMobileLicenseExtendedV1> SearchForExtended(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings);

        TammMobileLicenseV1 CreateForWfm(string wfmId, TammMobileLicenseRequestV1 request, TammMobileLicenseStatus status, DateTime? expirationDate, byte[] activationKey);

        TammMobileLicenseV1 Update(TammMobileLicenseV1 dto);

        TammMobileLicenseExtendedV1 UpdateForExtended(TammMobileLicenseExtendedV1 dto);

        int Delete(string id);

        int UpdateExpiredLicenses(int maxItems);

        string ExtractCompanyId(string wfmId);

        int ReleaseExpiredLicenses(string companyId, uint tolleranceDays, int maxItems);
    }
}