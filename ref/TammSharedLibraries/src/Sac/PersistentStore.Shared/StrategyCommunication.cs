using SharedDataStore;
using System;
using System.Runtime.Serialization;

namespace PersistentStore
{
    [KnownType(typeof(SMSCommunication))]
    [KnownType(typeof(StrategyCommunicationPush))]
    public class StrategyCommunication
    {
        public DateTime DataComunicazione { get; set; }
        public StrategyMode ModoComunicazione { get; set; }
        public string DatiComunicazione { get; set; }
    }
    public class StrategyCommunicationPush : StrategyCommunication
    {
        public NetworkCommunication Data { get; set; }
    }

    public class SMSCommunication : StrategyCommunication
    {
        public SmsChannel smsChannel { get; set; }
    }

    public enum SmsChannel
    {
        MODEM,
        PSTI,
        EIP,
    }
}
