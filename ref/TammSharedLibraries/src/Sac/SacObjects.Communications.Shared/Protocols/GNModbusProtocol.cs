using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.GnModbusInfo;

namespace SACObjects.Communications.Protocols
{
    public class GNModbusProtocol : ModbusProtocol
    {
        private int timeOut = 10000;
        public List<ModuleDescriptor> moduleDescriptors;
        public byte remoteAddress;

        public GNModbusProtocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.RTU)
        {
            //Assegnato durante la creazione del Wrapper
            //_device = socketDev;
            protoc = Protocolli.GNMODBUS;
            cmod = StrategyMode.GPRS_Inbound; //Verificare

            moduleDescriptors = new List<ModuleDescriptor>();
            moduleDescriptors.Add(new ModuleDescriptor(Module.GlobalRegisters, 0));

            RX_TIMEOUT_MS = 50000;
            COMMUNICATION_TRIES = 1;
        }

        public void updateLinesModuleDescriptors(byte[] addresses)
        {
            updateModuleDescriptors(addresses, Module.LineA);
        }

        public void updateLoggersModuleDescriptors(byte[] addresses)
        {
            updateModuleDescriptors(addresses, Module.LoggerA);
        }

        private void updateModuleDescriptors(byte[] addresses, Module baseModule)
        {
            if (addresses.Length != 16)
            {
                throw new Exception("Invalid addresses length");
            }

            uint currAdd;
            Module currModule;
            for (int i = 0; i < 4; i++)
            {
                currAdd = UintHelper.ByteArrToUInt(addresses, (uint)(4 * i), 4);
                LoggerManager.Debug("currAdd =  {0} (0x{0:X})", currAdd);
                if (currAdd != 0xFFFFFFFF)
                {
                    currModule = (Module)Enum.Parse(typeof(Module), Enum.GetName(typeof(Module), (uint)(Convert.ToUInt32(baseModule) + i)));
                    LoggerManager.Debug("currModule =  {0}", currModule.ToString());
                    moduleDescriptors.Add(new ModuleDescriptor(currModule, currAdd));
                }
            }
        }

        public void dumpModules()
        {
            LoggerManager.Debug("Sono presenti {0} modules", moduleDescriptors.Count);
            foreach (ModuleDescriptor md in moduleDescriptors)
            {
                LoggerManager.Debug("Module {0}:   baseAddress = {1}", md.module.ToString(), md.baseAddress);
            }
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            identifData.cost = Costruttore.GASNATURAL;

            MeterCommunicationResult comRes = MeterCommunicationResult.OK_OK;

            byte[] receivedBytes;
            //Receive senza lunghezza o limiti
            if (_device.Receive(out receivedBytes, timeOut) > 2)
                remoteAddress = receivedBytes[2];
            else
                throw new InvalidOperationException("Not enough data from device");

            //provo a laggere il serial number dell'apparato
            receivedBytes = ReadObject(Module.GlobalRegisters, GNObjName.Sn_dev_1_1);
            identifData.idtlt = UintHelper.ByteArrToUInt(receivedBytes, 0, 4).ToString();

            LoggerManager.Debug($"Detected SerialData {identifData.idtlt} with RemoteAddress = {remoteAddress}");

            return comRes;
        }


        public ModuleDescriptor getModuleDescriptor(Module module)
        {
            ModuleDescriptor md = moduleDescriptors.First(m => m.module == module);
            if (md == null)
            {
                throw new Exception("Module " + module + " not present");
            }
            return md;
        }

        public GNModbusObjectDescriptor getObjectDescriptor(ModuleDescriptor md, GNObjName objName)
        {
            if (md == null)
            {
                throw new Exception("Module not present");
            }
            if ((md.module != Module.GlobalRegisters) && (md.baseAddress == 0))
            {
                throw new Exception("Invalid base address for module " + md.module);
            }
            IReadOnlyCollection<GNModbusObjectDescriptor> currList = null;
            if (md.module == Module.GlobalRegisters)
            {
                currList = GnModbusInfo.GlobalObjects;
            }
            if ((Convert.ToUInt64(Module.LineA) <= Convert.ToUInt64(md.module)) && (Convert.ToUInt64(md.module) <= Convert.ToUInt64(Module.LineD)))
            {
                currList = GnModbusInfo.LineaObjects;
            }
            if ((Convert.ToUInt64(Module.LoggerA) <= Convert.ToUInt64(md.module)) && (Convert.ToUInt64(md.module) <= Convert.ToUInt64(Module.LoggerD)))
            {
                currList = GnModbusInfo.LoggerObjects;
            }
            GNModbusObjectDescriptor objDesc = currList.First(od => od.objName == objName);
            if (objDesc == null)
            {
                throw new Exception("Invalid object name " + objName);
            }
            return objDesc;
        }

        //public byte[] ReadObject(Module module, GNObjName objName)
        //{
        //    ModuleDescriptor md = getModuleDescriptor(module);
        //    GNModbusObjectDescriptor objDesc = getObjectDescriptor(md, objName);
        //    return ReadObject(md, objDesc);
        //}

        //public byte[] ReadObject(ModuleDescriptor md, GNModbusObjectDescriptor objDesc)
        //{
        //    byte[] receivedBytes;
        //    ushort addr = (ushort)(md.baseAddress + objDesc.offsetAddress);
        //    ushort numbOfRegs = (ushort)(objDesc.size / 2);
        //    receivedBytes = ReadRegisters(remoteAddress, addr, numbOfRegs);
        //    if (receivedBytes == null)
        //    {
        //        //Probabilmente è scaduto il timeout lancio una eccezione
        //        throw new Exception(string.Format("Received null data"));
        //    }
        //    return receivedBytes;
        //}

        public byte[] ReadObject(Module module, GNObjName objName)
        {
            ModuleDescriptor md = getModuleDescriptor(module);
            GNModbusObjectDescriptor objDesc = getObjectDescriptor(md, objName);
            return ReadObject(md, objDesc);
        }

        public byte[] ReadObject(ModuleDescriptor md, GNModbusObjectDescriptor objDesc)
        {
            byte[] receivedBytes;
            ushort addr = (ushort)(md.baseAddress + objDesc.offsetAddress);
            ushort numbOfRegs = (ushort)(objDesc.size / 2);
            receivedBytes = ReadHoldingRegisters(remoteAddress, addr, numbOfRegs);
            if (receivedBytes == null)
            {
                //Probabilmente è scaduto il timeout lancio una eccezione
                throw new TimeoutException("Received null data");
            }
            return receivedBytes;
        }

        public byte[] ReadSamples(ModuleDescriptor md, GNModbusObjectDescriptor objDesc, uint sampleIndex, uint sampleNumber)
        {
            byte[] receivedBytes;
            ushort numbOfRegs = (ushort)((objDesc.size * sampleNumber) / 2);
            //ushort addr = (ushort)(md.baseAddress + objDesc.offsetAddress + sampleIndex * ModuleDescriptor.LOGGER_MODULE_LEN);
            ushort addr = (ushort)(md.baseAddress + objDesc.offsetAddress + sampleIndex * md.moduleLen); //Così è generale, ma ha senso solo per il Logger.
            receivedBytes = ReadHoldingRegisters(remoteAddress, addr, numbOfRegs);
            if (receivedBytes == null)
            {
                //Probabilmente è scaduto il timeout lancio una eccezione
                throw new Exception(string.Format("Received null data"));
            }
            return receivedBytes;
        }

        public void WriteObject(Module module, GNObjName objName, byte[] bytes)
        {
            ModuleDescriptor md = getModuleDescriptor(module);
            GNModbusObjectDescriptor objDesc = getObjectDescriptor(md, objName);
            WriteObject(md, objDesc, bytes);
        }

        public void WriteObject(ModuleDescriptor md, GNModbusObjectDescriptor objDesc, byte[] bytes)
        {
            if (objDesc.size == bytes.Length)
            {
                ushort addr = (ushort)(md.baseAddress + objDesc.offsetAddress);
                //ushort numbOfRegs = (ushort)(objDesc.size / 2);
                //WriteRegisters(remoteAddress, addr, bytes);
                bool bResult = WriteRegisters(remoteAddress, addr, bytes);
                if (!bResult)
                {
                    //Anzichè tornare con false lancio un'eccezione perché non desidero continuare con la strategia
                    //throw new Exception(string.Format("Write registers failed for {0}", MapErrorCode(errorCode)));
                    throw new ModbusCommunicationException(string.Format("Write registers failed for {0}", MapErrorCode()), ErrorCode);
                }
            }
            else
            {
                throw new Exception(string.Format("Invalid data len. Field size = {0} and data len = {1}", objDesc.size, bytes.Length));
            }
        }


        public override void EndSession(bool waitForAnswer)
        {
            CloseCommunication();
            LoggerManager.Debug("Closing GNModbusProtocol: {0} packet sent, {1} packet received", traficMeter.Tx, traficMeter.Rx);
        }
    }
}
