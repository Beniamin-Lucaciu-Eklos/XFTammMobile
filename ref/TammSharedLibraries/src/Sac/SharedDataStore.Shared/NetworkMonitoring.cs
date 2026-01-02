namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class NetworkMonitoring
    {
        /// <summary>
        /// Four-byte cell ID in hexadecimal format;
        /// </summary>
        public uint? CellId { get; set; }
        /// <summary>
        /// Two-byte location area code (LAC) in hexadecimal format
        /// </summary>
        public ushort? LocationID { get; set; }
        /// <summary>
        /// Represents the signal quality in dbm
        /// </summary>
        public double? SignalQuality { get; set; }
        /// <summary>
        /// Bit Error Rate (BER) measurement, 0 is the best quality, 7 is the worst
        /// </summary>
        public byte? Ber { get; set; }
        /// <summary>
        /// Mobile Country Code of the serving network
        /// </summary>
        public ushort? Mcc { get; set; }
        /// <summary>
        /// Mobile Network Code of the serving network
        /// </summary>
        public ushort? Mnc { get; set; }
        /// <summary>
        /// Represents the absolute radio-frequency channel number
        /// </summary>
        public uint? ChannelNumber { get; set; }
        /// <summary>
        /// Timer in seconds, used on PLMN selection procedure and sent by the network to the modem
        /// </summary>
        public ushort? T3402 { get; set; }
        /// <summary>
        /// Timer in seconds used to manage the periodic tracking area updating procedure and sent by the network to the modem.
        /// </summary>
        public ushort? T3412 { get; set; }
        /// <summary>
        /// Represents the signal quality in dbm
        /// </summary>
        public double? RSRQ { get; set; }
        /// <summary>
        /// Represents the signal level in dbm
        /// </summary>
        public double? RSRP { get; set; }
        /// <summary>
        /// Specifies the minimum required Rx level in the cell in dBm
        /// </summary>
        public double? QRxlevMin { get; set; }
        /// <summary>
        /// ECL
        /// </summary>
        public ushort? Ecl { get; set; }

    }
}
