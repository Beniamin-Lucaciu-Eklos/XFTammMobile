using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO
{
    public class FIOModbusSerialNumberAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SN };

        public FIOModbusSerialNumberAttribute(IDevice device)
            : base(213, 12, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(FIOModbusSerialNumberAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
            if (content.Length >= 12)
                Value = content.Substring(0, 12);
            else
                Value = content;
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}