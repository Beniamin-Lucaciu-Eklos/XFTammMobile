using PersistentStore;
using System;

namespace SACObjects.Communications
{
    public class FirmwareHelper
    {
        public readonly static CacheDiz<string, Info> Info_Cache = new CacheDiz<string, Info>(TimeSpan.FromMinutes(30));

        public class Info
        {
            public byte[] dat;
            public string signature;
        }        
    }
}
