using TammMobile.Core.Devices;
using CommResources = TammMobile.Resources.Comm.Resources;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSCellInfo
    {
        public const string SignalQualtySecondCaseDescription = "-111";
        /// <summary>
        /// Two-byte cell ID in hexadecimal format
        /// </summary>
        public uint CellID { get; set; }

        /// <summary>
        /// Two-byte location area code (LAC) in hexadecimal format (e.g. "00C3" equals 195 in decimal)
        /// </summary>
        public ushort LocationID { get; set; }

        /// <summary>
        /// (0) –113 dBm or less,
        /// (1) –111 dBm,
        /// (2...30) –109…-53 dBm,
        /// (31) –51 or greater,
        /// (99) not known or not detectable
        /// </summary>
        public byte SignalQuality { get; set; }

        public bool IsSignalQualitydBmValid
        {
            get
            {
                return this.SignalQuality == 0
                   || this.SignalQuality == 1
                   || (this.SignalQuality >= 2 && this.SignalQuality <= 30)
                   || this.SignalQuality == 31
                   || this.SignalQuality == 99;
            }
        }

        public TammDeviceValueException SignalQualityException { get { return TammCriticalDeviceValueException.CreateOrNull(!this.IsSignalQualitydBmValid, this.GetSignalQualityDbmDescription()); } }

        public short? SignalQualitydBm
        {
            get
            {
                short? dBm = null;

                float ratio = (109 - 53) / (30 - 2);

                if (this.SignalQuality == 0)
                    dBm = -113;
                else if (this.SignalQuality == 1)
                    dBm = -111;
                else if (this.SignalQuality >= 2 && this.SignalQuality <= 30)
                    dBm = (short)(-109 + (ratio * (this.SignalQuality - 2)));
                else if (this.SignalQuality == 31)
                    dBm = -51;
                else if (this.SignalQuality == 99)
                    dBm = null;
                else
                    dBm = null;

                return dBm;
            }
        }

        /// <summary>
        /// Bit error (BER) measurement in percent.
        ///(0…7) as RXQUAL_n values specified in ETSI GSM 05.08 8.2.4.
        ///(99) not known or not detectable
        /// </summary>
        public byte Ber { get; set; }

        public string GetSignalQualityDbmDescription()
        {
            string signalQualityDbmDescription = string.Empty;

            if (SignalQuality == 0)
                signalQualityDbmDescription = CommResources.SignalLess113;
            else if (SignalQuality == 1)
                signalQualityDbmDescription = SignalQualtySecondCaseDescription;
            else if (SignalQuality >= 2 && SignalQuality <= 30)
                signalQualityDbmDescription = SignalQualitydBm is not null ? SignalQualitydBm.Value.ToString() : string.Empty;
            else if (SignalQuality == 31)
                signalQualityDbmDescription = CommResources.SignalGreater51;
            else if (SignalQuality == 99)
                signalQualityDbmDescription = CommResources.UnknownSignalQuality;

            return signalQualityDbmDescription;
        }

        public override string ToString()
        {
            return string.Format("CellID:{0}, Location:{1}, Signal:{2}, Bit Error:{3}%", this.CellID, this.LocationID, this.GetSignalQualityDbmDescription(), Ber);
        }
    }
}
