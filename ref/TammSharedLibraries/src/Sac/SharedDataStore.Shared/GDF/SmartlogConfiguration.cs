using System;
using System.Threading;

namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class SmartlogConfiguration : DeviceConfiguration
    {
        public string DeviceComposition { get; set; }
        public SmartlogCurrentData CurrentData;
        public SmartlogHistoricalData HistoricalData;
        public ManualResetEvent[] manualEvents;
    }

    public class SmartlogCurrentData : ICloneable
    {
        public uint HourlyMeasuredVolume;
        public string StationName;
        public string StationId;
        public string PDR;
        public string FWVer;
        public string LocalPassword;

        public DateTime UtcTimeStamp;
        public string StrUtcTimeStamp;
        public ushort BatteryLeft;
        public ushort AlimentationStatus;
        public ushort NumberOfRecords;
        public TimeSpan timeDifference;
        public ushort Pu;
        public ushort Pd;
        public ushort PuFullRange;
        public ushort PdFullRange;
        public ushort IndexDecimalPart;
        public uint IndexIntegerPart;
        public float Index;
        public ushort CallReason;
        private DriverType dt = DriverType.Invalid;
        public DriverType driverType
        { 
            get
            {
                if (dt == DriverType.Invalid)
                {
                    ushort usTmp = (ushort)(CallReason & 0x00F0);
                    if (Enum.IsDefined(typeof(DriverType), usTmp))
                    {
                        dt = (DriverType)usTmp;
                    }
                }
                return dt;
            }
            private set
            {
                throw new InvalidOperationException(); //[csharpsquid:S3237] "value" parameters should be used
            }
        }
        
        public bool FwDownloadRunningFlag;
        public short GSMSignalHourlyMean;
        public short GSMSignal;
        public ushort OperatorPresenceStatus;
        public ushort NumbOfDigitsOfIntegerPartOfIndex;
        public ushort PressureMeasuresHistoryDepth;     //QRYEHIM
        public ushort MultiValuesHistoryDepth;          //QRYEHIS
        public ushort JournalEventHistoryDepth;         //QRYEJEV

        public string SMSDestinationNumber;
        public UInt64 MinutesClockOffset;
        public ushort PressionMeasuresAcquisitionTime;
        public ushort PressionMeasuresRecordingTime;
        public ushort PressionStatisticsRecordingTime;
        public ushort PressionHistoryBeforeAlarm;
        public ushort PressionHistoryAfterAlarm;
        public PressionInput PuPressureInput;
        public PressionInput PdPressureInput;
        public ushort ToRAcquisitionTime;
        public DigitalInput[] DigitalInputs;
        //public OperatorPresenceAlarm OperatorPresenceAlarmInfo;
        public bool OperatorPresenceAlarmInhibition;

        public ushort CommunicationMode2G3G;
        public string FTPAddressLoginAndPassword;
        public string NominalAlarmDriverAddress;
        public ushort NominalAlarmDriverPort;
        public string BackupAlarmDriverAddress;
        public ushort BackupAlarmDriverPort;
        public string NominalCommunicationDriverAddress;
        public ushort NominalCommunicationDriverPort;
        public string BackupCommunicationDriverAddress;
        public ushort BackupCommunicationDriverPort;
        public ushort OperatorPresenceDelay;
        public DigitalInputCurrentStatus[] DigitalInputsCurrentStatus;
        public AlarmCurrentStatus[] AlarmsCurrentStatus;
        public FaultCurrentStatus[] FaultsCurrentStatus;

        public ushort PuMeanCurrent;
        public ushort PuMinCurrent;
        public ushort PuMaxCurrent;
        public ushort PdMeanCurrent;
        public ushort PdMinCurrent;
        public ushort PdMaxCurrent;
        public bool CommunicationError;

        public SmartlogCurrentData()
        {
            PuPressureInput = new PressionInput();
            PdPressureInput = new PressionInput();

            DigitalInputs = new DigitalInput[8];
            for (int i = 0; i < DigitalInputs.Length; i++)
            {
                DigitalInputs[i] = new DigitalInput();
            }

            DigitalInputsCurrentStatus = new DigitalInputCurrentStatus[8];
            for (int i = 0; i < DigitalInputsCurrentStatus.Length; i++)
            {
                DigitalInputsCurrentStatus[i] = new DigitalInputCurrentStatus();
            }

            //Numero di allarmi disponibili aggiornato alla mappa versione 20I
            AlarmsCurrentStatus = new AlarmCurrentStatus[14];
            for (int i = 0; i < AlarmsCurrentStatus.Length; i++)
            {
                AlarmsCurrentStatus[i] = new AlarmCurrentStatus();
            }

            //Numero di fault disponibili aggiornato alla mappa versione 20I
            FaultsCurrentStatus = new FaultCurrentStatus[6];
            for (int i = 0; i < FaultsCurrentStatus.Length; i++)
            {
                FaultsCurrentStatus[i] = new FaultCurrentStatus();
            }
        }

        public object Clone()
        {
            SmartlogCurrentData rslt = new SmartlogCurrentData();
            rslt.HourlyMeasuredVolume = this.HourlyMeasuredVolume;
            rslt.StationName = this.StationName;
            rslt.StationId = this.StationId;
            rslt.PDR = this.PDR;
            rslt.FWVer = this.FWVer;
            rslt.LocalPassword = this.LocalPassword;
            rslt.UtcTimeStamp = this.UtcTimeStamp;
            rslt.StrUtcTimeStamp = this.StrUtcTimeStamp;
            
            rslt.BatteryLeft = this.BatteryLeft;
            rslt.AlimentationStatus = this.AlimentationStatus;
            rslt.NumberOfRecords = this.NumberOfRecords;
            rslt.timeDifference = this.timeDifference;
            rslt.Pu = this.Pu;
            rslt.Pd = this.Pd;
            rslt.PuFullRange = this.PuFullRange;
            rslt.PdFullRange = this.PdFullRange;
            rslt.IndexDecimalPart = this.IndexDecimalPart;
            rslt.IndexIntegerPart = this.IndexIntegerPart;
            rslt.Index = this.Index;
            rslt.CallReason = this.CallReason;
            rslt.FwDownloadRunningFlag = this.FwDownloadRunningFlag;
            rslt.GSMSignalHourlyMean = this.GSMSignalHourlyMean;
            rslt.GSMSignal = this.GSMSignal;
            rslt.OperatorPresenceStatus = this.OperatorPresenceStatus;
            rslt.NumbOfDigitsOfIntegerPartOfIndex = this.NumbOfDigitsOfIntegerPartOfIndex;
            rslt.PressureMeasuresHistoryDepth = this.PressureMeasuresHistoryDepth;
            rslt.MultiValuesHistoryDepth = this.MultiValuesHistoryDepth;
            rslt.JournalEventHistoryDepth = this.JournalEventHistoryDepth;
            
            rslt.SMSDestinationNumber = this.SMSDestinationNumber;
            rslt.MinutesClockOffset = this.MinutesClockOffset;
            rslt.PressionMeasuresAcquisitionTime = this.PressionMeasuresAcquisitionTime;
            rslt.PressionMeasuresRecordingTime = this.PressionMeasuresRecordingTime;
            rslt.PressionStatisticsRecordingTime = this.PressionStatisticsRecordingTime;
            rslt.PressionHistoryBeforeAlarm = this.PressionHistoryBeforeAlarm;
            rslt.PressionHistoryAfterAlarm = this.PressionHistoryAfterAlarm;
            rslt.PuPressureInput = (PressionInput)this.PuPressureInput.Clone();
            rslt.PdPressureInput = (PressionInput)this.PdPressureInput.Clone();
            rslt.ToRAcquisitionTime = this.ToRAcquisitionTime;
            rslt.DigitalInputs = new DigitalInput[this.DigitalInputs.Length];
            for (int i = 0; i < this.DigitalInputs.Length; i++)
            {
                rslt.DigitalInputs[i] = (DigitalInput)this.DigitalInputs[i].Clone();
            }
            //rslt.OperatorPresenceAlarmInfo = (OperatorPresenceAlarm)this.OperatorPresenceAlarmInfo.Clone();
            rslt.OperatorPresenceAlarmInhibition = this.OperatorPresenceAlarmInhibition;
            rslt.CommunicationMode2G3G = this.CommunicationMode2G3G;
            rslt.FTPAddressLoginAndPassword = this.FTPAddressLoginAndPassword;
            rslt.NominalAlarmDriverAddress = this.NominalAlarmDriverAddress;
            rslt.NominalAlarmDriverPort = this.NominalAlarmDriverPort;
            rslt.BackupAlarmDriverAddress = this.BackupAlarmDriverAddress;
            rslt.BackupAlarmDriverPort = this.BackupAlarmDriverPort;
            rslt.NominalCommunicationDriverAddress = this.NominalCommunicationDriverAddress;
            rslt.NominalCommunicationDriverPort = this.NominalCommunicationDriverPort;
            rslt.BackupCommunicationDriverAddress = this.BackupCommunicationDriverAddress;
            rslt.BackupCommunicationDriverPort = this.BackupCommunicationDriverPort;
            rslt.OperatorPresenceDelay = this.OperatorPresenceDelay;

            for (int i = 0; i < DigitalInputsCurrentStatus.Length; i++)
            {
                rslt.DigitalInputsCurrentStatus[i] = (DigitalInputCurrentStatus)this.DigitalInputsCurrentStatus[i].Clone();
            }

            for (int i = 0; i < AlarmsCurrentStatus.Length; i++)
            {
                rslt.AlarmsCurrentStatus[i] = (AlarmCurrentStatus)this.AlarmsCurrentStatus[i].Clone();
            }

            for (int i = 0; i < FaultsCurrentStatus.Length; i++)
            {
                rslt.FaultsCurrentStatus[i] = (FaultCurrentStatus)this.FaultsCurrentStatus[i].Clone();
            }

            rslt.PuMeanCurrent = this.PuMeanCurrent;
            rslt.PuMinCurrent = this.PuMinCurrent;
            rslt.PuMaxCurrent = this.PuMaxCurrent;
            rslt.PdMeanCurrent = this.PdMeanCurrent;
            rslt.PdMinCurrent = this.PdMinCurrent;
            rslt.PdMaxCurrent = this.PdMaxCurrent;
            rslt.CommunicationError = this.CommunicationError;

            return rslt;
        }
    }

    public class PressionInput : ICloneable
    {
        public string PressureInputLabel;
        public ushort Hysteresis;
        public ThresholdAlarm High = new ThresholdAlarm();
        public ThresholdAlarm Low = new ThresholdAlarm();

        public object Clone()
        {
            PressionInput rslt = new PressionInput();
            rslt.PressureInputLabel = this.PressureInputLabel;
            rslt.Hysteresis = this.Hysteresis;
            rslt.High = (ThresholdAlarm)this.High.Clone();
            rslt.Low = (ThresholdAlarm)this.Low.Clone();
            return rslt;
        }
    }

    public class ThresholdAlarm : DigitalInputAlarm
    {
        public string PressureInputAlarmLabel;
        public ushort Threshold;

        public override object Clone()
        {
            ThresholdAlarm rslt = new ThresholdAlarm();
            rslt.PressureInputAlarmLabel = this.PressureInputAlarmLabel;
            rslt.Threshold = this.Threshold;
            rslt.Inhibit = base.Inhibit;
            rslt.Delay = base.Delay;
            return rslt;
        }
    }

    public class DigitalInput : ICloneable
    {
        public string NormalStatusLabel;
        public string FaultStatusLabel;
        //public bool ContactType
        public DigitalInputAlarm Alarm = new DigitalInputAlarm();

        public virtual object Clone()
        {
            DigitalInput rslt = new DigitalInput();
            rslt.NormalStatusLabel = this.NormalStatusLabel;
            rslt.FaultStatusLabel = this.FaultStatusLabel;
            rslt.Alarm = (DigitalInputAlarm)this.Alarm.Clone();
            return rslt;
        }
    }

    public class DigitalInputAlarm : ICloneable
    {
        public bool Inhibit;
        public ushort Delay;

        public virtual object Clone()
        {
            DigitalInputAlarm rslt = new DigitalInputAlarm();
            rslt.Inhibit = this.Inhibit;
            rslt.Delay = this.Delay;
            return rslt;
        }
    }

    //public class OperatorPresenceAlarm : DigitalInputAlarm
    //{
    //    public override object Clone()
    //    {
    //        OperatorPresenceAlarm rslt = new OperatorPresenceAlarm();
    //        rslt.Inhibit = this.Inhibit;
    //        rslt.Delay = this.Delay;
    //        return rslt;
    //    }
    //}

    public class AlarmCurrentStatus : ICloneable
    {
        public bool alarmActive = false;
        public DateTime lastChangeTimestamp = DateTime.MinValue;
        public GdfAlarmType alarmType = GdfAlarmType.Undefined;

        public virtual object Clone()
        {
            AlarmCurrentStatus acs = new AlarmCurrentStatus();
            acs.alarmActive = this.alarmActive;
            acs.lastChangeTimestamp = this.lastChangeTimestamp;
            acs.alarmType = this.alarmType;
            return acs;
        }
    }


    //La mappatura dello stato degli ingressi digitali è stato fatto in modo tale che quando l'ingresso digitale è 
    //in stato normale viene restituito "true". Un ingresso digitale è in stato normale quando il suo stato fisico (aperto/chiuso)
    //coincide con lo stato di normale utilizzo (Normalmente aperto o normalmente chiuso). 
    //Nel registro 75 ci sono i bit che indicano lo stato attuale dell'ingresso digitale mentre nel registro 230 viene indicato lo 
    //stato che deve essere considerato come FAULT.

    /*
    |   stato  attuale  |  stato di fault |  stato logico  |  tag ETAEIN  |
    |-------------------|-----------------|----------------|--------------| 
    |         A         |        C        |     NORMALE    |      1       |
    |         A         |        A        |      FAULT     |      0       | 
    |         C         |        C        |      FAULT     |      0       |
    |         C         |        A        |     NORMALE    |      1       |
    */


    //Quello che conta veramente sono i valori dei bit nei registri 75 e 230.

    /*
    |   stato  attuale  |  stato di FAULT |  stato logico  |  tag ETAEIN  |
    |   registro 75     |  registro 230   |                |              |
    |-------------------|-----------------|----------------|--------------| 
    |         0         |        1        |     NORMALE    |      1       |
    |         0         |        0        |      FAULT     |      0       | 
    |         1         |        1        |      FAULT     |      0       |
    |         1         |        0        |     NORMALE    |      1       |
    */

    public class DigitalInputCurrentStatus : ICloneable
    {
        private bool? currentStatus;
        private bool? faultStatus;
        private bool? isInFault;

        public bool? CurrentStatus
        {
            //private get { return currentStatus; }
            set 
            { 
                currentStatus = value;
                updateIsInFault();
            }
        }

        public bool? FaultStatus
        {
            //private get { return faultStatus; }
            set
            {
                faultStatus = value;
                updateIsInFault();
            }
        }

        public bool? isInNormalStatus()
        {
            return !isInFault;
        }

        public bool? isInFaultStatus()
        {
            return isInFault;
        }

        private void updateIsInFault()
        {
            if ((currentStatus != null) && (faultStatus != null))
            {
                isInFault = currentStatus == faultStatus;
            }
        }

        public DigitalInputCurrentStatus()
        {
            reset();
        }

        public void reset()
        {
            currentStatus = null;
            faultStatus = null;
            isInFault = null;
        }

        public virtual object Clone()
        {
            DigitalInputCurrentStatus dics = new DigitalInputCurrentStatus();
            dics.currentStatus = this.currentStatus;
            dics.faultStatus = this.faultStatus;
            dics.isInFault = this.isInFault;
            return dics;
        }
    }

    public class FaultCurrentStatus : ICloneable
    {
        public bool faultActive = false;
        public GdfFaultType faultType = GdfFaultType.Undefined;

        public virtual object Clone()
        {
            FaultCurrentStatus acs = new FaultCurrentStatus();
            acs.faultActive = this.faultActive;
            acs.faultType = this.faultType;
            return acs;
        }
    }

    public enum CallReasonValues : ushort
    {
        PeriodicCallRequested = 0,
        ExceptionalCallRequested = 1,
        Restart = 2,
        ParametersWriting = 3,
        OperatorPresentStart = 4,
        OperatorPresentEnd = 5,
        AlarmsCall = 6,
    }

    public enum DriverType : ushort
    {
        CommunicationNominal = 0x0010,
        CommunicationBackup = 0x0020,
        AlarmNominal = 0x0030,
        AlarmBackup = 0x0040,
        Invalid = 0x00F0
    }

    public enum GdfAlarmType : ushort
    {
        //Deve rispecchiere il numero di bit 
        //corrispondente all'allarme nella documentazione

        Undefined = 0x0000,
        Din1Alarm = 0x0001,
        Din2Alarm = 0x0002,
        Din3Alarm = 0x0004,
        Din4Alarm = 0x0008,
        Din5Alarm = 0x0010,
        Din6Alarm = 0x0020,
        Din7Alarm = 0x0040,
        Din8Alarm = 0x0080,
        PuHigh = 0x0100,
        PuLow = 0x0200,
        PdHigh = 0x0400,
        PdLow = 0x0800,
        OperatorDelay = 0x1000,
        OperatorPresence = 0x2000,
    }

    public enum GdfFaultType : ushort
    {
        //Deve rispecchiere il numero di bit 
        //corrispondente all'allarme nella documentazione

        Undefined = 0x0000,
        ExternalPowerSupplyMissing = 0x0001,
        InternalFault = 0x0002,
        PuFault = 0x0004,
        PdFault = 0x0008,
        RemoteCommPrimaryFault = 0x0010,
        RemoteCommSecondaryFault = 0x0020,
    }
}
