using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Calibration
{
    public abstract class MiniDLCalibrationCommandAttribute : ModbusAttribute<MiniDLCalibrationCommand>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        private MiniDLCalibrationCommand _calibrationCommand;

        public MiniDLCalibrationCommandAttribute(IDevice device, MiniDLCalibrationCommand calibrationCommand)
            : base(251, 1, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _calibrationCommand = calibrationCommand;
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLCalibrationCommand)value;
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(_calibrationCommand);
        }

        public override MiniDLCalibrationCommand Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLCalibrationStartCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationStartCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.StartCalibration)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalibrationStartCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationFirstPointCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationFirstPointCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.SetZeroScaleFirstPoint)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalibrationFirstPointCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationSecondPointCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationSecondPointCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.SetFullScaleSecondPoint)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalibrationSecondPointCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationSaveCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationSaveCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.EndCalibrationAndSave)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalibrationSaveCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationCancelCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationCancelCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.EndCalibrationAndCancel)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCalibrationCancelCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}