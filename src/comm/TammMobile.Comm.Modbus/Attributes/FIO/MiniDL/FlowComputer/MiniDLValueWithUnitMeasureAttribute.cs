using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public abstract class MiniDLValueWithUnitMeasureAttribute : ModbusAttribute<Types.FIO.MiniDL.MiniDLFlowComputer>
    {
        protected Types.FIO.MiniDL.MiniDLFlowComputer _flowComputer;

        public MiniDLValueWithUnitMeasureAttribute(ushort address, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 3, ModbusSlave.Slave8, device, microOpeParam, modelParams)
        {
            _flowComputer = new Types.FIO.MiniDL.MiniDLFlowComputer();
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            _flowComputer.Value = BitConverter.ToSingle(new byte[] { byValue[2], byValue[3], byValue[0], byValue[1] }, 0);
            _flowComputer.UnitMeasure = BitConverter.ToUInt16(byValue, 4).GetUnitMeasureFrom();
        }

        public override Types.FIO.MiniDL.MiniDLFlowComputer Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ByteArray; } }
    }
}