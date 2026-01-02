using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class MeterCommandResult : IGuided
    {
        [DataMember]
        public Guid Ticket { get; set; }
        Guid IGuided.Tkt { get { return Ticket; } }
        [DataMember]
        public StatoComando Esito { get; set; }
        [DataMember]
        public DateTime DataExe { get; set; }
        [DataMember]
        public int? FC { get; set; }

        [DataMember]
        public string FailureRson { get; set; }

        [DataMember]
        public unsolicited_notify_command UnsolicitedNotify { get; set; }

        [DataMember]
        public bool LastCMDD { get; set; }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class unsolicited_notify_command
    {
        [DataMember]
        public string CMDK { get; set; } //TODO: mappare con un enumerato
        [DataMember]
        public string ARGS { get; set; }
    }
}
