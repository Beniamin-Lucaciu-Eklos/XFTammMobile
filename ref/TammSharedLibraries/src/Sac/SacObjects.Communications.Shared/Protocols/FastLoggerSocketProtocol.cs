using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.FastLoggerInfo;
using static SACObjects.Communications.DataManagers.ModbusInfo;

namespace SACObjects.Communications.Protocols
{
    public class FastLoggerSocketProtocol : ModbusProtocol
    {
        public const int MAX_NUM_REG_PER_BLOCK = 120;

        private byte rtuModbusAddress = 0xFF;

        public FastLoggerSocketProtocol(IBaseDevice currentDevice) : base(currentDevice, ModbusProtocolWrapper.TCP)
        {
            protoc = Protocolli.FAST_MODBUS;
            RX_TIMEOUT_MS = 3000000;
            COMMUNICATION_TRIES = 1;
        }

        public override void EndSession(bool waitForAnswer)
        {
            bool written = ForceSingleCoilObject(FastLoggerObjectID.EndOfSession, 0xFF00);
            if (!written)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Communication session was not correctly closed");
            }

            CloseCommunication();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);
            _device.sHeaderLog = identifData.idtlt;
            //this.identifData = identifData;

            //Su connessione Periferica-Centro il Centro effettua una lettura virtuale in area HR della password e
            //dell’indirizzo completo della RTU, utilizzando l’UI ModBus riservato 0xFF. Se la lettura non dà
            //luogo ad eccezioni e la RTU viene identificata, l’accesso è riuscito. Segue l’autenticazione.
            //Codice funzione: 0x03
            //Registro Start: 65007
            //Trama Registri: 1 registro (Indirizzo completo, di cui il byte meno significativo coincide con l’UI
            //Modbus) + 8 registri (password da 16 caratteri, se più corta completata con 0x00)
            //Esempio: Identificazione della RTU id=”1” and password entrante=blank
            //TX: 00 00 00 00 00 06 FF 03 FD EF 00 09
            //RX: 00 00 00 00 00 15 FF 03 12 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00

            try
            {
                FastLoggerAnswer loggerAnswer = ReadObject(FastLoggerObjectID.Identification);
                if (loggerAnswer == null)
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Device not identified");
                    return EsitoComunicazione;
                }

                IdentificationAnswer identificationAnswer = FastLoggerDataManager.GetIdentificationData(loggerAnswer);
                identifData.idtlt = identificationAnswer.rtuAddress;
                rtuModbusAddress = identificationAnswer.rtuModbudsAddress;
                _device.sHeaderLog = identificationAnswer.rtuAddress;

                //Adesso devo fare la autenticazione. Per farla mi serve la password, la prendo da anagrafica
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Not present in cache");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }
                LoggerManager.Debug($"ID {identifData.idtlt} Device identified");
                identifData.cost = anagrafica.COST;

                byte[] sacToRtuPwd = new byte[16];
                if (string.IsNullOrEmpty(anagrafica.Profile.PSW0))
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Password not found");
                    return MeterCommunicationResult.KO_SecurityError;
                }

                string emptyPwd = StringByteHelper.ByteArrayToString(Encoding.ASCII.GetBytes("emptypwd"));
                if (anagrafica.Profile.PSW0 == emptyPwd)
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Password not initialized");
                    return MeterCommunicationResult.KO_SecurityError;
                }

                byte[] pwd = StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0);
                Array.Copy(pwd, sacToRtuPwd, pwd.Length);

                bool written = WriteObject(FastLoggerObjectID.Authentication, sacToRtuPwd);
                if (!written)
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Device not authenticated");
                    return MeterCommunicationResult.KO_SecurityError;
                }

                LoggerManager.Debug($"ID {identifData.idtlt} Device authenticated");

                return MeterCommunicationResult.OK_OK;
            }
            catch (Exception)
            {
                LoggerManager.Info($"Device connected on {_device.LocalAddress} from {_device.RemoteAddress} not identified!");
                return MeterCommunicationResult.KO_MalformedPacket;
            }
        }

        public FastLoggerAnswer ReadObject(FastLoggerObjectID objId)
        {
            FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.GetLogicalObject(objId);
            if (memoryObject == null)
                return null;

            return ReadObject(memoryObject);
        }

        public FastLoggerAnswer ReadObject(FastLoggerLogicalObject memoryObject)
        {
            ModbusFunction function = FastLoggerObjectInfo.GetFunctionToRead(memoryObject.modbusArea);

            int readRegisters = 0;
            int missingRegisters;
            int registersToRead;
            int startReadingRegister;
            byte[] answer;
            FastLoggerAnswer loggerAnswer = null;
            while (readRegisters < memoryObject.fieldRegisterLength)
            {
                missingRegisters = memoryObject.fieldRegisterLength - readRegisters;
                registersToRead = Math.Min(missingRegisters, MAX_NUM_REG_PER_BLOCK);
                startReadingRegister = memoryObject.fieldRegisterAddress + readRegisters;
                answer = ReadRegisters(function, rtuModbusAddress, (ushort)startReadingRegister, (ushort)registersToRead);
                if (answer == null)
                    return loggerAnswer;

                if (loggerAnswer == null)
                    loggerAnswer = new FastLoggerAnswer(memoryObject.objectId, answer);
                else
                    loggerAnswer.AddBuffer(answer);
                readRegisters += registersToRead;
            }
            loggerAnswer?.Dump(anagrafica?.IDTLT);
            return loggerAnswer;
        }

        public byte[] ReadHoldingRegisters(ushort startRegister, ushort registries)
        {
            return ReadRegisters(ModbusFunction.ReadHoldingRegisters, rtuModbusAddress, startRegister, registries);
        }


        /// <summary>
        /// Scrittura sul dispositivo di un oggetto formato da uno o più registri. 
        /// Utilizza la funzione modbus 0x10: Preset multiple registers.
        /// </summary>
        /// <param name="objId">Identificativo FastLoggerObjectID dell'oggetto da scrivere</param>
        /// <param name="buffer">Sequenza di byte da scrivere</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        //public bool writeObject(FastLoggerObjectID objId, byte[] buffer)
        //{
        //    FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.getLogicalObject(objId);
        //    if (memoryObject == null)
        //        return false;

        //    if (buffer == null)
        //        return false;

        //    int expectedBufferLength = memoryObject.fieldRegisterLength * 2;

        //    if (buffer.Length != expectedBufferLength)
        //    {
        //        LoggerManager.Warn($"Length mismatch for object {memoryObject}. Expected buffer length:{expectedBufferLength} real buffer length:{buffer.Length}");
        //        return false;
        //    }

        //    ModbusFunction function = FastLoggerObjectInfo.getFunctionToWrite(memoryObject.modbusArea);
        //    return WriteRegisters(function, rtuModbusAddress, memoryObject.fieldRegisterAddress, buffer);   
        //}

        public bool WriteObject(FastLoggerObjectID objId, byte[] buffer)
        {
            FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.GetLogicalObject(objId);
            if (memoryObject == null)
                return false;

            if (buffer == null)
                return false;

            int expectedBufferLength = memoryObject.fieldRegisterLength * 2;

            if (buffer.Length != expectedBufferLength)
            {
                LoggerManager.Warn($"Length mismatch for object {objId}. Expected buffer length:{expectedBufferLength} real buffer length:{buffer.Length}");
                return false;
            }

            ModbusFunction function = FastLoggerObjectInfo.GetFunctionToWrite(memoryObject.modbusArea);

            int writtenRegisters = 0;
            int missingRegisters = 0;
            int registersToWrite = 0;
            int startWritingRegister = 0;
            byte[] tmpBuffer = null;
            while (writtenRegisters < memoryObject.fieldRegisterLength)
            {
                missingRegisters = memoryObject.fieldRegisterLength - writtenRegisters;
                registersToWrite = Math.Min(missingRegisters, MAX_NUM_REG_PER_BLOCK);
                startWritingRegister = memoryObject.fieldRegisterAddress + writtenRegisters;
                tmpBuffer = new byte[registersToWrite * 2];
                Array.Copy(buffer, writtenRegisters * 2, tmpBuffer, 0, registersToWrite * 2);
                bool written = WriteRegisters(function, rtuModbusAddress, (ushort)startWritingRegister, tmpBuffer);
                if (!written)
                {
                    LoggerManager.Warn($"Error in writing {memoryObject} using function {function} at starting address {startWritingRegister}");
                    return false;
                }
                writtenRegisters = writtenRegisters + registersToWrite;
            }
            return true;
        }

        /// <summary>
        /// Scrittura sul dispositivo di un oggetto formato da un solo registro (2 bytes). 
        /// Utilizza la funzione modbus 0x06: Preset single register.
        /// </summary>
        /// <param name="objId">Identificativo FastLoggerObjectID dell'oggetto da scrivere</param>
        /// <param name="buffer">Sequenza di byte da scrivere</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool WriteSingleRegistrObject(FastLoggerObjectID objId, byte[] buffer)
        {
            FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.GetLogicalObject(objId);
            if (memoryObject == null)
                return false;

            if (buffer == null)
                return false;

            int expectedBufferLength = memoryObject.fieldRegisterLength * 2;

            if (buffer.Length != expectedBufferLength)
            {
                LoggerManager.Warn($"Length mismatch for object {memoryObject}. Expected buffer length:{expectedBufferLength} real buffer length:{buffer.Length}");
                return false;
            }

            return WriteRegisters(ModbusFunction.PresetSingleRegister, rtuModbusAddress, memoryObject.fieldRegisterAddress, buffer);
        }

        /// <summary>
        /// Scrittura sul dispositivo di un oggetto formato da un solo registro (2 bytes). 
        /// Utilizza la funzione modbus 0x06: Preset single register.
        /// </summary>
        /// <param name="objId">Identificativo FastLoggerObjectID dell'oggetto da scrivere</param>
        /// <param name="coilValue">Valore del coil. Il valore FF00 hex mette il coil ON. Il valore 0000 mette il coil OFF</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool ForceSingleCoilObject(FastLoggerObjectID objId, ushort coilValue)
        {
            if ((coilValue != 0xFF00) && (coilValue != 0x0000))
            {
                LoggerManager.Info($"Invalid coil value 0x{coilValue:X4}. Admitted values are 0xFF00 and 0x0000");
                return false;
            }

            byte[] buffer = BitConverter.GetBytes(coilValue).Reverse().ToArray();
            if ((buffer == null) || (buffer.Length != 2))
                return false;

            return ForceSingleCoilObject(objId, buffer);
        }

        /// <summary>
        /// Scrittura sul dispositivo di un oggetto formato da un solo registro (2 bytes). 
        /// Utilizza la funzione modbus 0x06: Preset single register.
        /// </summary>
        /// <param name="objId">Identificativo FastLoggerObjectID dell'oggetto da scrivere</param>
        /// <param name="buffer">Sequenza di byte da scrivere</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool ForceSingleCoilObject(FastLoggerObjectID objId, byte[] buffer)
        {
            FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.GetLogicalObject(objId);
            if (memoryObject == null)
                return false;

            if (buffer == null)
                return false;

            int expectedBufferLength = memoryObject.fieldRegisterLength * 2;

            if (buffer.Length != expectedBufferLength)
            {
                LoggerManager.Warn($"Length mismatch for object {memoryObject}. Expected buffer length:{expectedBufferLength} real buffer length:{buffer.Length}");
                return false;
            }

            return WriteRegisters(ModbusFunction.ForceSingleCoil, rtuModbusAddress, memoryObject.fieldRegisterAddress, buffer);
        }

        /// <summary>
        /// Scrittura sul dispositivo di un oggetto formato da un solo registro (2 bytes). 
        /// Utilizza la funzione modbus 0x06: Preset single register.
        /// </summary>
        /// <param name="objId">Identificativo FastLoggerObjectID dell'oggetto da scrivere</param>
        /// <param name="value">Il valore da scrivere</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool WriteSingleRegistrObject(FastLoggerObjectID objId, ushort value)
        {
            return WriteSingleRegistrObject(objId, BitConverter.GetBytes(value));
        }
    }
}
