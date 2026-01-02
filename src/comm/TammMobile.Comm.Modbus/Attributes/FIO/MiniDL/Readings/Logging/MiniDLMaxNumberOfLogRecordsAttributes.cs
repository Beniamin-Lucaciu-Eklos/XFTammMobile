using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLMaxNumberOfLogRecordsBaseAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLMaxNumberOfLogRecordsBaseAttribute(ModbusSlave slave, IDevice device)
            : base(217, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.MaxNumberOfRecords = Value;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.MaxNumberOfRecords);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> writingSettings = valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave);
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).SetValue(writingSettings.Value, writingSettings.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate();
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave3Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave3Attribute(IDevice device)
            : base(ModbusSlave.Slave3, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave4Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave4Attribute(IDevice device)
            : base(ModbusSlave.Slave4, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave5Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave5Attribute(IDevice device)
            : base(ModbusSlave.Slave5, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}