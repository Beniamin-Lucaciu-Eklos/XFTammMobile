using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages
{
    public interface IAndroidPackageInfoV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        WfmPackageInfoV1 LoadPackageInfo(string packagePath);
    }
}
