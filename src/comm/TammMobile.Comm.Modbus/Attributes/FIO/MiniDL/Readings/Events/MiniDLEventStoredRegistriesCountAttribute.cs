using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Events
{
    public class MiniDLEventStoredRegistriesCountAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLEventStoredRegistriesCountAttribute(IDevice device)
            : base(206, ModbusSlave.Slave7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLEventStoredRegistriesCountAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
