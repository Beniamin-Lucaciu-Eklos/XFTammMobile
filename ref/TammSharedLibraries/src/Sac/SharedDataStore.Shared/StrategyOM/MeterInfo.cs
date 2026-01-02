using ProtoBuf;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class MeterInfo
    {
        [DataMember]
        public string CIA { get; set; }

        [DataMember]
        public string CAP { get; set; }

        [DataMember]
        public string CCA { get; set; }


        [DataMember]
        public double? BatteryCorrector { get; set; }

        /// <summary>
        /// Report the data logger battery charge. It is displayed in the column 'Batteria DataLogger' on the web interface.
        /// </summary>
        [DataMember]
        public double? BatteryDataLogger { get; set; }

        //[DataMember]
        //public double? BatteryCharge4 { get; set; } ==> Modem

        //[DataMember]
        //public double? BatteryCharge2 { get; set; } ==> Correttore

        //[DataMember]
        //public double? BatteryCharge3 { get; set; } ==> DataLogger

        /// <summary>
        /// Report the modem battery charge. It is displayed in the column 'Batteria Modem' on the web interface.
        /// </summary>
        [DataMember]
        public double? BatteryModem { get; set; } // Ex BatteryCharge4 (Modem)


        [DataMember]
        public double? BatteryVoltage2 { get; set; }

        [DataMember]
        public double? BatteryVoltage3 { get; set; }

        [DataMember]
        public double? BatteryVoltage4 { get; set; }

        /// <summary>
        /// Report the signal strength of the connection. For NbIoT devices, this is the RSRP (Reference Signal Received Power).
        /// It is displayed in the column 'Segnale' on the web interface.
        /// </summary>
        [DataMember]
        public double? RadioSignal1 { get; set; }

        [DataMember]
        public double? RadioSignal2 { get; set; }


        #region Traffic
        [DataMember]
        public double? RxPackets { get; set; }

        [DataMember]
        public double? RxBytes { get; set; }

        [DataMember]
        public double? TxPackets { get; set; }

        [DataMember]
        public double? TxBytes { get; set; }
        #endregion


        [DataMember]
        public string VF { get; set; }

        [DataMember]
        public string DownloadStatus { get; set; }


        [DataMember]
        public double? ClockDisplacement { get; set; }  //(Now - deviceClock).TotalSeconds;

        //Nelle comunicazioni GPRS: indirizzo IP, negli SMS: numero di telefono
        [DataMember]
        public string CallingAddress { get; set; }

        public static bool IsEmpty(MeterInfo mi)
        {
            return !(mi.CIA != null
                  || mi.CAP != null
                  || mi.BatteryCorrector.HasValue
                  || mi.BatteryDataLogger.HasValue
                  || mi.BatteryModem.HasValue
                  || mi.BatteryVoltage2.HasValue
                  || mi.BatteryVoltage3.HasValue
                  || mi.BatteryVoltage4.HasValue
                  || mi.RadioSignal1.HasValue
                  || mi.RadioSignal2.HasValue
                  || mi.RxPackets.HasValue
                  || mi.RxBytes.HasValue
                  || mi.TxPackets.HasValue
                  || mi.TxBytes.HasValue
                  || mi.VF != null
                  || mi.DownloadStatus != null
                  || mi.ClockDisplacement.HasValue
                  || mi.CallingAddress != null
                  );
        }
    }
}
