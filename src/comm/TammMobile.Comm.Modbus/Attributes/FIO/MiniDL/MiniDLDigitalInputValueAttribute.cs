using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLDigitalInputValueAttribute : ModbusAttribute<MiniDLDigitalInputValue>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalInputValueAttribute(IDevice device)
            : this(229, 1, 2, device)
        {

        }

        public MiniDLDigitalInputValueAttribute(ushort address, ushort count, int slave, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new MiniDLDigitalInputValue();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalInputValueAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new MiniDLDigitalInputValue((MiniDLDigitalInputValueFlags)Convert.ToUInt16(value, CultureInfo.InvariantCulture));
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {

        }

        public override MiniDLDigitalInputValue Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.DigitalInput1Value.SetValue(this.Value.DigitalInput1Status, this.ValueException);
            valuesForReading.MiniDL.DigitalInput2Value.SetValue(this.Value.DigitalInput2Status, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //nothing to do here
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.DigitalInput1Value.Invalidate(exInvalidate);
            valuesForReading.MiniDL.DigitalInput2Value.Invalidate(exInvalidate);
        }
    }
}