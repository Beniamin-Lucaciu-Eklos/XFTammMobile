using System;
using System.Globalization;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLDLSEnableAttribute : ModbusNumericAttribute<bool>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDLSEnableAttribute(IDevice device)
            : this(258, 1, device)
        {
        }

        public MiniDLDLSEnableAttribute(ushort address, ushort count, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDLSEnableAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.DaylightSavingsEnabled.Value);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(valuesForWriting.DaylightSavingsEnabled.Value, valuesForWriting.DaylightSavingsEnabled.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}
