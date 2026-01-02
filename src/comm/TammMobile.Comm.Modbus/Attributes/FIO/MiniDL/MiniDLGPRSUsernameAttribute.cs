using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLGPRSUsernameAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLGPRSUsernameAttribute(IDevice device)
            : base(315, 32, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLGPRSUsernameAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            if (value is byte[])
            {
                string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
                if (content.Length >= 32)
                    Value = content.Substring(0, 32);
                else
                    Value = content;
            }
            else
            {
                Value = null;
            }
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.Username.Value);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.Username.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.Username.Invalidate(exInvalidate);
        }
    }
}