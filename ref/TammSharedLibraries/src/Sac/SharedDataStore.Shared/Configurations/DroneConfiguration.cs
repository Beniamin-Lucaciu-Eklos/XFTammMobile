using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    public enum EnigmaDeviceType
    {
        NXT = 1,
        DK = 2,
    }

    [DataContract]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class EnigmaDeviceConfiguration : DeviceConfiguration
    {
        public EnigmaDeviceConfiguration()
        {
            ChannelsConfiguration = new List<ChannelConfiguration>();
            MissionOFFConfig = new MissionOffConfiguration();
            Missions = new List<MissionConfiguration>();
            MissionsState = new MissionStateForSerial();
            NxtStatLogSectors = new List<ushort>();
            NxtContLogSectors = new List<ushort>();
        }

        [DataMember]
        public EnigmaDeviceType deviceType { get; set; }

        [DataMember]
        public List<ChannelConfiguration> ChannelsConfiguration { get; set; }
        [DataMember]
        public MissionOffConfiguration MissionOFFConfig { get; set; }
        [DataMember]
        public List<MissionConfiguration> Missions { get; set; }
        [DataMember]
        public MissionStateForSerial MissionsState { get; set; }

        public List<ushort> NxtStatLogSectors { get; set; }
        public List<ushort> NxtContLogSectors { get; set; }
    }

    [ProtoContract]
    public class MissionStateForSerial
    {
        public MissionStateForSerial()
        {
            x = new byte[12];
        }
        [ProtoIgnore]
        public byte[] x;
        [ProtoMember(1)]
        byte a { get { return x[0]; } set { x[0] = value; } }
        [ProtoMember(2)]
        byte b { get { return x[1]; } set { x[1] = value; } }
        [ProtoMember(3)]
        byte c { get { return x[2]; } set { x[2] = value; } }
        [ProtoMember(4)]
        byte d { get { return x[3]; } set { x[3] = value; } }
        [ProtoMember(5)]
        byte e { get { return x[4]; } set { x[4] = value; } }
        [ProtoMember(6)]
        byte f { get { return x[5]; } set { x[5] = value; } }
        [ProtoMember(7)]
        byte g { get { return x[6]; } set { x[6] = value; } }
        [ProtoMember(8)]
        byte h { get { return x[7]; } set { x[7] = value; } }
        [ProtoMember(9)]
        byte i { get { return x[8]; } set { x[8] = value; } }
        [ProtoMember(10)]
        byte l { get { return x[9]; } set { x[9] = value; } }
        [ProtoMember(11)]
        byte m { get { return x[10]; } set { x[10] = value; } }
        [ProtoMember(12)]
        byte n { get { return x[11]; } set { x[11] = value; } }
    }

    [DataContract]
    public class MissionConfiguration
    {
        [DataMember]
        public byte channelNumber { get; set; }

        [DataMember]
        public MissionEnable Enable { get; set; }

        [DataMember]
        public MissionType MissionType { get; set; }

        [DataMember]
        public DateTime? activationDateTime { get; set; }   //Per il NEXT è datazip, per il drone forse è UTC

        [DataMember]
        public uint reActivationHours { get; set; } //FFFFFFFF per nessuna ripetizione

        [DataMember]
        public ushort sampling { get; set; }  //Campioni al secondo per log continui, al minuto per quelli estesi

        [DataMember]
        public DateTime? endRegistration { get; set; }  //FFFFFFFF per illimitata, data fine per il DK, numero di pagine per NEXT

        [DataMember]
        public byte numberOfSamples { get; set; } //Solo per log continui
    }

    [DataContract]
    public class ChannelConfiguration
    {

        [DataMember]
        public byte channelNumber { get; set; }

        [DataMember]
        public byte activation { get; set; }

        [DataMember]
        public ushort samplingInterval { get; set; }

        [DataMember]
        public ushort millisBeforeSampling { get; set; }

        [DataMember]
        public DkSamplingRate samplingRate { get; set; }

        [DataMember]
        public ushort samplesForAverage { get; set; }

        [DataMember]
        public AlarmActivation alarmActivation { get; set; }

        [DataMember]
        public ushort alarmDelay { get; set; } //Seconds

        [DataMember]
        public bool minThresholdActivation { get; set; }

        [DataMember]
        public float minThresholdValue { get; set; }

        [DataMember]
        public bool minThresholdHistActivation { get; set; }

        [DataMember]
        public float minThresholdHisteresys { get; set; }

        [DataMember]
        public bool maxThresholdActivation { get; set; }

        [DataMember]
        public float maxThresholdValue { get; set; }

        [DataMember]
        public bool maxThresholdHistActivation { get; set; }

        [DataMember]
        public float maxThresholdHisteresys { get; set; }

        [DataMember]
        public ushort alarmDeletionDelay { get; set; } //Seconds

        [DataMember]
        public DkAdcGain adcGain { get; set; }
    }

    [DataContract]
    public class MissionOffConfiguration
    {
        [DataMember]
        public MissionEnable Enable { get; set; }

        [DataMember]
        public DateTime? missionActivationDateTime { get; set; }
        [DataMember]
        public DateTime? missionEndDateTime { get; set; }
        [DataMember]
        public ushort readingDelay { get; set; }
        [DataMember]
        public ushort samplingTime { get; set; }
        [DataMember]
        public byte offPeriod { get; set; }
        [DataMember]
        public byte numberOfSamples { get; set; }
    }

    public enum DkSamplingRate : ushort
    {
        SPS_5 = 0,
        SPS_10 = 1,
        SPS_20 = 2,
        SPS_40 = 3,
        SPS_80 = 4,
        SPS_160 = 5,
        SPS_320 = 6,
        SPS_640 = 7,
        SPS_1000 = 8
    }

    public enum AlarmActivation : byte
    {
        Inactive = 0,
        ActiveNoSMS = 1,
        ActiveSMS = 2
    }

    public enum DkAdcGain : byte
    {
        PGA_1 = 0,
        PGA_2 = 1,
        PGA_4 = 2,
        PGA_8 = 3,
        PGA_16 = 4,
        PGA_32 = 5,
        PGA_64 = 6,
        PGA_128 = 7
    }

    public enum MissionType : byte
    {
        Statistic = 0,
        Continuous = 1,
        ExternalOff = 2
    }

    public enum MissionEnable : byte
    {
        Disabled = 0,
        Enabled = 1
    }

    public enum SyncroReason : byte
    {
        NoSyncro = 0,
        MriReset = 1,
        MriReplacement = 2,
        FirstRestart = 11,
        RestartAfterInterruption = 12,
        TemporaryClosure = 98,
        FinalClosure = 99,
        OtherReason = 255,
    }

    public enum EnigmaDeviceStatus : byte
    {
        NotConfigured = 4,
        Normal = 1,
        Maintenance = 2,
        Fault = 3,
    }
}
