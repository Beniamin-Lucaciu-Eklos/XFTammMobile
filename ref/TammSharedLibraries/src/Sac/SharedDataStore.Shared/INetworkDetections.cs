using System;

namespace SharedDataStore
{
    public interface INetworkDetections
    {
        int CFGW { get; set; }
        string cID { get; set; }
        int DES { get; set; }
        DateTime FirstDetection { get; set; }
        FSAType FSA { get; set; }
        FSAType FSAC { get; set; }
        Guid ID_NTR { get; }
        string IDTLT { get; set; }
        DateTime LastDetection { get; set; }
        DateTime LastUpdate { get; set; }
        MacAddress mID { get; set; }
        int RFOF { get; set; }
        double RSSIAVG { get; set; }
        uint RSSICNT { get; set; }
        double RSSIMAX { get; set; }
        double RSSIMIN { get; set; }
        string SENT { get; set; }
        int STATW { get; set; }
        Guid Tckt { get; set; }
        string TKT { get; set; }

        bool Equals(object other);
        int GetHashCode();
        string ToString();
    }
}