using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    public interface ITammMobileLogV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<TammMobileLogExtendedV1> Search(TammMobileLogV1Filters filters, TrnSearchSettingsV1 settings);

        TammMobileLogV1 Load(string wfmId);

        TammMobileLogV1 Create(TammMobileLicenseLogRawDataV1 dto);

        TammMobileLogV1 Create(TammMobileDeviceSecurityKeysLogRawDataV1 dto);
    }
}
