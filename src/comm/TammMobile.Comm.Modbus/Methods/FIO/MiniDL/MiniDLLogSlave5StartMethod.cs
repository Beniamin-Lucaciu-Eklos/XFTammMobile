using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLLogSlave5StartMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogSlave5StartMethod(IDevice device)
            : base(205, ModbusSlave.Slave5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLogSlave5StartMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue((ushort)MiniDLCommandValue.StartLogging);
        }
    }
}