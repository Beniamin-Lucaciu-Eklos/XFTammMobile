using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public interface IRealTimeSurvey
    {
        IStrategyResult InitRealTimeData(RealTimeData rtd);

        void ExecuteRealTimeSurvey(IStrategyResult sr);
    }
}
