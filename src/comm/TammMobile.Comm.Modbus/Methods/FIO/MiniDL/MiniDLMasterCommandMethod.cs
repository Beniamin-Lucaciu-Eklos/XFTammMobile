using System;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public abstract class MiniDLMasterCommandMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLMasterCommandMethod(IDevice device)
            : base(251, ModbusSlave.Slave1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }
}
