using ProtoBuf;
using SharedDataStore;
using System.Runtime.Serialization;

namespace Terranova.Tamm.SharedLibraries.Test.App;

//[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
[ProtoInclude(100, typeof(StrategyResultEx2Fake))]
[DataContract]
public class StrategyResultExFake : IStrategyResultEx
{
    [DataMember]
    [ProtoMember(1)]
    public string Kpdr { get; set; } //Se KPDR è null significa che la StrategyResult è anomala (in caso di NM porta i TTL scaduti)

    [DataMember]
    [ProtoMember(2)]
    public StrategyResultFake Result { get; set; }

    [ProtoIgnore]
    IStrategyResult IStrategyResultEx.Result { get => Result; set => Result = (StrategyResultFake)value; }

    [ProtoIgnore]
    public string Id { get { return Result.Id; } }

    //Empty constructor required by Protobuffer
    public StrategyResultExFake()
    {
        this.Result = null;
        this.Kpdr = null;
    }

    public StrategyResultExFake(StrategyResultFake result, string kpdr)
    {
        this.Result = result;
        this.Kpdr = kpdr;
    }
}
