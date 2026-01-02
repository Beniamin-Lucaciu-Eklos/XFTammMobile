using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLVMSetAttribute : ModbusIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVMSetAttribute(IDevice device)
            : base(296, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLVMSetAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<int> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.FlowComputer.VolumesVMSet;
        }

        protected override ITMDeviceValue<int> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.FlowComputer.VolumesVMSet;
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            //intentionally avoid reconciliation
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //intentionally avoid reconciliation
        }
    }
}