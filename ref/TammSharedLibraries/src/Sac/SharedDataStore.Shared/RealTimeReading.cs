using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [DataContract]
    [KnownType(typeof(FIO2_RealTimeReading))]
    [KnownType(typeof(FIO1_RealTimeReading))]
    [KnownType(typeof(FIO2_RealTimeReading))]
    [KnownType(typeof(RealTimeReading))]
    public abstract class RealTimeReading
    {
        [DataMember]
        public DateTime LastReadTimeStamp;
        [DataMember]
        public List<MeterEvent> LastEvents = new List<MeterEvent>();

        public abstract RealTimeReading DetachedCopy();
        public abstract void UpdateWith(RealTimeReading sourceRtd);
    }

    [DataContract]
    [KnownType(typeof(FIO_RealTimeParameter))]
    [KnownType(typeof(RealTimeParameter))]
    public abstract class RealTimeParameter
    {
        public abstract RealTimeParameter DeepCopy();
    }

    /// <summary>
    /// Introduce grandezze specifiche del FIOECU <-----------------------------------------------------------------------------------------------
    /// </summary>
    [DataContract]
    public class FIO1_RealTimeReading : RealTimeReading
    {
        public class ECUSpecificReadings
        {
            public float? Pd;
            public float? Pu;
            public float? Opening;
            public ushort? DiagECU;
            public ushort? LIM_status;
            public float? Qb;
            public ushort? DigitalInputs;
            public float? P_SetPoint;
            public ushort? StatusECU;
            public ushort[] RecAllAiStatus;
            public ushort? CntUp;
            public ushort? CntDown;
            public float? CntCom;

            public ECUSpecificReadings DeepCopy()
            {
                ECUSpecificReadings copia = new ECUSpecificReadings();
                copia.Pd = this.Pd;
                copia.Pu = this.Pu;
                copia.Opening = this.Opening;
                copia.DiagECU = this.DiagECU;
                copia.LIM_status = this.LIM_status;
                copia.Qb = this.Qb;
                copia.DigitalInputs = this.DigitalInputs;
                copia.P_SetPoint = this.P_SetPoint;
                copia.StatusECU = this.StatusECU;

                if (copia.RecAllAiStatus == null)
                {
                    copia.RecAllAiStatus = new ushort[this.RecAllAiStatus.Length];
                }
                for (int i = 0; i < this.RecAllAiStatus.Length; i++)
                {
                    copia.RecAllAiStatus[i] = this.RecAllAiStatus[i];
                }
                copia.CntUp = this.CntUp;
                copia.CntDown = this.CntDown;
                copia.CntCom = this.CntCom;
                return copia;
            }

            public void UpdateWith(ECUSpecificReadings sourceEcu)
            {
                //Alcune grandezze devono essere comunque rinfrescate ad ogni lettura. Sono quelle che nella 
                //pagina web andranno aformare i grafici: Pu, Pd Qb, Displacement
                //Le altre devono essere copiate solo se sono diverse da null.

                //if(sourceEcu.Pd != null)
                this.Pd = sourceEcu.Pd;

                //if (sourceEcu.Pu != null)
                this.Pu = sourceEcu.Pu;

                //if (sourceEcu.Opening != null)
                this.Opening = sourceEcu.Opening;

                if (sourceEcu.DiagECU != null)
                    this.DiagECU = sourceEcu.DiagECU;

                if (sourceEcu.LIM_status != null)
                    this.LIM_status = sourceEcu.LIM_status;

                //if (sourceEcu.Qb != null)
                this.Qb = sourceEcu.Qb;

                if (sourceEcu.DigitalInputs != null)
                    this.DigitalInputs = sourceEcu.DigitalInputs;

                if (sourceEcu.P_SetPoint != null)
                    this.P_SetPoint = sourceEcu.P_SetPoint;

                if (sourceEcu.StatusECU != null)
                    this.StatusECU = sourceEcu.StatusECU;

                if (sourceEcu.CntUp != null)
                    this.CntUp = sourceEcu.CntUp;

                if (sourceEcu.CntDown != null)
                    this.CntDown = sourceEcu.CntDown;

                if (sourceEcu.CntCom != null)
                    this.CntCom = sourceEcu.CntCom;

                //Qui faccio una copia dell'array.
                if (sourceEcu.RecAllAiStatus != null)
                {
                    if (this.RecAllAiStatus == null)
                    {
                        this.RecAllAiStatus = new ushort[sourceEcu.RecAllAiStatus.Length];
                    }
                    for (int i = 0; i < sourceEcu.RecAllAiStatus.Length; i++)
                    {
                        this.RecAllAiStatus[i] = sourceEcu.RecAllAiStatus[i];
                    }
                }
            }
        }

        public class PeCDSpecificReadings
        {
            public ushort? usGSMSignalStrength;
            public uint? uiStatusPeCD;
            public uint? uiOreAutonomiaBatterie;

            public PeCDSpecificReadings DeepCopy()
            {
                PeCDSpecificReadings copia = new PeCDSpecificReadings();
                copia.usGSMSignalStrength = this.usGSMSignalStrength;
                copia.uiStatusPeCD = this.uiStatusPeCD;
                copia.uiOreAutonomiaBatterie = this.uiOreAutonomiaBatterie;
                return copia;
            }

            public void UpdateWith(PeCDSpecificReadings sourcePeCD)
            {
                if (sourcePeCD.usGSMSignalStrength != null)
                    this.usGSMSignalStrength = sourcePeCD.usGSMSignalStrength;

                if (sourcePeCD.uiStatusPeCD != null)
                    this.uiStatusPeCD = sourcePeCD.uiStatusPeCD;

                if (sourcePeCD.uiOreAutonomiaBatterie != null)
                    this.uiOreAutonomiaBatterie = sourcePeCD.uiOreAutonomiaBatterie;
            }
        }

        public FIO1_RealTimeReading() //Senza questo costruttore il servizio non viene esposto
        {
            PeCD = new PeCDSpecificReadings();
            ECUn = new ECUSpecificReadings[1];
        }
        public FIO1_RealTimeReading(int nECU)
        {
            PeCD = new PeCDSpecificReadings();
            ECUn = new ECUSpecificReadings[nECU];
            for (int i = 0; i < nECU; i++)
            {
                ECUn[i] = new ECUSpecificReadings();
                ECUn[i].RecAllAiStatus = null;
            }
        }

        //public override RealTimeReading DetachedCopy()
        //{
        //    FIO1_RealTimeReading copia = new FIO1_RealTimeReading(ECUn.Length);
        //    copia.LastReadTimeStamp = this.LastReadTimeStamp;
        //    //copia.LastEvents = new List<MeterEvent>(this.LastEvents);                       //Copia shallow
        //    //copia.LastEvents = this.LastEvents.Select(me => new MeterEvent(me)).ToList();   //Copia deep
        //    copia.LastEvents = this.LastEvents;
        //    this.LastEvents = new List<MeterEvent>();                                         //Detach degli elementi
        //    //PeCD ed ECU are structs, which are a value types, so everything is a clone by default.
        //    copia.PeCD = PeCD;
        //    for (int i = 0; i < ECUn.Length; i++)
        //    {
        //        copia.ECUn[i] = ECUn[i];
        //        if (ECUn[i].RecAllAiStatus != null)
        //            copia.ECUn[i].RecAllAiStatus = (ushort[])ECUn[i].RecAllAiStatus.Clone();   //L'array non viene clonato per default quindi procedo manualmente con la shallow copy (tanto sono ushort)
        //        else
        //            copia.ECUn[i].RecAllAiStatus = null;
        //    }
        //    return copia;
        //}

        public override RealTimeReading DetachedCopy()
        {
            FIO1_RealTimeReading copia = new FIO1_RealTimeReading(ECUn.Length);

            copia.LastReadTimeStamp = this.LastReadTimeStamp;

            //copia.LastEvents = new List<MeterEvent>();
            //foreach (MeterEvent me in this.LastEvents)
            //{
            //    copia.LastEvents.Add(new MeterEvent(me));
            //}

            //Lo so, qui ci vorrebbe la copia della lista evento per evento.
            //Però, nel nostro caso quello che conta è la struttura di destinazione
            copia.LastEvents = this.LastEvents;
            this.LastEvents = new List<MeterEvent>();

            copia.PeCD = this.PeCD.DeepCopy();

            for (int i = 0; i < ECUn.Length; i++)
            {
                copia.ECUn[i] = this.ECUn[i].DeepCopy();
            }
            return copia;
        }

        public override void UpdateWith(RealTimeReading sourceRtd)
        {
            if (sourceRtd.GetType() == typeof(FIO1_RealTimeReading))
            {
                FIO1_RealTimeReading sourceFio1Rtd = (FIO1_RealTimeReading)sourceRtd;

                //Questo devo aggiornarlo sempre.
                this.LastReadTimeStamp = sourceFio1Rtd.LastReadTimeStamp;

                //Eventi
                //Aggiungo i vecchi eventi a quelli nuovi per mantenere l'ordine
                sourceFio1Rtd.LastEvents.AddRange(this.LastEvents);

                //Copio tutti gli eventi nella lista aggiornata
                this.LastEvents = new List<MeterEvent>(sourceFio1Rtd.LastEvents);

                //Svuoto la lista della struttura di origine
                sourceFio1Rtd.LastEvents.Clear();


                //Chiamo la update sul PeCD
                this.PeCD.UpdateWith(sourceFio1Rtd.PeCD);

                //Chiamo la update sugli ECUn
                //Suppongo che gli array siano della stessa dimensione. Da verificare.
                for (int i = 0; i < this.ECUn.Length; i++)
                {
                    this.ECUn[i].UpdateWith(sourceFio1Rtd.ECUn[i]);
                }
            }
        }

        [DataMember]
        public PeCDSpecificReadings PeCD;
        [DataMember]
        public ECUSpecificReadings[] ECUn;
    }

    /// <summary>
    /// Introduce grandezze specifiche del FIOECU <-----------------------------------------------------------------------------------------------
    /// </summary>
    [DataContract]
    public class FIO_RealTimeParameter : RealTimeParameter
    {
        public class ECUParameters
        {
            //Simone: perchè non inserire direttamente un oggetto di classe FIOECUConf?
            public FIOECUConf.ParCommons ParameterCommons;
            public FIOECUConf.ParModulationStyle ParameterModulationStyle;
            public FIOECUConf.ParFlowMeasure ParameterFlowMeasure;
            public FIOECUConf.ParRemote ParameterRemote;

            public FIOECUConf.ParCompensation ParameterCompensation;
            public FIOECUConf.ParFlowLimitation ParameterFlowLimitation;
            public FIOECUConf.ParRemoteShtdwn ParameterRemoteShtdwn;
            public FIOECUConf.ParAnalogThreshold ParameterAnalogThreshold;

            public FIOECUConf.ParProfile ParameterProfile7x7;

            public UInt32? FIO_mode;
            //public ECUParameters()
            //{
            //    ParameterCommons = new FIOECUConf.ParCommons();
            //    ParameterModulationStyle = new FIOECUConf.ParModulationStyle();
            //    ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
            //    ParameterRemote = new FIOECUConf.ParRemote();
            //    ParameterCompensation = new FIOECUConf.ParCompensation();
            //    ParameterFlowLimitation = new FIOECUConf.ParFlowLimitation();
            //    ParameterRemoteShtdwn = new FIOECUConf.ParRemoteShtdwn();
            //    ParameterAnalogThreshold = new FIOECUConf.ParAnalogThreshold();
            //}
        }
        public class PeCDParameters
        {
            public FIOECUConf.ParPatrol ParameterPatrol;
            public FIOECUConf.ParRifTel ParameterRifTel;
        }

        public FIO_RealTimeParameter() //Senza questo costruttore il servizio non viene esposto
        {
        }
        public FIO_RealTimeParameter(int nECU)
        {
            ECUParn = new ECUParameters[nECU];
            for (int i = 0; i < nECU; i++)
            {
                ECUParn[i] = new ECUParameters();
            }
            PeCDParn = new PeCDParameters();
        }

        public override RealTimeParameter DeepCopy()  //viene invocata al momento di 'staccare' una copia per poi spedirla con calma al richiedente (nella Refresh)
        {
            FIO_RealTimeParameter copia = new FIO_RealTimeParameter(ECUParn.Length);
            for (int i = 0; i < ECUParn.Length; i++)
            {
                copia.ECUParn[i].ParameterCommons = (this.ECUParn[i].ParameterCommons == null) ? null : new FIOECUConf.ParCommons(this.ECUParn[i].ParameterCommons);
                copia.ECUParn[i].ParameterModulationStyle = (this.ECUParn[i].ParameterModulationStyle == null) ? null : new FIOECUConf.ParModulationStyle(this.ECUParn[i].ParameterModulationStyle);
                copia.ECUParn[i].ParameterFlowMeasure = (this.ECUParn[i].ParameterFlowMeasure == null) ? null : new FIOECUConf.ParFlowMeasure(this.ECUParn[i].ParameterFlowMeasure);
                copia.ECUParn[i].ParameterRemoteShtdwn = (this.ECUParn[i].ParameterRemoteShtdwn == null) ? null : new FIOECUConf.ParRemoteShtdwn(this.ECUParn[i].ParameterRemoteShtdwn);
                copia.ECUParn[i].ParameterRemote = (this.ECUParn[i].ParameterRemote == null) ? null : new FIOECUConf.ParRemote(this.ECUParn[i].ParameterRemote);
                copia.ECUParn[i].ParameterCompensation = (this.ECUParn[i].ParameterCompensation == null) ? null : new FIOECUConf.ParCompensation(this.ECUParn[i].ParameterCompensation);
                copia.ECUParn[i].ParameterFlowLimitation = (this.ECUParn[i].ParameterFlowLimitation == null) ? null : new FIOECUConf.ParFlowLimitation(this.ECUParn[i].ParameterFlowLimitation);
                copia.ECUParn[i].ParameterAnalogThreshold = (this.ECUParn[i].ParameterAnalogThreshold == null) ? null : new FIOECUConf.ParAnalogThreshold(this.ECUParn[i].ParameterAnalogThreshold);
                copia.ECUParn[i].ParameterProfile7x7 = (this.ECUParn[i].ParameterProfile7x7 == null) ? null : new FIOECUConf.ParProfile(this.ECUParn[i].ParameterProfile7x7);
                copia.ECUParn[i].FIO_mode = this.ECUParn[i].FIO_mode;
            }
            copia.PeCDParn = new PeCDParameters();
            copia.PeCDParn.ParameterPatrol = (this.PeCDParn.ParameterPatrol == null) ? null : new FIOECUConf.ParPatrol(this.PeCDParn.ParameterPatrol);
            copia.PeCDParn.ParameterRifTel = (this.PeCDParn.ParameterRifTel == null) ? null : new FIOECUConf.ParRifTel(this.PeCDParn.ParameterRifTel);
            return copia;
        }

        [DataMember]
        public ECUParameters[] ECUParn;
        [DataMember]
        public PeCDParameters PeCDParn;
    }

    /// <summary>
    /// Introduce grandezze specifiche del FIO2 <-------------------------------------------------------------------------------------------------
    /// </summary>
    [DataContract]
    public class FIO2_RealTimeReading : RealTimeReading
    {
        public class AnalogAlarmThresholds
        {


            public FIOECUConf.TipoGrandezza Grandezza;
            public bool FaultHigh;
            public bool HighHigh;
            public bool High;
            public bool Low;
            public bool LowLow;
            public bool FaultLow;
            public bool MaxExcursion;
            public bool Alarmed { get { return FaultHigh || HighHigh || High || Low || LowLow || FaultLow || MaxExcursion; } }
            public string ActiveAlarm
            {
                get
                {
                    if (MaxExcursion)
                        return "MaxExcursion";
                    if (FaultHigh)
                        return "Fault High";
                    if (HighHigh)
                        return "High High";
                    if (High)
                        return "High";
                    if (FaultLow)
                        return "Fault Low";
                    if (LowLow)
                        return "Low Low";
                    if (Low)
                        return "Low";
                    return "";
                }
            }
            public override string ToString()
            {
                return (MaxExcursion ? "+" : "-") +
                    (FaultHigh ? "+" : "-") +
                    (HighHigh ? "+" : "-") +
                    (High ? "+" : "-") +
                    (Low ? "+" : "-") +
                    (LowLow ? "+" : "-") +
                    (FaultLow ? "+" : "-");
            }
            public AnalogAlarmThresholds()
            {
                this.FaultHigh = this.HighHigh = this.High = this.Low = this.LowLow = this.FaultLow = this.MaxExcursion = false;
                //PhysicalQuantity = string.Empty;
                Grandezza = FIOECUConf.TipoGrandezza.NULL;
            }
            public AnalogAlarmThresholds(FIOECUConf.TipoGrandezza Grandezza, UInt16 usStatus)
            {
                this.Grandezza = Grandezza;
                this.FaultLow = ((usStatus & 0x01) != 0);
                this.LowLow = ((usStatus & 0x02) != 0);
                this.Low = ((usStatus & 0x04) != 0);
                this.High = ((usStatus & 0x08) != 0);
                this.HighHigh = ((usStatus & 0x10) != 0);
                this.FaultHigh = ((usStatus & 0x20) != 0);
                this.MaxExcursion = ((usStatus & 0x40) != 0);
            }
            public AnalogAlarmThresholds(AnalogAlarmThresholds copy)
            {
                this.Grandezza = copy.Grandezza;
                this.FaultLow = copy.FaultLow;
                this.LowLow = copy.LowLow;
                this.Low = copy.Low;
                this.High = copy.High;
                this.HighHigh = copy.HighHigh;
                this.FaultHigh = copy.FaultHigh;
                this.MaxExcursion = copy.MaxExcursion;
            }
        }

        public enum ModulationStyle
        {
            No = 0,
            Remote,
            Profiling,
            Compensation
        }
        public enum ModulationStatus
        {
            Idle = 0,
            Run,
            Complete,
            Timeout
        }
        public enum LimitationStatus
        {
            Disabled = 0,
            Enabled,
            Active,
            Return
        }
        public enum DisconnectStatus
        {
            Disabled = 0,
            Enabled = 1,
            FeedbackAwaited = 2,
            Active = 3
        }
        public class FIO2SpecificReadings
        {
            //Comuni
            public UInt32? Diagnostic;
            public bool? MaintenanceStatus;
            public float? P_SetPoint;
            public ModulationStatus? CurrentModulationStatus;
            public LimitationStatus? CurrentLimitationStatus;
            public bool? EmergencyStatus;
            //            public ModulationStyle? CurrentModulationStyle;
            public bool? BackPressureStatus;
            public DisconnectStatus? CurrentDisconnectionStatus;
            //            public ushort[] RecAllAiStatus;
            public AnalogAlarmThresholds[] AnalogAlarmsThresholds;
            public bool[] DigitalInputStatus;
            public bool[] DigitalInputAlarm;
            //public float? CntCom;
            public ushort? usGSMSignalStrength;
            public uint? uiOreAutonomiaBatterie;
            public float? Pd;
            public ValidityCheck? PdCheck;
            public float? Temperature;
            public float? Ptank;
            public float? Patm;
            //Linea 1
            public float? Pu1;
            public ValidityCheck? Pu1Check;
            public float? Opening1;
            public float? Qb1;
            public ushort? CntUp1;
            public ushort? CntDown1;
            //Linea 2
            public float? Pu2;
            public ValidityCheck? Pu2Check;
            public float? Opening2;
            public float? Qb2;
            public ushort? CntUp2;
            public ushort? CntDown2;

            public FIO2SpecificReadings DeepCopy()
            {
                FIO2SpecificReadings copia = new FIO2SpecificReadings();
                copia.Diagnostic = this.Diagnostic;
                copia.MaintenanceStatus = this.MaintenanceStatus;
                copia.P_SetPoint = this.P_SetPoint;
                copia.CurrentModulationStatus = this.CurrentModulationStatus;
                copia.CurrentLimitationStatus = this.CurrentLimitationStatus;
                copia.EmergencyStatus = this.EmergencyStatus;
                copia.BackPressureStatus = this.BackPressureStatus;
                copia.CurrentDisconnectionStatus = this.CurrentDisconnectionStatus;

                if (copia.AnalogAlarmsThresholds == null)
                {
                    copia.AnalogAlarmsThresholds = new AnalogAlarmThresholds[this.AnalogAlarmsThresholds.Length];
                }
                for (int i = 0; i < this.AnalogAlarmsThresholds.Length; i++)
                {
                    copia.AnalogAlarmsThresholds[i] = new AnalogAlarmThresholds(this.AnalogAlarmsThresholds[i]);
                }

                if (copia.DigitalInputStatus == null)
                {
                    copia.DigitalInputStatus = new bool[this.DigitalInputStatus.Length];
                }
                for (int i = 0; i < this.DigitalInputStatus.Length; i++)
                {
                    copia.DigitalInputStatus[i] = this.DigitalInputStatus[i];
                }

                if (copia.DigitalInputAlarm == null)
                {
                    copia.DigitalInputAlarm = new bool[this.DigitalInputAlarm.Length];
                }
                for (int i = 0; i < this.DigitalInputAlarm.Length; i++)
                {
                    copia.DigitalInputAlarm[i] = this.DigitalInputAlarm[i];
                }

                copia.usGSMSignalStrength = this.usGSMSignalStrength;
                copia.uiOreAutonomiaBatterie = this.uiOreAutonomiaBatterie;
                copia.Pd = this.Pd;
                copia.Temperature = this.Temperature;
                copia.Ptank = this.Ptank;
                copia.Patm = this.Patm;
                copia.Pu1 = this.Pu1;
                copia.Opening1 = this.Opening1;
                copia.Qb1 = this.Qb1;
                copia.CntUp1 = this.CntUp1;
                copia.CntDown1 = this.CntDown1;
                copia.Pu2 = this.Pu2;
                copia.Opening2 = this.Opening2;
                copia.Qb2 = this.Qb2;
                copia.CntUp2 = this.CntUp2;
                copia.CntDown2 = this.CntDown2;
                return copia;
            }

            public void UpdateWith(FIO2SpecificReadings sourceFio2)
            {
                //Alcune grandezze devono essere comunque rinfrescate ad ogni lettura. Sono quelle che nella 
                //pagina web andranno aformare i grafici: Pu1, Pu2 Pd Qb1, Qb2, Displacement1, displacement2
                //Le altre devono essere copiate solo se sono diverse da null.

                if (sourceFio2.Diagnostic != null)
                    this.Diagnostic = sourceFio2.Diagnostic;

                if (sourceFio2.MaintenanceStatus != null)
                    this.MaintenanceStatus = sourceFio2.MaintenanceStatus;

                if (sourceFio2.P_SetPoint != null)
                    this.P_SetPoint = sourceFio2.P_SetPoint;

                if (sourceFio2.CurrentModulationStatus != null)
                    this.CurrentModulationStatus = sourceFio2.CurrentModulationStatus;

                if (sourceFio2.CurrentLimitationStatus != null)
                    this.CurrentLimitationStatus = sourceFio2.CurrentLimitationStatus;

                if (sourceFio2.EmergencyStatus != null)
                    this.EmergencyStatus = sourceFio2.EmergencyStatus;

                if (sourceFio2.BackPressureStatus != null)
                    this.BackPressureStatus = sourceFio2.BackPressureStatus;

                if (sourceFio2.usGSMSignalStrength != null)
                    this.usGSMSignalStrength = sourceFio2.usGSMSignalStrength;

                if (sourceFio2.uiOreAutonomiaBatterie != null)
                    this.uiOreAutonomiaBatterie = sourceFio2.uiOreAutonomiaBatterie;

                //if (sourceFio2.Pd != null)
                this.Pd = sourceFio2.Pd;

                if (sourceFio2.Temperature != null)
                    this.Temperature = sourceFio2.Temperature;

                if (sourceFio2.Ptank != null)
                    this.Ptank = sourceFio2.Ptank;

                if (sourceFio2.Patm != null)
                    this.Patm = sourceFio2.Patm;

                //if (sourceFio2.Pu1 != null)
                this.Pu1 = sourceFio2.Pu1;

                //if (sourceFio2.Opening1 != null)
                this.Opening1 = sourceFio2.Opening1;

                //if (sourceFio2.Qb1 != null)
                this.Qb1 = sourceFio2.Qb1;

                if (sourceFio2.CntUp1 != null)
                    this.CntUp1 = sourceFio2.CntUp1;

                if (sourceFio2.CntDown1 != null)
                    this.CntDown1 = sourceFio2.CntDown1;

                //if (sourceFio2.Pu2 != null)
                this.Pu2 = sourceFio2.Pu2;

                //if (sourceFio2.Opening2 != null)
                this.Opening2 = sourceFio2.Opening2;

                //if (sourceFio2.Qb2 != null)
                this.Qb2 = sourceFio2.Qb2;

                if (sourceFio2.CntUp2 != null)
                    this.CntUp2 = sourceFio2.CntUp2;

                if (sourceFio2.CntDown2 != null)
                    this.CntDown2 = sourceFio2.CntDown2;

                //Qui faccio una copia dell'array.
                if (sourceFio2.AnalogAlarmsThresholds != null)
                {
                    if (this.AnalogAlarmsThresholds == null)
                    {
                        this.AnalogAlarmsThresholds = new AnalogAlarmThresholds[sourceFio2.AnalogAlarmsThresholds.Length];
                    }
                    for (int i = 0; i < sourceFio2.AnalogAlarmsThresholds.Length; i++)
                    {
                        this.AnalogAlarmsThresholds[i] = new AnalogAlarmThresholds(sourceFio2.AnalogAlarmsThresholds[i]);
                    }
                }

                //Qui faccio una copia dell'array.
                if (sourceFio2.DigitalInputStatus != null)
                {
                    if (this.DigitalInputStatus == null)
                    {
                        this.DigitalInputStatus = new bool[sourceFio2.DigitalInputStatus.Length];
                    }
                    for (int i = 0; i < sourceFio2.DigitalInputStatus.Length; i++)
                    {
                        this.DigitalInputStatus[i] = sourceFio2.DigitalInputStatus[i];
                    }
                }

                //Qui faccio una copia dell'array.
                if (sourceFio2.DigitalInputAlarm != null)
                {
                    if (this.DigitalInputAlarm == null)
                    {
                        this.DigitalInputAlarm = new bool[sourceFio2.DigitalInputAlarm.Length];
                    }
                    for (int i = 0; i < sourceFio2.DigitalInputAlarm.Length; i++)
                    {
                        this.DigitalInputAlarm[i] = sourceFio2.DigitalInputAlarm[i];
                    }
                }
            }
        }

        public const int DIGITAL_INPUT_NUMBER = 8;

        [DataMember]
        public FIO2SpecificReadings Fio2;

        public FIO2_RealTimeReading() //Senza questo costruttore il servizio non viene esposto
        {
            Fio2 = new FIO2SpecificReadings();
            Fio2.AnalogAlarmsThresholds = new AnalogAlarmThresholds[6];
            Fio2.DigitalInputAlarm = new bool[DIGITAL_INPUT_NUMBER];
            Fio2.DigitalInputStatus = new bool[DIGITAL_INPUT_NUMBER];
        }

        //public override RealTimeReading DetachedCopy()
        //{
        //    FIO2_RealTimeReading copia = new FIO2_RealTimeReading();
        //    copia.LastReadTimeStamp = this.LastReadTimeStamp;
        //    copia.LastEvents = this.LastEvents;
        //    this.LastEvents = new List<MeterEvent>();                                         //Detach degli elementi

        //    copia.Fio2 = Fio2;
        //    copia.Fio2.AnalogAlarmsThresholds = new AnalogAlarmThresholds[this.Fio2.AnalogAlarmsThresholds.Length];
        //    for (int i = 0; i < this.Fio2.AnalogAlarmsThresholds.Length; i++)
        //    {
        //        copia.Fio2.AnalogAlarmsThresholds[i] = new AnalogAlarmThresholds(this.Fio2.AnalogAlarmsThresholds[i]);
        //    }
        //    copia.Fio2.DigitalInputAlarm = new bool[this.Fio2.DigitalInputAlarm.Length];
        //    for (int i = 0; i < this.Fio2.DigitalInputAlarm.Length; i++)
        //    {
        //        copia.Fio2.DigitalInputAlarm[i] = this.Fio2.DigitalInputAlarm[i];
        //    }
        //    copia.Fio2.DigitalInputStatus = new bool[this.Fio2.DigitalInputStatus.Length];
        //    for (int i = 0; i < this.Fio2.DigitalInputStatus.Length; i++)
        //    {
        //        copia.Fio2.DigitalInputStatus[i] = this.Fio2.DigitalInputStatus[i];
        //    }
        //    //if (Fio2.RecAllAiStatus != null)
        //    //    copia.Fio2.RecAllAiStatus = (ushort[])Fio2.RecAllAiStatus.Clone();   //L'array non viene clonato per default quindi procedo manualmente con la shallow copy (tanto sono ushort)
        //    //else
        //    //    copia.Fio2.RecAllAiStatus = null;            
        //    return copia;
        //}

        public override RealTimeReading DetachedCopy()
        {
            FIO2_RealTimeReading copia = new FIO2_RealTimeReading();
            copia.LastReadTimeStamp = this.LastReadTimeStamp;

            copia.LastEvents = this.LastEvents;
            this.LastEvents = new List<MeterEvent>();                                         //Detach degli elementi

            //copia.LastEvents = new List<MeterEvent>();
            //copia.LastEvents.AddRange(this.LastEvents);

            copia.Fio2 = Fio2.DeepCopy();
            return copia;
        }

        public override void UpdateWith(RealTimeReading sourceRtd)
        {
            if (sourceRtd.GetType() == typeof(FIO2_RealTimeReading))
            {
                FIO2_RealTimeReading sourceFio2Rtd = (FIO2_RealTimeReading)sourceRtd;

                //Questo devo aggiornarlo sempre.
                this.LastReadTimeStamp = sourceFio2Rtd.LastReadTimeStamp;


                //Eventi
                //Aggiungo i vecchi eventi a quelli nuovi per mantenere l'ordine
                sourceFio2Rtd.LastEvents.AddRange(this.LastEvents);

                //Copio tutti gli eventi nella lista aggiornata
                this.LastEvents = new List<MeterEvent>(sourceFio2Rtd.LastEvents);

                //Svuoto la lista della struttura di origine
                sourceFio2Rtd.LastEvents.Clear();


                this.Fio2.UpdateWith(sourceFio2Rtd.Fio2);
            }
        }
    }
}
