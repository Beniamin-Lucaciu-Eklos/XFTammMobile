using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Helpers;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLogRecordAttribute : ModbusAttribute<MiniDLLogRecord>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogRecordAttribute(ushort address, ModbusSlave slave, MiniDLLoggingType loggingType, MiniDLLoggingParameters parameters, IDevice device)
            : base(address, 0, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            LoggingType = loggingType;
            Parameters = parameters;
            RegistryCount = GetRegistryOffset(LoggingType, Parameters);
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLLogRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public static ushort GetRegistryOffset(MiniDLLoggingType loggingType, MiniDLLoggingParameters parameters)
        {
            throw new NotImplementedException();
            const ushort DateTimeRegistryCount = 3;
            ushort logRegistryCount = DateTimeRegistryCount;

            //foreach (MiniDLLogParametersValue parameter in parameters)
            //{
            //    ushort regCount = GetRegistryCount(loggingType, parameter);
            //    if (regCount == 0)
            //        break;

            //    logRegistryCount += regCount;
            //}


            return logRegistryCount;
        }

        private static ushort GetRegistryCount(MiniDLLoggingType loggingType, MiniDLLogParametersValue parametersValues)
        {
            switch (parametersValues)
            {
                case MiniDLLogParametersValue.G1:
                case MiniDLLogParametersValue.G2:
                    return (ushort)(loggingType == MiniDLLoggingType.MeanValue ? 2 : 8);

                case MiniDLLogParametersValue.Undefined:
                    return 0;

                default:
                    return 2;
            }
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new MiniDLLogRecord();

            byte[] byValue = (byte[])value;

            try
            {
                Value.TimeStamp = ParseHelper.ParseMiniDLTimestamp(byValue);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex, $"Fail on acquire log date at:{Address}");
                Value.TimeStamp = DateTime.MinValue;
            }

            try
            {
                byte[] parametersData = new byte[byValue.Length - 6];
                Buffer.BlockCopy(byValue, 6, parametersData, 0, byValue.Length - 6);

                AcquireParametersData(parametersData);
            }
            catch (Exception ex)
            {
                throw MiniDLValueParseException.Create(ex.Message, ex);
            }
        }

        private void AcquireParametersData(byte[] parametersData)
        {
            int offset = 0;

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

            foreach (MiniDLLogParametersValue parametersValue in parametersValues)
            {
                if (parametersValue == MiniDLLogParametersValue.Undefined)
                    break;

                offset = AcquireParameterData(parametersValue, parametersData, offset);
            }
        }

        private int AcquireParameterData(MiniDLLogParametersValue parameter, byte[] parametersData, int offset)
        {
            MiniDLLogRecordValueItem valueItem = null;

            switch (parameter)
            {
                case MiniDLLogParametersValue.G1:
                case MiniDLLogParametersValue.G2:
                    valueItem = new MiniDLLogRecordValueItem(parameter, LoggingType, LogValueType.Float);

                    if (LoggingType == MiniDLLoggingType.MeanValue)
                    {
                        valueItem.Value = BitConverter.ToSingle(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                        offset += 4;
                    }
                    else
                    {
                        FillParameterStatisticalValues(valueItem, parametersData, offset);
                        offset += 16;
                    }

                    break;

                case MiniDLLogParametersValue.Vme:
                case MiniDLLogParametersValue.TFSmaxG1:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingType.MeanValue, LogValueType.Float);
                    valueItem.Value = BitConverter.ToSingle(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                case MiniDLLogParametersValue.Vm:
                case MiniDLLogParametersValue.Vb:
                case MiniDLLogParametersValue.TFSminG1:
                case MiniDLLogParametersValue.TFSmaxG2:
                case MiniDLLogParametersValue.TFSminG2:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingType.MeanValue, LogValueType.Int);
                    valueItem.Value = BitConverter.ToInt32(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                case MiniDLLogParametersValue.Diagn:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingType.MeanValue, LogValueType.Diagnostics);
                    valueItem.Value = BitConverter.ToInt32(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                default:
                    throw new ArgumentException("Invalid parameter: " + parameter.ToString());
            }

            Value.Values.Add(parameter, valueItem);

            return offset;
        }

        private byte[] ExtractParameterMeanValueBytes(byte[] parametersData, int offset)
        {
            byte[] parameterData = new byte[4];

            Buffer.BlockCopy(parametersData, offset, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);

            return parameterData;
        }

        private void FillParameterStatisticalValues(MiniDLLogRecordValueItem valueItem, byte[] parametersData, int offset)
        {
            byte[] parameterData = new byte[4];

            Buffer.BlockCopy(parametersData, offset, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MeanValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 4, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MaximumValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 8, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MinimumValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 12, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.StandardDeviation = BitConverter.ToSingle(parameterData, 0);
        }

        private void SwapForBug(byte[] a)
        {
            byte t;

            t = a[0];
            a[0] = a[2];
            a[2] = t;

            t = a[1];
            a[1] = a[3];
            a[3] = t;
        }

        public MiniDLLoggingType LoggingType { get; private set; }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public override MiniDLLogRecord Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.LogRecord; } }
    }
}