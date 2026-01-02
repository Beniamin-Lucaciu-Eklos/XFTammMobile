using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Alarms
{
    public class MiniDLAlarmStoredRegistriesCountAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAlarmStoredRegistriesCountAttribute(IDevice device)
            : base(206, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAlarmStoredRegistriesCountAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
