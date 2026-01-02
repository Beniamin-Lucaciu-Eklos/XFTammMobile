using PersistentStore;
using System;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered as singleton
    public class DisconnectionProfiles : CacheProviderDiz<int, DisconnectionProfile>
    {
        public DisconnectionProfiles(ISacRedis redis)
            : base(TimeSpan.FromHours(1), redis.GetDisconnectionProfile)
        {
        }

        //Questo Fake è inutile se ISacRedis viene popolato adeguatamente
        public DisconnectionProfiles()
            : base(TimeSpan.FromHours(1), Fake)
        {
        }

        private static bool Fake(int id, out DisconnectionProfile b)
        {
            b = null;
            return true;
        }
    }
}
