using SharedDataStore;

namespace TammMobile.Comm.Ctr.Types;

public class MeterInfoExtended
{
    public MeterInfo MeterInfo { get; set; } = new MeterInfo();
    
    public string CCode { get; set; }
}
