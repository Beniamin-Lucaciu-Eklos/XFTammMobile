using ProtoBuf;
using SharedDataStore;
using System.Runtime.Serialization;

namespace TammMobile.Comm.Shared.Sac;

//[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
[ProtoInclude(100, typeof(TMSacStrategyResultEx2))]
[DataContract]
public class TMSacStrategyResultEx : IStrategyResultEx
{
    [DataMember]
    [ProtoMember(1)]
    public string Kpdr { get; set; } //Se KPDR è null significa che la StrategyResult è anomala (in caso di NM porta i TTL scaduti)

    [DataMember]
    [ProtoMember(2)]
    public TMSacStrategyResult Result { get; set; }

    [ProtoIgnore]
    IStrategyResult IStrategyResultEx.Result { get => Result; set => Result = (TMSacStrategyResult)value; }

    [ProtoIgnore]
    public string Id { get { return Result.Id; } }

    //Empty constructor required by Protobuffer
    public TMSacStrategyResultEx()
    {
        this.Result = null;
        this.Kpdr = null;
    }

    public TMSacStrategyResultEx(TMSacStrategyResult result, string kpdr)
    {
        this.Result = result;
        this.Kpdr = kpdr;
    }
}
