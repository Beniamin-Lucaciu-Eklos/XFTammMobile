using PersistentStore;

namespace TammMobile.Core.App;

public interface ITMSacRedis : ISacRedis
{
    ITMWdbManager WdbManager { get; }
}