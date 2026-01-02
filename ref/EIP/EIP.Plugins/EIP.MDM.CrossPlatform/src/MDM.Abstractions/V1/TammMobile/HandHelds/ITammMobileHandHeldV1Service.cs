using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds
{
    public interface ITammMobileHandHeldV1Service : IMdmService<IMdmUnitOfWork>
    {
        TammMobileHandHeldV1 CreateHandHeldInfoByRequest(TammMobileLicenseRequestV1 request);

        TammMobileHandHeldV1 UpdateHandHeldInfoByRequest(ITammMobileHandHeldRequestV1 request);
    }
}