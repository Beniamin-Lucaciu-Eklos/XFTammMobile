using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.Types
{
    public class RealTimeData  
    {
        //IN
        public object rtdRequestsLock = new object();
        public List<StrategyCommand> lNewCommands = new List<StrategyCommand>();
        //OUT
        public object rtdResultsLock = new object();
        public RealTimeDataResults rtdResults = new RealTimeDataResults();
    }
    
    public class RealTimeDataResults
    {
        public string CODUTE;
        public Costruttore Cost;
        public RealTimeReading rtReading;
        public RealTimeParameter rtParameter;
        public List<MeterCommandResult> lExecutedCommands = new List<MeterCommandResult>();
        public List<RecordLOG> lLoggedMeasures; // = new List<MeasureDescriptor>();
    }
}
