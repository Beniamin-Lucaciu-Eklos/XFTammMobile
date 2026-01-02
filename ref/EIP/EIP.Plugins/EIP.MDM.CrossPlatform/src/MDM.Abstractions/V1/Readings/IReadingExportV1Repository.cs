using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IReadingExportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkForSendToValidationAndReconstructionModule(long marker, int maxItems);
        int SendToValidationAndReconstructionModule(long marker);

        int UnmarkForCleanup(long cleanupMarker);
    }
}