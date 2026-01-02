using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLStartOfConventionalDayAttribute : ModbusAttribute<TimeSpan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLStartOfConventionalDayAttribute(IDevice device)
            : base(244, 1, ModbusSlave.Slave1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLStartOfConventionalDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            short hours = Convert.ToInt16(value, CultureInfo.InvariantCulture);
            Value = new TimeSpan(hours, 0, 0);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            TimeSpan hh = (valuesForWriting.StartOfConventionalGasDay.Value != null ? (TimeSpan)valuesForWriting.StartOfConventionalGasDay.Value : TimeSpan.Zero);
            SetValue(hh);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Hour; } }

        public override TimeSpan Value { get; protected set; }
    }
}