using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.ModbusInfo;

namespace SACObjects.Communications.Protocols
{
    public class AusySocketProtocol : ModbusProtocol
    {
        private byte[] barcode;
        private string sBarcode;
        private byte channel;
        private byte newChannel;

        public byte[] machineStatusMessage { get; protected set; }
        public DateTime machineStatusMessageTime { get; protected set; }

        public AusySocketProtocol(IBaseDevice currentDevice)
            : base(currentDevice, ModbusProtocolWrapper.TCP, MasterSlave.Slave)
        {
            protoc = Protocolli.MODBUS;
            barcode = StringByteHelper.StringToByteArray("0000000000000000");
            channel = 255;
            newChannel = 254;
        }

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            return LoopIdentification(out identifData);
        }

        #region identificazione con ciclo while

        protected MeterCommunicationResult LoopIdentification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);
            _device.sHeaderLog = identifData.idtlt;
            //this.identifData = identifData;
            MeterCommunicationResult identificationResult = MeterCommunicationResult.OK_OK;

            byte[] message;
            bool identified = false;
            while (!identified && (identificationResult == MeterCommunicationResult.OK_OK))
            {
                if (!ReceiveBytes(out message))
                    return MeterCommunicationResult.KO_HostNotResponding;

                ModbusFunction receivedFunction = GetReceivedModbusFunction(message);
                LoggerManager.Debug($"ID {_device.sHeaderLog} - Received {receivedFunction} packet type");

                ushort modbusAddress;
                int index = AusyDataManager.EstraiValore(message, 2, out modbusAddress);
                AusyObjectID ausyObjectID = AusyObjectInfo.GetObjIdFromModbusAddress(modbusAddress);
                if (ausyObjectID == AusyObjectID.None)
                {
                    LoggerManager.Warn($"ID {_device.sHeaderLog} - Modbus Object not found for address {modbusAddress}");
                    return MeterCommunicationResult.KO_RejectedRequest;
                }

                ManageReceivedPacket(message, receivedFunction, modbusAddress, ausyObjectID, out identified, out identificationResult);
            }

            if (identified && (identificationResult == MeterCommunicationResult.OK_OK))
            {
                identifData.idtlt = sBarcode;
                _device.sHeaderLog = identifData.idtlt;
                identifData.cost = Costruttore.AUSY_XLEAF_1CH;

                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

                //Recupero l'anagrafica in modo che non debba farlo il SessioManager
                if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
                {
                    LoggerManager.Warn($"ID {identifData.idtlt} Not present in cache");
                    return MeterCommunicationResult.KO_UnknownDevice;
                }

                //return MeterCommunicationResult.OK_OK;
            }

            return identificationResult;
        }

        private void ManageReceivedPacket(byte[] message, ModbusFunction receivedFunction, ushort modbusAddress, AusyObjectID ausyObjectID, out bool identified, out MeterCommunicationResult identificationResult)
        {
            identified = false;
            identificationResult = MeterCommunicationResult.OK_OK;

            switch (receivedFunction)
            {
                case ModbusFunction.ReadHoldingRegisters:
                    ManageReceivedReadHoldingRegisters(message, modbusAddress, ausyObjectID, out identified, out identificationResult);
                    break;

                case ModbusFunction.PresetMultipleRegisters:
                    ManageReceivedPresetMultipleRegisters(message, modbusAddress, ausyObjectID, out identified, out identificationResult);
                    break;

                default:
                    //L'utilizzo di message[1] nella stampa è un po' rischioso. Se message è lungo meno di due bytes va in eccezione 
                    LoggerManager.Warn($"ID {_device.sHeaderLog} - Received unexpected function {receivedFunction} (0x{message[1]})");
                    identificationResult = MeterCommunicationResult.KO_RejectedRequest;
                    break;
            }
        }


        private void ManageReceivedReadHoldingRegisters(byte[] message, ushort modbusAddress, AusyObjectID ausyObjectID, out bool identified, out MeterCommunicationResult identificationResult)
        {
            identified = false;

            //Nella identificazione posso ricevere solo richieste di lettura del barcode
            if (ausyObjectID != AusyObjectID.Barcode)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - reading request for unexpected object: Received {ausyObjectID} Expected: {AusyObjectID.Barcode}");
                identificationResult = MeterCommunicationResult.KO_RejectedRequest;
                return;
            }

            ManageBarcodeRequestForLoop(message, modbusAddress, out identified, out identificationResult);
        }

        private void ManageBarcodeRequestForLoop(byte[] message, ushort modbusAddress, out bool identified, out MeterCommunicationResult identificationResult)
        {
            identified = false;
            identificationResult = MeterCommunicationResult.OK_OK;

            newChannel = message[0];
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Received barcode reading request on channel {newChannel}");


            //Se è la prima richiesta di barcode, o se il meter fa una richiesta
            //di barcode su un canale diverso dal precedente devo rispondere con un barcode pulito
            //ed impostare il nuovo canale come canale corrente
            if (newChannel != channel)
            {
                barcode = StringByteHelper.StringToByteArray("0000000000000000");
                channel = newChannel;
            }


            //Ho ricevuto una richiesta di lettura del Barcode sul canale
            if (!AnswerToReadRequest(channel, barcode))
                identificationResult = MeterCommunicationResult.KO_RejectedRequest;
        }

        private void ManageReceivedPresetMultipleRegisters(byte[] message, ushort modbusAddress, AusyObjectID ausyObjectID, out bool identified, out MeterCommunicationResult identificationResult)
        {
            switch (ausyObjectID)
            {
                case AusyObjectID.MachineStatusPacket:
                    ManageMachineStatusPacketWriteForLoop(message, out identified, out identificationResult);
                    break;

                case AusyObjectID.MachineStatusTrigger:
                    ManageMachineStatusTriggerWriteForLoop(message, out identified, out identificationResult);
                    break;

                default:
                    ManageUnknownObjectWriteRequest(message, modbusAddress, out identified, out identificationResult);
                    return;
            }

            //Ho ricevuto la richiesta di scrittura dello Stato della macchina, invio la risposta.
            _ = AusyDataManager.EstraiValore(message, 4, out ushort numbOfRegisters);
            if (!AnswerToWriteRequest(ModbusFunction.PresetMultipleRegisters, message[0], modbusAddress, numbOfRegisters))
            {
                identificationResult = MeterCommunicationResult.KO_RejectedRequest;
                return;
            }
        }


        private void ManageMachineStatusPacketWriteForLoop(byte[] message, out bool identified, out MeterCommunicationResult identificationResult)
        {
            //Mi salvo il DateTime.Now del momento in cui arriva il pacchetto di stato macchina.
            //Servirà nella strategia per calcolare il displacement
            machineStatusMessageTime = DateTime.UtcNow;
            int index = 9;

            identified = false;
            identificationResult = MeterCommunicationResult.OK_OK;

            //Aggiorno il deviceName ed il barcode con i valori ricevuti nel pacchetto inviato dal meter
            bool extracted = AusyDataManager.EstraiValore(message, ref index, 8, out string sDeviceName);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            sDeviceName = sDeviceName.TrimEnd('\x0');
            LoggerManager.Info($"ID {_device.sHeaderLog} - Received device name: {sDeviceName}");


            barcode = new byte[8];
            Array.Copy(message, index, barcode, 0, 8);
            extracted = AusyDataManager.EstraiValore(message, ref index, 8, out sBarcode);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            sBarcode = sBarcode.TrimEnd('\x0');
            LoggerManager.Info($"ID {sBarcode} - Received barcode: {sBarcode}");

            _device.sHeaderLog = sBarcode;

            extracted = AusyDataManager.EstraiValore(message, ref index, 4, out string firmwareVersion);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            firmwareVersion = firmwareVersion.TrimEnd('\x0');
            //LoggerManager.Info($"ID {sBarcode} - Received Firmware version: {firmwareVersion}");

            extracted = AusyDataManager.EstraiValore(message, ref index, 2, out string builtInfirmwareVersion);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            builtInfirmwareVersion = builtInfirmwareVersion.TrimEnd('\x0');
            //LoggerManager.Info($"ID {sBarcode} - Received Built in Firmware version: {builtInfirmwareVersion}");

            extracted = AusyDataManager.EstraiValore(message, ref index, 4, out string hardwareVersion);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            hardwareVersion = hardwareVersion.TrimEnd('\x0');
            //LoggerManager.Info($"ID {sBarcode} - Received Hardware version: {hardwareVersion}");

            LoggerManager.Info($"ID {sBarcode} - Received Firmware version: {firmwareVersion + builtInfirmwareVersion + hardwareVersion}");

            extracted = AusyDataManager.EstraiValore(message, ref index, 16, out string AEEGCode);
            if (!extracted)
            {
                identificationResult = MeterCommunicationResult.KO_MalformedPacket;
                return;
            }
            AEEGCode = AEEGCode.TrimEnd('\x0');
            LoggerManager.Info($"ID {sBarcode} - Received AEEGCode: {AEEGCode}");

            //Mi salvo anche il messaggio che sarà utile poi alla strategia
            machineStatusMessage = new byte[message.Length];
            Array.Copy(message, machineStatusMessage, message.Length);

            LoggerManager.Debug($"ID {sBarcode}: Utc message reception time: {machineStatusMessageTime}");

            return;
        }


        private void ManageMachineStatusTriggerWriteForLoop(byte[] message, out bool identified, out MeterCommunicationResult identificationResult)
        {
            identified = true;
            identificationResult = MeterCommunicationResult.OK_OK;
            return;
        }

        private void ManageUnknownObjectWriteRequest(byte[] message, ushort modbusAddress, out bool identified, out MeterCommunicationResult identificationResult)
        {
            identified = false;
            identificationResult = MeterCommunicationResult.OK_OK;
            LoggerManager.Warn($"ID {_device.sHeaderLog} - writing request for unexpected object at address 0x{modbusAddress:X4} that is {modbusAddress + 40001}");
        }

        #endregion identificazione con ciclo while


        public ModbusFunction GetReceivedModbusFunction(byte[] message)
        {
            if ((message == null) || (message.Length < 2) || (!Enum.IsDefined(typeof(ModbusFunction), message[1])))
                return ModbusFunction.Null;

            return (ModbusFunction)message[1];
        }


        public bool AnswerToReadRequest(byte slaveAddress, byte[] values)
        {
            return AnswerToReadRequest(ModbusFunction.ReadHoldingRegisters, slaveAddress, values);
        }

        //public bool AnswerToWriteRequest(AusyObjectID ausyObjectID, byte slaveAddress)
        //{
        //    AusyLogicalObject ausyLogicalObject = AusyObjectInfo.GetLogicalObject(ausyObjectID);
        //    if (ausyLogicalObject == null)
        //        return false;

        //    return AnswerToWriteRequest(ModbusFunction.PresetMultipleRegisters, slaveAddress, ausyLogicalObject.fieldRegisterAddress, ausyLogicalObject.fieldRegisterLength);
        //}

        //Portato Timeout a 60 secondi
        public bool ReceiveBytes(out byte[] message)
        {
            return ReceiveBytes(out message, 1, RX_TIMEOUT_MS * 6) >= 0;
        }
    }
}
