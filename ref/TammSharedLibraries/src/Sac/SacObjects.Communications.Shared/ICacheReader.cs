using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered ICacheReaderProxy
    public interface ICacheReader
    {
        int GetLrc<T>(T sr);

        Dictionary<string, Parameters> ReadDTMCacheFromSACRT(Dictionary<string, int> hashdiz);

        Dictionary<string, DeviceRegistry> ReadPdrCacheFromSACRT(Dictionary<string, int> hashdiz);

        StrategyRegistry ReadAnagraficaFromSACRT(string idtlt);

        Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> ReadTraceMeasureRangeFromSACRT();
    }
}
