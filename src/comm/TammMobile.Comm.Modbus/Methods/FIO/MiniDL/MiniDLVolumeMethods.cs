using System;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public abstract class MiniDLVolumeBaseMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVolumeBaseMethod(IDevice device)
            : base(298, ModbusSlave.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }

    public class MiniDLApplyVMSetMethod : MiniDLVolumeBaseMethod
    {
        private ITMDeviceData _valuesForReading;
        private ITMDeviceData _valuesForWriting;

        public MiniDLApplyVMSetMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLApplyVMSetMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            const ushort setVMToVMSetCommandID = 5;
            SetValue(setVMToVMSetCommandID);
            _valuesForReading = valuesForReading;
            _valuesForWriting = valuesForWriting;
        }

        public override void CheckResult()
        {
            try
            {
                base.CheckResult();

                _valuesForReading.MiniDL.FlowComputer.VolumesVMSet.SetValue(_valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.Value, _valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.ValueException);
                _valuesForReading.VM.SetValue(_valuesForWriting.VM.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

    public class MiniDLClearVBMethod : MiniDLVolumeBaseMethod
    {
        public MiniDLClearVBMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLClearVBMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            const ushort clearVBCommandID = 6;
            SetValue(clearVBCommandID);
        }
    }

    public class MiniDLClearVErrAndVBEMethod : MiniDLVolumeBaseMethod
    {
        public MiniDLClearVErrAndVBEMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLClearVErrAndVBEMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            const ushort clearVBErrAndVBECommandID = 7;
            SetValue(clearVBErrAndVBECommandID);
        }
    }
}