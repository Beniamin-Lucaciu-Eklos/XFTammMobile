using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLZFormulaCurrentlyUsedAttribute : ModbusAttribute<MiniDLCompressibilityFormula>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLZFormulaCurrentlyUsedAttribute(IDevice device)
            : base(204, 1, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLZFormulaCurrentlyUsedAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLCompressibilityFormula)value;
        }

        protected override ITMDeviceValue<MiniDLCompressibilityFormula> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AnalysisData.ZFormula;
        }

        protected override ITMDeviceValue<MiniDLCompressibilityFormula> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AnalysisData.ZFormula;
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }

        public override MiniDLCompressibilityFormula Value { get; protected set; }
    }

    public class MiniDLZFormulaModificationAreaAttribute : ModbusAttribute<MiniDLCompressibilityFormula>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLZFormulaModificationAreaAttribute(IDevice device)
            : base(340, 1, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLZFormulaModificationAreaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLCompressibilityFormula)value;
        }

        protected override ITMDeviceValue<MiniDLCompressibilityFormula> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AnalysisData.ZFormula;
        }

        protected override ITMDeviceValue<MiniDLCompressibilityFormula> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AnalysisData.ZFormula;
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //intentionally avoid reconciliation
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }

        public override MiniDLCompressibilityFormula Value { get; protected set; }
    }
}