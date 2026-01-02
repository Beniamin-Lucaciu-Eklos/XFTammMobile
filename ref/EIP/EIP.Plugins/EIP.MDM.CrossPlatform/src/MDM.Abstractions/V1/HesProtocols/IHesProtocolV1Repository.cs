using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesProtocols
{
    public interface IHesProtocolV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalHesProtocolV1 LoadByHesProtocolCode(string deviceHesProtocolCode);
    }
}
