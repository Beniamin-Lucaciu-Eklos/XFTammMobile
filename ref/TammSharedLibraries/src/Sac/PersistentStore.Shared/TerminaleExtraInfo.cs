using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    public class TerminaleExtraInfo : ExtraInfo
    {
        public TerminaleExtraInfo() : base()
        {
            anagraficaContatore = new AnagraficaContatore();
            statoComunicazione = new StatoComunicazione();
        }

        public int? shiftClock { get; set; }
        public string NSA { get; set; }
        public string disco { get; set; }
        public string VFM { get; set; }

        public string CCID_DCE1 { get; set; }
        public string CCID_DCE2 { get; set; }

        public uint? NEM { get; set; }
        public uint? EmSize { get; set; }
        public ushort DiagCorrente { get; set; }
        public ushort DiagCorrentePrivata { get; set; }
        public List<MeterDiag> listDiagCorrente { get; set; }
        public InboundData inboundData { get; set; }
        public FiorentiniModemStatus fiorentiniModemStatus { get; set; }
        public AnagraficaContatore anagraficaContatore { get; set; }
        public StatoComunicazione statoComunicazione { get; set; }
        public ParametriGestioneValvola Pgv { get; set; }
        public string CCODE { get; set; }

        public double BatteryMeasurement { get; set; }
    }

    public class InboundData
    {
        public byte mese { get; set; }
        public ushort delay { get; set; }
        public byte metodo { get; set; }
        public byte retry { get; set; }
    }
    public class AnagraficaContatore
    {
        public float? Calibro { get; set; }
        public string MatricolaCont { get; set; }
        public string TipoCont { get; set; }
    }

    public class StatoComunicazione
    {
        public DateTime tStart { get; set; }
        public DateTime tEnd { get; set; }
        public bool running { get; set; }
        public EsitoComunicazione esitoComunicazione { get; set; }
    }

    public class ParametriGestioneValvola
    {
        public int Tipo { get; set; }
        public int? GiorniNc { get; set; }
        public long? TentFr { get; set; }
        public short PercBatt { get; set; }
        public short TpsBatt { get; set; }
        public short T { get; set; }
        public short? Ql { get; set; }
        public int Tent { get; set; }
        public int TentPssw { get; set; }
    }

    public enum EsitoComunicazione : byte
    {
        Success = 0,
        ErrorAccessCommModule = 1,
        ErrorCommModule = 2,
        LowSignal = 3,
        EocFromClient = 4,
        NoNetwork = 5,
        NoConnectionToClient = 6,
        TimeoutNoEocFromClient = 7,
    }

    public class FiorentiniModemStatus
    {
        public FiorentiniModemInit modemStatus { get; set; }
        public FiorentiniModemCall callStatus { get; set; }
        public FiorentiniModemCall smsStatus { get; set; }
    }

    public enum FiorentiniModemInit : byte
    {
        ModemError = 0x00,
        ModemOff = 0x01,
        ModemOn = 0x02,
        Initializing = 0x03,
        GprsInit = 0x04, //Stato non gestito da apparati HM
        SimError = 0x05,
        PinRequired = 0x06, //Stato non gestito da apparati HM
        PukRequired = 0x07, //Stato non gestito da apparati HM
        PinError = 0x08,
        PukError = 0x09, //Stato non gestito da apparati HM
        NoResponse = 0x0A,
        NetworkRegistrationFailed = 0x0B
    }

    public enum FiorentiniModemCall : byte
    {
        Error = 0x00,
        GsmConnection = 0x01, //Stato non gestito da apparati HM
        GsmConnected = 0x02,
        GsmEos = 0x03,
        GsmFailure = 0x04,
        StartingGprsConnection = 0x05, //Stato non gestito da apparati HM
        GprsConnectionActive = 0x06,
        GprsEos = 0x07,
        GprsFailure = 0x08,
        SmsSent = 0x09,
        SmsFailure = 0x0A,
        NoDestination = 0x0B,
        GsmNoEos = 0x0C,
        GprsNoEos = 0x0D,
        IdleOrWakeup = 0x0E
    }
}
