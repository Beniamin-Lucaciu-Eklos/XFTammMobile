using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public abstract class MiniDLLoggingStatusSlaveAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingStatusSlaveAttribute(ModbusSlave slave, IDevice device)
            : base(202, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.IsActive = Value == 1;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate(exInvalidate);
        }
    }

    public class MiniDLLoggingStatusSlave3Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave3Attribute(IDevice device)
            : base(ModbusSlave.Slave3, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStatusSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStatusSlave4Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave4Attribute(IDevice device)
            : base(ModbusSlave.Slave4, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStatusSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStatusSlave5Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave5Attribute(IDevice device)
            : base(ModbusSlave.Slave5, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingStatusSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}