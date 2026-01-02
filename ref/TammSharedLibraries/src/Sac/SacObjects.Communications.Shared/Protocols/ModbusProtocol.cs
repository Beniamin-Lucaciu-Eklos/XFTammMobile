using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.ModbusInfo;

namespace SACObjects.Communications.Protocols
{
    public enum MODBUS_Error_Code : ushort
    {
        //Errori interni
        TIMEOUT = 1,
        WRONG_FORMAT,
        CHECK_FAIL,
        GENERIC_ERROR,
        TIMEOUT_WHILE_RECEIVING_ON_SERIAL_PORT,
        TIMEOUT_WHILE_SENDING_ON_SERIAL_PORT,
        SECURITY_FAIL,

        //Eccezioni MODBUS
        ILLEGAL_FUNCTION = 0x11,
        ILLEGAL_DATA_ADDRESS,
        ILLEGAL_DATA_VALUE,
        SLAVE_DEVICE_FAILURE,
        ACKNOWLEDGE,
        SLAVE_DEVICE_BUSY,
        NEGATIVE_ACKNOWLEDGE,
        MEMORY_PARITY_ERROR,

        //Errori Smartlog
        UNKNOWN = 0x10, //Ers SUCCESS cambiato per evitare il brutto mapping 'SUCCESS ERROR'
        GENERIC = 0x90,
        UNKNOWN_COMMAND,
        INVALID_PARAMETER,
        INVALID_ADDRESS,
        INVALID_DIMENSION,
        ACCESS_DENIED,
        WRITE,
        BUSY,
    }

    public abstract class ModbusProtocol : BaseProtocol
    {
        protected ModbusWrapper ProtocolWrapper;

        public ModbusProtocol(IBaseDevice CurrentDevice, ModbusProtocolWrapper WrapperType, MasterSlave masterSlave = MasterSlave.Master)
            : base(CurrentDevice)
        {
            switch (WrapperType)
            {
                case ModbusProtocolWrapper.ASCII:
                    ProtocolWrapper = new ModbusASCIIWrapper(CurrentDevice, traficMeter);
                    break;
                case ModbusProtocolWrapper.RTU:
                    ProtocolWrapper = new ModbusRTUWrapper(CurrentDevice, traficMeter);
                    break;
                case ModbusProtocolWrapper.TCP:
                    ProtocolWrapper = new ModbusTCPWrapper(CurrentDevice, traficMeter, masterSlave);
                    break;
                case ModbusProtocolWrapper.FIORENTINI:
                    ProtocolWrapper = new ModbusFiorentiniWrapper(CurrentDevice, traficMeter, masterSlave);
                    break;
                case ModbusProtocolWrapper.SAFE:
                    ProtocolWrapper = new ModbusSafeWrapper(CurrentDevice, traficMeter, masterSlave);
                    break;
                default:
                    throw new Exception("Undefined Modbus wrapper type");
            }
        }

        //Ho tolto const perchè altrimenti non avrei potuto modificarle nella classe derivata
        protected int RX_TIMEOUT_MS = 10000;
        protected int COMMUNICATION_TRIES = 3;

        public void ClearError() { ErrorCode = 0; }
        public int ErrorCode { get; protected set; }
        public MeterCommunicationResult EsitoComunicazione
        {
            get
            {
                if (ErrorCode == 0)
                    return MeterCommunicationResult.OK_OK;
                if (ErrorCode == 1)
                    return MeterCommunicationResult.NOK_HostNotResponding;
                if (!Enum.IsDefined(typeof(System.Net.Sockets.SocketError), -ErrorCode))
                {
                    return MeterCommunicationResult.NOK_HostNotResponding;
                }
                return MeterCommunicationResult.NOK_MalformedPacket;
            }
        }

        private readonly object ReadWriteLock = new object();


        #region lettura registri
        /// <summary>
        /// Lettura da dispositivo di una serie consecutiva di registri. Utilizza la funzione modbus 0x03: Read Holding Registers.
        /// </summary>
        /// <param name="function">Il tipo di funzione da usare per effettuare la lettura</param>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la lettura</param>
        /// <param name="StartRegister">Registro di partenza della lettura</param>
        /// <param name="nRegisters">Numero di registri da leggere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <param name="iMsTimeOut">Timeout (ms) di attesa prima del fallimento</param>
        /// <returns>array dei byte ricevuti, null in caso di errore</returns>
        /// <remarks>Il TimeOut tra i parametri consente di effettuare richieste speciali (ad es. usando un timeOut pari a 0)</remarks>
        public byte[] ReadRegisters(ModbusFunction function, byte address, ushort StartRegister, ushort nRegisters, int iMsTimeOut)
        {
            if ((function != ModbusFunction.ReadHoldingRegisters) && (function != ModbusFunction.ReadInputRegisters))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} can't be used to read registers");
            }

            //Gli apparati di FAST prevedono la scrittura all'address 255 in fase di autenticazione
            //if (address == 255)
            //{
            //    LoggerManager.Warn("Indirizzo fisico non supportato");
            //    return null;
            //}
            byte[] buffer = new byte[6];
            buffer[0] = address;
            buffer[1] = (byte)function;
            buffer[2] = (byte)(StartRegister >> 8);
            buffer[3] = (byte)StartRegister;
            buffer[4] = (byte)(nRegisters >> 8);
            buffer[5] = (byte)nRegisters;

            return SendAndReceiveForRead(function, buffer, address, nRegisters, iMsTimeOut);
        }

        private byte[] SendAndReceiveForRead(ModbusFunction function, byte[] buffer, byte address, ushort nRegisters, int iMsTimeOut)
        {
            int iEsito = ProtocolWrapper.SendBytes(buffer);
            if (iEsito < 0)
            {
                ErrorCode = -iEsito;
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sending error: {MapErrorCode()}");
                return null;       //Fail
            }
            //Risposta attesa: 2 byte per ogni registro richiesto + address + function + count
            int iExpectedLen = nRegisters * 2 + 3;

            //Occorre attendere una risposta alla domanda (positiva o negativa che sia), dal dispositivo interrogato, ovviamente a meno di errori
            while (true)
            {
                iEsito = ProtocolWrapper.ReceiveBytes(out byte[] byResponse, iExpectedLen, iMsTimeOut);

                if (iEsito < 0)
                {
                    OnFailAction(iEsito);
                    LoggerManager.Info($"ID {_device.sHeaderLog} - Receiving error: {MapErrorCode()}");
                    return null;       //Fail
                }

                if (byResponse[0] == address)
                {
                    byte[] byResult = new byte[iEsito - 3];
                    Buffer.BlockCopy(byResponse, 3, byResult, 0, iEsito - 3);
                    if (byResponse[1] == (byte)function)
                    {
                        LoggerManager.Debug($"ID {_device.sHeaderLog} - Confirmed receive");
                        return byResult;   //OK
                    }
                    if (byResponse[1] == (byte)((byte)function | 0x80))
                    {
                        LoggerManager.Warn($"ID {_device.sHeaderLog} - Receiving error: {MapErrorCode()}");
                        ErrorCode = byResponse[2] + 0x10;
                        return null;
                    }
                }
                LoggerManager.Info($"ID {_device.sHeaderLog} - Unacceptable response, continue waiting");
            }
        }

        /// <summary>
        /// Lettura da dispositivo di una serie consecutiva di registri.
        /// </summary>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la lettura</param>
        /// <param name="StartRegister">Registro di partenza della lettura</param>
        /// <param name="nRegisters">Numero di registri da leggere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <returns>array dei byte ricevuti, null in caso di errore</returns>
        public byte[] ReadHoldingRegisters(byte address, ushort StartRegister, ushort nRegisters)
        {
            return ReadRegisters(ModbusFunction.ReadHoldingRegisters, address, StartRegister, nRegisters, RX_TIMEOUT_MS, COMMUNICATION_TRIES);
        }

        /// <summary>
        /// Lettura da dispositivo di una serie consecutiva di registri.
        /// </summary>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la lettura</param>
        /// <param name="StartRegister">Registro di partenza della lettura</param>
        /// <param name="nRegisters">Numero di registri da leggere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <returns>array dei byte ricevuti, null in caso di errore</returns>
        public byte[] ReadRegisters(ModbusFunction function, byte address, ushort StartRegister, ushort nRegisters)
        {
            return ReadRegisters(function, address, StartRegister, nRegisters, RX_TIMEOUT_MS, COMMUNICATION_TRIES);
        }


        /// <summary>
        /// Lettura da dispositivo di una serie consecutiva di registri. Utilizza la funzione modbus 0x03: Read Holding Registers.
        /// </summary>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la lettura</param>
        /// <param name="StartRegister">Registro di partenza della lettura</param>
        /// <param name="nRegisters">Numero di registri da leggere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <param name="iMsTimeOut">Tempo massimo di attesa in millisecondi</param>
        /// <param name="nTries">Numero di tentativi di ritrasmissione in caso di errore</param>
        /// <returns>array dei byte ricevuti, null in caso di errore</returns>
        private byte[] ReadRegisters(ModbusFunction function, byte address, ushort StartRegister, ushort nRegisters, int iMsTimeOut, int nTries)
        {
            lock (ReadWriteLock)
            {
                byte[] byResult = ReadRegisters(function, address, StartRegister, nRegisters, iMsTimeOut);
                if (byResult != null)
                    return byResult;
                nTries--;

                //In caso di TimeOut è opportuno procedere ad una IdentificationRequest in caso di comunicazione sicura


                if (nTries > 0 && ErrorCode != (int)MODBUS_Error_Code.ILLEGAL_DATA_ADDRESS)   //Se c'è stato un ILLEGAL DATA ADDRESS inutile riprovare
                {
                    LoggerManager.Info($"ID {_device.sHeaderLog} - attempt failed for {MapErrorCode()}, try again with {nTries} tries left");
                    ErrorCode = 0;
                    //Eventuale aggiornamento FC in caso di comunicazione sicura
                    return ReadRegisters(function, address, StartRegister, nRegisters, iMsTimeOut, nTries);
                }
                LoggerManager.Warn($"ID {_device.sHeaderLog} - give up trying, report error ({MapErrorCode()})");
                return null;
            }
        }

        #endregion lettura registri


        #region scrittura registri

        /// <summary>
        /// Scrittura sul dispositivo di uno o più registri (Due bytes per ogni registro).
        /// Utilizza la funzione modbus 0x10: Preset multiple registers.
        /// </summary>
        /// <param name="address">Indirizzo Modbus a cui indirizzare il comando di scrittura</param>
        /// <param name="StartRegister">Registro iniziale a partire dal quale saranno scritti i byte desiderati</param>
        /// <param name="values">Sequenza di byte da scrivere</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool WriteRegisters(byte address, ushort startRegister, byte[] values)
        {
            //return WriteRegisters(ModbusFunction.PresetMultipleRegisters, address, startRegister, values, RX_TIMEOUT_MS, COMMUNICATION_TRIES);
            return WriteRegisters(ModbusFunction.PresetMultipleRegisters, address, startRegister, values);
        }


        /// <summary>
        /// Scrittura su dispositivo di uno o piu registri o coil.
        /// </summary>
        /// <param name="function">Il tipo di funzione da usare per effettuare la scrittura</param>
        /// <param name="address">Indirizzo dello slave</param>
        /// <param name="coilAddress">L'indirizzo del coil da scrivere</param>
        /// <param name="values">Per scrivere un Coil si usa comunque un registro, ossia due bytes:  
        /// Il valore FF00 hex mette il coil ON. Il valore 0000 mette il coil OFF</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        public bool WriteRegisters(ModbusFunction function, byte address, ushort startRegister, byte[] values)
        {
            return WriteRegisters(function, address, startRegister, values, RX_TIMEOUT_MS, COMMUNICATION_TRIES);
        }

        /// <summary>
        /// Scrittura su dispositivo di uno o piu registri o coil.
        /// </summary>
        /// <param name="function">Il tipo di funzione da usare per effettuare la scrittura</param>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la scrittura</param>
        /// <param name="startRegister">Registro di partenza della scrittura</param>
        /// <param name="nRegisters">Numero di registri da leggere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <param name="iMsTimeOut">Timeout (ms) di attesa prima del fallimento</param>
        /// <param name="nTries">Numero di tentativi da effettuare prima di considerare fallita la scrittura</param>
        /// <returns>True solo in caso di conferma da parte del device</returns>
        private bool WriteRegisters(ModbusFunction function, byte address, ushort coilAddress, byte[] values, int iMsTimeOut, int nTries)
        {
            lock (ReadWriteLock)
            {
                if (WriteRegisters(function, address, coilAddress, values, iMsTimeOut) == true)
                    return true;
                nTries--;
                //TODO Simone: andrebbero riprovati solo i Timeout, non credo valga la pena riprovare gli altri
                if (nTries > 0 && ErrorCode != (int)MODBUS_Error_Code.ILLEGAL_DATA_ADDRESS)   //Se c'è stato un ILLEGAL DATA ADDRESS inutile riprovare
                {
                    LoggerManager.Info($"ID {_device.sHeaderLog} - attempt failed for {MapErrorCode()}, try again with {nTries} tries left");
                    ErrorCode = 0;
                    return WriteRegisters(function, address, coilAddress, values, iMsTimeOut, nTries);
                }
                LoggerManager.Warn($"ID {_device.sHeaderLog} - give up trying, report error ({MapErrorCode()})");
                return false;
            }
        }


        /// <summary>
        /// Scrittura su dispositivo di uno o piu registri o coil.
        /// </summary>
        /// <param name="function">Il tipo di funzione da usare per effettuare la scrittura</param>
        /// <param name="address">Indirizzo modbus del dispositivo su cui effettuare la scrittura</param>
        /// <param name="startRegister">Registro di partenza della scrittura</param>
        /// <param name="nRegisters">Numero di registri da scrivere (ATTENZIONE ogni registro contiene due byte)</param>
        /// <param name="iMsTimeOut">Timeout (ms) di attesa prima del fallimento</param>
        /// <returns>array dei byte ricevuti, null in caso di errore</returns>
        /// <remarks>Il TimeOut tra i parametri consente di effettuare richieste speciali (ad es. usando un timeOut pari a 0)</remarks>
        public bool WriteRegisters(ModbusFunction function, byte address, ushort startRegister, byte[] values, int iMsTimeOut)
        {
            if ((function != ModbusFunction.ForceSingleCoil) && (function != ModbusFunction.PresetMultipleRegisters) && (function != ModbusFunction.PresetSingleRegister))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} can't be used to write registers");
            }

            if (values == null || values.Length < 2 || values.Length % 2 != 0 /*|| values.Length > 255*/)
                throw new System.ArgumentException("Parametri della ModbusBaseProtocol.WriteRegisters");

            byte[] buffer = createBuffer(function, address, startRegister, values);
            if (buffer == null)
                return false;

            return sendAndReceiveForWrite(function, buffer, address, iMsTimeOut);
        }


        private byte[] createBuffer(ModbusFunction function, byte address, ushort startRegister, byte[] values)
        {
            List<byte> buffer = null;
            switch (function)
            {
                case ModbusFunction.PresetMultipleRegisters:
                    int nRegisters = values.Length / 2;
                    buffer = new List<byte>(7 + values.Length);
                    buffer.Add(address);
                    buffer.Add((byte)function);
                    buffer.Add((byte)(startRegister >> 8));
                    buffer.Add((byte)startRegister);
                    buffer.Add((byte)(nRegisters >> 8));
                    buffer.Add((byte)nRegisters);
                    buffer.Add((byte)(values.Length % 255));
                    buffer.AddRange(values);
                    break;

                case ModbusFunction.PresetSingleRegister:
                case ModbusFunction.ForceSingleCoil:
                    buffer = new List<byte>(4 + values.Length);
                    buffer.Add(address);
                    buffer.Add((byte)function);
                    buffer.Add((byte)(startRegister >> 8));
                    buffer.Add((byte)startRegister);
                    buffer.AddRange(values);
                    break;
            }
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} can't create buffer to send");
                return null;
            }

            return buffer.ToArray();
        }

        private bool sendAndReceiveForWrite(ModbusFunction function, byte[] buffer, byte address, int iMsTimeOut)
        {
            int iEsito = ProtocolWrapper.SendBytes(buffer);
            if (iEsito < 0)
            {
                ErrorCode = -iEsito;
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sending error: {MapErrorCode()}");
                return false;       //Fail
            }
            //Risposta di conferma attesa: address(1) + function(1) + Start(2) + N(2) utilizzata solo per RTU-MODBUS anche se in realtà dovrebbe prevalere la temporizzazione
            int iExpectedLen = 6;
            byte[] byResponse;
            //Uso un while perchè potrebbero arrivare (per errore, gravi ritardi, risposte non ascoltate, etc) risposte ad altre domande
            //Posso smettere di aspettare se ho un errore o la risposta dal dispositivo interrogato
            while (true)
            {
                iEsito = ProtocolWrapper.ReceiveBytes(out byResponse, iExpectedLen, iMsTimeOut);
                if (iEsito < 0)
                {
                    OnFailAction(iEsito);
                    LoggerManager.Info($"ID {_device.sHeaderLog} - Receiving error: {MapErrorCode()}");
                    return false;       //Fail
                }

                if (byResponse[0] == address)
                {
                    if (byResponse[1] == (byte)function)
                    {
                        LoggerManager.Debug($"ID {_device.sHeaderLog} - Confirmed response");
                        return true;   //OK
                    }
                    if (byResponse[1] == (byte)((byte)function | 0x80))
                    {
                        LoggerManager.Warn($"ID {_device.sHeaderLog} - Fail response: {MapErrorCode()}");
                        ErrorCode = byResponse[2] + 0x10;
                        return false;
                    }
                }
                LoggerManager.Info($"ID {_device.sHeaderLog} - Unacceptable response, continue waiting");
            }
        }

        #endregion scrittura registri

        protected virtual void OnFailAction(int result)
        {
            ErrorCode = -result;
            return;
        }

        #region metodi per la gestione delle risposte

        /// <summary>
        /// Invio di una risposta ad una richiesta di lettura. Utilizzabile nel caso in cui il SAC sia Slave
        /// </summary>
        /// <param name="function">Il tipo di funzione a cui si risponde</param>
        /// <param name="address">Indirizzo modbus del dispositivo a cui si risponde</param>
        /// <param name="nRegisters">Numero di registri inviati nella risposta (ATTENZIONE ogni registro contiene due byte)</param>
        /// <returns>booleano che indica il corretto invio della risposta</returns>
        public bool AnswerToReadRequest(ModbusFunction function, byte address, byte[] values)
        {
            if ((function != ModbusFunction.ReadHoldingRegisters) && (function != ModbusFunction.ReadInputRegisters))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Answer to function {function} is not implemented yet");
            }

            if (values == null || values.Length < 2 || values.Length % 2 != 0 /*|| values.Length > 255*/)
                throw new ArgumentException("Parametri della ModbusBaseProtocol.WriteRegisters");

            byte[] buffer = CreateReadAnswerBuffer(function, address, values);
            if (buffer?.Length > 0)
            {
                int iEsito = ProtocolWrapper.SendBytes(buffer);
                if (iEsito < 0)
                {
                    ErrorCode = -iEsito;
                    LoggerManager.Info($"ID {_device.sHeaderLog} - Sending error: {MapErrorCode()}");
                    return false;       //Fail
                }
                return true;
            }
            else
                return false;
        }

        public bool AnswerToWriteRequest(ModbusFunction function, byte address, ushort startRegister, ushort numbOfRegisters)
        {
            if ((function != ModbusFunction.PresetMultipleRegisters) && (function != ModbusFunction.PresetSingleRegister))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Answer to function {function} is not implemented yet");
            }

            byte[] buffer = createWriteAnswerBuffer(function, address, startRegister, numbOfRegisters);
            if (buffer?.Length == 0)
                return false;

            int iEsito = ProtocolWrapper.SendBytes(buffer);
            if (iEsito < 0)
            {
                ErrorCode = -iEsito;
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sending error: {MapErrorCode()}");
                return false;       //Fail
            }
            return true;
        }

        private byte[] CreateReadAnswerBuffer(ModbusFunction function, byte address, byte[] values)
        {
            List<byte> buffer;
            switch (function)
            {
                case ModbusFunction.ReadInputRegisters:
                case ModbusFunction.ReadHoldingRegisters:
                    buffer = createReadAnswerBufferHeader(function, address, values);
                    buffer.AddRange(values);
                    break;

                //case ModbusFunction.ReadInputRegisters:
                //    if(values.Length != 2)
                //    {
                //        string errorLog = $"ID {_device.sHeaderLog} - In Function {function} buffer can be of one register only. This is {values.Length} bytes ({values.Length / 2} register) long";
                //        LoggerManager.Warn(errorLog);
                //        throw (new Exception(errorLog));
                //    }
                //    buffer = createReadAnswerBufferHeader(function, address, values);
                //    buffer.AddRange(values);
                //    break;
                default:
                    LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} can't create buffer to send");
                    return new byte[0];
            }
            return buffer.ToArray();
        }

        private List<byte> createReadAnswerBufferHeader(ModbusFunction function, byte address, byte[] values)
        {
            return new List<byte>(3 + values.Length)
                    {
                        address,
                        (byte)function,
                        (byte)(values.Length % 255)
                    };
        }

        private byte[] createWriteAnswerBuffer(ModbusFunction function, byte address, ushort startRegister, ushort numbOfRegisters)
        {
            switch (function)
            {
                case ModbusFunction.PresetSingleRegister:
                case ModbusFunction.PresetMultipleRegisters:
                    return new byte[]
                    {
                        address,
                        (byte)function,
                        (byte)(startRegister >> 8),
                        (byte)startRegister,
                        (byte)(numbOfRegisters >> 8),
                        (byte)numbOfRegisters
                    };
            }
            LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} can't create buffer to send");
            return new byte[0];
        }

        #region risposta alla ForceSingleCoil

        public bool answerToForceSingleCoil(ModbusFunction function, byte address, ushort startRegister, byte[] values)
        {
            if ((function != ModbusFunction.ForceSingleCoil))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Answer to function {function} is not implemented yet");
            }

            byte[] buffer = createForceSingleCoilAnswerBuffer(function, address, startRegister, values);
            if (buffer?.Length == 0)
                return false;

            int iEsito = ProtocolWrapper.SendBytes(buffer);
            if (iEsito < 0)
            {
                ErrorCode = -iEsito;
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sending error: {MapErrorCode()}");
                return false;       //Fail
            }
            return true;
        }

        private byte[] createForceSingleCoilAnswerBuffer(ModbusFunction function, byte address, ushort startRegister, byte[] values)
        {
            if (values == null)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} missing buffer");
                return new byte[0];
            }

            if (values.Length != 2)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Function {function} invalid buffer length: received {values.Length} expected 2");
                return new byte[0];
            }

            if (function != ModbusFunction.ForceSingleCoil)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Invalid function {function}. Expected ForceSingleCoil");
                return new byte[0];
            }

            return new byte[]
            {
                address,
                (byte)function,
                (byte)(startRegister >> 8),
                (byte)startRegister,
                values[0],
                values[1]
            };
        }

        #endregion risposta alla ForceSingleCoil


        #endregion metodi per la gestione delle risposte


        //---------------------------------------------------------------------------------------------------------------------
        //Rese pubbliche per il SimulatorProtocol
        public int SendBytes(byte[] data)
        {
            return ProtocolWrapper.SendBytes(data);
        }
        public int ReceiveBytes(out byte[] message, int iExpectedLen, int iMillisecondsTimeOut)
        {
            return ProtocolWrapper.ReceiveBytes(out message, iExpectedLen, iMillisecondsTimeOut);
        }

        public void SetPacketCounter(UInt16 value)
        {
            ProtocolWrapper.PacketCounter = value;
        }

        protected virtual string MapErrorCode()
        {
            if (Enum.IsDefined(typeof(System.Net.Sockets.SocketError), ErrorCode))
            {
                return ((System.Net.Sockets.SocketError)ErrorCode).ToString() + " ERROR";
            }
            return ((MODBUS_Error_Code)ErrorCode).ToString() + " ERROR";
        }
    }

    #region Wrappers

    public enum ModbusProtocolWrapper
    {
        ASCII,
        RTU,
        TCP,
        FIORENTINI,
        SAFE
    }

    public enum MasterSlave
    {
        Master,
        Slave
    }

    [Serializable]
    public sealed class ModbusCommunicationException : Exception
    {
        public int errorCode;

        public ModbusCommunicationException(string message, int errCode) : base(message)
        {
            errorCode = errCode;
        }

        private ModbusCommunicationException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            // ... Richiesta da SonarQube
        }
    }

    #endregion


}
