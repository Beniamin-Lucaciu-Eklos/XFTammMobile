using ProtoBuf;
using System.Runtime.Serialization;

namespace TammMobile.Comm.Shared.Sac;

[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
[DataContract]
public class TMSacStrategyResultEx2 : TMSacStrategyResultEx
{
    [DataMember]
    public int Priority { get; set; }

    [DataMember]
    public string CommunicationHandlerId { get; set; }

    //Empty constructor required by Protobuffer
    public TMSacStrategyResultEx2()
    {
        this.Result = null;
        this.Priority = 10;
    }

    public TMSacStrategyResultEx2(TMSacStrategyResult result, int priority)
    {
        this.Result = result;
        this.Priority = priority;
    }

    public TMSacStrategyResultEx2(string kpdr, TMSacStrategyResult result, int priority, string CommunicationHandlerId) 
        : base(result, kpdr)
    {
        this.Priority = priority;
        this.CommunicationHandlerId = CommunicationHandlerId;
    }
}
