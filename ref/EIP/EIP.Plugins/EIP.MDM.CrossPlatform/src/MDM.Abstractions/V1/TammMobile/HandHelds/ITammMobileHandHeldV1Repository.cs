using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds
{
    public interface ITammMobileHandHeldV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        TammMobileHandHeldV1 Load(string id);

        TammMobileHandHeldV1 Create(TammMobileHandHeldV1 dto);

        TammMobileHandHeldV1 Create(TammMobileLicenseRequestV1 dto);

        TammMobileHandHeldV1 Update(TammMobileHandHeldV1 dto);
    }
}
