using ProtoBuf;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public abstract class KamstrupNbiotBaseStrategy : BaseStrategy
    {
        protected KAMPProtocol _Protocol => (KAMPProtocol)baseProtocol;
        public KamstrupNbiotBaseStrategy(KAMPProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        { }

        private CoapMessage Coap;
        private KamstrupDataObjectHelper KDOHelp;
        private CborFormatStructure CborStructure;
        protected abstract ModuleMode Modulo { get; }

        /// <summary>
        /// Estrazione del datagram Cbor
        /// </summary>
        /// <param name="communicationMode"></param>
        /// <returns></returns>
        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(PersistentStore.PersistentStoreGlobals.DetDeviceTypeForCostruttore(anagrafica.COST));
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            //LoggerManager.Debug($"ID {anagrafica.IDTLT} - Strategy Start");

            byte[] dataGram = (baseProtocol as IInitialMessage).Datagram;
            byte[] commandTo = DecryptDatagram(dataGram, sr);

            if (commandTo.Length == 0)
            {
                return sr; // Esce subito se non ci sono comandi da inviare
            }

            if (!SendResponse(commandTo))
            {
                LoggerManager.Error("Unable to send and Ack message to Device");
            }

            if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
            {
                return sr;
            }

            MessageContent messageContent = CborStructure.PlaintextM.MessageContent;
            byte[] mbusData = messageContent?.MbusDataMessage?.MBusDecryptedPacket;

            if (mbusData == null)
            {
                return sr; // Esce subito se non c'è un pacchetto decifrato
            }

            try
            {
                sr.MeterInfo.VF = ExtractVF(messageContent.FirmwareVersion);
                BaseDataMan.EstraiDati(mbusData, sr);
                (BaseDataMan as MeasureStorageDataManager).FinalizeResult(sr, anagrafica.DTI);
                InsertTmOrRemoveMeasures(sr); //Simone§ potrebbe essere opportuno spostare questa verifica in fase di StoreMeasure
                sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList(); //Rimozione dei duplicati nella MeterDiag
                //Se non è attivo l'apposito modulo, le curve di Tot_Vm_h vengono rimosse
                if (!ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOCURVETOTALIZZATORIORARI))
                    sr.Trace.RemoveAll(t => t.PhysicalQuantity == OutType.Tot_Vm_h);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error decoding push: {ex.Message}", ex);
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }

            return sr;
        }

        /// <summary>
        /// Inserisce le misure nelle tracemeasure, se già presenti le rimuove dalla StrategyResult
        /// </summary>
        /// <param name="sr"></param>
        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            //Simone§3 Si potrebbe utilizzare con giovamento il meccanismo delle 'famiglie'
            InsertTmOrRemoveMeasures(sr, new MeasureGroup(OutType.Qm_max_g, OutType.Qm_min_g, OutType.Tenv_max_g, OutType.Tenv_min_g, OutType.T_max_g, OutType.T_min_g));
        }


        private byte[] DecryptDatagram(byte[] dataGram, IStrategyResult sr)
        {
            Coap = new CoapMessage(dataGram);
            if (!DecryptAndValidateDatagram(Coap))
            {
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Packet formal validity check failed");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                return new byte[0];
            }

            sr.CommunicationResult = MBusDecryptAndValidate(CborStructure, out byte[] Command);
            return Command;
        }

        //Decrypt and Validate Cbor Datagram
        private bool DecryptAndValidateDatagram(CoapMessage Coap)
        {
            // Plaintext estraction and Crc check with Aes Ccm
            CborStructure = new CborFormatStructure(Coap.Payload);
            CborStructure.Nonce = CborFormatStructure.ComposeCborNonce(CborStructure.UnProtectedHeader);
            LoggerManager.Debug($"Id {anagrafica.IDTLT} - Nonce {StringByteHelper.ByteArrayToString(CborStructure.Nonce)}");
            CborStructure.Tek = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_GARANTE);
            byte[] plaintext = CborFormatStructure.DecryptCBorDatagram(CborStructure, CborStructure.Nonce, CborStructure.Tek);

            if (!(plaintext[0] == 0x9F && plaintext[plaintext.Length - 1] == 0xFF))
                return false;

            LoggerManager.Debug($"Id {anagrafica.IDTLT} - Cbor Decrypted Plaintext Datagram {StringByteHelper.ByteArrayToString(plaintext)}");
            CborStructure.PlaintextM.Plaintext = plaintext;
            return true;
        }

        //Decrypt and Validate MBus Data
        private MeterCommunicationResult MBusDecryptAndValidate(CborFormatStructure CborStructure, out byte[] CommandTosend)
        {
            try
            {
                // Recupero Info e modifica datamessage
                FillCborFormatStrtureProperties(CborStructure, out byte[] Command);
                CommandTosend = Command;
                if (CborStructure.PlaintextM.MessageContent.MbusDataMessage.MBusEncryptedPacket != null)
                {
                    KDOHelp = new KamstrupDataObjectHelper(CborStructure.PlaintextM.MessageContent.MbusDataMessage.MBusEncryptedPacket, Modulo);
                    return DecryptMBusData(CborStructure.PlaintextM.MessageContent.MbusDataMessage.MBusEncryptedPacket);
                }
                return MeterCommunicationResult.NOK_MalformedPacket;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Id {anagrafica.IDTLT} - Error on Decrypt and Validate MBus Packet. {ex.Message}");
                CommandTosend = new byte[0];
                return MeterCommunicationResult.KO_MalformedPacket;
            }
        }

        private void FillCborFormatStrtureProperties(CborFormatStructure CborStruct, out byte[] Command)
        {
            // Deserialize Message Content
            CborReader readerEncryptedPlaintext = new CborReader(CborStruct.PlaintextM.Plaintext);
            CborReaderWriterOutils.ParseCborData(readerEncryptedPlaintext, out Dictionary<int, object> CborStructDictionary);

            CborStructureAngCommandToSend(CborStructDictionary, out byte[] CommandTosend);
            Command = CommandTosend;
        }

        private MeterCommunicationResult DecryptMBusData(byte[] dataMessage)
        {
            try
            {
                byte[] Key = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);
                if (Key == null)
                    LoggerManager.Debug($"Id {anagrafica.IDTLT} - Key not found");
                byte[] IV = KDOHelp.BaseMod.BuildIV;
                if (IV != null)
                    LoggerManager.Debug($"Id {anagrafica.IDTLT} - IV for decode {StringByteHelper.ByteArrayToString(IV)}");
                byte[] EncryptedMbusData = KDOHelp.BaseMod.CheckCrc(dataMessage) ? KDOHelp.BaseMod.MbusEncryptedFrame : new byte[0];
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Encrypted Data Extract for decode {StringByteHelper.ByteArrayToString(EncryptedMbusData)}");

                byte[] mBusDecryptedPayload = DecrypterMBusData(EncryptedMbusData, Key, IV);

                if (!mBusDecryptedPayload.SequenceEqual(EncryptedMbusData))
                    LoggerManager.Info($"Id {anagrafica.IDTLT} - Decrypted payload {StringByteHelper.ByteArrayToString(mBusDecryptedPayload)}");

                CborStructure.PlaintextM.MessageContent.MbusDataMessage.MBusDecryptedPacket = RebuildDataMessage(mBusDecryptedPayload);
            }

            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error decoding push: {ex.Message}", ex);
                return MeterCommunicationResult.KO_InternalError;
            }
            return MeterCommunicationResult.OK_OK;
        }

        /// <summary>
        ///Array di 4 byte: The first four digits represent the software followed by the next four digit for revision. The revision is split into two parts(rev letter and Rev number) Rev letter converted as 01=A, 02=B ..
        /// </summary>
        /// <param name="vf"></param>
        /// <returns>Firmware version string</returns>
        private string ExtractVF(byte[] vf)
        {
            try
            {
                uint softVal = BitConverter.ToUInt32(vf, 0);
                int softwareNumber = (int)(softVal / 10000);
                int revisionCode = (int)(softVal % 10000);

                int revisionLetterCode = revisionCode / 100;
                int revisionNumber = revisionCode % 100;

                if (revisionLetterCode is < 1 or > 26)
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Invalid revision letter code.");

                char revisionLetter = (char)('A' + revisionLetterCode - 1);
                return $"{softwareNumber}{revisionLetter}{revisionNumber:D2}";
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception  Extracting Firmware Versione: {ex.Message}", ex);
                return string.Empty;
            }
        }


        private bool SendResponse(byte[] Command)
        {
            // Encode del Coap, Message
            Coap.Payload = Command;
            byte[] EncodedCoap = CoapMessageManager.Encode(Coap);
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Hex Command: {StringByteHelper.ByteArrayToString(EncodedCoap)}");
            return _Protocol.SendResponse(EncodedCoap);
        }

        private void CborStructureAngCommandToSend(Dictionary<int, object> CborStructDictionary, out byte[] CommandToSend)
        {
            CommandToSend = null;
            CborStructure.PlaintextM.MessageContent = new MessageContent()
            {
                MbusDataMessage = new MbusDataMessage()
            };
            try
            {
                if (CborStructDictionary.ContainsKey(4))
                {
                    //Device Time concept
                    Dictionary<int, object> DevStatus = CborStructDictionary[4] as Dictionary<int, object>;
                    ulong devSattus = (UInt64)((Dictionary<int, object>)DevStatus[4])[3];
                    if (devSattus != 0 && devSattus != 1)
                        return;
                    CborStructure.PlaintextM.MessageContent.DeviceTimeConc = (UInt64)((Dictionary<int, object>)DevStatus[4])[3];
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Chiave non presente nel dizionario. {ex.Message} ");
                return;
            }
            foreach (var item in CborStructDictionary)
            {
                switch (item.Key)
                {
                    case 0:  //Command
                        CommandToSend = ComposeCommand(item);
                        break;
                    case 1:  //Device Data coded as Mbus, Timestamp
                        ExtractDeviceData(item);
                        break;
                    case 2:  //Ignore
                        break;
                    case 3:  //Time Synch
                        break;
                    case 4:  //Device Status, (Firmware Version, Max MTU Data Size, Last Reset Timestamp, Device Time concept
                        ExtractDeviceStatus(item);
                        break;
                    case 5:  //Device Info
                        break;
                    case 6:  //Data Tranfer Offset
                        break;
                    default:
                        LoggerManager.Warn("Payload Component Map are not implemented yet");
                        break;
                }
            }
            CommandToSend ??= ComposeDefaultCommand();
        }

        private void ExtractDeviceStatus(KeyValuePair<int, object> item)
        {
            Dictionary<int, object> DevStatus = item.Value as Dictionary<int, object>;
            CborStructure.PlaintextM.MessageContent.FirmwareVersion = ((Dictionary<int, object>)DevStatus[4])[0] as byte[];
            CborStructure.PlaintextM.MessageContent.MaxMTDUData = (ulong)((Dictionary<int, object>)DevStatus[4])[1];
            UInt32 timeStampLastReset = Convert.ToUInt32(((Dictionary<int, object>)DevStatus[4])[2]);
            CborStructure.PlaintextM.MessageContent.LastResetTimestamp = BitConverter.GetBytes(timeStampLastReset);
        }

        private void ExtractDeviceData(KeyValuePair<int, object> item)
        {
            Dictionary<int, object> DevData = item.Value as Dictionary<int, object>;
            CborStructure.PlaintextM.MessageContent.MbusDataMessage.MBusEncryptedPacket = ((Dictionary<int, object>)DevData[1])[0] as byte[];
            UInt32 timeStamp = Convert.ToUInt32(((Dictionary<int, object>)DevData[1])[1]);
            CborStructure.PlaintextM.MessageContent.MbusDataMessage.RSSI = Convert.ToByte(((Dictionary<int, object>)DevData[1])[2]);
            CborStructure.PlaintextM.MessageContent.MbusDataMessage.Timestamp = BitConverter.GetBytes(timeStamp);
            CborStructure.PlaintextM.MessageContent.MbusDataMessage.FrameKind = (FrameKind)Convert.ToByte(((Dictionary<int, object>)DevData[1])[2]);
        }


        private byte[] ComposeCommand(KeyValuePair<int, object> item)
        {
            try
            {
                SetCoapValues();
                // Recupero comando ID
                Dictionary<int, object> Command = item.Value as Dictionary<int, object>;
                ushort comId = Convert.ToUInt16(((Dictionary<int, object>)Command[0])[0]);

                // Imposta il Partial IV con il MSB
                CborStructure.UnProtectedHeader.PartialIV[0] |= 0x80;

                // Selezione del comando
                byte[] commandData = comId switch
                {
                    0 => HandleTimeSynchronizationCommand(),
                    1 => HandleAckWithEmptyData(),
                    _ => HandleUnknownCommand()
                };

                return commandData;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error in ComposeCommand: {ex.Message}");
                return Array.Empty<byte>();
            }
        }

        private void SetCoapValues()
        {
            // Imposta i valori di CoAP
            Coap.Type = CoapType.ACK;
            Coap.CodeOption = new CodeOption(CodeClassOption.Successful, CodeDetailOption.Get);
        }

        private byte[] ComposeDefaultCommand()
        {
            try
            {
                SetCoapValues();
                // Imposta il Partial IV con il MSB
                CborStructure.UnProtectedHeader.PartialIV[0] |= 0x80;
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Handle Ack With Empty Data");
                return HandleAckWithEmptyData();
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error in Compose Default Command: {ex.Message}");
                return Array.Empty<byte>();
            }
        }

        /// <summary>
        /// Handles the time synchronization command by preparing and encrypting the command.
        /// </summary>
        /// <returns>The serialized CBOR data containing the encrypted command.</returns>
        private byte[] HandleTimeSynchronizationCommand()
        {
            // Prepara il comando di sincronizzazione dell'ora
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Handle Ack with Timesynch");
            byte[] now = BitConverter.GetBytes(DateTime.UtcNow.ToUnixSeconds());
            Array.Reverse(now);
            CborStructure.Command = ComposeComandText(now, CborStructure.PlaintextM.MessageContent.DeviceTimeConc);
            CborStructure.CipherWithTag = CborFormatStructure.EncryptCBorDatagram(
                CborStructure,
                CborFormatStructure.ComposeCborNonce(CborStructure.UnProtectedHeader),
                CborStructure.Tek
            );

            return CborReaderWriterOutils.SerializeCBorData(CborStructure);
        }

        /// <summary>
        /// Handles the acknowledgment with empty data command by preparing and encrypting the command.
        /// </summary>
        /// <returns>The serialized CBOR data containing the encrypted command.</returns>
        private byte[] HandleAckWithEmptyData()
        {
            CborStructure.Command = new byte[] { 0x80 };
            CborStructure.CipherWithTag = CborFormatStructure.EncryptCBorDatagram(
                CborStructure,
                CborFormatStructure.ComposeCborNonce(CborStructure.UnProtectedHeader),
                CborStructure.Tek
            );

            return CborReaderWriterOutils.SerializeCBorData(CborStructure);
        }

        /// <summary>
        /// Handles the unknown command by logging an error and returning an empty byte array.
        /// </summary>
        /// <returns>An empty byte array indicating that the command is not implemented.</returns>
        private byte[] HandleUnknownCommand()
        {
            LoggerManager.Error("Command Not Implemented yet");
            return Array.Empty<byte>();
        }


        public override void Terminate()
        {

        }

        /// <summary>
        /// Decodifica della PDU cifrata
        /// </summary>
        /// <param name="Data">Messaggio cifrato</param>
        /// <param name="Key">Chiave</param>
        /// <param name="IV">Vettore di inizializzazione</param>
        /// <returns>Messaggio in chiaro</returns>
        protected byte[] DecrypterMBusData(byte[] Data, byte[] Key, byte[] IV)
        {
            return AESCryptoHelper.AesCtrTransform(Data, Key, IV);
        }

        /// <summary>
        /// Ricompone il messaggio decifrato per l'interpretazione
        /// </summary>
        /// <param name="decryptedPayload"></param>
        /// <returns></returns>
        protected virtual byte[] RebuildDataMessage(byte[] buffer)
        {
            int byteToCut = buffer[2] == 0x79 ? 7 : 3;
            return new byte[] { (byte)CborStructure.PlaintextM.MessageContent.DeviceTimeConc }
            .Concat(buffer.Take(byteToCut))
            .Concat(CborStructure.PlaintextM.MessageContent.MbusDataMessage.Timestamp)
            .Concat(new byte[] { CborStructure.PlaintextM.MessageContent.MbusDataMessage.RSSI })
            .Concat(buffer.Skip(byteToCut))
            .ToArray();
        }

        /// <summary>
        /// Composizione del comando di Timesync
        /// </summary>
        /// <param name="Now"></param>
        /// <returns></returns>
        protected byte[] ComposeComandText(byte[] utcNow, ulong timeConcept)
        {
            TimeSpan baseUtcOffset = (BaseDataMan as MeasureStorageDataManager)?.BaseTime.Remote.BaseUtcOffset ?? TimeSpan.Zero;
            return CborFormatStructure.CborCommand(utcNow, timeConcept, baseUtcOffset);
        }

    }
}
