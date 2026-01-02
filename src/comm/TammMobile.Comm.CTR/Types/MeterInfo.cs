namespace TammMobile.Comm.Ctr.Types
{
    public class MeterInfo
    {
        public string CCODE { get; set; }
        public string CCA { get; set; }
        public string CIA { get; set; }
        public byte[] ByteCIA { get; set; }
        public string CAP { get; set; }

        public double? BatteryCharge1 { get; set; }
        public double? BatteryCharge2 { get; set; }
        public double? BatteryCharge3 { get; set; }
        public double? BatteryCharge4 { get; set; }

        public double? BatteryVoltage2 { get; set; }
        public double? BatteryVoltage3 { get; set; }
        public double? BatteryVoltage4 { get; set; }

        public double? GSMSignal { get; set; }

        #region Traffic
        public double? RxPackets { get; set; }
        public double? RxBytes { get; set; }
        public double? TxPackets { get; set; }
        public double? TxBytes { get; set; }
        #endregion        

        public string VF { get; set; }
        public string DownloadStatus { get; set; }

        public double? ClockDisplacement { get; set; }  //(Now - deviceClock).TotalSeconds;
    }
}
