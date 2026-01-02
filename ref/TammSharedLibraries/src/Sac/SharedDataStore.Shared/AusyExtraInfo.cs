using System;
using System.Collections.Generic;
//using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SharedDataStore
{
    public class AusyExtraInfo : ExtraInfo
    {
        public List<AusyLogSession> ausyLogSessions { get; set; }
        public int lastAddedLogSession = 0;
        public List<PressureStatistic> pressureStatistics { get; set; }
        public List<AusyEvent> ausyEvents { get; set; }
        public List<AusyAlarm> ausyAlarms { get; set; }

        public bool mustReboot { get; set; } = false;

        public AusyExtraInfo()
        {
            ausyLogSessions = new List<AusyLogSession>();
            pressureStatistics = new List<PressureStatistic>();
            ausyEvents = new List<AusyEvent>();
            ausyAlarms = new List<AusyAlarm>();
        }
    }

    #region Classi di gestione dei log

    public class AusyLogSession
    {
        public string kpdr;
        private int orderNumber;
        public int sessionOrderNumber 
        { 
            get
            {
                return orderNumber;
            } 
        }

        public AusyLogHeader logHeader;
        public List<AusyLogBlock> logBlocks;
        public int lastAddedLogBlock;

        public AusyLogSession(int orderNumber)
        {
            this.orderNumber = orderNumber;
            logBlocks = new List<AusyLogBlock>();
        }
    }

    public class AusyLogHeader
    {
        public string barcode { get; set; }
        public uint sessionId { get; set; }
        public ushort channel { get; set; }
        public DateTime blockTimeStamp { get; set; }
    }

    public class AusyLogBlock
    {
        public AusyLogBlock(int orderNumber)
        {
            this.orderNumber = orderNumber;
            numbered = false;
            triggered = false;
        }

        public readonly int orderNumber;
        public bool numbered { get; set; }
        public bool triggered { get; set; }

        public float[] logMeasures { get; set; }
        public DateTime[] logTimestamps { get; set; }
        public ushort logBlockNumber { get; set; }
        public ushort logBlockTrigger { get; set; }
    }
    
    #endregion Classi di gestione dei log

    public class PressureStatistic
    {
        public PressureStatistic()
        {
            channelStatistics = new List<ChannelStatistics>();
        }

        public List<ChannelStatistics> channelStatistics;
        public DateTime? timeStamp { get; set; }
        public byte[] trigger;
    }

    public class ChannelStatistics
    {
        public const float StatisticValuesMinThreshold = 0.2F;

        //Float 4 byte Media 40642-40643
        //Float 4 byte Massimo 40644-40645
        //Float 4 byte Minimo 40646-40647
        //Float 4 byte Scarto quadratico medio 40648-40649
        //Uint32 4 byte Tempo in range LL 40650-40651
        //Uint32 4 byte Tempo in range L 40652-40653
        //Uint32 4 byte Tempo in normale funzionamento 40654-40655
        //Uint32 4 byte Tempo in range H 40656-40657
        //Uint32 4 byte Tempo in range HH 40658-40659
        //Uint16 2 byte range attuale 40660
        //Uint32 4 byte Ultimo valore letto 40661-40662
        //Uint32 4 byte Timestamp valore min 40663-40664
        //Uint32 4 byte Timestamp valore max 40665-40666

        public byte ChannelNumber { get; set; }
        public float MeanValue { get; set; }
        public float MaxValue { get; set; }
        public float MinValue { get; set; }
        public float StandardDeviation { get; set; }  //Scarto quadratico medio
        public uint TimeInRangeLL { get; set; }
        public uint TimeInRangeL { get; set; }
        public uint TimeInRangeN { get; set; }
        public uint TimeInRangeH { get; set; }
        public uint TimeInRangeHH { get; set; }
        public ushort CurrentRange { get; set; }
        public uint LastReadValue { get; set; }
        public DateTime TimeStampMinValue { get; set; }
        public DateTime TimeStampMaxValue { get; set; }

        public bool IsEmpty()
        {
            //return (MeanValue == 0) && (MaxValue == 0) && (MinValue == 0) && (StandardDeviation == 0) && (LastReadValue == 0);
            return (MeanValue < StatisticValuesMinThreshold) && (MaxValue < StatisticValuesMinThreshold) && (MinValue < StatisticValuesMinThreshold) && 
                (StandardDeviation < StatisticValuesMinThreshold) && (LastReadValue < StatisticValuesMinThreshold);
        }

        //public void dump()
        //{
        //    string dumpString = $"ChannelNumber: {ChannelNumber} MeanValue: {MeanValue} MaxValue: {MaxValue} MinValue: {MinValue} StandardDeviation: {StandardDeviation}" +
        //        $"TimeInRangeLL: {TimeInRangeLL} TimeInRangeL: {TimeInRangeL} TimeInRangeN: {TimeInRangeN} TimeInRangeH: {TimeInRangeH} : {TimeInRangeHH}" +
        //        $"CurrentRange: {CurrentRange} LastReadValue: {LastReadValue} TimeStampMinValue: {TimeStampMinValue} TimeStampMaxValue: {TimeStampMaxValue}";

        //    LoggerManager.Info(dumpString);
        //}
    }

    public class AusyEvent
    {
        public uint EventTimeStamp;
        public ushort EventChannel;
        public uint EventCode;
        public uint? EventTrigger;
        public float? EventValueP1;
        public float? EventValueP2;
        public float? EventValuePT1000;
    }

    public class AusyAlarm
    {
        public uint AlarmTimeStamp;
        public uint AlarmCode;
        public uint? AlarmTrigger;
    }
}
