using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLoggingParametersSlaveAttribute : ModbusAttribute<IModbusByteArray>, IModbusByteArray
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingParametersSlaveAttribute(ModbusSlave slave, IDevice device)
            : this(219, 10, slave, device)
        {
        }

        public MiniDLLoggingParametersSlaveAttribute(ushort address, ushort count, ModbusSlave slave, IDevice device)
            : base(address, count, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Parameters = new MiniDLLoggingParameters();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingParametersSlaveAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;

            Parameters.Parameter1 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 0);
            Parameters.Parameter2 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 2);
            Parameters.Parameter3 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 4);
            Parameters.Parameter4 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 6);
            Parameters.Parameter5 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 8);
            Parameters.Parameter6 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 10);
            Parameters.Parameter7 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 12);
            Parameters.Parameter8 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 14);
            Parameters.Parameter9 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 16);
            Parameters.Parameter10 = (MiniDLLogParametersValue)BitConverter.ToInt16(byValue, 18);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            Parameters.AssignFrom(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.Parameters);
            SetValue((IModbusByteArray)this);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            ITMDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.Parameters.AssignFrom(Parameters);
            settings.SetValueExceptionIfNeeded(ValueException);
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

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ByteArray; } }

        public override IModbusByteArray Value
        {
            get { return this; }
            protected set { /* intentionally empty */ }
        }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public byte[] GetBytes()
        {
            List<byte> bytes = new List<byte>();

            List<MiniDLLogParametersValue> parametersValues = new List<MiniDLLogParametersValue>
            {
               Parameters.Parameter1,
               Parameters.Parameter2,
               Parameters.Parameter3,
               Parameters.Parameter4,
               Parameters.Parameter5,
               Parameters.Parameter6,
               Parameters.Parameter7,
               Parameters.Parameter8,
               Parameters.Parameter9,
               Parameters.Parameter10,
            };

            foreach (var parameter in parametersValues)
            {
                byte[] byParamValue;

                ushort paramValue = (ushort)parameter;
                if (paramValue != 0)
                    byParamValue = BitConverter.GetBytes(paramValue);
                else
                    byParamValue = new byte[2];

                bytes.AddRange(byParamValue);
            }

            return bytes.ToArray();
        }
    }

    public class MiniDLLoggingParametersSlave3Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave3Attribute(IDevice device)
            : base(ModbusSlave.Slave3, device)
        {
        }

        public static new TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingParametersSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingParametersSlave4Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave4Attribute(IDevice device)
            : base(ModbusSlave.Slave4, device)
        {
        }

        public static new TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingParametersSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingParametersSlave5Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave5Attribute(IDevice device)
            : base(ModbusSlave.Slave5, device)
        {
        }

        public static new TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLoggingParametersSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}