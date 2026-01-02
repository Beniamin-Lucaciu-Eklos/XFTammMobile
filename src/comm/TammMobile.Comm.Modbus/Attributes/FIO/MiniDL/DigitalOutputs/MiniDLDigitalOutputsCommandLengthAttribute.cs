using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public class MiniDLDigitalOutput1CommandLengthAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput1CommandLengthAttribute(IDevice device)
            : base(235, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandLengthAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<ushort> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandLength;
        }

        protected override ITMDeviceValue<ushort> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandLength;
        }
    }

    public class MiniDLDigitalOutput2CommandLengthAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput2CommandLengthAttribute(IDevice device)
            : base(244, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandLengthAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
        protected override ITMDeviceValue<ushort> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandLength;
        }

        protected override ITMDeviceValue<ushort> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandLength;
        }
    }
}