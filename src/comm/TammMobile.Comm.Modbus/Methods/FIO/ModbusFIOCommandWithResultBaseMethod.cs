using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = TammMobile.Resources.Comm.Resources;
using TammMobile.Comm.Modbus.Attributes;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Methods.FIO
{
    public abstract class ModbusFIOCommandWithResultBaseMethod : ModbusUShortAttribute, IModbusFIOCommandResultEvaluator
    {
        public ModbusFIOCommandWithResultBaseMethod(ushort address, ModbusSlave slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, slave, device, microOpeParam, modelParams)
        {
        }

        public virtual void CheckResult()
        {
            switch (Value)
            {
                case 0:
                    break;

                case 2:
                    throw new InvalidOperationException(CommResources.ModbusFIOCommandNotAcknowledged);

                default:
                    throw new InvalidOperationException(CommResources.ModbusFIOUnknownCommand);
            }
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.CommandWithResult; } }
    }
}