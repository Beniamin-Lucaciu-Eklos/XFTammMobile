using System;

namespace TammMobile.Comm.Ctr.Types
{
    //Questa classe è usata per memorizzare le informazioni nella Configurazione corrente della StrategyResult
    //Si basa sul presupposto che l'eventuale secondo modulo ECU non sia utilizato in maniera autonoma e che
    //quindi non abbia valori propri di configurazione
    //La classe FIOECU_RealTimeParameter è invece leggermente diversa perché presenta in effetti i due moduli ECU come unità distinte ed autonome
    //Una procedura di Mapping legherà le informazioni tra le due classi lasciando il secondomodilo ECU indefinito
    public class FIOECUConf : MeterConfiguration
    {
        public enum TipoGrandezza
        {
            NULL = 0,
            Pu1,
            Pu2,
            Pd,
            T,
            TotVm1,
            TotVb1,
            TotVme1,
            TotVm2,
            TotVb2,
            TotVme2,
            TotVm,
            TotVb,
            TotVme,
            Qm1,
            Qm2,
            Qm,
            Qb1,
            Qb2,
            Qb,
            Vm1,
            Vm2,
            Vm,
            Vb1,
            Vb2,
            Vb,
            Vme1,
            Vme2,
            Vme,
            Speed1,
            Speed2,
            Diag,
            Ptank,
            Displ1,
            Displ2,
            Patm,
            Tenv,
            //FIO1
            //Pd,   Questa è in comune con il FIO2
            Pu,
            TorD,
            Q1,
            Q2,
            Q3
        };

        public string DeviceComposition { get; set; }
        //public UInt16 OperativeStatus { get; set; }

        public ParCommons ParameterCommons;
        public ParCompensation ParameterCompensation;
        public ParRemote ParameterRemote;
        public ParFlowLimitation ParameterFlowLimitation;
        public ParFlowMeasure ParameterFlowMeasure;
        public ParRemoteShtdwn ParameterRemoteShtdwn;
        public ParModulationStyle ParameterModulationStyle;
        public ParAnalogThreshold[] ParameterAnalogThreshold = new ParAnalogThreshold[2];
        public UInt32? FIO_mode;

        public ParRifTel ParameterRifTel;
        public ParPatrol ParameterPatrols;
        public ParProfile ParameterProfile;

        #region Specifico GdF
        public ParGdF ParameterGdF;
        #endregion

        //Le varie classi sono dotate di un costruttore che, ricevuto un oggetto corrispondente in ingresso, lo duplica.
        //Risulterà utile per copiare i parametri nelle strutture della RealTime
        public class ParCommons
        {
            public ushort MOD_status;
            public ushort DurInc;
            public ushort DurDec;
            public ushort Trp;
            public ushort Tmax;

            public Single DeadBand;
            public Single InsensitivityBand;
            public Single PoutMax;
            public Single PoutMin;
            public Single Velocity;

            public ParCommons() { }
            public ParCommons(ParCommons src)
            {
                if (src == null)
                    return;
                this.MOD_status = src.MOD_status;
                this.DurInc = src.DurInc;
                this.DurDec = src.DurDec;
                this.Trp = src.Trp;
                this.Tmax = src.Tmax;
                this.DeadBand = src.DeadBand;
                this.InsensitivityBand = src.InsensitivityBand;
                this.PoutMax = src.PoutMax;
                this.PoutMin = src.PoutMin;
                this.Velocity = src.Velocity;
            }
        }
        public class ParCompensation
        {
            public Single Flow;
            public Single[] Pressure = new float[10];
            public ParCompensation() { }
            public ParCompensation(ParCompensation src)
            {
                if (src == null)
                    return;
                this.Flow = src.Flow;
                for (int i = 0; i < Pressure.Length; i++)
                    this.Pressure[i] = src.Pressure[i];
            }
        }
        public class ParRemote
        {
            public Single SetPoint;
            public ParRemote() { }
            public ParRemote(ParRemote src)
            {
                if (src == null)
                    return;
                this.SetPoint = src.SetPoint;
            }
        }
        public class ParFlowLimitation
        {
            public bool Enabled;
            public Single QLim;
            public Single DeadBand;
            public Single InsBand;
            public Single Pmin;
            public UInt32 TrqSecondi;
            public UInt32 TmaxQsecondi;
            public ParFlowLimitation() { }
            public ParFlowLimitation(ParFlowLimitation src)
            {
                if (src == null)
                    return;
                this.Enabled = src.Enabled;
                this.QLim = src.QLim;
                this.DeadBand = src.DeadBand;
                this.InsBand = src.InsBand;
                this.Pmin = src.Pmin;
                this.TrqSecondi = src.TrqSecondi;
                this.TmaxQsecondi = src.TmaxQsecondi;
            }
        }
        public class ParFlowMeasure
        {
            //Fio 1
            public Single RelDens;
            public ushort MIS_SetCmd;
            public ushort RegTypeId;
            //Fio 2
            public ushort Calculation1;
            public ushort Calculation2;
            public Single K0_1;
            public Single K0_2;
            public Single Kf_2;
            public ushort PresChannel2;
            public string TipoReg2;
            //comuni
            public Single Kf_1;
            public ushort PresChannel1;
            public string TipoReg1;
            public ParFlowMeasure() { }
            public ParFlowMeasure(ParFlowMeasure src)
            {
                if (src == null)
                    return;
                this.RelDens = src.RelDens;             //Fio1
                this.MIS_SetCmd = src.MIS_SetCmd;       //Fio1
                this.RegTypeId = src.RegTypeId;         //Fio1

                this.K0_1 = src.K0_1;                   //Fio2
                this.Kf_1 = src.Kf_1;
                this.PresChannel1 = src.PresChannel1;
                this.TipoReg1 = src.TipoReg1;

                this.K0_2 = src.K0_2;                   //Fio2
                this.Kf_2 = src.Kf_2;
                this.PresChannel2 = src.PresChannel2;
                this.TipoReg2 = src.TipoReg2;
            }
        }
        public class ParRemoteShtdwn
        {
            public ushort IPI_mod;
            public DateTime ProgrammedInstant;  //FIO2
            public float Ps_min;                //FIO2
            public float QLim_Eum;              //FIO2
            public ParRemoteShtdwn() { }
            public ParRemoteShtdwn(ParRemoteShtdwn src)
            {
                if (src == null)
                    return;
                this.IPI_mod = src.IPI_mod;
                this.ProgrammedInstant = src.ProgrammedInstant;
                this.Ps_min = src.Ps_min;
                this.QLim_Eum = src.QLim_Eum;
            }
        }
        public class ParAnalogThreshold
        {
            public struct AnalogThreshold
            {
                public Single Value;
                public bool EnabledEvent;
                public bool EnabledAlarm;
            }
            public struct REC_ALL_AI
            {
                //Fio2
                public AnalogThreshold Threshold_FLS;
                public AnalogThreshold Threshold_AA;
                public AnalogThreshold Threshold_A;
                public AnalogThreshold Threshold_B;
                public AnalogThreshold Threshold_BB;
                public AnalogThreshold Threshold_FLI;
                public AnalogThreshold Threshold_EXC;
                public FIOECUConf.TipoGrandezza Grandezza;

                //Fio1
                //public Single FLS_Threshold;
                //public Single AA_Threshold;
                //public Single A_Threshold;
                //public Single B_Threshold;
                //public Single BB_Threshold;
                //public Single FLI_Threshold;
                //public Single EXC_Threshold;
                //public ushort EventMask;
                //public ushort AlarmMask;
            }
            public REC_ALL_AI[] AnalogueAlarm;

            public bool EnableMaskEventSet(int i, UInt16 mask)
            {
                if (i < 0 || i >= AnalogueAlarm.Length)
                {
                    return false;
                }
                AnalogueAlarm[i].Threshold_FLI.EnabledEvent = ((mask & 0x01) != 0);
                AnalogueAlarm[i].Threshold_BB.EnabledEvent = ((mask & 0x02) != 0);
                AnalogueAlarm[i].Threshold_B.EnabledEvent = ((mask & 0x04) != 0);
                AnalogueAlarm[i].Threshold_A.EnabledEvent = ((mask & 0x08) != 0);
                AnalogueAlarm[i].Threshold_AA.EnabledEvent = ((mask & 0x10) != 0);
                AnalogueAlarm[i].Threshold_FLS.EnabledEvent = ((mask & 0x20) != 0);
                AnalogueAlarm[i].Threshold_EXC.EnabledEvent = ((mask & 0x40) != 0);
                return true;
            }
            public UInt16 EnableMaskEventGet(int i)
            {
                if (i < 0 || i >= AnalogueAlarm.Length)
                {
                    return 0;
                }
                UInt16 result = 0;
                if (AnalogueAlarm[i].Threshold_FLI.EnabledEvent)
                    result |= 0x01;
                if (AnalogueAlarm[i].Threshold_BB.EnabledEvent)
                    result |= 0x02;
                if (AnalogueAlarm[i].Threshold_B.EnabledEvent)
                    result |= 0x04;
                if (AnalogueAlarm[i].Threshold_A.EnabledEvent)
                    result |= 0x08;
                if (AnalogueAlarm[i].Threshold_AA.EnabledEvent)
                    result |= 0x10;
                if (AnalogueAlarm[i].Threshold_FLS.EnabledEvent)
                    result |= 0x20;
                if (AnalogueAlarm[i].Threshold_EXC.EnabledEvent)
                    result |= 0x40;
                return result;
            }

            public bool EnableMaskAlarmSet(int i, UInt16 mask)
            {
                if (i < 0 || i >= AnalogueAlarm.Length)
                {
                    return false;
                }
                AnalogueAlarm[i].Threshold_FLI.EnabledAlarm = ((mask & 0x01) != 0);
                AnalogueAlarm[i].Threshold_BB.EnabledAlarm = ((mask & 0x02) != 0);
                AnalogueAlarm[i].Threshold_B.EnabledAlarm = ((mask & 0x04) != 0);
                AnalogueAlarm[i].Threshold_A.EnabledAlarm = ((mask & 0x08) != 0);
                AnalogueAlarm[i].Threshold_AA.EnabledAlarm = ((mask & 0x10) != 0);
                AnalogueAlarm[i].Threshold_FLS.EnabledAlarm = ((mask & 0x20) != 0);
                AnalogueAlarm[i].Threshold_EXC.EnabledAlarm = ((mask & 0x40) != 0);
                return true;
            }

            public UInt16 EnableMaskAlarmGet(int i)
            {
                if (i < 0 || i >= AnalogueAlarm.Length)
                {
                    return 0;
                }
                UInt16 result = 0;
                if (AnalogueAlarm[i].Threshold_FLI.EnabledAlarm)
                    result |= 0x01;
                if (AnalogueAlarm[i].Threshold_BB.EnabledAlarm)
                    result |= 0x02;
                if (AnalogueAlarm[i].Threshold_B.EnabledAlarm)
                    result |= 0x04;
                if (AnalogueAlarm[i].Threshold_A.EnabledAlarm)
                    result |= 0x08;
                if (AnalogueAlarm[i].Threshold_AA.EnabledAlarm)
                    result |= 0x10;
                if (AnalogueAlarm[i].Threshold_FLS.EnabledAlarm)
                    result |= 0x20;
                if (AnalogueAlarm[i].Threshold_EXC.EnabledAlarm)
                    result |= 0x40;
                return result;
            }

            public ParAnalogThreshold()
            {
                AnalogueAlarm = new REC_ALL_AI[6];
                //Inizializzazione con i valori del FIO1
                AnalogueAlarm[0].Grandezza = TipoGrandezza.Pd;
                AnalogueAlarm[1].Grandezza = TipoGrandezza.Pu;
                AnalogueAlarm[2].Grandezza = TipoGrandezza.TorD;
                AnalogueAlarm[3].Grandezza = TipoGrandezza.Q1;
                AnalogueAlarm[4].Grandezza = TipoGrandezza.Q2;
                AnalogueAlarm[5].Grandezza = TipoGrandezza.Q3;
            }
            public ParAnalogThreshold(ParAnalogThreshold src)
                : this()
            {
                if (src == null)
                    return;
                for (int i = 0; i < 6; i++)
                {
                    this.AnalogueAlarm[i] = src.AnalogueAlarm[i];
                }
            }
            //public Single[] FLS_Threshold;
            //public Single[] AA_Threshold;
            //public Single[] A_Threshold;
            //public Single[] B_Threshold;
            //public Single[] BB_Threshold;
            //public Single[] FLI_Threshold;
            //public Single[] EXC_Threshold;
            //public ushort[] EventMask;
            //public ushort[] AlarmMask;
            //public ParAnalogThreshold()
            //{
            //    FLS_Threshold = new Single[6];
            //    AA_Threshold = new Single[6];
            //    A_Threshold = new Single[6];
            //    B_Threshold = new Single[6];
            //    BB_Threshold = new Single[6];
            //    FLI_Threshold = new Single[6];
            //    EXC_Threshold = new Single[6];

            //    EventMask = new ushort[6];
            //    AlarmMask = new ushort[6];
            //}
            //public ParAnalogThreshold(ParAnalogThreshold src)
            //    : this()
            //{
            //    if (src == null)
            //        return;
            //    for (int i = 0; i < 6; i++)
            //    {
            //        this.FLS_Threshold[i] = src.FLS_Threshold[i];
            //        this.AA_Threshold[i] = src.AA_Threshold[i];
            //        this.A_Threshold[i] = src.A_Threshold[i];
            //        this.B_Threshold[i] = src.B_Threshold[i];
            //        this.BB_Threshold[i] = src.BB_Threshold[i];
            //        this.FLI_Threshold[i] = src.FLI_Threshold[i];
            //        this.EXC_Threshold[i] = src.EXC_Threshold[i];
            //        this.EventMask[i] = src.EventMask[i];
            //        this.AlarmMask[i] = src.AlarmMask[i];
            //    }
            //}
        }

        public class ParRifTel
        {
            public string SacAddress { get; set; }
            public ParRifTel() { }
            public ParRifTel(ParRifTel src)
            {
                this.SacAddress = src.SacAddress;
            }
        }
        public class ParPatrol
        {
            public ushort Frequency;
            public ushort Number;
            public ushort MinutesInterval;
            public ushort Day, Hour, Minute;
            public ParPatrol() { }
            public ParPatrol(ParPatrol src)
            {
                this.Frequency = src.Frequency;
                this.Number = src.Number;
                this.MinutesInterval = src.MinutesInterval;
                this.Day = src.Day;
                this.Hour = src.Hour;
                this.Minute = src.Minute;
            }
        }

        public class ParModulationStyle
        {
            public ushort MOD_status;
            public ParModulationStyle() { }
            public ParModulationStyle(ParModulationStyle src)
            {
                if (src == null)
                    return;
                this.MOD_status = src.MOD_status;
            }
        }
        public class Profile
        {
            public Single RestPoint;
            public FasciaProfilo[] Fascia = new FasciaProfilo[7];
            public Profile() { }
            public Profile(Profile src)
            {
                this.RestPoint = src.RestPoint;
                for (int i = 0; i < Fascia.Length; i++)
                    this.Fascia[i] = src.Fascia[i];
            }

        }
        public class ParProfile
        {
            public Profile[] Profilo = new Profile[7];
            public ParProfile()
            {
                for (int i = 0; i < Profilo.Length; i++)
                    this.Profilo[i] = new Profile();
            }
            public ParProfile(ParProfile src)
            {
                for (int i = 0; i < Profilo.Length; i++)
                    this.Profilo[i] = new Profile(src.Profilo[i]);
            }
        }
        public struct FasciaProfilo //Meglio passare a class?
        {
            public int HourStart, HourEnd, MinuteStart, MinuteEnd;
            public Single SetPoint;
            public Single QLim;   //Introdotta nel FIO2
        }

        #region Specifico GdF
        //Implemento l'Interfaccia ICloneable invece dell'apposito costruttore per dublicare un oggetto per leggibilità
        //In realtà non viene usata perchè mai impiegata nel RealTime
        public class ParGdF : ICloneable
        {
            public string StationName;	        //(char[32])
            public string StationId;	        //(char[8])
            public string FWVer;	            //(char[4])
            public string LocalPassword;	    //(char[8])
            public string SMSDestinationNumber; //(char[32])
            public string StandardDriver;	    //(char[32])
            public string BackupDriver;	        //(char[32])
            public ushort StandardPort;
            public ushort BackupPort;
            public ushort MaxMTUSize;
            public ushort MinutesClockOffset;
            public ushort PressionMeasuresAcquisitionTime;
            public ushort PressionMeasuresRecordingTime;
            public ushort PressionStatisticsRecordingTime;
            public ushort PressionHistoryBeforeAlarm;
            public ushort PressionHistoryAfterAlarm;
            public PressionInputAlarm PuAlarm;
            public PressionInputAlarm PdAlarm;
            public ushort ToRAcquisitionTime;
            public DigitalAlarm[] ToR;

            public ParGdF()
            {
                PuAlarm = new PressionInputAlarm();
                PdAlarm = new PressionInputAlarm();
                ToR = new DigitalAlarm[8];
                for (int i = 0; i < ToR.Length; i++)
                {
                    ToR[i] = new DigitalAlarm();
                }
            }

            public object Clone()
            {
                ParGdF rslt = new ParGdF();
                rslt.StationId = this.StationId;
                rslt.FWVer = this.FWVer;
                rslt.LocalPassword = this.LocalPassword;
                rslt.StandardDriver = this.StandardDriver;
                rslt.BackupDriver = this.BackupDriver;
                rslt.StandardPort = this.StandardPort;
                rslt.BackupPort = this.BackupPort;
                rslt.MaxMTUSize = this.MaxMTUSize;
                rslt.MinutesClockOffset = this.MinutesClockOffset;
                rslt.PressionMeasuresAcquisitionTime = this.PressionMeasuresAcquisitionTime;
                rslt.PressionMeasuresRecordingTime = this.PressionMeasuresRecordingTime;
                rslt.PressionStatisticsRecordingTime = this.PressionStatisticsRecordingTime;
                rslt.PressionHistoryBeforeAlarm = this.PressionHistoryBeforeAlarm;
                rslt.PressionHistoryAfterAlarm = this.PressionHistoryAfterAlarm;
                rslt.PuAlarm = (PressionInputAlarm)this.PuAlarm.Clone();
                rslt.PdAlarm = (PressionInputAlarm)this.PdAlarm.Clone();
                rslt.ToRAcquisitionTime = this.ToRAcquisitionTime;
                rslt.ToR = new DigitalAlarm[this.ToR.Length];
                for (int i = 0; i < this.ToR.Length; i++)
                {
                    rslt.ToR[i] = (DigitalAlarm)this.ToR[i].Clone();
                }
                return rslt;
            }
        }
        public class PressionInputAlarm : ICloneable
        {
            public float Hysteresis;
            public ThresholdAlarm High = new ThresholdAlarm();
            public ThresholdAlarm Low = new ThresholdAlarm();

            public object Clone()
            {
                PressionInputAlarm rslt = new PressionInputAlarm();
                rslt.Hysteresis = this.Hysteresis;
                rslt.High = (ThresholdAlarm)this.High.Clone();
                rslt.Low = (ThresholdAlarm)this.Low.Clone();
                return rslt;
            }
        }
        public class ThresholdAlarm : DigitalAlarm
        {
            public float Threshold;

            public override object Clone()
            {
                ThresholdAlarm rslt = new ThresholdAlarm();
                rslt.Threshold = this.Threshold;
                rslt.Inhibit = base.Inhibit;
                rslt.Delay = base.Delay;
                return rslt;
            }

        }
        public class DigitalAlarm : ICloneable
        {
            public bool Inhibit;
            public ushort Delay;

            public virtual object Clone()
            {
                DigitalAlarm rslt = new DigitalAlarm();
                rslt.Inhibit = this.Inhibit;
                rslt.Delay = this.Delay;
                return rslt;
            }
        }
        #endregion
    }
}
