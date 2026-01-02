using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.FastLoggerInfo;
using static SACObjects.Communications.DataManagers.ModbusInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Protocols
{
    public class FastLoggerSocketProtocolForSimulator : ModbusProtocol
    {
        public FastLoggerSocketProtocolForSimulator(IBaseDevice currentDevice) : base(currentDevice, ModbusProtocolWrapper.TCP, MasterSlave.Slave)
        {
        }

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        public void SendBytes(byte slaveAddress, ModbusFunction receivedFunction, PacketsContainer answer, FastLoggerLogicalObject fastLoggerLogicalObject, ref bool simDone)
        {
            switch (receivedFunction)
            {
                case ModbusFunction.ReadHoldingRegisters:
                    if ((answer == null) || answer.Size == 0)
                        throw new Exception($"Missing answer");
                    answerToReadHoldingRegisters(slaveAddress, answer.GetBuffer(0));
                    break;


                case ModbusFunction.PresetSingleRegister:
                case ModbusFunction.PresetMultipleRegisters:
                    //Qui il packet container non serve
                    answerToWriteRequest(receivedFunction, fastLoggerLogicalObject.objectId, slaveAddress);
                    break;


                case ModbusFunction.ReadInputRegisters:
                    if ((answer == null) || answer.Size == 0)
                        throw new Exception($"Missing answer");
                    answerToReadReadInputRegisters(slaveAddress, answer.GetBuffer(0));
                    break;


                case ModbusFunction.ForceSingleCoil:
                    if ((answer == null) || answer.Size == 0)
                        throw new Exception($"Missing answer");
                    answerToForceSingleCoil(fastLoggerLogicalObject.objectId, slaveAddress, answer.GetBuffer(0));
                    if (fastLoggerLogicalObject.objectId == FastLoggerObjectID.EndOfSession)
                        simDone = true;
                    break;
            }
        }

        public bool answerToReadHoldingRegisters(byte slaveAddress, byte[] values)
        {
            return AnswerToReadRequest(ModbusFunction.ReadHoldingRegisters, slaveAddress, values);
        }

        public bool answerToWriteRequest(ModbusFunction receivedFunction, FastLoggerObjectID objectID, byte slaveAddress)
        {
            if ((receivedFunction == ModbusFunction.PresetMultipleRegisters) && (objectID == FastLoggerObjectID.Identification))
                objectID = FastLoggerObjectID.Authentication;

            FastLoggerLogicalObject fastLogicalObject = FastLoggerObjectInfo.GetLogicalObject(objectID);
            if (fastLogicalObject == null)
                return false;

            return AnswerToWriteRequest(receivedFunction, slaveAddress, fastLogicalObject.fieldRegisterAddress, fastLogicalObject.fieldRegisterLength);
        }

        public bool answerToReadReadInputRegisters(byte slaveAddress, byte[] values)
        {
            return AnswerToReadRequest(ModbusFunction.ReadInputRegisters, slaveAddress, values);
        }

        public bool answerToForceSingleCoil(FastLoggerObjectID objectID, byte slaveAddress, byte[] values)
        {
            FastLoggerLogicalObject fastLogicalObject = FastLoggerObjectInfo.GetLogicalObject(objectID);
            if (fastLogicalObject == null)
                return false;

            return answerToForceSingleCoil(ModbusFunction.ForceSingleCoil, slaveAddress, fastLogicalObject.fieldRegisterAddress, values);
        }
    }
}
