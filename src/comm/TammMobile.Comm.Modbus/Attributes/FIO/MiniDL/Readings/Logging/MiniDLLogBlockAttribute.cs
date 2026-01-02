using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLogBlockAttribute : ModbusAttribute<List<MiniDLLogRecord>>
    {
        public const int MAX_REGISTRY_DIM = 65000;
        private const int MAX_MODBUS_BYTE = 80;
        private ushort logSize;

        public MiniDLLogBlockAttribute(ushort address, ModbusSlave slave, MiniDLLoggingParameters parameters, ushort logSize, IDevice device)
            : base(address, 0, slave, device)
        {
            Parameters = parameters;
            this.logSize = logSize;
            RegistryCount = GetRegistryOffset(logSize, parameters);
            Value = new List<MiniDLLogRecord>();
        }

        public static bool DoDownload(ushort startAddress, MiniDLLoggingParameters parameters)
        {
            ushort LogRegistryOffset = GetRegistryOffset(parameters);
            return startAddress + LogRegistryOffset <= MAX_REGISTRY_DIM; //Almeno un log è scaricabile
        }

        public static ushort GetDownloadLogSize(ushort startAddress, ushort remainingLogCount, MiniDLLoggingParameters @params)
        {
            if (!DoDownload(startAddress, @params))
                return 0;

            int maxLogSize = GetMaxLogSize(@params);
            ushort logRegistryOffset = GetRegistryOffset(@params);

            ushort logSize = 0;
            while (true)
            {
                if (startAddress + (logSize + 1) * logRegistryOffset <= MAX_REGISTRY_DIM && logSize < remainingLogCount && logSize < maxLogSize)
                    logSize += 1;
                else
                    break;

            }

            return logSize;
        }

        public static ushort GetDownloadRegistrySize(ushort startAddress, ushort remainingLogCount, MiniDLLoggingParameters @params)
        {
            return GetRegistryOffset(GetDownloadLogSize(startAddress, remainingLogCount, @params), @params);
        }


        public static int GetMaxLogSize(MiniDLLoggingParameters @params)
        {
            ushort logRegistryCount = GetRegistryOffset(@params);
            return MAX_MODBUS_BYTE / (logRegistryCount * 2);
        }

        public static ushort GetRegistryOffset(ushort logCount, MiniDLLoggingParameters @params)
        {
            ushort logRegistryCount = GetRegistryOffset(@params);
            return (ushort)(logCount * logRegistryCount);
        }

        public static ushort GetRegistryOffset(MiniDLLoggingParameters parameters)
        {
            ushort logRegistryCount = 0;
            logRegistryCount += 3; //Data e ora
            List<MiniDLLogParametersValue> parametersValues = new List<MiniDLLogParametersValue>
            {
               parameters.Parameter1,
               parameters.Parameter2,
               parameters.Parameter3,
               parameters.Parameter4,
               parameters.Parameter5,
               parameters.Parameter6,
               parameters.Parameter7,
               parameters.Parameter8,
               parameters.Parameter9,
               parameters.Parameter10,
            };
            foreach (MiniDLLogParametersValue parametersValue in parametersValues)
            {
                ushort regCount = GetRegistryCount(parametersValue);
                if (regCount == 0)
                    break;

                logRegistryCount += regCount;
            }


            return logRegistryCount;
        }

        private static ushort GetRegistryCount(MiniDLLogParametersValue val)
        {
            return (ushort)(val != MiniDLLogParametersValue.Undefined ? 2 : 0);
        }

        protected override void OnAcquireValue(object value)
        {
            //byte[] dataValue = (byte[])value;
            //ushort logRegistryOffset = GetRegistryOffset(Parameters);
            //ushort byteOffset = (ushort)(logRegistryOffset * 2);

            //for (int i = 1; i <= this.logSize; i++)
            //{
            //    MiniDLLogRecord log = new MiniDLLogRecord();

            //    byte[] byValue = new byte[byteOffset];
            //    System.Buffer.BlockCopy(dataValue, (i - 1) * byteOffset, byValue, 0, byteOffset);

            //    try
            //    {
            //        log.TimeStamp = ParseHelper.ParseMiniDLTimestamp(byValue);
            //    }
            //    catch (Exception ex)
            //    {
            //        TULogger.WriteError(ex, "Fail on acquire log date at:{0}", this.Address);
            //        throw MiniDLValueParseException.Create(MiniDLError.OtherError, this.ToString(), value, null, ex);
            //    }

            //    byte[] parametersData = new byte[byValue.Length - 6];
            //    System.Buffer.BlockCopy(byValue, 6, parametersData, 0, byValue.Length - 6);

            //    int parCount = 0;
            //    byte[] parData = new byte[4];
            //    foreach (MiniDLLogParametersValue parameter in Parameters)
            //    {
            //        int offSet = parCount * 4;
            //        int byteIndex = offSet + 4;

            //        if (parameter == MiniDLLogParametersValue.Undefined || byteIndex > parametersData.Length)
            //            break;

            //        System.Buffer.BlockCopy(parametersData, offSet, parData, 0, 4);

            //        if (System.BitConverter.IsLittleEndian)
            //        {
            //            SwapForBug(parData);
            //        }

            //        switch (parameter)
            //        {
            //            case MiniDLLogParametersValue.G1:
            //            case MiniDLLogParametersValue.G2:
            //            case MiniDLLogParametersValue.Vme:
            //            case MiniDLLogParametersValue.TFSmaxG1:
            //                float fValue = System.BitConverter.ToSingle(parData, 0);
            //                log.Values.Add(parameter, new MiniDLLogRecordValueItem(parameter, fValue, LogValueType.Float));
            //                break;

            //            case MiniDLLogParametersValue.Vm:
            //            case MiniDLLogParametersValue.Vb:
            //            case MiniDLLogParametersValue.TFSminG1:
            //            case MiniDLLogParametersValue.TFSmaxG2:
            //            case MiniDLLogParametersValue.TFSminG2:
            //                int iValue = System.BitConverter.ToInt32(parData, 0);
            //                log.Values.Add(parameter, new MiniDLLogRecordValueItem(parameter, iValue, LogValueType.Int));
            //                break;


            //            case MiniDLLogParametersValue.Diagn:
            //                int dValue = System.BitConverter.ToInt32(parData, 0);
            //                log.Values.Add(parameter, new MiniDLLogRecordValueItem(parameter, dValue, LogValueType.Diagnostics));
            //                break;
            //        }

            //        parCount += 1;
            //    }

            //    this.Value.Add(log);

            //}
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


        public MiniDLLoggingParameters Parameters { get; private set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.LogRecord; } }

        public override List<MiniDLLogRecord> Value { get; protected set; }
    }
}