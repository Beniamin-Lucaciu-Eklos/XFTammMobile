using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    public class RealTimeData   //Questa classe è instanziata nella ExtraInfo della StrategyResult quando si usa il RealTime
    {
        //IN
        public object rtdRequestsLock = new object();
        public List<StrategyCommand> lNewCommands = new List<StrategyCommand>();
        //OUT
        public object rtdResultsLock = new object();
        public RealTimeDataResults rtdResults = new RealTimeDataResults();

    }


    [DataContract]
    public class RealTimeDataResults
    {
        [DataMember]
        public string IDTLT { get; set; }
        [DataMember]
        public Costruttore Cost { get; set; }
        [DataMember]
        public RealTimeReading rtReading { get; set; }
        [DataMember]
        public RealTimeParameter rtParameter { get; set; }
        [DataMember]
        public List<MeterCommandResult> lExecutedCommands = new List<MeterCommandResult>();
        [DataMember]
        public List<RecordLOG> lLoggedMeasures { get; set; } // = new List<MeasureDescriptor>();
    }
}
