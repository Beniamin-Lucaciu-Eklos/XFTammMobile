using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Ctr.Types
{
    public class ExtraInfo
    {
        public ClockValue clockValue;
        public bool gestioneAutomaticaOraLegale;
        public InternalSoftware internalSoftware;
        public InfoSostituzioneBatterie[] InfoSostituzioneBatteria;
        public ushort wEventiDaCancellare;
        public ushort wLastConsecutiveEventId;
        public ushort wNumberOfEventsInQueue;
        public ushort DiagnosticaRidotta;
        public RealTimeData rtData;
        public StrategyResult FASTresult;
        public NetworkInfo Network;
    }

    public class NetworkInfo
    {
        public List<PushData> ComunicazioniGdM;
        public List<CommandResponse> EsitiComandiGdM;
        public List<NetworkDetections> Avvistamenti;
    }

    public class ComInfo
    {
        public bool instantDataRead;        //Mettere a true se si entra nell'if della DTUPD
        public bool parametersRead;         //Mettere a true se si entra nell'if della DTUPP
    }

    public class ClockValue
    {
        public DateTime When;
        public byte DayOfWeek { get { return (byte)((When.DayOfWeek == 0) ? 7 : (byte)When.DayOfWeek); } }
        public sbyte Gmt;
        public bool IsLegal;
        public override string ToString()
        {
            return string.Format("{0}, GMT {1}, DST {2}", When, Gmt == -127 ? "??" : Gmt.ToString("+#;-#;0"), IsLegal ? "on" : "off");
        }
        public ClockValue()
        {
            Gmt = 1;    //SAC standard GMT (Italia)
        }
        public ClockValue(ClockValue cv)
        {
            this.When = cv.When;
            this.Gmt = cv.Gmt;
            this.IsLegal = cv.IsLegal;
        }
    }

    public class InternalSoftware
    {
        public string RunningVersion;
        public uint ReadyID;
        public uint RunningID;
        public DateTime ActivationDate;
        public string VFA = string.Empty;
        public string VFM = string.Empty;
        public bool Pending { get { return ((ReadyID != 0) && (ReadyID != RunningID)); } }
    }

    public class InfoSostituzioneBatterie
    {
        public uint uNumero { get; protected set; }
        public uint uTipo { get; protected set; }
        public void NessunaSostituzione() { uNumero = 15; uTipo = 15; }
        public bool ModuloSenzaBatterie { get { return (uNumero | uTipo) == 0; } }
        public InfoSostituzioneBatterie() { NessunaSostituzione(); }
        public InfoSostituzioneBatterie(uint n, uint t) { uNumero = (uint)(n & 0x0F); uTipo = (uint)(t & 0x0F); }
    }
}
