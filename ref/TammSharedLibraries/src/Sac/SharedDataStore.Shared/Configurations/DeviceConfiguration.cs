using ProtoBuf;
using SharedDataStore.Configurations;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [ProtoInclude(200, typeof(FastLoggerConfiguration))]
    [ProtoInclude(300, typeof(EnigmaDeviceConfiguration))]
    [ProtoInclude(400, typeof(GasMeterConfiguration))]
    [ProtoInclude(500, typeof(FIOECUConf))]
    [ProtoInclude(600, typeof(WaterMeterConfiguration))]
    [DataContract]
    public class DeviceConfiguration  
    {
        public enum tExtension
        {
            BaseDevice,
            GasMeter,
            PowerMeter,
            Concentrator,
            FIOECU,
            Smartlog,
            Drone,
            WaterMeter,
            FastLogger,
            Ausy
        }

        /// <summary>
        /// General purpose address of the device.
        /// </summary>
        [DataMember]
        public string Address { get; set; }

        /// <summary>
        /// It contains the current device operating mode.
        /// </summary>
        [DataMember]
        public byte? DeviceStatus { get; set; }

        /// <summary>
        /// Modem duty cycle within communication window.
        /// </summary>
        [DataMember]
        public StrategyWindow WakeUpConfiguration { get; set; }

        /// <summary>
        /// Group of variables containing IP address, port or phone number of the server contacted by device.
        /// </summary>
        [DataMember]
        public SACReferenceGroup SacReferences { get; set; }

        /// <summary>
        /// Group of variables concerning valve status.
        /// </summary>
        [DataMember]
        public ValveStatusGroup ValveStatus { get; set; }

        /// <summary>
        /// Group of variables concerning Sim card.
        /// </summary>
        [DataMember]
        public SIMDataGroup SimData { get; set; }

        /// <summary>
        /// It specifies the hour when metrological day starts.
        /// </summary>
        [DataMember]
        public int? StartOfMetrologicDayHour { get; set; }

        /// <summary>
        /// It specifies whether device automatically handles DST.
        /// </summary>
        [DataMember]
        public bool? AutomaticDSTHandling { get; set; }

        /// <summary>
        ///Gas/Water/Power user identifier or meter identifier.
        /// </summary>
        [DataMember]
        public string PDR { get; set; }

        /// <summary>
        /// It contains the serial number of the device.
        /// </summary>
        [DataMember]
        public string SerialNumber { get; set; }

        /// <summary>
        /// It specifies the moment when device contacts AMR.
        /// </summary>
        [DataMember]
        public string AutoConnect { get; set; }

        /// <summary>
        /// Group of variables concerning prepayment.
        /// </summary>
        [DataMember]
        public PrePaymentGroup PrePayment { get; set; }

        /// <summary>
        /// It specifies whether encryption is enabled on the device.
        /// </summary>
        [DataMember]
        public string Encryption { get; set; }
        /// <summary>
        /// Informazioni di rete per NB-IoT (sotto modulo)
        /// </summary>
        [DataMember]
        public string NetworkMonitoring { get; set; }

        [ProtoIgnore]
        public int? GetFcOn
        {
            get
            {
                return (this is IFrameCounters ff) ? ff.FCON : null;
            }
        }
        [ProtoIgnore]
        public int? GetFcOff
        {
            get
            {
                return (this is IFrameCounters ff) ? ff.FCOF : null;
            }
        }
    }
}
