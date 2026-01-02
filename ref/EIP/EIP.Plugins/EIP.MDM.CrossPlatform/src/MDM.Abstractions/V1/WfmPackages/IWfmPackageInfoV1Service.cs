using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages
{
    public interface IWfmPackageInfoV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<WfmPackageInfoV1> Load(TammMobilePlatform platform);
    }
}
