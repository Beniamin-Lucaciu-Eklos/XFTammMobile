using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace PersistentStore
{
    [DataContract]
    [Serializable]
    [KnownType(typeof(Command_RadioChannel))]
    public abstract class Command_BaseRequest
    {
        [DataMember]
        public byte[] SystemTitle; //Id del destinatario del comando
        [DataMember]
        public DateTime UtcDTE; //Scadenza del comando
    }

    [DataContract]
    [Serializable]
    public class Command_RadioChannel : Command_BaseRequest
    {
        [DataMember]
        public UInt16 RadioChannel;
    }


    //===============================================================================================


    [DataContract]
    [Serializable]
    [KnownType(typeof(PreProtected_ShiftTime))]              //Invocato quando viene rilevato un disallineamento clock
    [KnownType(typeof(PreProtected_FWImageBlock))]           //Invocato quando si riceve risposta ad una CF13 incompleta
    [KnownType(typeof(PreProtected_Get_CF22))]
    [KnownType(typeof(PreProtected_Get_CF))]                 //Invocato per richiedere la CF3 e la CF20
    [KnownType(typeof(PreProtected_Get_CF15))]               //Invocato quando la push segnala nuovi eventi (?)
    [KnownType(typeof(PreProtected_DisconnectControl))]      //Invocabile per gestione prepagato
    [KnownType(typeof(PreProtected_AskDbases))]              //Invocabile per il recupero di storici mancanti
    [KnownType(typeof(PreProtected_DataRequest))]            //Invocabile per la lettura di parametri dal misuratore
    [KnownType(typeof(PreProtected_OperationMode))]
    [KnownType(typeof(PreProtected_MoneyParameters))]
    [KnownType(typeof(PreProtected_MoneyRecharge))]
    [KnownType(typeof(PreProtected_CUSTOM))]
    public abstract class PreProtected_BaseRequest
    {
        [DataMember(IsRequired = true)]
        public TipoComando TipoComando { get; set; }

        [DataMember]
        public string IDTLT { get; set; }

        [DataMember]
        public Guid Ticket { get; set; }

        [DataMember]
        public bool SubCommand { get; set; }

        [DataMember]
        public DateTime? CommandDeadline { get; set; }

        [DataMember]
        public string Encryption { get; set; }

        public abstract string PrintValuesForARGS();

        public string GetCMDK
        {
            get
            {
                string cmdk = this.GetType().ToString();
                int pos = cmdk.LastIndexOf('_') + 1;
                return cmdk.Substring(pos);
            }
        }

        public void TicketizePreProtected(Guid tkt)
        {
            if (tkt == Guid.Empty)
            {
                TipoComando = TipoComando.Unsolicited;
                Ticket = Guid.NewGuid();
            }
            else
            {
                TipoComando = TipoComando.PreProtetto;
                Ticket = tkt;
            }
            SubCommand = false; //tranne gli aggiornamenti FW i comandi non sono mai SubCommand, preimposto questo valore
        }
        public string ParametersString { get { return PrintValuesForARGS(); } set { Parse(value); } }

        protected virtual void Parse(string config)
        {
            throw new NotImplementedException($"Parameters Parse not implemented for {this.GetType().Name}");
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_GlobalScript : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 Script { get; set; }

        public override string PrintValuesForARGS()
        {
            return string.Format("Script;{0}", Script);
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_Get_CF : PreProtected_BaseRequest
    {
        [DataMember(IsRequired = true)]
        public int CfId { get; set; }

        [DataMember]
        public bool IsOptional { get; set; }

        public override string PrintValuesForARGS()
        {
            return "CF" + CfId.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_Get_CF22 : PreProtected_Get_CF
    {
        const char SEPARATOR = ',';

        [DataMember]
        public int[] Missings { get; set; }

        public override string PrintValuesForARGS()
        {
            StringBuilder result = new StringBuilder("CF22");
            if (Missings == null)
                result.Append(":"); //Attenzione, lasciare vuoto il campo di specifica blocchi mancanti implica che mancano tutti
            else if (Missings.Length != 0)
            {
                result.Append(":");
                result.Append(BuildMissings());
            }
            string sResult = result.ToString();
            //Su Oracle e postgres c'è il limite di 4000 caratteri al campo ARGS, in caso trascuro gli eccedenti che verranno spediti alla prossiam occasione
            const int DBLIMIT = 4000;
            if (result.Length > DBLIMIT)
            {
                int last_comma = Math.Max(sResult.LastIndexOf(SEPARATOR, DBLIMIT), 4);
                sResult = sResult.Substring(0, last_comma);
            }
            return sResult;
        }

        private StringBuilder BuildMissings()
        {
            StringBuilder result = new StringBuilder();
            result.Append(Missings[0]);
            bool aperto = false;
            int last = Missings[0];
            for (int i = 1; i < Missings.Length; i++)
            {
                if (Missings[i] == last + 1)
                {
                    last++;
                    aperto = true;
                }
                else
                {
                    if (aperto)
                    {
                        result.Append('-');
                        result.Append(last);
                    }
                    result.Append(SEPARATOR);
                    last = Missings[i];
                    result.Append(last);
                    aperto = false;
                }
            }
            if (aperto)
            {
                result.Append('-');
                result.Append(last);
            }
            return result;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_Get_CF15 : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16? FromSelectiveAccess { get; set; }
        [DataMember]
        public UInt16? ToSelectiveAccess { get; set; }

        public override string PrintValuesForARGS()
        {
            if (FromSelectiveAccess.HasValue && ToSelectiveAccess.HasValue)
                return string.Format("CF15;{0};{1}", FromSelectiveAccess, ToSelectiveAccess);
            else
                return "CF15";
        }
    }

    /// <summary>
    /// Abilitazione al trasferimento del FW
    /// Attenzione su questo nome c'è una stringa correlata in NMS_UNITSpp3_Strategy.cs linee 766 e 787
    /// TODO Modificare per avere più sicurezza
    /// </summary>
    [DataContract]
    [Serializable]
    public class PreProtected_EnableFWImageTransfer : PreProtected_BaseRequest
    {
        [DataMember]
        public string FileName { get; set; }    //Inutile se non per indicazione in fase di debug
        [DataMember]
        public uint FileSize { get; set; }
        [DataMember]
        public string Signature { get; set; }
        [DataMember]
        public DateTime ActivationDate { get; set; }
        [DataMember]
        public uint Lenght { get; set; }
        [DataMember]
        public bool NBIoT { get; set; }    //Per consentire la generazione automatica delle richieste CF22
        public override string PrintValuesForARGS()
        {
            return string.Format("{0};{1};VF;{2};{3}", FileName, NBIoT ? "NBIoT" : "CIA", Signature, ActivationDate.ToString("dd/MM/yyyy"));
        }

        protected override void Parse(string config)
        {
            string[] frmwitValues = config.Split(';');
            FileName = frmwitValues[0];
            if (uint.TryParse(frmwitValues[1], out uint CustomSize))
                FileSize = CustomSize;
            Signature = frmwitValues[3];
            ActivationDate = DateTime.ParseExact(frmwitValues[4], "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }

        public void TicketizeBroadcast(Guid tkt, bool unicast)
        {
            TipoComando = TipoComando.Broadcast;
            Ticket = tkt;
            SubCommand = true;
            NBIoT = unicast;
        }
    }

    /// <summary>
    /// Trasferimento di un blocco di FW
    /// </summary>
    [DataContract]
    [Serializable]
    public class PreProtected_FWImageBlock : PreProtected_BaseRequest
    {
        [DataMember]
        public int[] MissingBlocks { get; set; }

        public byte[] Firmware { get; set; }

        public override string PrintValuesForARGS()
        {
            return string.Join(",", MissingBlocks.Select(t => t.ToString()).ToArray());
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_RadioChannel : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 RadioChannel { get; set; }

        public override string PrintValuesForARGS()
        {
            return RadioChannel.ToString();
        }

        protected override void Parse(string config)
        {
            RadioChannel = ushort.Parse(config);
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_SetClearStatusFlags : PreProtected_BaseRequest
    {
        [DataMember]
        public String Status { get; set; }

        public override string PrintValuesForARGS()
        {
            return Status;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_ChangePdr : PreProtected_BaseRequest
    {
        [DataMember]
        public string PDR { get; set; }

        public override string PrintValuesForARGS()
        {
            return PDR;
        }
    }

    //[DataContract]
    //[Serializable]
    //public class PreProtected_SetTime : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public double Seconds { get; set; }

    //    public override string PrintValuesForARGS()
    //    {
    //        return Seconds.ToString();
    //    }
    //}

    [DataContract]
    [Serializable]
    public class PreProtected_GetAuxiliaryDataRequest : PreProtected_BaseRequest
    {
        public override string PrintValuesForARGS()
        {
            return "Get Aux Data Req";
        }
    }


    [DataContract]
    [Serializable]
    public class PreProtected_DisconnectControl : PreProtected_BaseRequest
    {
        [DataMember]
        public string Operation { get; set; } //CC=Comando di chiusura, AR=Abilitazione all'apertura, CAP=Chiusura e riabilitazione, ARP=Abilitazione con pwd
        [DataMember]
        public DateTime ActivationDate { get; set; }
        [DataMember]
        public string Password { get; set; } //0000..9999
        [DataMember]
        public bool ClosingWithSnapshot { get; set; }
        [DataMember]
        public UInt16 OpenValidityTime { get; set; } //In ore
        [DataMember]
        public string Parameters { get; set; }

        public override string PrintValuesForARGS()
        {
            //CC;ND;201408250000;48;false;000000
            string Param = string.IsNullOrEmpty(Parameters) ? "NB" : Parameters; //Per mantenere lo stesso comportamento
            return Operation + ";" + Param + ";" + ActivationDate.ToString("yyyyMMddHHmmss") + ";" + OpenValidityTime.ToString() + ";" + ClosingWithSnapshot.ToString() + ";" + Password;
        }

        protected override void Parse(string config)
        {
            string[] dcValues = config.Split(';');
            string esecuzione = (dcValues[2].Length > 12) ? dcValues[2].Substring(0, 12) : dcValues[2];
            bool.TryParse(dcValues[4].ToLower(), out bool closeWithSnapshot);

            Operation = dcValues[0];
            ActivationDate = DateTime.ParseExact(esecuzione, "yyyyMMddHHmm", System.Globalization.CultureInfo.InvariantCulture);
            ClosingWithSnapshot = closeWithSnapshot;
            Password = dcValues[5];

            if (dcValues[3].Length < 12)
                OpenValidityTime = Convert.ToUInt16(dcValues[3]);
            else
            {
                if (!DateTime.TryParseExact(dcValues[3], "yyyyMMddHHmm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime ValidityEnd))
                    ValidityEnd = DateTime.MaxValue;
                if (ValidityEnd > ActivationDate)
                    OpenValidityTime = (ushort)Math.Min((ValidityEnd - ActivationDate).TotalHours, (double)0xFFFF);
                else
                    OpenValidityTime = 0xFFFF;
            }
            Parameters = dcValues[1];
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_DownloadFirmware : PreProtected_BaseRequest
    {
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public DateTime ActivationDate { get; set; }

        public override string PrintValuesForARGS()
        {
            return FileName + ";CIA;VF;SIGNATURE;" + ActivationDate.ToString("dd/MM/yyyy");
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_PeriodicData : PreProtected_BaseRequest
    {
        [DataMember]
        public int PeriodicUpdate { get; set; }

        public override string PrintValuesForARGS()
        {
            return PeriodicUpdate.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_AskDbases : PreProtected_BaseRequest
    {
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }

        public override string PrintValuesForARGS()
        {
            return StartDate.ToString("dd/MM/yyyy HH:mm") + ";" + EndDate.ToString("dd/MM/yyyy HH:mm");
        }
        protected override void Parse(string config)
        {
            string[] parametri = config.Split(';');
            StartDate = DateTime.ParseExact(parametri[1], "yyyyMMddHHmm", System.Globalization.CultureInfo.InstalledUICulture);
            EndDate = DateTime.ParseExact(parametri[2], "yyyyMMddHHmm", System.Globalization.CultureInfo.InstalledUICulture);
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_AskEvents : PreProtected_BaseRequest
    {
        [DataMember]
        public LogSource Source { get; set; }
        [DataMember]
        public UInt16 BeginFrom { get; set; }
        [DataMember]
        public UInt16? EndTo { get; set; }

        public override string PrintValuesForARGS()
        {
            return $"From {BeginFrom} to {EndTo ?? -1}";
        }

        protected override void Parse(string config)
        {
            string[] parameters = config.Split(';');
            Source = (LogSource)UInt16.Parse(parameters[1]);
            BeginFrom = UInt16.Parse(parameters[2]);
            EndTo = (string.IsNullOrEmpty(parameters[3])) ? (UInt16?)null : UInt16.Parse(parameters[3]);
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_ShiftTime : PreProtected_BaseRequest
    {
        [DataMember(IsRequired = true)]
        public short ShiftDateTime { get; set; }

        public override string PrintValuesForARGS()
        {
            return ShiftDateTime.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_MaintenanceWindow : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 ChannelAccessInfo { get; set; }
        [DataMember]
        public UInt32 StartTimeUnix { get; set; }
        [DataMember]
        public UInt16 Resolution { get; set; }
        [DataMember]
        public UInt16 NumberOfFramesInWindow { get; set; }
        [DataMember]
        public UInt16 NumberOfFramesInDrift { get; set; }
        [DataMember]
        public UInt32 NumberOfRepeat { get; set; }
        [DataMember]
        public UInt16 TimeBetweenRepeat { get; set; }
        [DataMember]
        public UInt16[] WindowStartTimes { get; set; }
        [DataMember]
        public UInt32 RepeaterOffsetTime { get; set; }
        [DataMember]
        public byte[] SoftAddress { get; set; }

        public override string PrintValuesForARGS()
        {
            string[] parts = new string[10];
            parts[0] = ChannelAccessInfo.ToString();
            parts[1] = StartTimeUnix.ToString();
            parts[2] = Resolution.ToString();
            parts[3] = NumberOfFramesInWindow.ToString();
            parts[4] = NumberOfFramesInDrift.ToString();
            parts[5] = NumberOfRepeat.ToString();
            parts[6] = TimeBetweenRepeat.ToString();
            parts[7] = string.Join(",", Array.ConvertAll(WindowStartTimes, i => i.ToString()));
            parts[8] = RepeaterOffsetTime.ToString();
            parts[9] = String.Concat(Array.ConvertAll(SoftAddress, x => x.ToString("X2")));
            return string.Join(";", parts);
        }

        public TimeSpan Duration
        {
            get
            {
                TimeSpan transmission_duration = TimeSpan.FromMilliseconds(Resolution * (NumberOfFramesInWindow + 2 * NumberOfFramesInDrift));
                TimeSpan last_transmission_start = TimeSpan.FromSeconds(WindowStartTimes.Max());
                TimeSpan repeat_delay = TimeSpan.FromMinutes(TimeBetweenRepeat * NumberOfRepeat);
                return repeat_delay + last_transmission_start + transmission_duration;
            }
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_GatewayAssociation : PreProtected_BaseRequest
    {
        [DataMember]
        public string Key { get; set; }

        public override string PrintValuesForARGS()
        {
            return Key;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_BroadcastingAssociation : PreProtected_BaseRequest
    {
        [DataMember]
        public string Key { get; set; }

        public override string PrintValuesForARGS()
        {
            return Key;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_PowerLevelSelection : PreProtected_BaseRequest
    {
        [DataMember]
        public int TxPowerLevel { get; set; }

        public override string PrintValuesForARGS()
        {
            return TxPowerLevel.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_OrphanedThreshold : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 DayThreshold { get; set; }

        public override string PrintValuesForARGS()
        {
            return DayThreshold.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public enum CF10_11_TransportServiceType
    {
        TCP,
        UDP,
        FTP,
        SMTP,
        SMS,
        HDLC,
        MBus,
        ZigBee,
        TCP_NBIOT = 254,
        UDP_NBIOT = 255,

    }

    [DataContract]
    [Serializable]
    public enum CF10_11_MessageType
    {
        AXDR = 0,
        XML = 1,
        UniTS_UnConfirmed = 128,
        UniTS_Confirmed = 129,
    }

    [DataContract]
    [Serializable]
    public class CF10_11_DlmsObjectDefinition
    {
        public UInt16 ClassId { get; set; }
        public byte[] LogicalName { get; set; }
        public sbyte AttributeIndex { get; set; }
        public UInt16 DataIndex { get; set; }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_CF10 : PreProtected_BaseRequest
    {
        [DataMember]
        public int Cfid { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler1ExecutionTime1 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler1ExecutionTime2 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler1ExecutionTime3 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler1ExecutionTime4 { get; set; }
        [DataMember]
        public ushort Setup1ClassId { get; set; }
        [DataMember]
        public byte[] Setup1Logicalname { get; set; }
        [DataMember]
        public sbyte Setup1AttibuteIndex { get; set; }
        [DataMember]
        public ushort Setup1DataIndex { get; set; }
        [DataMember]
        public ushort Setup1RandomisationStartInterval { get; set; }
        [DataMember]
        public byte Setup1NumberOfRetries { get; set; }
        [DataMember]
        public ushort Setup1RepetitionDelay { get; set; }

        [DataMember]
        public DlmsDateTime Scheduler2ExecutionTime1 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler2ExecutionTime2 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler2ExecutionTime3 { get; set; }
        [DataMember]
        public DlmsDateTime Scheduler2ExecutionTime4 { get; set; }
        [DataMember]
        public ushort Setup2ClassId { get; set; }
        [DataMember]
        public byte[] Setup2Logicalname { get; set; }
        [DataMember]
        public sbyte Setup2AttibuteIndex { get; set; }
        [DataMember]
        public ushort Setup2DataIndex { get; set; }
        [DataMember]
        public ushort Setup2RandomisationStartInterval { get; set; }
        [DataMember]
        public byte Setup2NumberOfRetries { get; set; }
        [DataMember]
        public ushort Setup2RepetitionDelay { get; set; }
        [DataMember]
        public CF10_11_MessageType SendMessageType { get; set; }

        public override string PrintValuesForARGS()
        {
            //StringBuilder res1 = new StringBuilder();
            //for (int i = 0; i < Setup1Logicalname.Length; i++)
            //    res1.Append(Setup1Logicalname[i].ToString("X2") + ";");

            //StringBuilder res2 = new StringBuilder();
            //for (int i = 0; i < Setup1Logicalname.Length; i++)
            //    res2.Append(Setup1Logicalname[i].ToString("X2") + ";");

            //return Scheduler1ExecutionTime1.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime2.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime3.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime4.ToString("dd/MM/yyyy HH:mm") + ";" + Setup1ClassId.ToString() + ";" + res1 + Setup1AttibuteIndex.ToString() + ";" + Setup1DataIndex.ToString() + ";" + Setup1RandomisationStartInterval.ToString() + ";" + Setup1NumberOfRetries.ToString() + ";" + Setup1RepetitionDelay.ToString() + ";" + Scheduler2ExecutionTime1.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime2.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime3.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime4.ToString("dd/MM/yyyy HH:mm") + ";" + Setup2ClassId.ToString() + ";" + res2 + Setup2AttibuteIndex.ToString() + ";" + Setup2DataIndex.ToString() + ";" + Setup2RandomisationStartInterval.ToString() + ";" + Setup2NumberOfRetries.ToString() + ";" + Setup2RepetitionDelay.ToString() + ";";
            //return Scheduler1ExecutionTime1.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime2.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime3.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler1ExecutionTime4.ToString("dd/MM/yyyy HH:mm") + ";" + Setup1ClassId.ToString() + ";" + Setup1AttibuteIndex.ToString() + ";" + Setup1DataIndex.ToString() + ";" + Setup1RandomisationStartInterval.ToString() + ";" + Setup1NumberOfRetries.ToString() + ";" + Setup1RepetitionDelay.ToString() + ";" + Scheduler2ExecutionTime1.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime2.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime3.ToString("dd/MM/yyyy HH:mm") + ";" + Scheduler2ExecutionTime4.ToString("dd/MM/yyyy HH:mm") + ";" + Setup2ClassId.ToString() + ";" + Setup2AttibuteIndex.ToString() + ";" + Setup2DataIndex.ToString() + ";" + Setup2RandomisationStartInterval.ToString() + ";" + Setup2NumberOfRetries.ToString() + ";" + Setup2RepetitionDelay.ToString() + ";";
            string a = string.Format("{0},{1},{2},{3},{4},{5},{6},{7}",
                Scheduler1ExecutionTime1,
                Scheduler1ExecutionTime2,
                Scheduler1ExecutionTime3,
                Scheduler1ExecutionTime4,
                Setup1ClassId,
                Setup1DataIndex,
                Setup1RandomisationStartInterval,
                Setup1NumberOfRetries);
            string b = string.Format("{0},{1},{2},{3},{4},{5},{6},{7}",
                Scheduler2ExecutionTime1,
                Scheduler2ExecutionTime2,
                Scheduler2ExecutionTime3,
                Scheduler2ExecutionTime4,
                Setup2ClassId,
                Setup2DataIndex,
                Setup2RandomisationStartInterval,
                Setup2NumberOfRetries);
            return a + ";" + b;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_ManagementSecuritySetup : PreProtected_BaseRequest
    {
        [DataMember]
        public string client_system_title { get; set; }

        public override string PrintValuesForARGS()
        {
            return client_system_title;
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_SetOFG : PreProtected_BaseRequest
    {
        [DataMember]
        public TimeSpan OFG { get; set; }

        public override string PrintValuesForARGS()
        {
            return OFG.TotalHours.ToString();
        }

        protected override void Parse(string config)
        {
            OFG = TimeSpan.FromHours(double.Parse(config));
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_SetPGV : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 Config { get; set; }
        [DataMember]
        public UInt16? DaysWithoutCommThreshold { get; set; }
        [DataMember]
        public uint? TamperingAttemptThreshold { get; set; }

        public override string PrintValuesForARGS()
        {
            return string.Format("{0:X4};{1};{2}", Config, DaysWithoutCommThreshold, TamperingAttemptThreshold);
        }
        protected override void Parse(string config)
        {
            //Ad es. 1100100000000000;;12
            string[] parts = config.Split(';');
            Config = Convert.ToUInt16(Reverse(parts[0].PadRight(16, '0')), 2);
            DaysWithoutCommThreshold = null;
            TamperingAttemptThreshold = null;
            if (UInt16.TryParse(parts[1], out ushort tmp16))
                DaysWithoutCommThreshold = tmp16;
            if (UInt32.TryParse(parts[2], out uint tmp32))
                TamperingAttemptThreshold = tmp32;
        }
        private static string Reverse(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        //[Flags]
        //enum PGVBit
        //{
        //    None = 0,
        //    CloseForMissingComms = 0x01,
        //    CloseForTampering = 0x02,
        //    CloseForBatteryLow = 0x04,
        //    CloseForBatteryChangeUnauthorized = 0x08,
        //    CloseForBatteryChangeTooLong = 0x10,
        //    CloseForSystemError = 0x20,
        //    EnabledToCloseAllDays = 0x40,
        //    EnabledPIN = 0x80,
        //    LeakegeTestOnOpening = 0x100,
        //    ReservedB9 = 0x200,
        //    ReservedB10 = 0x400,
        //    ReservedB11 = 0x800,
        //    ReservedB12 = 0x1000,
        //    ReservedB13 = 0x2000,
        //    ReservedB14 = 0x4000,
        //    ReservedB15 = 0x8000
        //}
    }

    #region Rimozione classi usate per comandi NB-IoT quando erano asincroni e oggi non più usate

    //[DataContract]
    //[Serializable]
    //public class PreProtected_SetRIFTEL10 : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public IPAddress address { get; set; }
    //    [DataMember]
    //    public UInt16 port { get; set; }
    //    public override string PrintValuesForARGS()
    //    {
    //        return string.Format("GPRS;{0};{1}", address, port);
    //    }
    //    protected override void Parse(string config)
    //    {
    //        string[] parms = config.Split(';');
    //        if (parms[0] != "GPRS")
    //            throw new ArgumentException("First parameter must be 'GPRS'");
    //        address = IPAddress.Parse(parms[1]);
    //        port = UInt16.Parse(parms[2]);
    //    }
    //}

    //[DataContract]
    //[Serializable]
    //public class PreProtected_SetRIFTEL20 : PreProtected_SetRIFTEL10
    //{
    //}


    //[DataContract]
    //[Serializable]
    //public class PreProtected_SetPushDestination : PreProtected_SetRIFTEL10
    //{
    //}

    //[DataContract]
    //[Serializable]
    //public class PreProtected_NBIoTTimeouts : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public uint session_max_duration { get; set; }
    //    [DataMember]
    //    public uint inactivity { get; set; }
    //    [DataMember]
    //    public uint network_attach { get; set; }
    //    //Non è una tryParse, mi sta bene che alzi una eccezione, dovrà essere gestita dal chiamante
    //    protected override void Parse(string config)
    //    {
    //        //60;20;120
    //        string[] parts = config.Split(';');
    //        session_max_duration = uint.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
    //        inactivity = uint.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
    //        network_attach = uint.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
    //    }
    //    public override string PrintValuesForARGS()
    //    {
    //        return $"{session_max_duration};{inactivity};{network_attach}";
    //    }
    //}

    //[DataContract]
    //[Serializable]
    //public class PreProtected_APN : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public string APN { get; set; }
    //    [DataMember]
    //    public string USERNAME { get; set; }
    //    [DataMember]
    //    public string PASSWORD { get; set; }
    //    //Non è una tryParse, mi sta bene che alzi una eccezione, dovrà essere gestita dal chiamante
    //    protected override void Parse(string config)
    //    {
    //        //APN;UserName;Password
    //        string[] parts = config.Split(';');
    //        APN = parts[0];
    //        USERNAME = parts[1];
    //        PASSWORD = parts[2];
    //    }
    //    public override string PrintValuesForARGS()
    //    {
    //        return $"{APN};{USERNAME};{PASSWORD}";
    //    }
    //}

    //[DataContract]
    //[Serializable]
    //public class PreProtected_PUSH_UNITS12 : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public string param { get; set; }
    //    [DataMember]
    //    public string cmdString { get; set; }
    //    protected override void Parse(string config)
    //    {
    //        cmdString = config;
    //        param = config;
    //    }
    //    public override string PrintValuesForARGS()
    //    {
    //        return cmdString;
    //    }
    //}

    //[DataContract]
    //[Serializable]
    //public class PreProtected_AutoConnect : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public CallingWindow[] cwArray;
    //    [DataMember]
    //    public string cmdString = string.Empty;
    //    protected override void Parse(string config)
    //    {
    //        cmdString = config;
    //        cwArray = CommonCommandsDecoder.extractCallingWindowArray(config);
    //    }
    //    public override string PrintValuesForARGS()
    //    {
    //        return cmdString;
    //    }
    //}


    #endregion

    //[DataContract]
    //[Serializable]
    //public class PreProtected_SetPushObjectList : PreProtected_BaseRequest
    //{
    //    [DataMember]
    //    public UInt16 class_id { get; set; }
    //    public byte[] logical_name { get; set; }
    //    public sbyte attribute_index { get; set; }
    //    public UInt16 data_index { get; set; }

    //    private string obis
    //    {
    //        get
    //        {
    //            return string.Join(".", logical_name.Select(t => t.ToString("X2")));
    //        }
    //    }
    //    public override string PrintValuesForARGS()
    //    {
    //        return string.Format("{0};{1};{2};{3}", class_id, obis, attribute_index, data_index);
    //    }
    //}

    [DataContract]
    [Serializable]
    public class PreProtected_CMDResetEventi : PreProtected_BaseRequest
    {
        [DataMember]
        public LogSource Coda { get; set; }

        protected override void Parse(string config)
        {
            //Per ora non prevedo parametri e cancello solo gli eventi metrologici ma mi riservo in futuro di prevedere anche altri reset
            Coda = LogSource.metrological;
        }

        public override string PrintValuesForARGS()
        {
            return Coda.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_ResetDiagnostic : PreProtected_BaseRequest
    {
        protected override void Parse(string config)
        {

        }

        public override string PrintValuesForARGS()
        {
            return "X";
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_OperationMode : PreProtected_BaseRequest
    {
        [DataMember]
        public byte operationMode { get; set; }

        public override string PrintValuesForARGS()
        {
            return operationMode.ToString();
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_MoneyParameters : PreProtected_BaseRequest
    {
        [DataMember]
        public DateTime TimeStamp { get; set; }

        [DataMember]
        public uint RemainingGasConsumption { get; set; }

        [DataMember]
        public uint NewBalance { get; set; }

        protected override void Parse(string config)
        {

            //24/01/2019;250;700  //Attenzione! nel comando immagino che si indichino i metri cubi.
            //Invece nel protocollo si devono inviare i centesimi di m3 quindi devo moltiplicare il valore per 100
            string[] parts = config.Split(';');

            TimeStamp = DateTime.Parse(parts[0]);
            RemainingGasConsumption = UInt32.Parse(parts[1]) * 100;
            NewBalance = UInt32.Parse(parts[2]);
        }

        public override string PrintValuesForARGS()
        {
            return string.Format("{0};{1};{2}", TimeStamp, RemainingGasConsumption, NewBalance);
        }
    }
    [DataContract]
    [Serializable]
    public class PreProtected_MoneyRecharge : PreProtected_BaseRequest
    {
        [DataMember]
        public double CubicMeters { get; set; }

        [DataMember]
        public double Tariff { get; set; }

        //Non è una tryParse, mi sta bene che alzi una eccezione, dovrà essere gestita dal chiamante
        protected override void Parse(string config)
        {
            //50;4 => ho comprato 50 metri cubi a 4 euro a metro cubo
            string[] parts = config.Split(';');
            CubicMeters = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            Tariff = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        }

        public override string PrintValuesForARGS()
        {
            return string.Format("{0};{1}", CubicMeters.ToString(System.Globalization.CultureInfo.InvariantCulture), Tariff.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    #region Tariff System

    public class SeasonProfileTariff
    {
        public string SeasonID { get; set; }
        public DlmsDateTime SeasonChange { get; set; }
        public string WeekId { get; set; }
        public override string ToString()
        {
            return SeasonID + "," + SeasonChange.ToString() + "," + WeekId;
        }
        public static SeasonProfileTariff Parse(string config)
        {
            string[] tmp = config.Split(',');
            DlmsDateTime x = new DlmsDateTime(StringToByteArray(tmp[1]));
            return new SeasonProfileTariff() { SeasonID = tmp[0].Trim(), SeasonChange = x, WeekId = tmp[2] };
        }
        public static byte[] StringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
    }

    public class WeekProfileTariff
    {
        public string WeekID { get; set; }
        public byte[] DayId { get; set; }
        public override string ToString()
        {
            return WeekID + "," + string.Join(",", DayId.Select(t => t.ToString()));
        }
        public static WeekProfileTariff Parse(string config)
        {
            string[] tmp = config.Split(',');
            byte[] days = new byte[7];
            for (int i = 0; i < 7; i++)
                days[i] = byte.Parse(tmp[i + 1]);
            return new WeekProfileTariff() { WeekID = tmp[0].Trim(), DayId = days };
        }
    }

    public class DayProfileTariff
    {
        public byte DayID { get; set; }
        public List<TimeSpan> Switch { get; set; }
        //public List<string> Script;  Per semplicità non considero l'OBIS dello script (in JANZ non serve)
        public List<UInt16> Tariff { get; set; }
        public override string ToString()
        {
            string[] tmp = new string[Switch.Count];
            for (int i = 0; i < Switch.Count; i++)
            {
                tmp[i] = string.Format("{0} {1}", Switch[i], Tariff[i]);
            }
            return DayID + "-" + string.Join(",", tmp);
        }
        public static DayProfileTariff Parse(string config)
        {
            DayProfileTariff result = new DayProfileTariff();
            string[] tmp1 = config.Split('-');
            result.DayID = byte.Parse(tmp1[0]);
            string[] tmp2 = tmp1[1].Split(',');
            result.Switch = new List<TimeSpan>(tmp2.Length);
            result.Tariff = new List<ushort>(tmp2.Length);
            foreach (string item in tmp2)
            {
                if (item != "")
                {
                    string[] tmp3 = item.Split(' ');
                    result.Switch.Add(TimeSpan.ParseExact(tmp3[0], "hhmmss", System.Globalization.CultureInfo.InvariantCulture));
                    result.Tariff.Add(UInt16.Parse(tmp3[1]));
                }
            }
            return result;
        }
    }

    public class SpecialDays
    {
        public string Index;
        public DlmsDateTime SpecialDays_Date;
        public string day_ID;
        public override string ToString()
        {
            return Index + "," + SpecialDays_Date.ToString() + "," + day_ID;
        }
        public static SpecialDays Parse(string config)
        {
            string[] tmp = config.Split(',');
            DlmsDateTime x = new DlmsDateTime(StringToByteArray(tmp[1] + "000000"));
            return new SpecialDays() { Index = tmp[0].Trim(), SpecialDays_Date = x, day_ID = tmp[2].Trim() };
        }
        public static byte[] StringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
    }

    public class TariffRates
    {
        public PreProtected_SeasonProfileTariffTable SeasonsTable { get; set; }
        public PreProtected_WeekProfileTariffTable WeeksTable { get; set; }
        public PreProtected_DayProfileTariffTable DaysTable { get; set; }
        public DateTime CalendarTime { get; set; }

        public static TariffRates Parse(string[] tmp)
        {
            //tmp[0] = KPROF (inutile)
            //tmp[1] = ACDATE
            //tmp[2] = Seasons
            //tmp[3] = Days description

            string[] stagioni = tmp[2].Split('#');

            string[][] SeasonsAndWeeks = new string[stagioni.Length][];
            int i = 0;
            foreach (string week in stagioni)
            {
                SeasonsAndWeeks[i] = week.Split(',');
                i++;
            }

            string[] DayDescription = tmp[3].Split('#');


            // I dati ricevuti vengono formattati per essere trattati da funzioni già presenti e testate
            // I controlli sono stati già fatti nella validazione del comando

            string[] Seasons = FormatSeasons(SeasonsAndWeeks);
            string[] Weeks = FormatWeeks(SeasonsAndWeeks);
            string[] Days = FormatDay(DayDescription);

            return new TariffRates() { SeasonsTable = PreProtected_SeasonProfileTariffTable.Parse(Seasons), WeeksTable = PreProtected_WeekProfileTariffTable.Parse(Weeks), DaysTable = PreProtected_DayProfileTariffTable.Parse(Days), CalendarTime = DateTime.ParseExact(tmp[1], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture) };
        }

        static string[] FormatSeasons(string[][] SeasonsAndWeeks)
        {
            List<string> Result = new List<string>();
            int Id = 0;
            foreach (string[] SeasonWeek in SeasonsAndWeeks)
            {
                //Formato=yyyyMMdd ma in decimale con wildcard y anche per il mese (??)
                // Esempio yyyy1101 => FF0B01000000
                string year = SeasonWeek[1].Substring(0, 4) == "yyyy" ? "FF" : (int.Parse(SeasonWeek[1].Substring(2, 2)).ToString("X2"));
                string month = SeasonWeek[1].Substring(4, 2) == "yy" ? "FF" : (int.Parse(SeasonWeek[1].Substring(4, 2))).ToString("X2");
                string day = SeasonWeek[1].Substring(6, 2) == "yy" ? "FF" : (int.Parse(SeasonWeek[1].Substring(6, 2))).ToString("X2");

                Result.Add(Id.ToString() + "," + year + month + day + "000000" + "," + Id.ToString());
                Id++;
            }
            return Result.ToArray();
        }

        static string[] FormatWeeks(string[][] SeasonsAndWeeks)
        {
            List<string> Result = new List<string>();
            int Id = 0;
            foreach (string[] SeasonWeek in SeasonsAndWeeks)
            {
                Result.Add(Id.ToString() + "," + SeasonWeek[2] + "," + SeasonWeek[3] + "," + SeasonWeek[4] + "," + SeasonWeek[5] + "," + SeasonWeek[6] + "," + SeasonWeek[7] + "," + SeasonWeek[8]);
                Id++;
            }
            return Result.ToArray();
        }

        static string[] FormatDay(string[] DayDescription)
        {
            List<string> Result = new List<string>();

            foreach (string Day in DayDescription)
            {
                string day_id = Day.Substring(0, 1);
                string[] StartTime = Day.Substring(2, Day.Length - 2).Split('$');
                StringBuilder Scheduler = new StringBuilder();
                for (int i = 0; i < StartTime.Length; i += 3)
                {
                    Scheduler.Append(StartTime[i] + "00 " + StartTime[i + 2] + ",");
                }

                Result.Add(day_id + "-" + Scheduler.ToString());
            }

            return Result.ToArray();
        }
    }


    public class PreProtected_SeasonProfileTariffTable : PreProtected_BaseRequest
    {
        public SeasonProfileTariff[] SeasonTable { get; set; }

        public static PreProtected_SeasonProfileTariffTable Parse(string[] config)
        {
            SeasonProfileTariff[] st = config.Select(t => SeasonProfileTariff.Parse(t)).ToArray();
            return new PreProtected_SeasonProfileTariffTable() { SeasonTable = st };
        }

        public override string PrintValuesForARGS()
        {
            return string.Join(";", SeasonTable.Select(t => t.ToString()));
        }
    }

    public class PreProtected_WeekProfileTariffTable : PreProtected_BaseRequest
    {
        public WeekProfileTariff[] WeekTable { get; set; }

        public static PreProtected_WeekProfileTariffTable Parse(string[] config)
        {
            WeekProfileTariff[] st = config.Select(t => WeekProfileTariff.Parse(t)).ToArray();
            return new PreProtected_WeekProfileTariffTable() { WeekTable = st };
        }

        public override string PrintValuesForARGS()
        {
            return string.Join(";", WeekTable.Select(t => t.ToString()));
        }
    }

    public class PreProtected_DayProfileTariffTable : PreProtected_BaseRequest
    {
        public DayProfileTariff[] DayTable { get; set; }

        public static PreProtected_DayProfileTariffTable Parse(string[] config)
        {
            DayProfileTariff[] st = config.Select(t => DayProfileTariff.Parse(t)).ToArray();
            return new PreProtected_DayProfileTariffTable() { DayTable = st };
        }

        public override string PrintValuesForARGS()
        {
            return string.Join(";", DayTable.Select(t => t.ToString()));
        }
    }

    public class PreProtected_SpecialDaysTable : PreProtected_BaseRequest
    {
        public SpecialDays[] SpecialDaysTable;

        public static PreProtected_SpecialDaysTable Parse(string[] config)
        {
            SpecialDays[] st = config.Select(t => SpecialDays.Parse(t)).ToArray();
            return new PreProtected_SpecialDaysTable() { SpecialDaysTable = st };
        }

        public override string PrintValuesForARGS()
        {
            return string.Join(";", SpecialDaysTable.Select(t => t.ToString()));
        }
    }

    public class PreProtected_TariffRates : PreProtected_BaseRequest
    {
        public TariffRates TariffRatesTot;

        public static PreProtected_TariffRates Parse(string[] config)
        {
            TariffRates TR = TariffRates.Parse(config);
            return new PreProtected_TariffRates() { TariffRatesTot = TR };
        }

        public static string Validate(string Config)
        {
            try
            {
                List<ushort> ID_trovati = new List<ushort>();
                string[] Commands = Config.Split(';');

                //Controllo la data del ChangeContractProfile
                int year;
                if (!int.TryParse(Commands[1].Substring(0, 4), out year))
                    return "Error: Year in ChangeContractProfile is not a number";
                int month;
                if (!int.TryParse(Commands[1].Substring(4, 2), out month))
                    return "Error: month in ChangeContractProfile is not a number";
                if (month < 1 || month > 12)
                    return "Error: month in ChangeContractProfile is not a valid month";
                int day;
                if (!int.TryParse(Commands[1].Substring(6, 2), out day))
                    return "Error: Day in ChangeContractProfile is not a number";
                if ((day < 1) || (day > DateTime.DaysInMonth(year, month)))
                    return "Error: Day in ChangeContractProfile is not a valid day";


                // Controllo che i day profile siano coerenti

                string[] DayDescription = Commands[3].Split('#');
                foreach (string Day in DayDescription)
                {
                    //Controllo day_id (massimo 10 per Janz)
                    ushort day_id;
                    if (!ushort.TryParse(Day.Substring(0, 1), out day_id))
                        return "Error: Day ID is not a number";
                    if (day_id > 10)
                        return "Error: Day ID > 10";
                    ID_trovati.Add(day_id);

                    // Controllo  tariffe
                    string[] scheduler = Day.Substring(2, Day.Length - 2).Split('$');
                    for (int i = 0; i < scheduler.Length; i += 3)
                    {
                        ushort tariff;
                        if (!ushort.TryParse(scheduler[i + 2], out tariff))
                            return "Error: tariff is not a number";
                        if ((tariff < 1) && (tariff > 6))
                            return "Error: tariff is not valid";
                    }

                    //Controllo coerenza tra inizio intervalli e durata
                    TimeSpan Stop = TimeSpan.ParseExact("0000", "hhmm", System.Globalization.CultureInfo.InvariantCulture);
                    for (int i = 0; i < scheduler.Length; i += 3)
                    {
                        TimeSpan Start;
                        if (!TimeSpan.TryParseExact(scheduler[i], "hhmm", System.Globalization.CultureInfo.InvariantCulture, out Start))
                            return "Error: start time not valid";
                        if (Start != Stop)
                            return "Error: mismatch in intervall";
                        uint durata;
                        if (!uint.TryParse(scheduler[i + 1], out durata))
                            return "Error: period lenght not valid";

                        Stop = Start.Add(TimeSpan.FromMinutes(durata));
                    }
                    TimeSpan Last = TimeSpan.FromDays(1);

                    if (Stop != Last)
                        return "Error: period lenght not valid";
                }

                // Controllo il Week profile

                string[] Seasons = Commands[2].Split('#');
                foreach (string SeasonAndWeek in Seasons)
                {

                    string[] all = SeasonAndWeek.Split(',');
                    if (all.Length != 10)
                        return "Error: wrong number of parameters for season description";
                    // Controllo day_id
                    for (int i = 2; i < 10; i++)
                    {
                        ushort day_id;
                        if (!ushort.TryParse(all[i], out day_id))
                            return "Error: day_id is not a number";
                        if (!ID_trovati.Contains(day_id))
                            return "Error: a Day_id is used but non described";
                    }

                    if (all[1].Length != 8)
                        return "Error: DataTime not valid";
                    if (!all[1].All(c => "0123456789y".Contains(c)))
                        return "Error: DataTime not valid";
                }


                // Controllo che il parse di quando spedirò il comando sia corretto
                TariffRates Tar = TariffRates.Parse(Commands);

                return null; //Nessun errore

            }
            catch
            {
                return "Error: malformat command";
            }

        }

        public override string PrintValuesForARGS()
        {
            return "";// string.Join(";", TariffRatesTot.Select(t => t.ToString()));
        }
    }

    #endregion

    [DataContract]
    [Serializable]
    public class PreProtected_DataRequest : PreProtected_BaseRequest
    {
        [DataMember]
        public string request { get; set; }
        public override string PrintValuesForARGS()
        {
            return request;
        }
    }


    [DataContract]
    [Serializable]
    public class Preprotected_IMSetup : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt32 ScheduledTime { get; set; }

        [DataMember]
        public ushort PresetDuration { get; set; }

        public override string PrintValuesForARGS()
        {
            return $"{ScheduledTime};{PresetDuration}";
        }

        //Non è una tryParse, mi sta bene che alzi una eccezione, dovrà essere gestita dal chiamante
        protected override void Parse(string config)
        {
            string[] paramValues = config.Split(';');
            ScheduledTime = (UInt32)DateTime.ParseExact(paramValues[0], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            PresetDuration = UInt16.Parse(paramValues[1]);
        }
    }


    [DataContract]
    [Serializable]
    public class Preprotected_SetPin : PreProtected_BaseRequest
    {
        [DataMember]
        public UInt16 PinValue { get; set; }


        public override string PrintValuesForARGS()
        {
            return $"{PinValue}";
        }

        //Non è una tryParse, mi sta bene che alzi una eccezione, dovrà essere gestita dal chiamante
        protected override void Parse(string config)
        {
            PinValue = UInt16.Parse(config);
        }
    }

    [DataContract]
    [Serializable]
    public class Preprotected_SnapshotPeriod : PreProtected_BaseRequest
    {
        [DataMember]
        public byte Period { get; set; }

        public override string PrintValuesForARGS()
        {
            return $"{Period}";
        }

        protected override void Parse(string config)
        {
            Period = byte.Parse(config);
        }
    }

    [DataContract]
    [Serializable]
    public class PreProtected_CUSTOM : PreProtected_BaseRequest
    {
        [DataMember]
        public string commandName { get; set; }
        [DataMember]
        public string commandValue { get; set; }
        public override string PrintValuesForARGS()
        {
            return commandValue;
        }
    }

}
