using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Events
{
    public class MiniDLEventRecordAttribute : MiniDLAlarmOrEventRecordAttribute<MiniDLEvent>
    {
        public MiniDLEventRecordAttribute(ushort address, IDevice device)
            : base(address, ModbusSlave.Slave7, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLEventRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.EventRecord; } }
    }
}