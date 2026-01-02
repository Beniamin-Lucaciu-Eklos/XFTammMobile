using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    public interface IEnelTwoBeatSecurityMaterialV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SecurityKeyV1 GetToken(MdmJwtTokenAlgorithm algorithm, uint numberOfValidityDays);
    }
}
