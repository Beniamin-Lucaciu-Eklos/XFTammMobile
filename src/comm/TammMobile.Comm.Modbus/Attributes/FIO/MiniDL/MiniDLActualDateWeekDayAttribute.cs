using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLActualDateWeekDayAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLActualDateWeekDayAttribute(IDevice device)
            : base(225, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MiniDLActualDateWeekDayAttribute(ushort address, ushort count, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLActualDateWeekDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            uint content = (uint)value;

            DayOfWeek weekDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), content.ToString());

            this.Value = weekDay.ToString();
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {

        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {

        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {

        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {

        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}
