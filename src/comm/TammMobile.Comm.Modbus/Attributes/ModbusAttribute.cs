using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;
using TammMobile.Core.Extensions;

namespace TammMobile.Comm.Modbus.Attributes
{
    public abstract class ModbusAttribute<T> : ModbusFieldBase<T>
    {
        private bool _canRead;

        public ModbusAttribute(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : this(address, count, ModbusSlave.Slave1, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(address, count, ModbusSlave.Slave1, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlave slave, IDevice device, params ModelParam[] modelParams)
            : this(address, count, slave, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlave slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(address, count, slave, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlave slave, bool canRead, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, device, MicroOperationParam.Unassigned, modelParams)
        {
            _canRead = canRead;
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlave slave, bool canRead, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, device, microOpeParam, modelParams)
        {
            _canRead = canRead;
        }

        public override bool CanRead { get { return _canRead; } }

        protected virtual ITMDeviceValue<T> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return null;
        }

        protected virtual ITMDeviceValue<T> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return null;
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            DeviceValueForReading(valuesForReading).With(x => x.SetValue(Value, ValueException));
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            if (DeviceValueForWriting(valuesForWriting) != null)
                SetValue(DeviceValueForWriting(valuesForWriting).Value);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            if (DeviceValueForReading(valuesForReading) != null && DeviceValueForWriting(valuesForWriting) != null)
                DeviceValueForReading(valuesForReading).SetValue(DeviceValueForWriting(valuesForWriting).Value, DeviceValueForWriting(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            DeviceValueForReading(valuesForReading).With(x => x.Invalidate(exInvalidate));
        }
    }
}
