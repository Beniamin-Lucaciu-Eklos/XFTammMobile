using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class DlmsEMHProtocol_ModoE : DlmsEMHProtocol
    {
        public DlmsEMHProtocol_ModoE(string IDTLT, IBaseDevice device, byte ClientProfile, UInt16 usLogicalDeviceServer, UInt16 usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(IDTLT, device, ClientProfile, usLogicalDeviceServer, usPhysicalDeviceServer, serverAddrSize)
        { }

        //Gestisce prima il passaggio da IEC Mode C a IEC Mode E (DLMS) e poi continua con il normale protocollo HDLC/Dlms
        public override MeterCommunicationResult AssociationWithSecurityLevelNone()
        {
            // IEC Sending:/?!<CR><LF>  2F 3F 21 0D 0A
            // Moving to mode E         06 32 35 32 0D 0A
            // SNRM                     7E A0 21 00 20 76 61 21 93 11 B0 81 80 12 05 01 75 06 01 72 07 04 00 00 00 01 08 04 00 00 00 01 66 84 7E

            #region test
            //La richiesta con matricola restituisce alla richiesta "Moving to mode E" la risposta 06020502CRLF che sarebbe la risposta corretta ma poi sembra che non sia entrato in Modo E (va in timeout)
            //CallNoParity(true);
            //CallWithParity(true);

            //La richiesta senza matricola restituisce alla richiesta "Moving to mode E" la risposta 8142300371 (SH B0 EX q = Break message (programming mode)) e poi entra correttamente in Mode E
            //dalle prove fatte sembra ininfluente la parità usata comunque usiamo la parità dispari come richiesto dal protocollo IEC
            //CallNoParity(false);
            //CallWithParity(false);
            #endregion

            MeterCommunicationResult Result = MeterCommunicationResult.KO_RejectedRequest;

            //Primo tentativo con IECAddress ricavato dall'Idtlt
            CallWithParity(true);
            //Non controllo la risposta ma do per scontato di essere entrato in Modo E
            Result = base.AssociationWithSecurityLevelNone();
            if (Result == MeterCommunicationResult.OK_OK)
                return Result;

            //Secondo tentativo senza IECAddress
            CallWithParity(false);
            return base.AssociationWithSecurityLevelNone();
        }

        /// <summary>
        /// Funzione di test usata durante lo sviluppo (potrebbe servire in futuro)
        /// </summary>
        /// <param name="WithIECAddress"></param>
        /// <returns></returns>
        private bool CallNoParity(bool WithIECAddress)
        {
            bool Result = false;
            string IdtltAscii = string.Empty;
            if (WithIECAddress)
            {
                IdtltAscii = StringByteHelper.ByteArrayToString(Encoding.ASCII.GetBytes(IDTLT.Substring(8)));
            }

            byte[] Message1 = StringByteHelper.StringToByteArray("2F3F" + IdtltAscii + "210D0A");

            _device.Send(new byte[] { 0x00 });
            Thread.Sleep(1000);
            _device.Send(Message1);
            _device.Receive(out byte[] Response1, new byte[0], new byte[] { 0x0A }, 3000);

            LoggerManager.Debug($"{_device.sHeaderLog} - Received: {Encoding.ASCII.GetString(Response1)}");

            byte[] Message2 = StringByteHelper.StringToByteArray("063235320D0A");
            _device.Send(Message2);
            Result = _device.Receive(out byte[] Response2, new byte[0], new byte[] { 0x71, 0x0A }, 3000);//0x71 perchè alle volte si ottiene il Breake Message 8142300371 (SH B0 EX q )
            LoggerManager.Debug($"{_device.sHeaderLog} - Received: {Encoding.ASCII.GetString(Response2)}");
            return Result;
        }

        private bool CallWithParity(bool WithIECAddress)
        {
            bool Result = false;
            string IdtltAscii = string.Empty;
            if (WithIECAddress)
            {
                byte[] IecAddress = Encoding.ASCII.GetBytes(IDTLT.Substring(8));
                IdtltAscii = StringByteHelper.ByteArrayToString(IEC62056Protocol.EvenParitySet(IecAddress));
            }

            byte[] Message1 = StringByteHelper.StringToByteArray("AF3F" + IdtltAscii + "218D0A");

            _device.Send(new byte[] { 0x00 });
            Thread.Sleep(1000);
            _device.Send(Message1);
            _device.Receive(out byte[] Response1, new byte[0], new byte[] { 0x0A }, 3000);

            LoggerManager.Debug($"{_device.sHeaderLog} - Received: {Encoding.ASCII.GetString(Response1)}");

            byte[] Message2 = StringByteHelper.StringToByteArray("06B235B28D0A");
            _device.Send(Message2);
            Result = _device.Receive(out byte[] Response2, new byte[0], new byte[] { 0x71, 0x0A }, 3000);//0x71 perchè alle volte si ottiene il Breake Message 8142300371 (SH B0 EX q )
            LoggerManager.Debug($"{_device.sHeaderLog} - Received: {Encoding.ASCII.GetString(Response2)}");
            return Result;
        }


    }



    public class DlmsEMHProtocol : DlmsHdlcSNDynamicProtocol
    {
        public DlmsEMHProtocol(string IDTLT, IBaseDevice device, byte ClientProfile, UInt16 usLogicalDeviceServer, UInt16 usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
           : base(device, ClientProfile, usLogicalDeviceServer, usPhysicalDeviceServer, serverAddrSize)
        {
            cmod = StrategyMode.GPRS_Outbound;
        }

        public override MeterCommunicationResult AssociationWithSecurityLevelNone()
        {
            //Controllo se in anagrafica c'è l'indirizzo fisico, se no lo cerco su redis, se no lascio il default

            //Valore di default calcolato in base alla matricola
            SERVER_SAP_PHYSICALDEVICE = PhysicalDeviceServerFromIDTLT(IDTLT);

            if (anagrafica.Registry.PHYSICALADDRESS != null)
            {
                //In anagrafica è presente solo se preso da una direttiva di un test di comunicazione in cui sono indicati
                //tutti i valori di connessione, compreso l'eventuale indirizzo fisico. 
                SERVER_SAP_PHYSICALDEVICE = anagrafica.Registry.PHYSICALADDRESS.Value;
            }
            else
            {
                ushort PhysicAddress;
                if (MultiDrop.Instance.GetPhysicalAddress(anagrafica.IDTLT, out PhysicAddress))
                    SERVER_SAP_PHYSICALDEVICE = PhysicAddress;
            }
            return base.AssociationWithSecurityLevelNone();
        }


        /// <summary>
        /// Ricava il PhysicalDeviceAddress a partire dall'IDTLT secondo la formula: ultime 4 cifre + 256
        /// </summary>
        /// <param name="idtlt"></param>
        /// <returns></returns>
        public static UInt16 PhysicalDeviceServerFromIDTLT(string idtlt)
        {
            return (UInt16)(UInt16.Parse(idtlt.Substring(idtlt.Length - 4, 4)) + 256);
        }


    }
}