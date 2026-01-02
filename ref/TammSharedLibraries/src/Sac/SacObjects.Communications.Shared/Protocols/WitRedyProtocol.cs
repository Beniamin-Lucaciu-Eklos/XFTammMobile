using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class WitRedyProtocol : ModbusProtocol
    {
        //public List<ModuleDescriptor> moduleDescriptors;
        public new byte RemoteAddress { get; set; }

        public WitRedyProtocol(IBaseDevice socketDev, string idtlt)
            : base(socketDev, ModbusProtocolWrapper.TCP)
        {
            cmod = StrategyMode.GPRS_Outbound;
            COMMUNICATION_TRIES = 1;
            protoc = Protocolli.MODBUS;
            RemoteAddress = GetAddressFromIdtlt(idtlt);
        }

        /// <summary>
        /// Formato IDTLT: "WIT" + <ModbusAddress:3 chars> + <IdSite: 5 chars>
        /// </summary>
        /// <param name="idtlt"></param>
        /// <returns></returns>
        public static byte GetAddressFromIdtlt(string idtlt)
        {
            if (!byte.TryParse(idtlt.Substring(3, 3), out byte result))
            {
                LoggerManager.Warn($"ID {idtlt} - bad format for WIT idtlt, can't extract the ModbusAddress (using dfault value of 1)");
                result = 1;
            }
            return result;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            byte[] receivedBytes = ReadObject(RemoteAddress, 0x4D, 1); // Lettura dell'identificativo
            if (receivedBytes == null)
            {
                LoggerManager.Warn("Device not identified");
                identifData = null;
                return MeterCommunicationResult.KO_UnknownDevice;
            }
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER)
            {
                cost = Costruttore.WIT_REDY,
                idtlt = GetIdentification(receivedBytes)
            };
            return MeterCommunicationResult.OK_OK;
        }

        private string GetIdentification(byte[] receivedData)
        {
            Array.Reverse(receivedData);
            return $"WIT{RemoteAddress:D3}{BitConverter.ToUInt16(receivedData, 0):D5}";
        }

        public override void EndSession(bool waitForAnswer)
        {
            CloseCommunication();
            LoggerManager.Debug($"Closing WITModbusProtocol: {traficMeter.Tx} packet sent, {traficMeter.Rx} packet received");
        }

        public byte[] ReadObject(byte remoteAddress, ushort addr, ushort numbOfRegs)
        {
            byte[] receivedBytes;
            receivedBytes = ReadHoldingRegisters(remoteAddress, addr, numbOfRegs);
            if (receivedBytes == null)
                throw new Exception("Received null data");
            return receivedBytes;
        }
    }
}













