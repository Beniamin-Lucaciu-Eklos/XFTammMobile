using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLCalendarStrategyAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCalendarStrategyAttribute(IDevice device)
            : base(234, 4, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalendarStrategyAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            string content = Encoding.Unicode.GetString((byte[])value);
            this.Value = content;
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            bool EnableSACCommunication = valuesForWriting.SACCommunicationEnabled.IsValid ? valuesForWriting.SACCommunicationEnabled.Value : (valuesForReading.SACCommunicationEnabled.IsValid ? valuesForReading.SACCommunicationEnabled.Value : true);
            byte[] strategy = new byte[4] { 0, 0, 0, 0 };
            if (EnableSACCommunication)
                strategy = new byte[4] { 127, 255, 255, 255 };
            string content = Encoding.Unicode.GetString(strategy);

            SetValue(content);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(Value.IsNullOrEmpty() ? false : true, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //valuesForReading.CalendarStrategy.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            //valuesForReading.CalendarStrategy.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Unicode; } }
    }
}