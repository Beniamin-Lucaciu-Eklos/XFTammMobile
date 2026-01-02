using PersistentStore;

namespace SACObjects.Communications.Strategies
{
    public interface IPacketEncode
    {
        int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr);
    }
}
