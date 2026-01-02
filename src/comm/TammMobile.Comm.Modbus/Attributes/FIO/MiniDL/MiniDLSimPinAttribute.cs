using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSimPinAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSimPinAttribute(IDevice device)
            : base(218, 4, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLSimPinAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            if (value is byte[])
            {
                string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
                if (content.Length >= 4)
                    Value = content.Substring(0, 4);
                else
                    Value = content.Substring(0, content.Length);
            }
            else
            {
                Value = null;
            }
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.SimPin.Value);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.SimPin.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Char; } }
    }
}