using System;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class LoadProfileStatistics
    {
        public int Pressure_avg { get; set; }
        public int Pressure_std { get; set; }
        public int Pressure_max { get; set; }
        public int Pressure_min { get; set; }
        public ushort Temperature_avg { get; set; }
        public ushort Temperature_std { get; set; }
        public ushort Temperature_max { get; set; }
        public ushort Temperature_min { get; set; }
        public uint Flowrate_avg { get; set; }
        public uint Flowrate_std { get; set; }
        public uint Flowrate_max { get; set; }
        public uint Flowrate_min { get; set; }
        public byte Gain_up_avg { get; set; }
        public byte Gain_up_std { get; set; }
        public byte Gain_up_max { get; set; }
        public byte Gain_up_min { get; set; }
        public byte Gain_down_avg { get; set; }
        public byte Gain_down_std { get; set; }
        public byte Gain_down_max { get; set; }
        public byte Gain_down_min { get; set; }
        public ushort Speed_of_sound_avg { get; set; }
        public ushort Speed_of_sound_std { get; set; }
        public ushort Speed_of_sound_max { get; set; }
        public ushort Speed_of_sound_min { get; set; }
        public ushort Umu_error { get; set; }
        public DateTime Flowrate_max_timestamp { get; set; }
    }
}
