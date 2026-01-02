using ProtoBuf;
using SharedDataStore;
using System;

namespace Terranova.Tamm.SharedLibraries.Test.App;

[ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
public class NetworkDetectionsFake : INetworkDetections
{
    public NetworkDetectionsFake()
    {
        ID_NTR = Guid.NewGuid();
    }

    public string cID { get; set; }             //concentratore ID

    public string IDTLT
    {
        get { return mID.AsIDTLT; }
        set { mID = AnagraficaMeter.GetOrAdd(value); }
    }

    public MacAddress mID { get; set; }

    public double RSSIAVG { get; set; }

    public DateTime LastDetection { get; set; } //data ultimo aggiornamento

    public Guid ID_NTR { get; private set; }

    public FSAType FSA { get; set; }            //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

    public FSAType FSAC { get; set; }           //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

    public string TKT
    {
        get { return Tckt.ToString(); }
        set
        {
            if (value != null && value != string.Empty) // utile per debug
                Tckt = new Guid(value);
            else
                Tckt = Guid.Empty;
        }
    }
    public Guid Tckt { get; set; }

    public DateTime LastUpdate { get; set; }    //data lettura da NM (network manager)

    public DateTime FirstDetection { get; set; }//data primo rilevamento

    public UInt32 RSSICNT { get; set; }         //count RSSI

    public double RSSIMAX { get; set; }         //valore massimo

    public double RSSIMIN { get; set; }         //valore minimo

    public int STATW { get; set; }              //Status Word

    public int CFGW { get; set; }               //Configuration Word

    public int RFOF { get; set; }               //RF Offset (in ppm)

    public int DES { get; set; }                //Detected Entry Status

    public string SENT { get; set; }

    public override string ToString()
    {
        return $"IDTLT: {IDTLT}, CNCID: {cID}, FSA: {FSA}, FSAC: {FSAC}, DTUA:{LastDetection}";
    }

    public override int GetHashCode()
    {
        int hash = mID.GetHashCode();
        if (!string.IsNullOrEmpty(cID))
            hash ^= cID.GetHashCode();
        hash ^= LastDetection.GetHashCode();
        return hash;
    }

    public override bool Equals(object other)
    {
        NetworkDetectionsFake a = this;
        NetworkDetectionsFake b = (other as NetworkDetectionsFake);

        // If one is null, but not both, return false.
        if (b is null)
            return false;

        // If both are null, or both are same instance, return true.
        if (ReferenceEquals(a, b))
            return true;
        //if (object.ReferenceEquals(a, null) || object.ReferenceEquals(b, null))
        //    return false;

        // Return true if the fields match:
        return a.mID == b.mID && a.cID == b.cID && a.LastDetection == b.LastDetection;
    }
}