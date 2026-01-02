using System;
using ProtoBuf;

namespace SharedDataStore
{
    //Questa classe è usata per memorizzare le informazioni nella Configurazione corrente della StrategyResult
    //Si basa sul presupposto che l'eventuale secondo modulo ECU non sia utilizato in maniera autonoma e che
    //quindi non abbia valori propri di configurazione
    //La classe FIOECU_RealTimeParameter è invece leggermente diversa perché presenta in effetti i due moduli ECU come unità distinte ed autonome
    //Una procedura di Mapping legherà le informazioni tra le due classi lasciando il secondomodilo ECU indefinito
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class FIOECUConf : DeviceConfiguration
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
        public ArrayParAnalogThreshold ParameterAnalogThreshold = new ArrayParAnalogThreshold();
        public UInt32? FIO_mode;

        public ParRifTel ParameterRifTel;
        public ParPatrol ParameterPatrols;
        public ParProfile ParameterProfile;

        [ProtoContract]
        public class ArrayParAnalogThreshold
        {
            public ArrayParAnalogThreshold()
            {
                x = new ParAnalogThreshold[2];
            }
            [ProtoIgnore]
            public ParAnalogThreshold[] x;
            [ProtoMember(1)]
            ParAnalogThreshold a { get { return x[0]; } set { x[0] = value; } }
            [ProtoMember(2)]
            ParAnalogThreshold b { get { return x[1]; } set { x[1] = value; } }
        }

        //Le varie classi sono dotate di un costruttore che, ricevuto un oggetto corrispondente in ingresso, lo duplica.
        //Risulterà utile per copiare i parametri nelle strutture della RealTime
        [ProtoContract]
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
        [ProtoContract]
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
        [ProtoContract]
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
        [ProtoContract]
        public class ParFlowLimitation
        {
            public UInt16 LIM_Mode;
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
                this.LIM_Mode = src.LIM_Mode;
                this.QLim = src.QLim;
                this.DeadBand = src.DeadBand;
                this.InsBand = src.InsBand;
                this.Pmin = src.Pmin;
                this.TrqSecondi = src.TrqSecondi;
                this.TmaxQsecondi = src.TmaxQsecondi;
            }
        }
        [ProtoContract]
        public class ParFlowMeasure
        {
            //Fio 1
            public Single RelDens;
            public ushort MIS_SetCmd;
            public ushort RegTypeId;
            //Fio 
            public ushort Calculation1;
            public ushort Calculation2;
            public Single K0_1;
            public Single K0_2;
            public Single Kf_2;
            public ushort PresChannel2;
            public string TipoReg2 { get; set; }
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
        [ProtoContract]
        public class ParRemoteShtdwn
        {
            public ushort IPI_mod;
            public DateTime ProgrammedInstant { get; set; }  //FIO2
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
        [ProtoContract]
        public class ParAnalogThreshold
        {
            public struct AnalogThreshold
            {
                public Single Value;
                public bool EnabledEvent;
                public bool EnabledAlarm;
                public override string ToString()
                {
                    return $"{Value}A{(EnabledAlarm ? "+" : "-") }E{(EnabledEvent ? "+" : "-")}";
                }
            }
            [ProtoContract]
            public struct REC_ALL_AI
            {
                public AnalogThreshold Threshold_FLS;
                public AnalogThreshold Threshold_AA;
                public AnalogThreshold Threshold_A;
                public AnalogThreshold Threshold_B;
                public AnalogThreshold Threshold_BB;
                public AnalogThreshold Threshold_FLI;
                public AnalogThreshold Threshold_EXC;
                public FIOECUConf.TipoGrandezza Grandezza;
                public override string ToString()
                {
                    return $"PhysicalQuantity {Grandezza} - FLS: {Threshold_FLS}, AA: {Threshold_AA}, A: {Threshold_A}, B: {Threshold_B}, BB: {Threshold_BB}, FLI: {Threshold_FLI}, EXC: {Threshold_EXC}";
                }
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

            public override string ToString()
            {
                string result = string.Empty;
                for (int i = 0; i < AnalogueAlarm.Length; i++)
                    result += $"{i} = {AnalogueAlarm[i]} ";
                return result;
            }
        }
        [ProtoContract]
        public class ParRifTel
        {
            public string SacAddress { get; set; }
            public ParRifTel() { }
            public ParRifTel(ParRifTel src)
            {
                this.SacAddress = src.SacAddress;
            }
        }
        [ProtoContract]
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
        [ProtoContract]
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
        [ProtoContract]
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
        [ProtoContract]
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
        [ProtoContract]
        public struct FasciaProfilo //Meglio passare a class?
        {
            public int HourStart, HourEnd, MinuteStart, MinuteEnd;
            public Single SetPoint;
            public Single QLim;   //Introdotta nel FIO2
        }
    }
}