using SACObjects.Abstractions.Configuration.WebApi;
using System;

namespace SACObjects.Communications.Tps
{
    public interface ITpsManager
    {
        void SetWebApiManager(WebApiManager webApiManager);

        double? GetNewThresholdBalance(string idtlt, double lastTotalizer, DateTime lastTotTimestamp);
        double? GetNewThresholdTotalizer(string idtlt, double lastTotalizer, DateTime lastTotTimestamp);

        (double? balance, double? totalizer) GetNewThresholds(string idtlt, double lastTotalizer, DateTime lastTotTimestamp);
    }
}
