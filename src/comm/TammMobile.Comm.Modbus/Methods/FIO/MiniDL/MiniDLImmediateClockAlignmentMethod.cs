using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLImmediateClockAlignmentMethod : MiniDLMasterCommandMethod
    {
        public MiniDLImmediateClockAlignmentMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLImmediateClockAlignmentMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue((ushort)MiniDLCommandValue.WriteDateAndTimeImmediate);
        }
    }
}