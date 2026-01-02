using DBEnum;
using ProtoBuf;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class ValveStatusGroup
    {
        [DataMember]
        public byte? valveStatusValue { get; set; }
        [DataMember]
        public ValveStatus? valveStatus { get; set; }
        [DataMember]
        public ControlState? controlState { get; set; }
        [DataMember]
        public StatusReason? statusReason { get; set; }
    }

    public enum ValveStatus
    {
        [DBValue("C")]
        [DBDescription("CONNECTED")]
        CONNECTED,
        [DBValue("D")]
        [DBDescription("DISCONNECTED")]
        DISCONNECTED
    }

    public enum ControlState
    {
        [DBValue("D")]
        [DBDescription("Disconnected")]
        Disconnected,
        [DBValue("C")]
        [DBDescription("Connected")]
        Connected,
        [DBValue("R")]
        [DBDescription("ReadyForReconnection")]
        ReadyForReconnection
    }

    //I valori delle causali sono presi dal CTR: appendice B al protocollo CTRV20
    public enum StatusReason
    {
        [DBValue("N")]
        [DBDescription("NoMorePasswordRetries")]
        NoMorePasswordRetries,
        [DBValue("M")]
        [DBDescription("Manumission")]
        Manumission,
        [DBValue("B")]
        [DBDescription("Battery")]
        Battery,
        [DBValue("C")]
        [DBDescription("NoCommunication")]
        NoCommunication,
        [DBValue("L")]
        [DBDescription("LossOnReopening")]
        LossOnReopening,
        [DBValue("R")]
        [DBDescription("NoMoreLossOnReopeningRetries")]
        NoMoreLossOnReopeningRetries,
        [DBValue("X")]
        [DBDescription("GenericCustomReason")]
        CustomReason, //Valore Custom generico
        [DBValue("P")]
        [DBDescription("NoMorePrepaidAmount")]
        NoMorePrepaidAmount //Valore Custom introdotto da Zenner
    }
}
