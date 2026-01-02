using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLoggingTypeAttribute : ModbusNumericAttribute<MiniDLLoggingType>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingTypeAttribute(ModbusSlave slave, IDevice device)
            : base(215, 1, slave, device)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLLoggingType)Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.Type);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.Type = Value;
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

    public class MiniDLLoggingTypeSlave3Attribute : MiniDLLoggingTypeAttribute
    {
        public MiniDLLoggingTypeSlave3Attribute(IDevice device)
            : base(ModbusSlave.Slave3, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingTypeSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingTypeSlave4Attribute : MiniDLLoggingTypeAttribute
    {
        public MiniDLLoggingTypeSlave4Attribute(IDevice device)
            : base(ModbusSlave.Slave4, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingTypeSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingTypeSlave5Attribute : MiniDLLoggingTypeAttribute
    {
        public MiniDLLoggingTypeSlave5Attribute(IDevice device)
            : base(ModbusSlave.Slave5, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingTypeSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}