using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Modbus.Types.FIO.MiniDL
{
    [Flags]
    public enum MiniDLSensorThresholdFlags
    {
        FLI = 0x1,
        BB = 0x2,
        B = 0x4,
        A = 0x8,
        AA = 0x10,
        FLS = 0x20,
    }

    public class MiniDLSensorThresholdMask
    {
        public MiniDLSensorThresholdMask()
        {
        }

        public MiniDLSensorThresholdMask(MiniDLSensorThresholdFlags content)
        {
            this.Content = content;
        }

        public MiniDLSensorThresholdFlags Content { get; set; }

        public bool ThresholdFLI { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.FLI); } }

        public bool ThresholdBB { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.BB); } }

        public bool ThresholdB { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.B); } }

        public bool ThresholdA { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.A); } }

        public bool ThresholdAA { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.AA); } }

        public bool ThresholdFLS { get { return this.Content.HasFlag(MiniDLSensorThresholdFlags.FLS); } }

    }
}