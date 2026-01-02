using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLCO2CurrentlyUsedAttribute : MiniDLValueWithUnitMeasureAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLCO2CurrentlyUsedAttribute(IDevice device)
            : base(218, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCO2CurrentlyUsedAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.AnalysisData.CO2.SetValue(_flowComputer.Value, ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.AnalysisData.CO2.Invalidate();
        }
    }

    public class MiniDLCO2ModificationAreaAttribute : ModbusFloatAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLCO2ModificationAreaAttribute(IDevice device)
            : base(318, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCO2ModificationAreaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<float> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AnalysisData.CO2;
        }

        protected override ITMDeviceValue<float> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AnalysisData.CO2;
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //intentionally avoid reconciliation
        }
    }
}