namespace TammMobile.Comm.Ctr.Types
{
    public class ValveStatusGroup
    {
        public int ValveStatusValue { get; set; }
        public ValveStatus? valveStatus { get; set; }
        public ControlState? controlState { get; set; }
        public ClosureReason? closureReason { get; set; }
    }

    public enum ValveStatus
    {
        Connected,
        Disconnected
    }

    public enum ControlState
    {
        Disconnected,
        Connected,
        ReadyForReconnection
    }

    //I valori delle causali sono presi dal CTR: appendice B al protocollo CTRV20
    public enum ClosureReason
    {
        NoMorePasswordRetries = 90,
        Manumission = 91,
        Battery = 92,
        NoCommunication = 93,
        LossOnReopening = 94,
        NoMoreLossOnReopeningRetries = 95
    }
}
