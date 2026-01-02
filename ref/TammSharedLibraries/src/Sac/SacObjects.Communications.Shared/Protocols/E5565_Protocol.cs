using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersistentStore;
using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class E5565_Protocol : BaseProtocol
    {
        //DEBUG
        //public E5565_Protocol(BaseDevice device) : base()
        //{
        //    base.anagrafica = new StrategyRegistry();
        //    anagrafica.COST = Costruttore.TECHNOLOG_NEWLOG;
        //    _device = device;
        //    anagrafica.IDTLT = "10495";
        //    base.IDTLT = anagrafica.IDTLT;
        //    equipmentID = UInt16.Parse(IDTLT);

        //    _device = device;
        //    //_device.sHeaderLog = _device.RemoteAddress;
        //    protoc = Protocolli.E5565;       //TODO (Simone): verificare se sia sostituibile con xxx is E5565_Protocol
        //    cmod = StrategyMode.GSM_Outbound;
        //}


        public E5565_Protocol(IBaseDevice device, StrategyRegistryEnhanced anagrafica) : base(device)
        {
            base.anagrafica = anagrafica;
            base.IDTLT = anagrafica.IDTLT;
            equipmentID = UInt16.Parse(IDTLT);
            _device.sHeaderLog = _device.RemoteAddress;
            protoc = Protocolli.E5565;       //TODO (Simone): verificare se sia sostituibile con xxx is E5565_Protocol
            cmod = StrategyMode.GSM_Outbound;
        }

        public override void EndSession(bool waitForAnswer)
        {
            //do nothing
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            LoggerManager.Debug($"ID {IDTLT} - Dummy identification process returns success");
            identifData = new IdentifyData(IDTLT); //, Costruttore.ELCON);
            _device.sHeaderLog = IDTLT;
            return MeterCommunicationResult.OK_OK;
        }

        byte Current_ODT;
        UInt16 equipmentID;
        public enum CommunicationResult
        {
            OK = 0,
            invalid_command,
            start_address_out_of_range,
            length_parameter_out_of_range,
            write_attempt_to_read_only_register,
            data_write_is_out_of_range_for_register,
            operational_data_table_number_not_implemented,
            register_option_not_implemented,
            existing_data_must_be_cleared_before_activation,
            illegal_write,
            illegal_read,
            temporary_buffer_full,
            hardware_fault = 128,
            send_fail = 256,
            timed_out,
            remote_disconnection,
            equipment_mismatch,
            crc_fail,
            invalid_data
        }
        enum message_type : byte
        {
            alarm = 65,
            read = 82,
            status = 83,
            write = 87
        }

        public CommunicationResult Write(byte odt, UInt16 addr, byte[] payload)
        {
            if (odt != Current_ODT)
            {
                CommunicationResult tmp = SwitchTo(odt);
                if (tmp != CommunicationResult.OK)
                    return tmp;
            }
            byte[] tx = BuildMessage(message_type.write, addr, payload);
            return GetCommandResult(tx);
        }
        public CommunicationResult Read(byte odt, UInt16 addr, byte qty, out byte[] payload)
        {
            if (odt != Current_ODT)
            {
                CommunicationResult tmp = SwitchTo(odt);
                if (tmp != CommunicationResult.OK)
                {
                    payload = null;
                    return tmp;
                }
            }
            byte[] tx = BuildMessage(message_type.read, addr, new byte[] { qty });
            return SendAndWait(tx, out payload);
        }

        private CommunicationResult SwitchTo(byte odt)
        {
            byte[] tx = BuildMessage(message_type.write, 0, new byte[] { odt });
            CommunicationResult esito = GetCommandResult(tx);
            if (esito == CommunicationResult.OK)
                Current_ODT = odt;
            return esito;
        }
        private CommunicationResult GetCommandResult(byte[] msg)
        {
            byte[] rx;
            CommunicationResult esito = SendAndWait(msg, out rx);
            if (esito == CommunicationResult.OK)
                esito = (CommunicationResult)rx[0];
            return esito;
        }
        private CommunicationResult SendAndWait(byte[] msg, out byte[] rx)
        {
            _device.Send(msg);
            byte[] header;
            int n = _device.Receive(out header, HEADER_SIZE, 12000);
            if (n <= 0)
            {
                rx = null;
                LoggerManager.Info("ID {0} - No answer waiting header", _device.sHeaderLog);
                return CommunicationResult.timed_out;
            }
            if (equipmentID != (header[0] << 8) + header[1])
            {
                rx = null;
                LoggerManager.Info("ID {0} - ID mismatch", _device.sHeaderLog);
                return CommunicationResult.equipment_mismatch;
            }
            if (header[2] != 'S' && header[2] != 'W' && header[2] != 'A')   //TODO: Gestire 'A'
            {
                rx = null;
                LoggerManager.Info("ID {0} - Unknown function code", _device.sHeaderLog);
                return CommunicationResult.invalid_command;
            }

            byte[] payload;
            n = _device.Receive(out payload, header[5] + CRC_SIZE, 30000);
            LoggerManager.Debug("ID {0} - Received {1} byte", _device.sHeaderLog, n);
            if (n <= 0)
            {
                rx = null;
                LoggerManager.Info("ID {0} - No answer waiting body", _device.sHeaderLog);
                return CommunicationResult.timed_out;
            }
            rx = header.Concat(payload).ToArray();
            UInt16 mio_crc = CRC16_CCITT.Crc.Calculate(rx, 0, rx.Length - CRC_SIZE);
            UInt16 rxed_crc = BitConverter.ToUInt16(rx, rx.Length - CRC_SIZE); //(rx[rx.Length - 1] << 8) + rx[rx.Length - 2])
            if (mio_crc != rxed_crc)
            {
                LoggerManager.Info("ID {0} - Failed CRC check computed: {1:X4} - Received: {2:X4}", _device.sHeaderLog, mio_crc, rxed_crc);
                return CommunicationResult.crc_fail;
            }
            rx = payload.Take(header[5]).ToArray();
            //TODO controlli sul campo ADDR
            return CommunicationResult.OK;
        }

        const int HEADER_SIZE = 6;
        const int CRC_SIZE = 2;
        private byte[] BuildMessage(message_type t, UInt16 addr, byte[] payload)
        {
            //check lenght
            //TODO

            int n = HEADER_SIZE + payload.Length + CRC_SIZE;
            byte[] result = new byte[n];
            //Equipment ID
            result[0] = (byte)(equipmentID >> 8);
            result[1] = (byte)(equipmentID);
            //Letter
            result[2] = (byte)t;
            //Start Address
            result[3] = (byte)(addr >> 8);
            result[4] = (byte)(addr);
            if (t == message_type.write)
            {
                //Lenght Write
                result[5] = (byte)(payload.Length);
                //Data   Write
                Array.Copy(payload, 0, result, 6, payload.Length);
            }
            else
            {
                //Lenght Read
                result[5] = payload[0];
                //Data   Read
                result[6] = 0;
            }
            //CRC CCITT-Kermit
            UInt16 crc = CRC16_CCITT.Crc.Calculate(result, 0, HEADER_SIZE + payload.Length);
            result[n - 2] = (byte)(crc);
            result[n - 1] = (byte)(crc >> 8);
            return result;
        }

    }
}
