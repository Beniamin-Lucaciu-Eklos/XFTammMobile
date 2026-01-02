using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputModeBaseAttribute : ModbusAttribute<MiniDLDigitalOutputMode>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputModeBaseAttribute(ushort address, IDevice device)
            : base(address, 1, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputMode)value;
        }

        public override MiniDLDigitalOutputMode Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1ModeAttribute : MiniDLDigitalOutputModeBaseAttribute
    {
        public MiniDLDigitalOutput1ModeAttribute(IDevice device)
            : base(231, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1ModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputMode> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.Mode;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputMode> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.Mode;
        }
    }

    public class MiniDLDigitalOutput2ModeAttribute : MiniDLDigitalOutputModeBaseAttribute
    {
        public MiniDLDigitalOutput2ModeAttribute(IDevice device)
            : base(240, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2ModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputMode> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.Mode;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputMode> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.Mode;
        }
    }
}