using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Alarms
{
    public class MiniDLAlarmRecordAttribute : MiniDLAlarmOrEventRecordAttribute<MiniDLAlarm>
    {
        public MiniDLAlarmRecordAttribute(ushort address, IDevice device)
            : base(address, ModbusSlave.Slave6, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAlarmRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.AlarmRecord; } }
    }
}