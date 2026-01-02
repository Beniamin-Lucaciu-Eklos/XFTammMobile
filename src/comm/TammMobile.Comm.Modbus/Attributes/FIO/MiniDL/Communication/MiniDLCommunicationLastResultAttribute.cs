using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public class MiniDLCommunicationLastResultAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCommunicationLastResultAttribute(IDevice device)
            : base(525, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCommunicationLastResultAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public GsmStatus Status
        {
            get
            {
                return FiotecHelpers.GetGsmStatus(this.Value);
            }
        }
    }
}
