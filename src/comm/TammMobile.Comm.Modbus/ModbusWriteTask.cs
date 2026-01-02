
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using Tsm;
using System.Collections;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Comm.Modbus
{
    internal class ModbusWriteTask : TrnTask<ModbusFieldBase[]>
    {
        private IDevice _device;
        private Tsm.ModBus.ModBusSecureConnection _connection;
        private ModbusFieldBase[] _attributes;

        public ModbusWriteTask(IDevice device, Tsm.ModBus.ModBusSecureConnection connection, params ModbusFieldBase[] attributes)
            : base("")
        {
            _device = device;
            _connection = connection;
            _attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<ModbusFieldBase[]>> DoWork()
        {
            try
            {
                if (_device.Model.Kind == DeviceModelKind.FiorentiniExplorerMiniDL
                    || _device.Model.Kind == DeviceModelKind.FiorentiniExplorerMiniEvcd)
                    await ProcessMiniDLAttributes();
                else
                    throw new NotImplementedException("Unmanaged Modbus Device " + _device.Model.Kind.ToString());

                return new TrnTaskOutcome<ModbusFieldBase[]>(_attributes);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return new TrnTaskOutcome<ModbusFieldBase[]>(ex);
            }
        }

        private async Task ProcessMiniDLAttributes()
        {
            foreach (var attribute in _attributes)
            {
                try
                {
                    //switch (attribute.RegisterType)
                    //{
                    //    case ModbusRegisterType.Char:
                    //        {
                    //            string textValue = (string)attribute.Value;
                    //            textValue = (textValue == null ? string.Empty : textValue);
                    //            byte[] byTextValue = Encoding.ASCII.GetBytes(textValue);
                    //            byte[] byToWrite = new byte[attribute.RegistryCount];
                    //            System.Buffer.BlockCopy(byTextValue, 0, byToWrite, 0, byTextValue.Length);
                    //            for (int i = 0; i < attribute.RegistryCount; i += 2)
                    //            {
                    //                byte swap = byToWrite[i];
                    //                byToWrite[i] = byToWrite[i + 1];
                    //                byToWrite[i + 1] = swap;
                    //            }

                    //            _connection.Write(attribute.Address, byToWrite);
                    //            LogActivity(attribute, byToWrite);
                    //            break;
                    //        }

                    //    case ModbusRegisterType.Uint:
                    //        Tsm.ModBus.ModbusRegister<uint> regUInt = new Tsm.ModBus.ModbusRegister<uint>(attribute.Address);
                    //        ushort uintValue = Convert.ToUInt16(attribute.Value);
                    //        regUInt.Write(_connection, uintValue);
                    //        LogActivity(attribute, uintValue);
                    //        break;

                    //    case ModbusRegisterType.Long:
                    //        Tsm.ModBus.ModbusRegister<long> regLong = new Tsm.ModBus.ModbusRegister<long>(attribute.Address);
                    //        regLong.Write(_connection, (int)attribute.Value);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.ULong:
                    //        Tsm.ModBus.ModbusRegister<long> regULong = new Tsm.ModBus.ModbusRegister<long>(attribute.Address);
                    //        regULong.Write(_connection, (int)attribute.Value);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.Float:
                    //        await WriteFloatReg((byte)attribute.Slave, attribute.Address, _connection, (float)attribute.Value);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.DateTime:
                    //        WriteDate(attribute);
                    //        break;

                    //    case ModbusRegisterType.Time:
                    //        await WriteModemWakeUp(attribute);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.Sensor1Alarm:
                    //        await WriteSensorAlarm((byte)attribute.Slave, attribute.Address, attribute.RegistryCount, attribute.Value, MiniDLAlarmId.G1);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.Sensor2Alarm:
                    //        await WriteSensorAlarm((byte)attribute.Slave, attribute.Address, attribute.RegistryCount, attribute.Value, MiniDLAlarmId.G2);
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.Unicode:
                    //        byte[] byUni = Encoding.Unicode.GetBytes((string)attribute.Value);
                    //        _connection.Write(attribute.Address, SwapChars(byUni));
                    //        LogActivity(attribute, attribute.Value);
                    //        break;

                    //    case ModbusRegisterType.Hour:
                    //        Tsm.ModBus.ModbusRegister<uint> regHH = new Tsm.ModBus.ModbusRegister<uint>((byte)attribute.Slave, attribute.Address);
                    //        TimeSpan ts = (TimeSpan)attribute.Value;
                    //        ushort vhh = Convert.ToUInt16(ts.Hours);
                    //        regHH.Write(_connection, vhh);
                    //        LogActivity(attribute, vhh);
                    //        break;

                    //    case ModbusRegisterType.ByteArray:
                    //        {
                    //            byte[] byToWrite = ((IModbusByteArray)attribute.Value).GetBytes();
                    //            _connection.Write(attribute.Address, byToWrite);
                    //            LogActivity(attribute, byToWrite);
                    //            break;
                    //        }

                    //    case ModbusRegisterType.CommandWithResult:
                    //        ushort valueToWrite = Convert.ToUInt16(attribute.Value, CultureInfo.InvariantCulture);
                    //        Tsm.ModBus.ModbusRegister<uint> regCmd = new Tsm.ModBus.ModbusRegister<uint>(attribute.Address);
                    //        regCmd.Write(_connection, valueToWrite);
                    //        Thread.Sleep(2000);
                    //        ushort commandResult = 0xffff;
                    //        try
                    //        {
                    //            commandResult = regCmd.Read(_connection);
                    //            TrnLogger.Instance.WriteInfo($"Successfully written Command:{attribute.ToString()} - value:{valueToWrite} - Result from device:{commandResult}");
                    //        }
                    //        catch
                    //        {
                    //            TrnLogger.Instance.WriteInfo($"ERROR - Successfully written Command:{attribute.ToString()} - value:{valueToWrite} but unable to read the result from device");
                    //            throw;
                    //        }

                    //        attribute.AcquireValue(commandResult);
                    //        ((IModbusFIOCommandResultEvaluator)attribute).CheckResult();
                    //        break;

                    //    default:
                    //        throw new InvalidOperationException("Invalid RegisterType " + attribute.RegisterType.ToString());
                    //}
                }
                catch (Exception ex)
                {
                    attribute.AcquireValue(ex);
                    TrnLogger.Instance.WriteError("Unexpected error when writing:{0} - value:{1} - error{2}", attribute.ToString(), attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                }
            }
        }

        private async Task WriteSensorAlarm(byte slave, ushort regAdr, ushort arLen, object value, MiniDLAlarmId signalId)
        {
            MiniDLAlarmThresholds sAlarmSet = (MiniDLAlarmThresholds)value;

            ushort startAddress = regAdr;
            ushort startAddressWrite = regAdr;
            Tsm.ModBus.ModbusRegister<uint> mbrEventMask;
            Tsm.ModBus.ModbusRegister<uint> mbrAlarmMask;

            ushort stepReg = arLen;
            bool bFound = false;
            uint sid;

            Tsm.ModBus.ModbusRegister<uint> mbrSignId;

            while ((!bFound) && (startAddress <= 440))
            {

                //mbrSignId = new Tsm.ModBus.ModbusRegister<uint>(slave, startAddress, stepReg);
                //sid = mbrSignId.Read(_connection);

                //if (sid == (uint)signalId)
                //{
                //    startAddressWrite = startAddress;
                //    bFound = true;
                //}

                //startAddress = (ushort)(startAddress + stepReg);
            }

            if (bFound)
            {
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 1), _connection, sAlarmSet.FaultHigh.ThresholdValue);
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 3), _connection, sAlarmSet.AlarmHighHigh.ThresholdValue);
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 5), _connection, sAlarmSet.AlarmHigh.ThresholdValue);
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 7), _connection, sAlarmSet.AlarmLow.ThresholdValue);
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 9), _connection, sAlarmSet.AlarmLowLow.ThresholdValue);
                await WriteFloatReg(slave, (ushort)(startAddressWrite + 11), _connection, sAlarmSet.FaultLow.ThresholdValue);

                //mbrEventMask = new Tsm.ModBus.ModbusRegister<uint>(slave, (ushort)(startAddressWrite + 15), arLen);
                //mbrAlarmMask = new Tsm.ModBus.ModbusRegister<uint>(slave, (ushort)(startAddressWrite + 16), arLen);

                //await WriteSensorMask(sAlarmSet, mbrEventMask, mbrAlarmMask);
            }
            else
            {
                startAddress = regAdr;
                bFound = false;

                //while ((!bFound) && (startAddress <= 440))
                //{
                //    mbrSignId = Tsm.ModBus.ModbusRegister<uint>(slave, startAddress, arLen);
                //    sid = mbrSignId.Read(_connection);

                //    if (sid == (uint)MiniDLAlarmId.NotSet)
                //    {
                //        mbrSignId.Write(_connection, (ushort)signalId);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 1), _connection, sAlarmSet.FaultHigh.ThresholdValue);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 3), _connection, sAlarmSet.AlarmHighHigh.ThresholdValue);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 5), _connection, sAlarmSet.AlarmHigh.ThresholdValue);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 7), _connection, sAlarmSet.AlarmLow.ThresholdValue);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 9), _connection, sAlarmSet.AlarmLowLow.ThresholdValue);
                //        await WriteFloatReg(slave, (ushort)(startAddress + 11), _connection, sAlarmSet.FaultLow.ThresholdValue);

                //        mbrEventMask = new Tsm.ModBus.ModbusRegister<uint>(slave, (ushort)(startAddress + 15), arLen);
                //        mbrAlarmMask = new Tsm.ModBus.ModbusRegister<uint>(slave, (ushort)(startAddress + 16), arLen);

                //        await WriteSensorMask(sAlarmSet, mbrEventMask, mbrAlarmMask);

                //        bFound = true;
                //    }

                //    startAddress = (ushort)(startAddress + stepReg);
                //}
            }
        }

        private async Task WriteSensorMask(MiniDLAlarmThresholds sAlarmSet, Tsm.ModBus.ModbusRegister<uint> mbrEventMask, Tsm.ModBus.ModbusRegister<uint> mbrAlarmMask)
        {

            BitArray bitAlarm = new BitArray(16);
            BitArray bitEvent = new BitArray(16);

            bitAlarm[0] = sAlarmSet.FaultLow.AlarmEnabled;
            bitEvent[0] = sAlarmSet.FaultLow.EventEnabled;
            bitAlarm[1] = sAlarmSet.AlarmLowLow.AlarmEnabled;
            bitEvent[1] = sAlarmSet.AlarmLowLow.EventEnabled;
            bitAlarm[2] = sAlarmSet.AlarmLow.AlarmEnabled;
            bitEvent[2] = sAlarmSet.AlarmLow.EventEnabled;
            bitAlarm[3] = sAlarmSet.AlarmHigh.AlarmEnabled;
            bitEvent[3] = sAlarmSet.AlarmHigh.EventEnabled;
            bitAlarm[4] = sAlarmSet.AlarmHighHigh.AlarmEnabled;
            bitEvent[4] = sAlarmSet.AlarmHighHigh.EventEnabled;
            bitAlarm[5] = sAlarmSet.FaultHigh.AlarmEnabled;
            bitEvent[5] = sAlarmSet.FaultHigh.EventEnabled;

            //Array TMP = new Array[16];
            //bitEvent.CopyTo(TMP , 0);
            //Array.Reverse(TMP);
            //TMP.CopyTo(bitEvent, 0);

            byte[] bAlarm = new byte[2];
            byte[] bEvent = new byte[2];

            bitAlarm.CopyTo(bAlarm, 0);
            bitEvent.CopyTo(bEvent, 0);

            ushort _iAlarm = BitConverter.ToUInt16(bAlarm, 0);
            ushort _iEvent = BitConverter.ToUInt16(bEvent, 0);

            await mbrAlarmMask.WriteAsync(_connection, _iAlarm);
            await mbrEventMask.WriteAsync(_connection, _iEvent);
        }

        private async Task WriteFloatReg(byte slave, ushort nReg, Tsm.ModBus.ModBusChannel mbc, float val)
        {
            Tsm.ModBus.ModBusRegister.Float mbrRegS = new Tsm.ModBus.ModBusRegister.Float(slave, nReg);
            await mbrRegS.WriteAsync(mbc, val);
        }

        private async Task WriteModemWakeUp(ModbusFieldBase attribute)
        {
            TimeSpan tsWakeUp = (TimeSpan)attribute.Value;
            Tsm.ModBus.ModbusRegister<uint> regUint;
            ushort address = attribute.Address;
            byte slave = (byte)attribute.Slave;

            //regUint = new Tsm.ModBus.ModbusRegister<uint>(slave, address);
            //await regUint.WriteAsync(_connection, (ushort)tsWakeUp.Hours);
            //address++;
            //regUint = new Tsm.ModBus.ModbusRegister<uint>(slave, address);
            //await regUint.WriteAsync(_connection, (ushort)tsWakeUp.Minutes);
        }

        private void WriteDate(ModbusFieldBase attribute)
        {
            ushort[] dateAsUshort = { 0, 0, 0, 0, 0, 0, 7 };

            DateTime dtWrt = Convert.ToDateTime(attribute.Value);
            dateAsUshort[0] = (ushort)dtWrt.Year;
            dateAsUshort[1] = (ushort)dtWrt.Month;
            dateAsUshort[2] = (ushort)dtWrt.Day;
            dateAsUshort[3] = (ushort)dtWrt.Hour;
            dateAsUshort[4] = (ushort)dtWrt.Minute;
            dateAsUshort[5] = (ushort)dtWrt.Second;

            Tsm.ModBus.ModbusRegister<uint> mbReg;

            ushort address = attribute.Address;

            //for (int i = 0; i <= attribute.RegistryCount; i++)
            //{
            //    mbReg = new Tsm.ModBus.ModbusRegister<uint>(address);
            //    address++;

            //    mbReg.Write(_connection, dateAsUshort[i]);
            //}

            LogActivity(attribute, dateAsUshort);
        }

        private byte[] SwapChars(byte[] arSwap)
        {
            for (int i = 0; i < arSwap.Length; i += 2)
            {
                byte swap = arSwap[i];
                arSwap[i] = arSwap[i + 1];
                arSwap[i + 1] = swap;
            }
            return arSwap;
        }

        private void LogActivity(ModbusFieldBase attribute, object value)
        {
            TrnLogger.Instance.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(),
                                value.ValueToString(attribute.ValueType == typeof(string)));
        }

        protected override ModbusFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
