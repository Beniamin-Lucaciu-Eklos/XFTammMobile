using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public interface ICommandRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalCommandRawDataV1 Create(InternalCommandRawDataV1 dto);

        int Import(long marker);

        int Mark(long marker, int maxItems);

        int Delete(long marker);

        int UnmarkForCleanup(long marker);
    }
}
