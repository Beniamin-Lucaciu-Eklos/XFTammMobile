using ProtoBuf;
using SACObjects.Abstractions;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SharedDataStore
{
    public class ExtraInfo
    {
        public ClockValue clockValue { get; set; }
        public bool gestioneAutomaticaOraLegale { get; set; }
        public InternalSoftware internalSoftware { get; set; }
        public ushort wLastConsecutiveEventId { get; set; }
        public ushort wNumberOfEventsInQueue { get; set; }
        public ushort? wNumberOfStandardEventsInQueue { get; set; }
        public ushort? wSnapshot { get; set; }
        public ushort DiagnosticaRidotta { get; set; }
        public BitArray DiagnosticaRidottaBia { get; set; }
        public RealTimeData rtData { get; set; }
        public NetworkInfo Network { get; set; }
        public int[] MissingImageBlocks { get; set; } //NULL: no image transfer running, EMPTY: trasferimento concluso, ELSE numeri di blocchi sicuramente mancanti (ce ne potrebbero essere altri)
        public bool ImageTransferCompleted { get; set; }
        public Guid BroadcastTicket { get; set; }
        public int? BroadcastStatus { get; set; }
        public bool SimOnChip { get; set; }
        public string KPDR { get; set; } //Necessario per poterlo passare ai DataManager per la estrazione delle CTV
        public uint?[] EventCounters { get; set; }
        public UInt32 localFrameCounter { get; set; }
        public UInt32 offlineFrameCounter { get; set; }
        public NetworkCommunication[] CollectedMessages { get; set; }
        public NetworkMonitoring NetMonitoring { get; set; }
        public double? RSRQ { get; set; }
        public ExtraInfo()
        {
            SimOnChip = false;
        }

        public string SerialNumber { get; set; }
    }

    public class BroadcastProcess
    {
        public int[] MissingImageBlocks { get; set; }
        public Guid Ticket { get; set; }
        public int DLMS_status { get; set; }
    }

    public class NetworkInfo
    {
        public List<PushMessage> ComunicazioniGdM { get; set; }
        public List<CommandResponseMessage> EsitiComandiGdM { get; set; }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class ComInfo
    {
        public enum PeriodicDataRead
        {
            //Attenzione l'ordine è importante perfacilitare l'operazione di merge
            NotDone,   //Non sono stati letti/richiesti
            Done,      //Sono stati letti/richiesti
            Booked,    //Prenota la lettura alla prossima occasione
            First      //Indica di effettuare la prossima periodica entro un numero casuale di giorni inferiore alla PUPx 
        }

        public PeriodicDataRead informations { get; set; }   //Valorizzare se si entra nell'if della DTUPD 
        public PeriodicDataRead parameters { get; set; }     //Valorizzare se si entra nell'if della DTUPP 

        public DateTime? LastInstantPeriodicRequest(bool allow_booking, int days) { return LastRequest(informations, allow_booking, days); }
        public DateTime? LastParameterPeriodicRequest(bool allow_booking, int days) { return LastRequest(parameters, allow_booking, days); }
        private static DateTime? LastRequest(PeriodicDataRead x, bool allow_booking, int days)
        {
            if (x == PeriodicDataRead.Done)
                return DateTime.Today;
            else if (x == PeriodicDataRead.Booked && allow_booking)
                return new DateTime(2000, 01, 01);
            else if (x == PeriodicDataRead.First)
                return DateTime.Today.AddDays(-RandomGenerator.Next(days));
            return null;
        }

        /// <summary>
        /// La presenza di 'Booked' deve essere preservata, altrimenti la presenza di 'Done'
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static PeriodicDataRead Merge(PeriodicDataRead a, PeriodicDataRead b)
        {
            return (PeriodicDataRead)Math.Max((int)a, (int)b);
        }
        public void Merge(ComInfo a)
        {
            if (a.informations > informations)
                informations = a.informations;
            if (a.parameters > parameters)
                parameters = a.parameters;
        }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class ClockValue
    {
        public DateTime When { get; set; }
        [ProtoIgnore]
        public byte DayOfWeek { get { return (byte)((When.DayOfWeek == 0) ? 7 : (byte)When.DayOfWeek); } }
        public sbyte Gmt { get; set; }
        public bool IsLegal { get; set; }
        public override string ToString()
        {
            return $"{When}, GMT {((Gmt == -127) ? "??" : Gmt.ToString("+#;-#;0"))}, DST {(IsLegal ? "on" : "off")}";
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
        public string RunningVersion { get; set; }
        public uint ReadyID { get; set; }
        public uint RunningID { get; set; }
        public DateTime ActivationDate { get; set; }
        public string VFA { get; set; }
        public string VFM { get; set; }
        public bool Pending { get { return ((ReadyID != 0) && (ReadyID != RunningID)); } }
        public InternalSoftware()
        {
            VFA = string.Empty;
            VFM = string.Empty;
        }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class BusinessCardInfo
    {
        public BusinessCardCommMode ReceivingMode { get; set; }
        public DateTime ReceivingTime { get; set; }
        public DateTime DeviceDateTime { get; set; }
        public Costruttore DeviceMaker { get; set; }
        public string TelephoneNumber { get; set; }
        public uint CallReason { get; set; }
        public string SerialNumber { get; set; }
        public string AEEGCode { get; set; }
        public string CustomerCode { get; set; }
        public uint Attribute { get; set; }
        public uint EndOfMetrologicDay { get; set; }
        public uint Shunt1 { get; set; }
        public uint Shunt2 { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public float? V1 { get; set; }                  //Ch1 DC
        public float? V2 { get; set; }                  //Ch2 DC
        public float? V3 { get; set; }                  //Ch3 DC
        public float? V4 { get; set; }                  //Ch4 DC
        public float? V5 { get; set; }                  //Ch1 AC
        public float? V6 { get; set; }                  //Ch2 AC
        public float? V7 { get; set; }                  //Ch3 AC
        public float? V8 { get; set; }                  //Ch4 AC
        public float? VOff { get; set; }                //Ch ON OFF DC
        public BUSINESS_CARD_ANSWER? DEV_ANSWER { get; set; }
        public string FirmwareVersion { get; set; }

        public List<MeterDiag> DiagnosticInformation { get; set; }

        public BusinessCardInfo()
        {
            this.DiagnosticInformation = new List<MeterDiag>();
        }
    }
}
