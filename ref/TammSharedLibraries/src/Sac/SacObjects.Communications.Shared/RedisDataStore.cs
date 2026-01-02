using PersistentStore;
using SharedDataStore;
using System.Collections.Generic;

namespace SACObjects.Communications
{
    /// <summary>
    /// Realizzazione dell'interfaccia IDataStore che usa REDIS
    /// </summary>
    public class RedisDataStore : IDataStore
    {
        private readonly ISacRedis _redis;

        public RedisDataStore(ISacRedis redis)
        {
            _redis = redis;
        }

        public bool WriteStore(string Idtlt, List<MeasureDescriptor> Readings)
        {
            return _redis.WriteDataRetention(Idtlt, Readings);
        }

        public List<MeasureDescriptor> ReadStore(string Idtlt)
        {
            return _redis.ReadDataRetention(Idtlt);
        }

        public void DelStore(string Idtlt)
        {
            _redis.DeleteDataRetention(Idtlt);
        }
    }
}
