using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public abstract class ModbusSafeProtocol : ModbusProtocol
    {
        public ModbusSafeProtocol(IBaseDevice CurrentDevice) : base (CurrentDevice, ModbusProtocolWrapper.TCP)
        {
            CommunicationDevice = CurrentDevice;
            RX_TIMEOUT_MS = 20000;
        }

        protected ModbusSafeProtocol(IBaseDevice CurrentDevice, ModbusProtocolWrapper wrapper) : base(CurrentDevice, wrapper)
        {
            CommunicationDevice = CurrentDevice;
        }

        public void SetKey(byte[] main)
        {
            (ProtocolWrapper as ModbusSafeWrapper).Update(main);
        }

        protected LoginResult Login(byte[] username)
        {
            if (ProtocolWrapper is ModbusSafeWrapper)
            {
                byte[] buffer = new byte[] { 0x00, 0x42, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                Array.Copy(username, 0, buffer, 2, Math.Min(16, username.Length));
                SendBytes(buffer);
                const int UNUSED = 0;
                int result = ReceiveBytes(out buffer, UNUSED, RX_TIMEOUT_MS);
                if (result != 3)
                    return LoginResult.ProtocolError;
                if (buffer[2] != 0)
                    return LoginResult.LoginError;
            }
            return LoginResult.LoginOk;
        }

        public virtual LoginResult Logout(byte[] username)
        {
            if (ProtocolWrapper is ModbusSafeWrapper)
            {
                byte[] buffer = new byte[] { 0x00, 0x43, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                Array.Copy(username, 0, buffer, 2, Math.Min(16, username.Length));
                SendBytes(buffer);
                const int UNUSED = 0;
                int result = ReceiveBytes(out buffer, UNUSED, RX_TIMEOUT_MS);
                if (result != 3)
                    return LoginResult.ProtocolError;
                if (buffer[2] != 0)
                    return LoginResult.LoginError;
                return LoginResult.LoginOk;
            }
            return LoginResult.ProtocolError;
        }

        protected IBaseDevice CommunicationDevice;

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult esito = NewIdentification(out identifData);
            //Non può essere fatto il login se non è stata recuperata la chiave
            //if (esito == CommunicationResult.OK_OK && ProtocolWrapper is ModbusSafeWrapper)
            //    return Login() ? CommunicationResult.OK_OK : CommunicationResult.NOK_SecurityError;
            //_device.sHeaderLog = identifData.idtlt;
            //this.identifData = identifData;
            //if (identifData != null)
            //{
            //    if (!string.IsNullOrEmpty(identifData.idtlt))
            //        _device.sHeaderLog = identifData.idtlt;
            //}
            if (!string.IsNullOrEmpty(identifData?.idtlt))
                _device.sHeaderLog = identifData.idtlt;
            return esito;
        }

        private MeterCommunicationResult NewIdentification(out IdentifyData identifData)
        {
            //ModbusSafeWrapper current_wrapper = null;
            if (ProtocolWrapper is ModbusSafeWrapper)
            {
                //current_wrapper = (ProtocolWrapper as ModbusSafeWrapper);
                ProtocolWrapper = new ModbusTCPWrapper(CommunicationDevice, traficMeter);
            }

            byte[] identification_response = null;
            int tries = 0;
            while (identification_response == null)
            {
                if (tries++ == COMMUNICATION_TRIES)
                {
                    identifData = null;
                    return MeterCommunicationResult.KO_HostNotResponding; //oppure altro?
                }
                identification_response = ReadIdentification();
            } 
            if (identification_response[0] != 0 || identification_response[1] != 0x41)
            {
                identifData = null;
                return MeterCommunicationResult.KO_MalformedPacket;
            }

            string ProductId = Encoding.ASCII.GetString(identification_response, 2, 8).Trim('\0');
            int[] FWversion = new int[2];
            FWversion[0] = identification_response[10] * 256 + identification_response[11];
            FWversion[1] = identification_response[12] * 256 + identification_response[13];
            identifData = new IdentifyData
            {
                idtlt = Encoding.ASCII.GetString(identification_response, 14, 16).Trim('\0'),
                cost = IdentifyProductId(ProductId)
            };
            int ProtId = identification_response[30] * 256 + identification_response[31];
            switch (ProtId)
            {
                case 0:
                    if (identifData.cost.HasValue)
                        ProtocolWrapper = GetUnsafeDefaultWrapper(identifData.cost.Value);
                    return MeterCommunicationResult.OK_OK;
                case 2:
                    UInt32 ScrambledCounter = UintHelper.BigEndianToUInt(identification_response, 32);
                    ModbusSafeWrapper current_wrapper = new ModbusSafeWrapper(CommunicationDevice, traficMeter);
                    current_wrapper.Update(identifData.idtlt, ScrambledCounter);
                    ProtocolWrapper = current_wrapper;
                    return MeterCommunicationResult.OK_OK;
                default:
                    return MeterCommunicationResult.KO_SecurityError; //Oppure eccezione?
            }
        }

        byte[] ReadIdentification()
        {
            byte[] buffer = new byte[] { 0x00, 0x41 };
            SendBytes(buffer);
            const int UNUSED = 0;
            int result = ReceiveBytes(out buffer, UNUSED, RX_TIMEOUT_MS);
            if (result < 0)
                buffer = null;
            return buffer;
        }

        protected override void OnFailAction(int result)
        {
            ErrorCode = -result;
            //In caso di TimeOut è meglio richiedere il FrameCounter per rimanere allineati
            if (ErrorCode == (int)MODBUS_Error_Code.TIMEOUT && ProtocolWrapper is ModbusSafeWrapper)
            {
                //IdentifyData unused;
                ////In seguito al timeout possono arrivare dei byte in ritardo e quindi è meglio ripulire il buffer per ripartire da zero
                //CommunicationDevice.DiscardInBuffer(TimeSpan.FromSeconds(1).Milliseconds);
                //byte[] Key = (ProtocolWrapper as ModbusSafeWrapper).Key();
                //NewIdentification(out unused);
                //(ProtocolWrapper as ModbusSafeWrapper).Update(Key);
            }
        }

        Costruttore? IdentifyProductId(string product_id)
        {
            switch (product_id)
            {
                case "FIO2":
                    return Costruttore.FIORENTINI_FIO2;
                case "FIO":
                    return Costruttore.FIORENTINI_FIO;
                case "MINIDL":
                    return Costruttore.FIORENTINI_MINIDL;
                case "EXPLO_DL":
                    return Costruttore.FIORENTINI_DL;
                default:
                    return null;
            }
        }
        ModbusWrapper GetUnsafeDefaultWrapper(Costruttore cost)
        {
            switch (cost)
            {
                case Costruttore.FIORENTINI_FIO2:
                case Costruttore.FIORENTINI_MINIDL:
                    return new ModbusTCPWrapper(CommunicationDevice, traficMeter);
                case Costruttore.FIORENTINI_FIO:
                case Costruttore.FIORENTINI_DL:
                    return new ModbusASCIIWrapper(CommunicationDevice, traficMeter);
                default:
                    return ProtocolWrapper;
            }
        }
    }
}
