using PersistentStore;
using SharedDataStore;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacWriteResult
{
    public MeterCommunicationResult CommunicationResult { get; set; }
    public StatoPacchetto ValidaPacchettoRx { get; set; }
}
