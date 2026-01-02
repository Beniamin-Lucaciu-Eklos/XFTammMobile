using System.Collections.Generic;

namespace SharedDataStore
{
    public class CtzExtraInfo : ExtraInfo
    {
        public ushort localPort { get; set; }
        public byte scanPortOrTimeRetry { get; set; }
        public byte tries { get; set; }
        public byte RAIMode { get; set; }
        public byte[] RATTimer { get; set; }
        public byte[] TAUTimer { get; set; }
        public byte[] eDRX { get; set; }
        public byte[] bands { get; set; }

        // Agginto nell'oggetto 8 della versione 2.0
        public byte NetMode { get; set; }
        public byte TimeRetry1 { get; set; }
        public byte TimeRetry2 { get; set; }
        public byte Tries1 { get; set; }
        public byte Tries2 { get; set; }
        //------------------
       
        public int[] BatteryParams { get; set; }
        public string HubVFInNBMeter { get; set; }
        public List<MeterDiag> HubDiagInNBMeter { get; set; }
        public byte[][] RdmStructs { get; set; }

        public byte connectionActive { get; set; }
        public byte? maxManualConnections { get; set; }
        public string connectionPassword { get; set; }
        public byte[][] dataConnectionMStructs { get; set; }
        public byte[] serviceConnectionMStruct { get; set; }
        public byte[] connectionDelaies { get; set; }

        public CtzExtraInfo() : base()
        {
            HubDiagInNBMeter = new List<MeterDiag>();
        }
    }
}
