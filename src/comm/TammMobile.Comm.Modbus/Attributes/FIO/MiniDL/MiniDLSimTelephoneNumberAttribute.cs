using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tsm;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSimTelephoneNumberAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSimTelephoneNumberAttribute(IDevice device)
            : base(220, 16, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLSimTelephoneNumberAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            if (value is byte[])
            {
                string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
                if (content.Length >= 16)
                    Value = content.Substring(0, 16);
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
            SetValue(valuesForWriting.SimTelephoneNumber.Value);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.SimTelephoneNumber.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.SimTelephoneNumber.SetValue(valuesForWriting.SimTelephoneNumber.Value, valuesForWriting.SimTelephoneNumber.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.SimTelephoneNumber.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Char; } }
    }
}