using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public class MiniDLDigitalOutput1CommandPeriodAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput1CommandPeriodAttribute(IDevice device)
                : base(236, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandPeriodAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<ushort> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandPeriod;
        }

        protected override ITMDeviceValue<ushort> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandPeriod;
        }
    }

    public class MiniDLDigitalOutput2CommandPeriodAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput2CommandPeriodAttribute(IDevice device)
                : base(245, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandPeriodAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<ushort> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandPeriod;
        }

        protected override ITMDeviceValue<ushort> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandPeriod;
        }
    }
}