using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public class MiniDLPeriodicStrategyDelayBetweenCallsAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLPeriodicStrategyDelayBetweenCallsAttribute(IDevice device)
            : base(238, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLPeriodicStrategyDelayBetweenCallsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<ushort> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes;
        }

        protected override ITMDeviceValue<ushort> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes;
        }
    }
}
