using DiskQueue;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing
{
    public interface IPersistentQueuesV1Repository
    {
        public IPersistentQueue GetQueue(string queuePath);

        public void DisposeAll();
    }
}
