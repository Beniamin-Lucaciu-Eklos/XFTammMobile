using ProtoBuf;
using System.Runtime.Serialization;

namespace Terranova.Tamm.SharedLibraries.Test.App;

[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
[DataContract]
public class StrategyResultEx2Fake : StrategyResultExFake
{
    [DataMember]
    public int Priority { get; set; }

    [DataMember]
    public string CommunicationHandlerId { get; set; }

    //Empty constructor required by Protobuffer
    public StrategyResultEx2Fake()
    {
        this.Result = null;
        this.Priority = 10;
    }

    public StrategyResultEx2Fake(StrategyResultFake result, int priority)
    {
        this.Result = result;
        this.Priority = priority;
    }

    public StrategyResultEx2Fake(string kpdr, StrategyResultFake result, int priority, string CommunicationHandlerId) 
        : base(result, kpdr)
    {
        this.Priority = priority;
        this.CommunicationHandlerId = CommunicationHandlerId;
    }
}
