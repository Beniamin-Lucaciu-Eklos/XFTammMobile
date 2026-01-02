using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public abstract class MiniDLLoggingStrategyAttribute : ModbusNumericAttribute<MiniDLLoggingStrategy>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingStrategyAttribute(ModbusSlave slave, IDevice device)
            : base(216, 1, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLLoggingStrategy)Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.Strategy);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.Strategy = Value;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> writingSettings = valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave);
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).SetValue(writingSettings.Value, writingSettings.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLLoggingStrategySlave3Attribute : MiniDLLoggingStrategyAttribute
    {
        public MiniDLLoggingStrategySlave3Attribute(IDevice device)
            : base(ModbusSlave.Slave3, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStrategySlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStrategySlave4Attribute : MiniDLLoggingStrategyAttribute
    {
        public MiniDLLoggingStrategySlave4Attribute(IDevice device)
            : base(ModbusSlave.Slave4, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStrategySlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStrategySlave5Attribute : MiniDLLoggingStrategyAttribute
    {
        public MiniDLLoggingStrategySlave5Attribute(IDevice device)
            : base(ModbusSlave.Slave5, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStrategySlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}