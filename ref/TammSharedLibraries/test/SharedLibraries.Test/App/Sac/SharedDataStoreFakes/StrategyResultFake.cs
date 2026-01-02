using ProtoBuf;
using SACObjects.Abstractions.Adapters;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

[ProtoContract]
[DataContract]
public class StrategyResultFake : StrategyResultLiteFake, IStrategyResult
{
    public StrategyResultFake()
        : this(DeviceConfiguration.tExtension.BaseDevice)
    {
    }

    public StrategyResultFake(DeviceConfiguration.tExtension eConf)
        : base(eConf)
    {
        AlarmEvent = new List<MeterEvent>();
        CTCList = new List<CTC>();

        CommunicationStartTime = DateTime.Now;
        NackTraceAnswers = 0;

        InternalInfo = new ExtraInfo();

        InnerResults = new Dictionary<string, Dictionary<DateTime, StrategyResultLiteFake>>();

        ComunicInfo = new ComInfo();
    }

    public StrategyResultFake(StrategyResultLiteFake srl) : base(srl)
    {
        AlarmEvent = new List<MeterEvent>();
        //StTable = new List<MeterTable>();
        CTCList = new List<CTC>();

        NackTraceAnswers = 0;

        InternalInfo = new ExtraInfo();

        InnerResults = new Dictionary<string, Dictionary<DateTime, StrategyResultLiteFake>>();
        ComunicInfo = new ComInfo();
    }

    /// <summary>
    /// The device identifier used for remote reading.
    /// It is the identifier used by AMR to identify the meter during the communication.
    /// </summary>
    [ProtoMember(1)]
    [DataMember]
    public string IDTLT { get; set; }

    [ProtoIgnore]
    public string Id { get { return IDTLT; } }

    /// <summary>
    /// The time when meter communication ended.
    /// </summary>
    [ProtoMember(2)]
    [DataMember]
    public DateTime CommunicationEndTime { get; set; }

    /// <summary>
    /// List of MeterTable.
    /// Each MeterTable contains a data table. 
    /// MeterTable is the base class of some Table class.
    /// Each table class contains different data, according to device type.
    /// </summary>
    /// [ProtoMember(3)]
    /// [DataMember]
    /// public List<MeterTable> StTable { get; set; }

    /// <summary>
    /// List of CTC
    /// In each CTC can be stored a list of samples of a physical quantity.
    /// Each CTC also contains the timestamp of the first sample and the sample rate.
    /// </summary>
    [ProtoMember(4)]
    [DataMember]
    public List<CTC> CTCList { get; set; }

    /// <summary>
    /// Number of consecutive Nack Answers to Trace request.
    /// </summary>
    [ProtoMember(5)]
    [DataMember]
    public uint NackTraceAnswers { get; set; }

    /// <summary>
    /// Additional information received from the meter.
    /// Such information are used by AMR during communication with the meter and are not stored in Database.
    /// </summary>
    [ProtoIgnore]
    public ExtraInfo InternalInfo { get; set; }

    /// <summary>
    /// Dictionary of StrategyResultLite.
    /// When the current StrategyResult is the result of a communication with a gateway
    /// the dictionary contains the StrategyResultLite of the meters enrolled with the gateway.
    /// </summary>
    private Dictionary<string, Dictionary<DateTime, StrategyResultLiteFake>> _innerResults;
    [ProtoMember(6)]
    [DataMember]
    public Dictionary<string, Dictionary<DateTime, StrategyResultLiteFake>> InnerResults
    {
        get => _innerResults;
        set
        {
            _innerResults = value;
            InnerResultsAdapter = new InnerResultsAdapterFake(this);
        }
    }

    [ProtoIgnore]
    public IInnerResultsAdapter InnerResultsAdapter { get; private set; }

    /// <summary>
    /// The time when meter communication started.
    /// </summary>
    [ProtoMember(7)]
    [DataMember]
    public DateTime CommunicationStartTime { get; set; }

    /// <summary>
    /// Indicates communication mode: Primary, Backup, DataRequest, Asynchronous, RealTime, Alarm.
    /// </summary>
    //public CommunicationMode CommMode { get; set; }

    /// <summary>
    /// List of MeterEvent
    /// Each MeterEvent contains the information of an Alarm from the meter, or of an event to be considered as Alarm.
    /// </summary>
    [ProtoMember(8)]
    [DataMember]
    public List<MeterEvent> AlarmEvent { get; set; }

    /// <summary>
    /// Contains the old values of device's configuration variables.
    /// Configuration variables are those variables that can't be autonomously modified by the meter, but can be modified by external intervention only.
    /// </summary>
    [ProtoMember(9)]
    [DataMember]
    public DeviceConfiguration PreviousDeviceConfiguration { get; set; }

    /// <summary>
    /// Indicates if periodic data requests were done during current communication with meter.
    /// </summary>
    [ProtoMember(10)]
    [DataMember]
    public ComInfo ComunicInfo { get; set; }

    /// <summary>
    ///  The gateway identifier. Used when AMR is communicating with a gateway.
    /// </summary>
    [ProtoMember(11)]
    [DataMember]
    public string CNCID { get; set; }

    /// <summary>
    /// Contains some generic information about the meter.
    /// </summary>
    [ProtoMember(12)]
    [DataMember]
    public BusinessCardInfo BusinessCard { get; set; }

    /// <summary>
    /// Ticket of the request from MDM (es. directive for force call)
    /// </summary>
    [ProtoMember(13)]
    [DataMember]
    public string Tkt { get; set; }

    //Inner Results       
    public void AddInnerResult(string IDTLT, DateTime Timestamp, StrategyResultLiteFake srl)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp = InnerResults.GetOrCreateWithLock(IDTLT);
        StrategyResultLiteFake internalsrl = tmp.GetOrCreateWithLock(Timestamp);
        internalsrl.Readings.AddRange(srl.Readings);
        internalsrl.DiagnosticInformation.AddRange(srl.DiagnosticInformation);
        internalsrl.CommandResults.AddRange(srl.CommandResults);
        internalsrl.CurrentDeviceConfiguration = srl.CurrentDeviceConfiguration;
        internalsrl.MeterInfo = srl.MeterInfo;
    }

    //Inner Meter Reading ------------------------------------------------------------------        
    public void AddInnerResultMeterReading(string id, DateTime Timestamp, MeterReading mr)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(id, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(id, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(Timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(Timestamp, srl);
        }
        srl.Readings.Add(mr);
    }

    //
    //Inner Meter Trace ------------------------------------------------------------------
    //
    /// <summary>
    /// Aggiunge una lista di Trace alla InnerResult, non aggiungendo doppioni se già presenti. Se la Inner result non c'è, la crea.
    /// </summary>
    /// <param name="idtlt">Identificativo del dispositivo</param>
    /// <param name="timestamp"></param>
    /// <param name="mtList">Lista di trace da aggiungere</param>
    public void AddRangeInnerResultMeterTrace(string idtlt, DateTime timestamp, List<MeterTrace> mtList)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(idtlt, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(idtlt, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(timestamp, srl);
        }

        foreach (var Trace in mtList)
        {
            if (srl.Trace.Any(t => t.ReferenceDate == Trace.ReferenceDate))
                continue;

            //Se la trace non è già presente, la aggiunge
            srl.Trace.Add(Trace);
        }

    }

    //Inner Meter Diag ---------------------------------------------------------------------       
    public void AddInnerResultMeterDiag(string IDTLT, DateTime Timestamp, MeterDiag md)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(IDTLT, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(IDTLT, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(Timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(Timestamp, srl);
        }
        srl.DiagnosticInformation.Add(md);
    }

    //Inner Meter Configuration ------------------------------------------------------------
    public void AddInnerResultMeterConfiguration(string id, DateTime Timestamp, DeviceConfiguration mc)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(id, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(id, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(Timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(Timestamp, srl);
        }
        srl.CurrentDeviceConfiguration = mc;
    }

    //Inner Meter Info ------------------------------------------------------------
    public void AddInnerResultMeterInfo(string IDTLT, DateTime Timestamp, MeterInfo mi)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(IDTLT, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(IDTLT, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(Timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(Timestamp, srl);
        }
        srl.MeterInfo = mi;
    }

    //Inner Command Results ------------------------------------------------------------
    public void AddInnerResulCommandResult(string IDTLT, DateTime Timestamp, MeterCommandResult mcr)
    {
        Dictionary<DateTime, StrategyResultLiteFake> tmp;
        if (!InnerResults.TryGetValue(IDTLT, out tmp))
        {
            tmp = new Dictionary<DateTime, StrategyResultLiteFake>();
            InnerResults.Add(IDTLT, tmp);
        }
        StrategyResultLiteFake srl;
        if (!tmp.TryGetValue(Timestamp, out srl))
        {
            srl = new StrategyResultLiteFake();
            tmp.Add(Timestamp, srl);
        }
        srl.CommandResults.Add(mcr);
    }

    public override string ToString()
    {
        StringBuilder result = new StringBuilder(string.Format("Communication start time: {0:G} - Communication end time: {1:G} - Communication duration {2}s",
                            CommunicationStartTime,
                            CommunicationEndTime,
                            (CommunicationEndTime - CommunicationStartTime).TotalSeconds));
        if (MeterInfo != null)
            result.AppendFormat(" - Tx: {0}, Rx: {1}", MeterInfo.TxBytes ?? 0, MeterInfo.RxBytes ?? 0);
        if (Readings.Count > 0)
            result.AppendFormat(" - Num Readings: {0}", Readings.Count);
        if (Trace.Count > 0)
            result.AppendFormat(" - Num Trace: {0}", Trace.Count);
        if (CTCList.Count > 0)
            result.AppendFormat(" - Num CTC: {0}", CTCList.Count);
        if (Events.Count > 0)
            result.AppendFormat(" - Num Events: {0}", Events.Count);
        //if (StTable.Count > 0)
        //    result.AppendFormat(" - Billing Tables: {0}", StTable.Count);
        if (InnerResults.Count > 0)
        {
            result.AppendFormat(" - Inner Results: {0}", InnerResults.Sum(t => t.Value.Count));
        }
        result.AppendFormat(" - Result: {0}", CommunicationResult);
        return result.ToString();
    }
}
