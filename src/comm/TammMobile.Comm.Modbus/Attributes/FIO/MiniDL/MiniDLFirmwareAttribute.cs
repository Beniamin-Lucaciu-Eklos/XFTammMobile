using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLFirmwareAttribute : ModbusStringAttribute
    {
        public MiniDLFirmwareAttribute(ushort address, ushort count, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            ushort typedValue = (ushort)value;
            ValueAsBytes = BitConverter.GetBytes(typedValue);
            string fwVersion = string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00}", ValueAsBytes[1], ValueAsBytes[0]);
            Value = fwVersion;
        }

        protected byte[] ValueAsBytes { get; private set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLFirmwareLAttribute : MiniDLFirmwareAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLFirmwareLAttribute(IDevice device)
            : base(261, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLFirmwareLAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.FirmwareVersionL.SetValue(Value, ValueException);
            valuesForReading.FirmwareVersionLAsBytes.SetValue(ValueAsBytes, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.FirmwareVersionL.Invalidate(exInvalidate);
            valuesForReading.FirmwareVersionLAsBytes.Invalidate(exInvalidate);
        }
    }

    public class MiniDLFirmwareHAttribute : MiniDLFirmwareAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLFirmwareHAttribute(IDevice device)
            : base(260, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLFirmwareHAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.FirmwareVersionH.SetValue(Value, ValueException);
            valuesForReading.FirmwareVersionHAsBytes.SetValue(ValueAsBytes, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.FirmwareVersionH.Invalidate(exInvalidate);
            valuesForReading.FirmwareVersionHAsBytes.Invalidate(exInvalidate);
        }
    }
}