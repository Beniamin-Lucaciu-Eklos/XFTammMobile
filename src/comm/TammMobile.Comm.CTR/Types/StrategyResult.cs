using System;
using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.Types
{
    public class StrategyResult : StrategyResultLite
    {
        public object LastIdentificationAnswer { get; set; }

        public string CODUTE { get; set; }
        public DateTime DataInizioComunicazione { get; set; }
        public DateTime DataFineComunicazione { get; set; }
        public List<MeterTable> StTable { get; set; }
        public List<CTV> CTVList { get; set; }
        public uint risposteNackAlleTrace { get; set; }
        public ExtraInfo InternalInfo { get; set; }
        public EventBufferInfo EventBufferInfo { get; set; }
        public Dictionary<string, Dictionary<DateTime, StrategyResultLite>> InnerResults { get; set; }

        public CTRCommunicationMode ModoComunicazione { get; set; }
        public List<MeterTrace> Trace { get; set; }
        public List<MeterEvent> Eventi { get; set; }
        public List<MeterEvent> AlarmEvent { get; set; }
        public MeterConfiguration ConfigurazionePrecedente { get; set; }
        public CommunicationResult EsitoComunicazione { get; set; }
        public ComInfo ComunicInfo { get; set; }
        public CallResult EsitoTestComunicazione { get; set; }
        public ModemStatusInfo ModemStatus { get; set; }
        public ParametriGestioneValvola ParametriGestioneValvola { get; set; }

        public StrategyResult()
            : this(MeterConfiguration.TExtension.Base) { }
        public StrategyResult(MeterConfiguration.TExtension eConf)
            : base(eConf)
        {
            CODUTE = string.Empty;
            ModoComunicazione = CTRCommunicationMode.Asynchronous;
            Trace = new List<MeterTrace>();
            Eventi = new List<MeterEvent>();
            AlarmEvent = new List<MeterEvent>();
            StTable = new List<MeterTable>();
            CTVList = new List<CTV>();
            ConfigurazionePrecedente = new MeterConfiguration();
            EsitoComunicazione = CommunicationResult.OK;
            DataInizioComunicazione = DateTime.Now;
            risposteNackAlleTrace = 0;
            InternalInfo = new ExtraInfo();
            InnerResults = new Dictionary<string, Dictionary<DateTime, StrategyResultLite>>();
            ComunicInfo = new ComInfo();
            EventBufferInfo = new EventBufferInfo();
            ModemStatus = new ModemStatusInfo();
            EsitoTestComunicazione = new CallResult();
            ParametriGestioneValvola = new ParametriGestioneValvola();
        }
    }

    public class StrategyResultLite
    {
        public List<MeterCommandResult> EsitoComandi { get; set; }
        public List<MeterReading> Letture { get; set; }
        public List<MeterDiag> Diagnostica { get; set; }
        public MeterConfiguration ConfigurazioneCorrente { get; set; }
        public MeterInfo MeterInfo { get; set; }

        public StrategyResultLite() : this(MeterConfiguration.TExtension.Base) { }
        public StrategyResultLite(MeterConfiguration.TExtension eConf)
        {
            EsitoComandi = new List<MeterCommandResult>();
            Letture = new List<MeterReading>();
            Diagnostica = new List<MeterDiag>();
            MeterInfo = new MeterInfo();
            switch (eConf)
            {
                case MeterConfiguration.TExtension.CTR:
                    ConfigurazioneCorrente = new CTRConf();
                    break;
                case MeterConfiguration.TExtension.DLMS:
                    ConfigurazioneCorrente = new DlmsConf();
                    break;
                case MeterConfiguration.TExtension.FIOECU:
                    ConfigurazioneCorrente = new FIOECUConf();
                    break;
                default:
                    ConfigurazioneCorrente = new MeterConfiguration();
                    break;
            }
        }
    }
}
