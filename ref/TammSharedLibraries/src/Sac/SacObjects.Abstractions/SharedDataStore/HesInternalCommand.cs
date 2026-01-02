using System;

namespace SharedDataStore
{
    public class HesInternalCommand
    {
        public Guid Tkt { get; set; }
        public string RemoteReadingId { get; set; }
        public DateTime CreationTimestamp { get; set; }
        public DateTime? OutcomeReceivingTimestamp { get; set; }
        public StatoComando CommandStatus { get; set; }  //Da rimappare
        public string CommandKey { get; set; }
        public string CommandArgs { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string FailureReason { get; set; }

        //public HesInternalCommandStatus MapCmdStatus(StatoComando statoComando)
        //{
        //    switch (statoComando)
        //    {
        //        case StatoComando.Ok:
        //            return HesInternalCommandStatus.AcceptedByMeter;

        //        case StatoComando.Ko:
        //        case StatoComando.Timeout:
        //            return HesInternalCommandStatus.Failed;

        //        default:
        //            throw new NotImplementedException($"Value StatoComando.{statoComando} is not mappable to HesInternalCommandStatus");

        //    }
        //}
    }

    public class PushInternalCommandOutcome
    {
        public Guid CommandId { get; set; }
        public bool Outcome { get; set; }
        public string ErrorDetails { get; set; }
    }

    public enum HesInternalCommandStatus
    {
        AcceptedByMeter, // Ok
        Failed, // Ko, Timeout
        Canceled
    };

    public enum HesInternalCommandType
    {
        MDMConfiguration, // tutti gli altri (Local presente in enum ma mai valorizzato...possibile?)
        Spontaneous, // Unsolicited
        Unplanned // UnsolicitedNotify
    }

}
