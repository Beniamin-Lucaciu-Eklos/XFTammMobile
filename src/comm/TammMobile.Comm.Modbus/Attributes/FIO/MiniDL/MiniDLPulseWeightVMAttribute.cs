using TammMobile.Comm.Modbus.Types;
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
    public class MiniDLPulseWeightVMAttribute : ModbusFloatAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLPulseWeightVMAttribute(IDevice device)
            : base(225, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MiniDLPulseWeightVMAttribute(ushort address, ModbusSlave slave, IDevice device)
            : base(address, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLPulseWeightVMAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.PulseWeightVM.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.PulseWeightVM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(ITMDeviceData values)
        {
            string descriptiveValue = values.PulseWeightVM.ValueToString(false);
            return descriptiveValue;
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.PulseWeightVM.Value);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
        }
    }
}
