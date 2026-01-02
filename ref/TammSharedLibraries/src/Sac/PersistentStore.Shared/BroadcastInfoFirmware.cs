using System;
using System.Linq;

namespace PersistentStore
{
    public class BroadcastInfoFirmware
    {
        public string FirmwareId { get; set; }
        public string Disco { get; set; }
        public int Delivered_Frames { get; set; }
        public int Total_Frames { get; set; }

        public UInt16 ChannelAccessInfo { get; set; }
        public uint StartTimeUnix { get; set; }
        public UInt16 ResolutionMs { get; set; }     //In millisecondi
        public UInt16 NumberOfFramesInWindow { get; set; }
        public UInt16 NumberOfFramesInDrift { get; set; }
        public UInt16 Repeat { get; set; }
        public UInt16 TimeBeetweenRepeat { get; set; }   //In minuti
        public UInt16[] Offsets { get; set; }        //In secondi

        public int LoadRate { get; set; }
        public int LoadSize { get; set; }

        public DateTime UtcBroadcastBegin
        {
            get
            {
                return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc) + TimeSpan.FromSeconds(StartTimeUnix);
            }
        }
        public DateTime UtcBroadcastEnd
        {
            get
            {
                return UtcBroadcastBegin + TimeSpan.FromMinutes(TimeBeetweenRepeat * Repeat) + EndOWindowTransmissionTimestamp;
            }
        }

        public TimeSpan EndOWindowTransmissionTimestamp
        {
            get
            {
                return TimeSpan.FromSeconds(Offsets.Last(t => t > 0)) + TimeSpan.FromMilliseconds((NumberOfFramesInWindow + NumberOfFramesInDrift) * ResolutionMs);
            }
        }

        public string ARGS
        {
            get
            {
                object[] part = new object[14];
                part[0] = ChannelAccessInfo;
                part[1] = StartTimeUnix;
                part[2] = ResolutionMs;
                part[3] = NumberOfFramesInWindow;
                part[4] = NumberOfFramesInDrift;
                part[5] = Repeat;
                part[6] = TimeBeetweenRepeat;
                part[7] = string.Join(",", Offsets[0], Offsets[1], Offsets[2], Offsets[3]);
                part[8] = FirmwareId;
                part[9] = Disco;
                part[10] = LoadRate;
                part[11] = LoadSize;
                part[12] = Total_Frames;
                part[13] = Delivered_Frames;
                return string.Join(";", part);
            }
            set
            {
                string[] args = value.Split(';');
                if (args.Length == 14)
                {
                    ChannelAccessInfo = UInt16.Parse(args[0]);
                    StartTimeUnix = UInt32.Parse(args[1]);
                    ResolutionMs = UInt16.Parse(args[2]);
                    NumberOfFramesInWindow = UInt16.Parse(args[3]);
                    NumberOfFramesInDrift = UInt16.Parse(args[4]);
                    Repeat = UInt16.Parse(args[5]);
                    TimeBeetweenRepeat = UInt16.Parse(args[6]);
                    string[] sOffs = args[7].Split(',');
                    Offsets = new UInt16[sOffs.Length];
                    for (int i = 0; i < sOffs.Length; i++)
                    {
                        Offsets[i] = UInt16.Parse(sOffs[i]);
                    }
                    FirmwareId = args[8];
                    Disco = args[9];
                    LoadRate = UInt16.Parse(args[10]);
                    LoadSize = UInt16.Parse(args[11]);
                    Total_Frames = int.Parse(args[12]);
                    Delivered_Frames = int.Parse(args[13]);
                }
            }
        }
    }

}
