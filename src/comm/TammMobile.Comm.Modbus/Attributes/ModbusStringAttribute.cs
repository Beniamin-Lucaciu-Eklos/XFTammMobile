using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes
{
    public abstract class ModbusStringAttribute : ModbusAttribute<string>
    {
        public ModbusStringAttribute(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : base(address, count, ModbusSlave.Slave1, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusStringAttribute(ushort address, ushort count, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, ModbusSlave.Slave1, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusStringAttribute(ushort address, ushort count, ModbusSlave slave, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusStringAttribute(ushort address, ushort count, ModbusSlave slave, IDevice device, 
                                        MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusStringAttribute(ushort address, ushort count, ModbusSlave slave, bool canRead, IDevice device, 
                                        params ModelParam[] modelParams)
            : base(address, count, slave, canRead, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusStringAttribute(ushort address, ushort count, ModbusSlave slave, bool canRead, IDevice device, 
                                        MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, canRead, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            if (CanRead)
            {
                if (value is byte[])
                    Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
                else
                    Value = (string)value;
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public override string Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Char; } }
    }
}