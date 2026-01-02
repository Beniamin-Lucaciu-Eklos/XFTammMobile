using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;
using System;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class FIO_ECUProtocol : ModbusSafeProtocol //ModbusProtocol
    {
        protected FioInterpreter fioInterpreter;
        protected FioPhisicalDevice fioDevice;
        protected ModbusFiorentiniDataTransferWrapper dataTransferWrapper;
        protected TraficMeter dataTransferTraficMeter;
        public FIO_ECUProtocol(IBaseDevice socketDev, ModbusProtocolWrapper Wrapper)
            : base(socketDev, Wrapper)
        {
            //Assegnato durante la creazione del Wrapper
            //_device = socketDev;
            protoc = Protocolli.FIOECU;
            cmod = StrategyMode.GPRS_Inbound;
            fioDevice = new FioPhisicalDevice(); //Da riempire poi con la composizione fisica del dispositivo

            dataTransferTraficMeter = new TraficMeter();
            dataTransferWrapper = new ModbusFiorentiniDataTransferWrapper(socketDev, dataTransferTraficMeter);
        }
        public override void EndSession(bool waitForAnswer)
        {
            CloseCommunication();
            LoggerManager.Info("Closing FIO_ECUProtocol: {0} packet sent, {1} packet received", traficMeter.Tx, traficMeter.Rx);
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            if (fioInterpreter != null)
            {
                identifData = new IdentifyData(_device.RemoteAddress);
                _device.sHeaderLog = identifData.idtlt;

                //this.identifData = identifData;
                try
                {
                    identifData.idtlt = GetIdentificationKey();
                    if (string.IsNullOrEmpty(identifData.idtlt))
                    {
                        identifData.idtlt = PersistentStoreGlobals.UNKNOWN_IDENTIFIER;
                        return EsitoComunicazione;
                    }
                    if (string.IsNullOrEmpty(identifData.idtlt))
                    {
                        return MeterCommunicationResult.KO_UnknownDevice;
                    }
                    _device.sHeaderLog = identifData.idtlt;
                    return MeterCommunicationResult.OK_OK;
                }
                catch (Exception)
                {
                    LoggerManager.Info("Device connected on {0} from {1} not identified!", _device.LocalAddress, _device.RemoteAddress);
                    return MeterCommunicationResult.KO_MalformedPacket;
                }
            }
            else
            {
                return base.Identification(out identifData);
            }
        }

        protected byte[] ReadBytes(FIOObjectId idObj)
        {
            FioMnemonicObject spObj = new FioMnemonicObject(idObj);
            byte[] buffer;
            buffer = ReadMnemonicObject(spObj, 1, false);
            if (buffer == null)
            {
                LoggerManager.Warn("Device from {0} - Error reading identification registers", _device.RemoteAddress);
                return null;
            }
            return buffer;
        }

        protected virtual string GetIdentificationKey()
        {
            LoggerManager.Debug("Identification request");
            //Estrazione serial Number
            byte[] buffer = ReadBytes(FIOObjectId.SerialNumber);
            string sResult = StringByteHelper.StripInvalidChar(Encoding.ASCII.GetString(buffer));
            if (string.IsNullOrEmpty(sResult)) //Il FIO2 non configurato ritorna una stringa di 12 '?' che vengono eliminati rendendo l'identificatore una stringa vuota
                sResult = "TEST_FIO2.0";
            _device.sHeaderLog = sResult;
            LoggerManager.Info($"ID {sResult} - Identification for {_device.RemoteAddress}: {1}");
            //identifData = new IdentifyData(sResult, Costruttore.FIORENTINI_FIO2);
            return sResult;
        }

        //Questo metodo è usato nella SmartlogDL.BL e permette di dichiarare protected il fioInterpreter
        public FioLogicalObject GetLogicalObject(FIOObjectId fioObjectId)
        {
            FioMnemonicObject mnemObj = new FioMnemonicObject(fioObjectId);
            return fioInterpreter.Logical(mnemObj);
        }

        //Questo metodo diventa necessario per il Fio2Protocol e lo SmartlogProtocol
        public virtual LoginResult Login(byte[] username, byte[] password)
        {
            return LoginResult.LoginOk;
        }

        public virtual bool IsSecure { get { return false; } }

        #region Lettura e scrittura dei registri logici

        public byte[] ReadMnemonicObject(FioMnemonicObject spObj, uint iQty, bool RaiseExceptionOnFail)
        {
            FioLogicalObject lObj = fioInterpreter.Logical(spObj);
            if (lObj == null)
            {
                string sMessage = $"ID {_device.sHeaderLog} - Mnemonic code {spObj.id} undefined for this device";
                if (RaiseExceptionOnFail)
                    throw new Exception(sMessage);
                LoggerManager.Error(sMessage);
                return null;    //Simone//Oppure è meglio ritornare un array di lunghezza 0 per distinguere il caso dell'errore di comunicazione?
            }
            return ReadLogicalObject(spObj.id, lObj, iQty, RaiseExceptionOnFail);
        }

        public byte[] ReadLogicalObject(FIOObjectId IdForLog, FioLogicalObject loID, uint uiQty, bool ExceptionOnFail)
        {
            LoggerManager.Debug("ID {0} - Asking for {1} of '{2}' [{3}]", _device.sHeaderLog, uiQty, IdForLog, loID);
            byte[] result = ReadHoldingRegisters(SlaveModbusAddress(loID), loID.RegisterAddress, (ushort)(loID.Length * uiQty));
            if (result == null && ExceptionOnFail)
            {
                //throw new Exception(string.Format("Read failed for {0}", MapErrorCode(errorCode)));
                throw new ModbusCommunicationException(string.Format("Read failed for {0}", MapErrorCode()), ErrorCode);
            }
            return result;
        }

        public byte SlaveModbusAddress(FioLogicalObject loID)
        {
            return fioDevice.GetModbusAddress(loID);
        }

        public bool WriteMnemomonicObject(FioMnemonicObject mneObj, byte[] byValues, bool RaiseExceptionOnFail)
        {
            FioLogicalObject lObj = fioInterpreter.Logical(mneObj);
            if (lObj == null)
            {
                string sMessage = $"ID {_device.sHeaderLog} - Mnemonic code '{mneObj.id}' undefined for this device";
                if (RaiseExceptionOnFail)
                    throw new Exception(sMessage);
                LoggerManager.Error(sMessage);
                return false;
            }
            return WriteLogicalObject(mneObj.id, lObj, byValues, RaiseExceptionOnFail);
        }

        public bool WriteLogicalObject(FIOObjectId Etichetta, FioLogicalObject lObj, byte[] byValues, bool RaiseExceptionOnFail)
        {
            if (lObj == null)
                return false;

            bool bResult = false;
            try
            {
                bResult = WriteRegisters(fioDevice.GetModbusAddress(lObj), lObj.RegisterAddress, byValues);
            }
            catch (Exception ex)
            {
                if (RaiseExceptionOnFail)
                    throw;
                LoggerManager.Error(ex);
                return false;
            }
            if (!bResult)
            {
                string sMessage = $"ID {_device.sHeaderLog} - Write registers of '{Etichetta}' [{lObj}] failed for {MapErrorCode()}";
                if (RaiseExceptionOnFail)
                    throw new Exception(sMessage);
                LoggerManager.Error(sMessage);
                return false;
            }
            return true;
            //return WriteRegisters(fioDevice.GetModbusAddress(lObj), lObj.RegisterAddress, byValues);
        }

        public bool WriteCommandActivation(FioMnemonicObject mneObj, bool RaiseExceptionOnFail)
        {
            FioLogicalObject lObj = fioInterpreter.Logical(mneObj);
            if (lObj == null)
            {
                if (RaiseExceptionOnFail)
                    //throw new Exception(string.Format("Mnemonic object {0} is unknown or not available", mneObj.id));
                    throw new ModbusCommunicationException(string.Format("Mnemonic object {0} is unknown or not available", mneObj.id), 0);
                else
                    return false;
            }
            if (lObj.ValidationCommand != null)
            {
                UInt16 modbusRegister = lObj.ValidationCommand.Register;
                byte modbusSlave = fioDevice.GetModbusAddress(lObj);
                byte[] commandValue = BitConverter.GetBytes(lObj.ValidationCommand.Value).Reverse().ToArray();
                bool bResult = WriteRegisters(modbusSlave, modbusRegister, commandValue);
                if (!bResult)
                {
                    if (RaiseExceptionOnFail)
                    {
                        //throw new Exception(string.Format("Write registers failed for {0}", MapErrorCode(errorCode)));
                        throw new ModbusCommunicationException(string.Format("Write registers failed for {0}", MapErrorCode()), ErrorCode);
                    }
                    else
                        return false;
                }
            }
            return true;
        }

        #endregion

        #region Gestione della configurazione

        public string ReadConfiguration(string sHeadLog)
        {
            LoggerManager.Debug("ID {0} - Retriving informations about ECU modules", sHeadLog);
            //byte[] rxBuffer = TryReadLogicalRegs(new FIO_LogicalObject(FIOECUObjectId.IndirizziECU));
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.IndirizziECU);
            byte[] rxBuffer = ReadMnemonicObject(spObj, 1, false);
            if (rxBuffer != null)
            {
                ushort usIndirizzo1, usIndirizzo2;
                int iOffset = 0;
                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, iOffset, out usIndirizzo1);
                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, iOffset, out usIndirizzo2);
                LoggerManager.Info("ID {0} - MODBUS addresses for possible ECU modules are {1} and {2}", sHeadLog, usIndirizzo1, usIndirizzo2);
                fioDevice.MODBUSecu1Address = (byte)usIndirizzo1;
                fioDevice.MODBUSecu2Address = (byte)usIndirizzo2;
            }
            else
            {
                LoggerManager.Warn("ID {0} - Error reading MODBUS addresses for possible ECU modules", sHeadLog);
                return null;
            }
            //Avendo attivato le procedure di riprova delle letture forse questo segnale di wakeup diventa superfluo ma velocizza l'esecuzione
            WakeUpECUs(sHeadLog, true);
            //Ricostruzione dispositivo fisico
            fioDevice.PeCD_slave = GetSlaveComposition(fioDevice.MODBUSbaseAddress, "P&CD", sHeadLog);
            fioDevice.ECU1_slave = GetSlaveComposition(fioDevice.MODBUSecu1Address, "ECU1", sHeadLog);
            fioDevice.ECU2_slave = GetSlaveComposition(fioDevice.MODBUSecu2Address, "ECU2", sHeadLog);
            return DescribeConfiguration();
        }

        public bool ValidateFioConfiguration(string sHeadLog, string sConfiguration)
        {
            if (string.IsNullOrEmpty(sConfiguration))
                return false;
            try
            {
                string[] sParti = sConfiguration.Split(';');
                if (sParti.Length != 5)
                    return false;
                fioDevice.MODBUSecu1Address = string.IsNullOrEmpty(sParti[0]) ? (byte)0 : byte.Parse(sParti[0]);
                fioDevice.MODBUSecu2Address = string.IsNullOrEmpty(sParti[1]) ? (byte)10 : byte.Parse(sParti[1]);
                fioDevice.PeCD_slave = ConvertStringToTypeArray(sParti[2]);
                fioDevice.ECU1_slave = ConvertStringToTypeArray(sParti[3]);
                fioDevice.ECU2_slave = ConvertStringToTypeArray(sParti[4]);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Error decoding configuration ADDR: {1}", ex, sHeadLog, sConfiguration.Length > 0 ? sConfiguration : "{empty}");
                return false;
            }

            string sPeCDsequence, sECU1sequence, sECU2sequence;
            sPeCDsequence = sECU1sequence = sECU2sequence = string.Empty;
            if (fioDevice.PeCD_slave != null)
                sPeCDsequence = string.Join(",", fioDevice.PeCD_slave.Select(x => x.ToString()).ToArray());
            if (fioDevice.ECU1_slave != null)
                sECU1sequence = string.Join(",", fioDevice.ECU1_slave.Select(x => x.ToString()).ToArray());
            if (fioDevice.ECU2_slave != null)
                sECU2sequence = string.Join(",", fioDevice.ECU2_slave.Select(x => x.ToString()).ToArray());

            //Descrizione composizione per singoli slave per migliorare la presentazione in caso di FIO 2.0
            string sLogText = string.Empty;
            if (sPeCDsequence.Length != 0)
                sLogText += " - Slave P&CD at address 20 [" + sPeCDsequence + "]";

            if (sECU1sequence.Length != 0)
                sLogText += " - Slave ECU at address " + fioDevice.MODBUSecu1Address.ToString() + " [" + sECU1sequence + "]";

            if (sECU2sequence.Length != 0)
                sLogText += " - Slave ECU2 at address " + fioDevice.MODBUSecu2Address.ToString() + " [" + sECU2sequence + "]";

            LoggerManager.Info("ID {0} - Device configuration recovered from PDRSTORE {1}", sHeadLog, sLogText);

            //Risveglio unità ECU
            //Avendo attivato le procedure di riprova delle letture forse questo segnale di wakeup diventa superfluo ma comunque velocizza
            //Risveglio previsto nel solo caso del FIO 1, quando cioè sto parlando con il P&CD
            if (sPeCDsequence.Length != 0)
                WakeUpECUs(sHeadLog, false);
            return true;
        }

        private string DescribeConfiguration()
        {
            StringBuilder sbResult = new StringBuilder(string.Format("{0};{1};", fioDevice.MODBUSecu1Address, fioDevice.MODBUSecu2Address));
            for (int i = 0; i < fioDevice.PeCD_slave.Length; i++)
                sbResult.Append(fioDevice.PeCD_slave[i].ToString("D"));
            sbResult.Append(";");
            if (fioDevice.ECU1_slave != null)
                for (int i = 0; i < fioDevice.ECU1_slave.Length; i++)
                    sbResult.Append(fioDevice.ECU1_slave[i].ToString("D"));
            sbResult.Append(";");
            if (fioDevice.ECU2_slave != null)
                for (int i = 0; i < fioDevice.ECU2_slave.Length; i++)
                    sbResult.Append(fioDevice.ECU2_slave[i].ToString("D"));
            return sbResult.ToString();
        }

        //protected static FIODatabaseType[] ConvertStringToTypeArray(string sequence)
        //{
        //    int lunghezzaStringa = sequence.Length;
        //    if (lunghezzaStringa == 0)
        //        return null;
        //    FIODatabaseType[] usResult = new FIODatabaseType[lunghezzaStringa];
        //    for (int i = 0; i < lunghezzaStringa; i++)
        //        usResult[i] = (FIODatabaseType)(sequence[i] - '0');
        //    return usResult;
        //}

        protected static FIODatabaseType[] ConvertStringToTypeArray(string sequence)
        {
            if (sequence.Contains('-'))
            {
                return ConvertStringToTypeArrayExtendedMode(sequence);
            }
            else
            {
                return ConvertStringToTypeArrayBaseMode(sequence);
            }
        }

        protected static FIODatabaseType[] ConvertStringToTypeArrayBaseMode(string sequence)
        {
            int lunghezzaStringa = sequence.Length;
            if (lunghezzaStringa == 0)
                return null;
            FIODatabaseType[] usResult = new FIODatabaseType[lunghezzaStringa];
            for (int i = 0; i < lunghezzaStringa; i++)
                usResult[i] = (FIODatabaseType)(sequence[i] - '0');
            return usResult;
        }

        protected static FIODatabaseType[] ConvertStringToTypeArrayExtendedMode(string sequence)
        {
            if (string.IsNullOrEmpty(sequence))
            {
                return null;
            }

            string[] strSlaves = sequence.Split('-');
            FIODatabaseType[] usResult = new FIODatabaseType[strSlaves.Length];
            for (int i = 0; i < strSlaves.Length; i++)
            {
                usResult[i] = (FIODatabaseType)ushort.Parse(strSlaves[i]);
            }
            return usResult;
        }


        protected FIODatabaseType[] GetSlaveComposition(byte baseAddress, string sDesc, string sHeadLog)
        {
            ushort usNoS;
            LoggerManager.Info("ID {0} - Recupero informazioni slave del modulo '{1}'", sHeadLog, sDesc);
            byte[] rxBuffer = ReadHoldingRegisters((byte)(baseAddress + 1), 204, 1);
            if (rxBuffer != null)
            {
                FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out usNoS);
                LoggerManager.Info("ID {0} - {1}+1 slave disponibili su '{2}'", sHeadLog, usNoS - 1, sDesc);
            }
            else
            {
                LoggerManager.Warn("ID {0} - Impossibile leggere informazioni sulla composizione dell'unità '{1}'", sHeadLog, sDesc);
                return null;
            }
            string sLogComposition = string.Empty;
            FIODatabaseType[] usResult = new FIODatabaseType[usNoS];
            usResult[0] = FIODatabaseType.MasterTable;
            for (int i = 1; i < usNoS; i++)
            {
                rxBuffer = ReadHoldingRegisters((byte)(baseAddress + i + 1), 200, 1);
                if (rxBuffer != null)
                {
                    ushort usAppo;
                    FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out usAppo);
                    usResult[i] = (FIODatabaseType)usAppo;
                }
                else
                {
                    LoggerManager.Warn("ID {0} - Impossibile leggere informazioni sullo slave {1} dell'unità '{2}'", sHeadLog, i, sDesc);
                    usResult[i] = 0;
                }
            }
            sLogComposition = string.Join(",", usResult.Select(type => type.ToString()).ToArray());
            LoggerManager.Info("ID {0} - Composizione unità '{1}': [{2}]", sHeadLog, sDesc, sLogComposition);
            return usResult;
        }

        protected virtual void WakeUpECUs(string sHeadLog, bool force)
        {
            if (IsECU1Available || force)
            {
                LoggerManager.Debug("ID {0} - Sending WakeUP ECU1", sHeadLog);
                SendWakeUp(fioDevice.MODBUSecu1Address);
            }
            if (IsECU2Available || force)
            {
                LoggerManager.Debug("ID {0} - Sending WakeUP ECU2", sHeadLog);
                SendWakeUp(fioDevice.MODBUSecu2Address);
            }
            ClearError();
        }
        private void SendWakeUp(byte ModbusBaseAddress)
        {
            byte[] rxBuffer = ReadRegisters(DataManagers.ModbusInfo.ModbusFunction.ReadHoldingRegisters, (byte)(ModbusBaseAddress + 1), 204, 1, 50);
        }

        public bool IsECU1Available { get { return fioDevice.ECU1_slave != null; } }
        public bool IsECU2Available { get { return fioDevice.ECU2_slave != null; } }
        public bool IsSlavePresent(FIOModule Modulo, FIODatabaseType Tipo, uint uiProgressivo)
        {   //Uno Slave è presente se ha un indirizzo MODBUS (metodo non molto efficente ma evita di duplicare codice) 
            //return pdFIOdevice.GetModbusAddress(new FIO_LogicalObject(Modulo, uiProgressivo, Tipo, (FIOECUObjectId)0)) != 0;
            return fioDevice.GetModbusAddress(new FioLogicalObject(Modulo, uiProgressivo, Tipo, 0)) != 0;
        }

        #endregion

        /// <summary>
        /// Eccezioni specifiche del FIO2 (§2.2 del manuale)
        /// </summary>
        /// <returns></returns>
        protected override string MapErrorCode()
        {
            switch (ErrorCode - 0x10)
            {
                case 252:
                    return "COMMUNICATON CHANNEL BUSY";
                case 253:
                    return "ACCESS DENIED";
            }
            return base.MapErrorCode();
        }

        #region Metodi per il protocollo di scambio dati

        //Cancellazione di tutta la flash. Necessaria solo se l'apparato memorizza i frame in flash 
        public bool ClearAllArea(byte slave, Area area)
        {
            return dataTransferWrapper.ClearAllArea(slave, area);
        }

        public bool FlashBlockErase(byte slave, Area area, ushort blockNumber)
        {
            return dataTransferWrapper.FlashBlockErase(slave, area, blockNumber);
        }

        //Per aggiornamento firmware e scrittura della configurazione
        public bool WriteFrame(byte slave, Area area, uint startAddress, byte[] frame)
        {
            return dataTransferWrapper.WriteFrame(slave, area, startAddress, frame);
        }

        //Per la lettura della configurazione
        public byte[] ReadFrame(byte slave, Area area, uint startAddress, ushort frameLen)
        {
            return dataTransferWrapper.ReadFrame(slave, area, startAddress, frameLen);
        }

        public bool Validate(byte slave, Area area, uint imgDimension, ushort imgCRC)
        {
            return dataTransferWrapper.Validate(slave, area, imgDimension, imgCRC);
        }

        public bool Validate(byte slave, Area area, uint imgDimension, ushort imgCRC, int validationTime)
        {
            return dataTransferWrapper.Validate(slave, area, imgDimension, imgCRC, validationTime);
        }

        public bool ValidateImmediately(byte slave, Area area, uint imgDimension, ushort imgCRC)
        {
            return dataTransferWrapper.ValidateImmediately(slave, area, imgDimension, imgCRC);
        }

        public bool ValidateWithTime(byte slave, Area area, uint imgDimension, ushort imgCRC, DateTime dt)
        {
            return dataTransferWrapper.ValidateWithTime(slave, area, imgDimension, imgCRC, dt);
        }

        public bool ValidateMulti(byte slave, Area area, uint imgDimension, ushort imgCRC, DateTime dt, byte[] slaves)
        {
            return dataTransferWrapper.ValidateMulti(slave, area, imgDimension, imgCRC, dt, slaves);
        }

        public bool CheckValidation(byte slave, byte areaId)
        {
            return dataTransferWrapper.CheckValidation(slave, areaId);
        }

        #endregion    
    }



    public class FIO1_Protocol : FIO_ECUProtocol
    {
        public FIO1_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.ASCII)
        {
            base.fioInterpreter = new Fio1_Interpreter();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);

            MeterCommunicationResult cr = FioEarlyLogin("conn");
            if (cr != MeterCommunicationResult.OK_OK)
            {
                return cr;
            }
            MeterCommunicationResult retVal = base.Identification(out identifData);
            identifData.cost = Costruttore.FIORENTINI_FIO;
            return retVal;
        }

        private MeterCommunicationResult FioEarlyLogin(string PasswordForEarlyLogin)
        {
            try
            {
                //Invio PASSWORD ?!? Non posso identificare senza quindi tutti i dispositivo hanno la stessa password??? SÌ
                if (PasswordForEarlyLogin.Length == 0)
                    return MeterCommunicationResult.OK_OK;
                byte[] buffer = Encoding.ASCII.GetBytes(PasswordForEarlyLogin.PadRight(8, '\x0').Substring(0, 8));

                FioMnemonicObject mneObj = new FioMnemonicObject(FIOObjectId.Login);

                //In caso di timeout aspetto 1 secondo e poi riprovo una volta
                //Scrittura della password
                if (!WriteMnemomonicObject(mneObj, buffer, false))
                {
                    if (ErrorCode == -1)
                    {
                        LoggerManager.Info($"Device from {_device.RemoteAddress} - First try failed during password write");
                        System.Threading.Thread.Sleep(1000);
                        //if (!TryWriteLogicalRegs(new FIO_LogicalObject(FIOECUObjectId.ConnectionPassword), buffer))
                        if (!WriteMnemomonicObject(mneObj, buffer, false))
                        {
                            LoggerManager.Warn($"Device from {_device.RemoteAddress} - Login failed on password write (time out)");
                            return MeterCommunicationResult.NOK_HostNotResponding;  //!?! Qual è il migliore per indicare un fallimento?
                        }
                    }
                    else
                    {
                        LoggerManager.Warn($"Device from {_device.RemoteAddress} - Login failed on password write");
                        return MeterCommunicationResult.KO_RejectedRequest;  //!?! Qual è il migliore per indicare un fallimento?
                    }
                }
                //Scrittura del codice di LOGIN per modifica
                WriteCommandActivation(mneObj, false);
                return MeterCommunicationResult.OK_OK;
            }
            catch (Exception ex)
            {
                LoggerManager.Info("Device connected on {0} from {1} not identified for: {2}", _device.LocalAddress, _device.RemoteAddress, ex.Message);
                //identifData.idtlt = Globals.UNKNOWN_IDENTIFIER;
                return MeterCommunicationResult.KO_InternalError;
            }
        }
    }

    public class FIO2_Protocol : FIO_ECUProtocol
    {
        public FIO2_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.TCP)
        {
            base.fioInterpreter = new Fio2_Interpreter();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult retVal = base.Identification(out identifData);
            identifData.cost = Costruttore.FIORENTINI_FIO2;
            return retVal;
        }

        public override LoginResult Login(byte[] username, byte[] password)
        {
            FioMnemonicObject mneObj = new FioMnemonicObject(FIOObjectId.GdFStationId);
            if (!WriteMnemomonicObject(mneObj, username, false))
            {
                LoggerManager.Warn("Identificazione fallita durante la scrittura della Station Id");
                return LoginResult.ProtocolError;
            }

            mneObj = new FioMnemonicObject(FIOObjectId.GdFLoginPassword);
            if (!WriteMnemomonicObject(mneObj, password, false))
            {
                LoggerManager.Warn("Identificazione fallita durante la scrittura della Password");
                return LoginResult.ProtocolError;
            }

            if (!WriteCommandActivation(mneObj, false))
            {
                LoggerManager.Warn("Identificazione fallita durante la scrittura della Password");
                return LoginResult.ProtocolError;
            }
            return LoginResult.LoginOk;
        }
    }

    public class EXPLORER_DL_Protocol : FIO_ECUProtocol
    {
        public EXPLORER_DL_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.ASCII)
        {
            base.fioInterpreter = new ExplorerDL_Interpreter();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult retVal = base.Identification(out identifData);
            identifData.cost = Costruttore.FIORENTINI_DL;
            return retVal;
        }

        protected override string GetIdentificationKey()
        {
            byte[] buffer = ReadBytes(FIOObjectId.IdentificationCode);
            string sResult = StringByteHelper.ByteArrayToString(buffer);
            LoggerManager.Info("Device from {0} - Identification result: {1}", _device.RemoteAddress, sResult);
            _device.sHeaderLog = sResult;
            return sResult;
        }
    }

    public class Smartlog_Protocol : FIO_ECUProtocol
    {
        private IdentificationAdditionalInfo deviceInfo;
        public IdentificationAdditionalInfo DeviceInfo
        {
            get { return deviceInfo; }
        }

        const int UNUSED = 0;
        private bool terminalConnection = false;

        public Smartlog_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.FIORENTINI)
        {
            RX_TIMEOUT_MS = 20000;
            COMMUNICATION_TRIES = 1;

            readCommParamsFromConfig();

            base.fioInterpreter = new Smartlog_Interpreter();
            dataTransferWrapper.ReceiveTimeout = RX_TIMEOUT_MS;
        }

        #region Identification

        private void readCommParamsFromConfig()
        {
            var appOptions = SacApplication.Current.Options;

            //TMBL [SHARING ConfigurationManager]
            if (appOptions.ReceiveTimeout is not null)
            {
                RX_TIMEOUT_MS = appOptions.ReceiveTimeout.Value * 1000;
            }

            if (appOptions.SendingAttempts is not null)
            {
                COMMUNICATION_TRIES = appOptions.SendingAttempts.Value;
            }
        }

        public void GetDeviceInfo()
        {
            if (terminalConnection)
            {
                GetDeviceInfoForTerminal();
            }
            else
            {
                GetDeviceInfoForDriver();
            }
        }

        private void GetDeviceInfoForDriver()
        {
            DateTime IdentifictionDateTime;
            //identifData = new IdentifyData(string.Empty, Costruttore.FIORENTINI_FIO2); //Inizializzazione necessaria per il terminale
            IdentifictionDateTime = DateTime.Now.ToUniversalTime();
            byte[] publicParametersBuffer = null;
            try
            {
                publicParametersBuffer = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.GdFParameters1And2), 1, true);
                if (publicParametersBuffer == null)
                {
                    return;
                }
            }
            catch (Exception)
            {
                throw new Exception("Error while reading identification response");
            }
            deviceInfo = new IdentificationAdditionalInfo(publicParametersBuffer);
            deviceInfo.IdentifictionDateTime = IdentifictionDateTime;
            SetPacketCounter(DeviceInfo.PacketCounter);
            //identifData = new IdentifyData(DeviceInfo.SerialNumber, Costruttore.FIORENTINI_FIO2);
            _device.sHeaderLog = DeviceInfo.stationId;
        }

        public void setDeviceInfoForTest(IdentificationAdditionalInfo di)
        {
            deviceInfo = di;
            _device.sHeaderLog = di.stationId;
        }

        public void GetDeviceInfoForTerminal()
        {
            DateTime IdentifictionDateTime;
            //identifData = new IdentifyData(string.Empty, Costruttore.FIORENTINI_FIO2); //Inizializzazione necessaria per il terminale
            IdentifictionDateTime = DateTime.Now.ToUniversalTime();
            byte[] PdrBuffer = null;
            byte[] timeBuffer = null;
            try
            {
                PdrBuffer = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.GdFStationId), 1, true);
                if (PdrBuffer == null)
                {
                    return;
                }
                timeBuffer = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.ClockGet), 1, true);
                if (timeBuffer == null)
                {
                    return;
                }
            }
            catch (Exception)
            {
                throw new Exception("Error while reading identification response");
            }
            deviceInfo = new IdentificationAdditionalInfo();
            deviceInfo.IdentifictionDateTime = IdentifictionDateTime;
            deviceInfo.stationId = Encoding.ASCII.GetString(PdrBuffer.Where(t => t != 0).ToArray());
            _device.sHeaderLog = DeviceInfo.stationId;
            SetPacketCounter(DeviceInfo.PacketCounter);
            //identifData = new IdentifyData(DeviceInfo.SerialNumber, Costruttore.FIORENTINI_FIO2);
        }

        protected override string GetIdentificationKey()
        {
            GetDeviceInfo();
            return DeviceInfo.stationId;
        }

        //Deve essere chiamata solo dal terminale
        public string GetIdentifyKey()
        {
            string retVal = string.Empty;
            try
            {
                terminalConnection = true;
                retVal = GetIdentificationKey();
            }
            catch
            {
                LoggerManager.Error("Error while reading identification key");
                retVal = null;
            }
            return retVal;
        }

        #endregion Identification

        #region End session

        public override void EndSession(bool waitForAnswer)
        {
            byte[] buffer = FIO_ECUDataManager.FIOFormatValue((ushort)GrdfCommandsTABValues.EndOfCommunication);
            WriteMnemomonicObject(new FioMnemonicObject(FIOObjectId.GdFCommandRegister), buffer, true);
            CloseCommunication();
            LoggerManager.Info("Closing FIO_ECUProtocol: {0} packet sent, {1} packet received", traficMeter.Tx, traficMeter.Rx);
        }

        #endregion

        #region Authentication no security

        public LoginResult LoginNoSecurity(byte[] username, byte[] password)
        {
            ((ModbusFiorentiniWrapper)ProtocolWrapper).SetSecurity(ModbusFiorentiniWrapper.SecureTalkType.None, ModbusFiorentiniWrapper.AntiReplayType.None);
            //((ModbusFiorentiniWrapper)ProtocolWrapper).SetSecurityKey(password);
            //((ModbusFiorentiniWrapper)ProtocolWrapper).SetSecurity(ModbusFiorentiniWrapper.SecureTalkType.AES128ECB, ModbusFiorentiniWrapper.AntiReplayType.None);
            byte[] LoginRequest = BuildLoginRequestNoSecurity(username, password);
            SendBytes(LoginRequest);
            byte[] LoginAnswer;
            if (ReceiveBytes(out LoginAnswer, UNUSED, RX_TIMEOUT_MS) < 0)
                return LoginResult.ProtocolError;
            if (LoginAnswer[0] == 0)
            {
                return LoginResult.LoginOk;
            }
            return LoginResult.LoginError;
        }
        private byte[] BuildLoginRequestNoSecurity(byte[] username, byte[] password)
        {
            byte[] message = new byte[2 + 16 + 16];

            //message[0] = fioDevice.GetModbusAddress(new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0)); //SlaveId
            message[0] = 0; //SlaveId
            message[1] = 0x42;
            Array.Copy(username, 0, message, 2, Math.Min(username.Length, 16));
            Array.Copy(password, 0, message, 18, Math.Min(password.Length, 16));
            return message;
        }

        #endregion Authentication

        #region Authentication with security

        public override LoginResult Login(byte[] username, byte[] password)
        {
            ((ModbusFiorentiniWrapper)ProtocolWrapper).SetSecurity(ModbusFiorentiniWrapper.SecureTalkType.None, ModbusFiorentiniWrapper.AntiReplayType.None);

            //Devo chidere il token al terminale in modo da averlo "fresco": Se il token è più vecchio di 10 secondi il login viene rifiutato quindi
            //non posso fare affidamento sul token recuperato dopo la connessione perchè potrei aspettare più di 10 secondi a fare il login
            byte[] token = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.ClockGet), 1, true);
            if ((token == null) || (token.Length != 12))
            {
                return LoginResult.ProtocolError;
            }

            //byte[] LoginRequest = BuildLoginRequest(token, password);
            byte[] LoginRequest = BuildLoginRequestWithUsername(token, password, username);
            if (SendBytes(LoginRequest) < 0)
            {
                return LoginResult.ProtocolError;
            }

            byte[] LoginAnswer;
            if (ReceiveBytes(out LoginAnswer, UNUSED, RX_TIMEOUT_MS) < 0)
            {
                return LoginResult.ProtocolError;
            }

            if (LoginAnswer[1] == 0x47)
            {
                return LoginResult.LoginOk;
            }
            return LoginResult.LoginError;
        }

        private byte[] BuildLoginRequest(byte[] token, byte[] password)
        {
            //Faccio padding per portare il token a 16 bytes
            byte[] extendedToken = new byte[16];
            Array.Copy(token, 0, extendedToken, 0, token.Length);

            //Ricavo la chiave dalla password
            byte[] key = FioInfo.BuildAES256Key(password);

            //Cifro il token con AES256
            byte[] encryptedToken = AESCryptoHelper.EncryptAes256Ecb(extendedToken, key);

            byte[] message = new byte[2 + extendedToken.Length + encryptedToken.Length];

            message[0] = 0; //SlaveId
            message[1] = 0x47;
            Array.Copy(extendedToken, 0, message, 2, extendedToken.Length);
            Array.Copy(encryptedToken, 0, message, extendedToken.Length + 2, encryptedToken.Length);
            return message;
        }

        private byte[] BuildLoginRequestWithUsername(byte[] token, byte[] password, byte[] userName)
        {
            //Faccio padding per portare il token a 16 bytes
            byte[] extendedToken = new byte[16];
            Array.Copy(token, 0, extendedToken, 0, token.Length);

            //Faccio padding per portare lo user name a 16 bytes
            byte[] extendedUserName = new byte[16];
            Array.Copy(userName, 0, extendedUserName, 0, userName.Length);

            //Ricavo la chiave dalla password
            byte[] key = FioInfo.BuildAES256Key(password);

            //Cifro il token con AES256
            byte[] encryptedToken = AESCryptoHelper.EncryptAes256Ecb(extendedToken, key);

            byte[] message = new byte[2 + extendedToken.Length + encryptedToken.Length + extendedUserName.Length];

            message[0] = 0; //SlaveId
            message[1] = 0x47;
            Array.Copy(extendedToken, 0, message, 2, extendedToken.Length);
            Array.Copy(encryptedToken, 0, message, 2 + extendedToken.Length, encryptedToken.Length);
            Array.Copy(extendedUserName, 0, message, 2 + extendedToken.Length + encryptedToken.Length, extendedUserName.Length);
            return message;
        }

        #endregion Authentication

        #region Change Authentication Parameters

        public enum AuthenticationField : byte
        {
            LocalLogin = 1,
            LocalPassword = 2,
        }

        private bool ChangeAuthenticationParameters(AuthenticationField af, string value)
        {
            byte[] ChangeAuthenticationParametersRequest = null;

            if (af == AuthenticationField.LocalPassword)
            {
                //Modifica della password. //Deve essere fatta solo da remoto.
                ChangeAuthenticationParametersRequest = BuildChangeAuthenticationPasswordRequest(value);
            }
            else
            {
                //Modifica del login. //Deve essere fatta solo da locale.
                ChangeAuthenticationParametersRequest = BuildChangeAuthenticationLoginRequest(value);
            }
            if (ChangeAuthenticationParametersRequest == null)
            {
                return false;
            }

            SendBytes(ChangeAuthenticationParametersRequest);
            byte[] ChangeAuthenticationParametersResult;
            if (ReceiveBytes(out ChangeAuthenticationParametersResult, UNUSED, RX_TIMEOUT_MS) < 0)
                return false;
            return ChangeAuthenticationParametersResult[0] == 0;
        }

        private byte[] BuildChangeAuthenticationLoginRequest(string value)
        {
            byte[] newValue = Encoding.ASCII.GetBytes(value);

            byte[] message = new byte[2 + 1 + 16];  //Per default effettua il pad a 0
            message[0] = 0; //SlaveId
            message[1] = 0x43;
            message[2] = (byte)1;
            Array.Copy(newValue, 0, message, 3, Math.Min(newValue.Length, 16));
            return message;
        }

        private byte[] BuildChangeAuthenticationPasswordRequest(string value)
        {
            //Devo limitare la lunghezza della password di ingresso: il valore cifrato non deve essere superiore ai 16 bytes
            //pertanto anche il valore in chiaro non deve contenere più di 16 caratteri
            if (value.Length > 16)
            {
                string shortValue = value.Substring(0, 16);
                LoggerManager.Warn("Password \"{0}\" is too long. Setting new password \"{1}\"", value, shortValue);
                value = shortValue;
            }



            //Attenzione. Il messaggio di cambio password da mandare allo smartlog deve avere una lunghezza di 32 bytes.
            //16 sono dedicati alla vecchia password cifrata, e 16 alla nuova password cifrata.
            //Se newValue ha una lunghezza minore di 16 l'array di bytes cifrato avrà una lunghezza pari a 16, quindi
            //Il messaggio viene compilato correttamente anche se la password in chiaro è più corta di 16 bytes.
            //Ma se la password in chiaro è vuota il newValue è un array di 0 bytes e quindi anche l'array di bytes 
            //contenente il valore cifrato sarà lungo 0 bytes. In tal caso si invierebbe un messaggio contenente la sola
            //vecchia password e tale messaggio verrebbe interpretato male dalo smartlog. (Purtroppo sta accadendo in campo)
            //Per ovviare a questo inconveniente devo fare in modo che, quando la password è vuota venga cifrato un array 
            //di 16 bytes di valore 0.
            //In pratica, nel caso di stringa vuota faccio un padding di 16 bytes a 0. 
            //Potrei fare il padding a 0 in tutti i casi in cui la stringa sia di lunghezza inferiore ai 16 bytes, ma 
            //preferisco non farlo qui e lasciarlo fare all'AESCryptoHelper. Nel costruttore del cifratore infatti si specifica
            //"PaddingMode.Zeros". Bisogna ricordarsi però che potrebbe cambiare l'algoritmo di cifratura, in tal caso e 
            //dobbiamo verificare se è ancora corretto cifrare un array di bytes tutti di valore 0 nel caso in cui la stringa sia vuota. 
            byte[] newValue = Encoding.ASCII.GetBytes(value);
            if (newValue.Length == 0)
            {
                //Attenzione, per lo smartlog una stringa vuota è rappresentabile con un array di bytes in cui il primo byte
                //è il terminatore di stringa, ossia ha valore 0x00. Se cifro un array di 16 bytes va bene, ma in pratica faccio io
                //il padding a 0 invece di farlo fare all'algoritmo di cifratura. Se invece, nel caso di stringa vuota, cifro un 
                //array di un solo byte di valore 0 faccio in modo che il padding lo faccia l'algoritmo di cifratura.
                //Ai fini pratici è la stessa cosa perchè l'algoritmo di cifratura fa il padding a 0, ma usando un array di un 
                //solo byte mi cautelo nel caso in cui l'algoritmo di cifratura dovesse cambiare.
                //newValue = new byte[16];
                newValue = new byte[1];
            }
            //Con queste righe invece farei qui il padding a 0 in tutti i casi in cui la stringa sia di lunghezza inferiore ai 16 bytes.
            //sostituendo il padding della cifratura. Con questo tipo di cifratura funzionerebbe perchè anche la cifratura fa il padding a 0.
            //byte[] tmpValue = Encoding.ASCII.GetBytes(value);
            //byte[] newValue = new byte[16];
            //Array.Copy(tmpValue, newValue, tmpValue.Length);



            //Calcolo la chiave dal serial number
            byte[] key = FioInfo.BuildAES256Key(DeviceInfo.serialNumberBuffer);

            LoggerManager.Debug("key: {0}", StringByteHelper.ByteArrayToString(key));

            //Chiedo la vecchia password cifrata
            byte[] encryptedOldValue = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.GdFLocalPassword), 1, true);
            if ((encryptedOldValue == null) || (encryptedOldValue.Length != 16))
            {
                return null;
            }
            LoggerManager.Debug("encryptedOldValue: {0}", StringByteHelper.ByteArrayToString(encryptedOldValue));

            //per DEBUG decifro la vecchia password
            byte[] decryptedOldValue = AESCryptoHelper.DecryptAes256Ecb(encryptedOldValue, key);
            LoggerManager.Debug("decryptedOldValue: {0}", StringByteHelper.ByteArrayToString(decryptedOldValue));


            //Cifro la nuova password
            byte[] encryptedNewValue = AESCryptoHelper.EncryptAes256Ecb(newValue, key);
            LoggerManager.Debug("encryptedNewValue: {0}", StringByteHelper.ByteArrayToString(encryptedNewValue));

            byte[] message = new byte[2 + encryptedOldValue.Length + encryptedNewValue.Length];

            message[0] = 0; //SlaveId
            message[1] = 0x48;
            Array.Copy(encryptedOldValue, 0, message, 2, encryptedOldValue.Length);
            Array.Copy(encryptedNewValue, 0, message, encryptedOldValue.Length + 2, encryptedNewValue.Length);

            LoggerManager.Debug("message: {0}", StringByteHelper.ByteArrayToString(message));
            return message;
        }

        public bool setLocalLogin(string value)
        {
            return ChangeAuthenticationParameters(AuthenticationField.LocalLogin, value);
        }

        public bool setLocalPassword(string value)
        {
            return ChangeAuthenticationParameters(AuthenticationField.LocalPassword, value);
        }

        public bool getLocalPassword(out string value, out string errorMessage)
        {
            value = string.Empty;
            errorMessage = string.Empty;

            byte[] encryptedPassword = ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.GdFLocalPassword), 1, true);
            if ((encryptedPassword == null) || (encryptedPassword.Length != 16))
            {
                return false;
            }

            if (deviceInfo.serialNumberBuffer.Length != 12)
            {
                return false;
            }

            //byte[] key = new byte[32];
            //Array.Copy(deviceInfo.serialNumberBuffer, 0, key, 0, deviceInfo.serialNumberBuffer.Length);
            //Array.Copy(deviceInfo.serialNumberBuffer, 0, key, deviceInfo.serialNumberBuffer.Length + 4, deviceInfo.serialNumberBuffer.Length);
            byte[] key = FioInfo.BuildAES256Key(deviceInfo.serialNumberBuffer);

            byte[] decryptedPassword = AESCryptoHelper.DecryptAes256Ecb(encryptedPassword, key);
            value = Encoding.ASCII.GetString(decryptedPassword);
            //LoggerManager.Debug("decryptedPassword: {0}", value);
            return true;
        }


        #endregion Change Authentication Parameters

    }


    public class EXPLORER_MINIDL_Protocol : FIO_ECUProtocol
    {
        public EXPLORER_MINIDL_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.TCP)
        {
            base.fioInterpreter = new ExplorerMiniDL_Interpreter();
        }
    }

    public class IdentificationAdditionalInfo
    {
        public string stationId;
        public string stationName;
        public string SerialNumber;
        public byte[] serialNumberBuffer;
        public byte[] VersionRevision;
        public UInt16 PacketCounter;
        public byte[] identificationDataBuffer;
        public DateTime IdentifictionDateTime;

        public IdentificationAdditionalInfo()
        {
        }

        public IdentificationAdditionalInfo(byte[] buffer)
        {
            //Indici aggiornati alla mappa versione 20I
            if (buffer.Length < 8 + 4 + 16 + 2)
                throw new Exception("Bad format of Identification response");
            identificationDataBuffer = buffer;
            stationId = Encoding.ASCII.GetString(buffer.Skip(4).Take(16).Where(t => t != 0).ToArray());
            stationName = Encoding.ASCII.GetString(buffer.Skip(4 + 16).Take(64).Where(t => t != 0).ToArray());
            serialNumberBuffer = buffer.Skip(4 + 16 + 64 + 16).Take(12).Where(t => t != 0).ToArray();
            //SerialNumber = Encoding.ASCII.GetString(buffer.Skip(4 + 16 + 64 + 16).Take(12).Where(t => t != 0).ToArray());
            SerialNumber = Encoding.ASCII.GetString(serialNumberBuffer);
            VersionRevision = buffer.Skip(4 + 16 + 64 + 16 + 12).Take(4).ToArray();
            PacketCounter = 0;

            LoggerManager.Debug($"ID {stationId} - StationName: {stationName}, SerialNumber:{SerialNumber}");

        }
    }

}
