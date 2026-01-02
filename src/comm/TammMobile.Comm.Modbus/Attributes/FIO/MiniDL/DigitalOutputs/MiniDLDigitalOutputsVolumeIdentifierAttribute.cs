using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputVolumeIdentifierBaseAttribute : ModbusAttribute<MiniDLDigitalOutputVolumeIdentifier>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputVolumeIdentifierBaseAttribute(ushort address, IDevice device)
                : base(address, 1, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputVolumeIdentifier)value;
        }

        public override MiniDLDigitalOutputVolumeIdentifier Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1VolumeIdentifierAttribute : MiniDLDigitalOutputVolumeIdentifierBaseAttribute
    {
        public MiniDLDigitalOutput1VolumeIdentifierAttribute(IDevice device)
                : base(233, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1VolumeIdentifierAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.VolumeIdentifier;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.VolumeIdentifier;
        }
    }

    public class MiniDLDigitalOutput2VolumeIdentifierAttribute : MiniDLDigitalOutputVolumeIdentifierBaseAttribute
    {
        public MiniDLDigitalOutput2VolumeIdentifierAttribute(IDevice device)
            : base(242, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2VolumeIdentifierAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.VolumeIdentifier;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.VolumeIdentifier;
        }
    }
}