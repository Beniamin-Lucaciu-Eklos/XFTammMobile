using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputsPrescalerBaseAttribute : ModbusAttribute<MiniDLDigitalOutputPrescaler>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputsPrescalerBaseAttribute(ushort address, IDevice device)
            : base(address, 1, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputPrescaler)value;
        }

        public override MiniDLDigitalOutputPrescaler Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1PrescalerAttribute : MiniDLDigitalOutputsPrescalerBaseAttribute
    {
        public MiniDLDigitalOutput1PrescalerAttribute(IDevice device)
            : base(232, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1PrescalerAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputPrescaler> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.Prescaler;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputPrescaler> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.Prescaler;
        }
    }

    public class MiniDLDigitalOutput2PrescalerAttribute : MiniDLDigitalOutputsPrescalerBaseAttribute
    {
        public MiniDLDigitalOutput2PrescalerAttribute(IDevice device)
            : base(241, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2PrescalerAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputPrescaler> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.Prescaler;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputPrescaler> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.Prescaler;
        }
    }
}