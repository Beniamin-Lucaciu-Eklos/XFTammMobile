using SACObjects.Communications;
using SharedDataStore;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class CacheReaderProxyFake : ICacheReader
{
    public int GetLrc<T>(T sr) => 0;

    public Dictionary<string, Parameters> ReadDTMCacheFromSACRT(Dictionary<string, int> hashdiz) => null;

    public Dictionary<string, DeviceRegistry> ReadPdrCacheFromSACRT(Dictionary<string, int> hashdiz) => null;

    public StrategyRegistry ReadAnagraficaFromSACRT(string idtlt) => null;

    public Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> ReadTraceMeasureRangeFromSACRT() => null;
}
