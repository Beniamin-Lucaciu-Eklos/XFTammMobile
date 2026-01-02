using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds
{
    public interface ITammMobileLogV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(TammMobileLogV1Filters filters, TrnSearchSettingsV1 settings);

        TammMobileLogV1 Create(TammMobileLicenseLogRawDataV1 dto);

        TammMobileLogV1 Create(TammMobileDeviceSecurityKeysLogRawDataV1 dto);
    }
}