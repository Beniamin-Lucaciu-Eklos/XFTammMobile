using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class PacketIdentifier
    {
        public static PacketIdentifier[] ParseIdentifiers(string logid, string tipo)
        {
            string[] protocols = tipo.Split(',');
            List<PacketIdentifier> identifiers = new List<PacketIdentifier>();
            for (int i = 0; i < protocols.Length; i++)
            {
                PacketIdentifier tmp = BuildPacketIdentifierFor(protocols[i].Trim());
                if (tmp == null)
                    LoggerManager.Warn($"[{logid}] Unknown Packet Identifier in config file: {protocols[i]}");
                else
                    identifiers.Add(tmp);
            }
            return identifiers.ToArray();
        }

        public static PacketIdentifier BuildPacketIdentifierFor(string identifier_name)
        {
            switch (identifier_name.ToUpper())
            {
                case "DLMS":
                case "NBIOT":   //Tag obsoleto da non usare, mantenuto per compatibilità con i vecchi
                    return new PacketIdentifierDlms();
                case "DLMS_TNV":
                    return new PacketIdentifierDlmsTnv();
                case "CJT188_TNV":
                    return new PacketIdentifierCjt188();
                case "SYST":
                    return new PacketIdentifierSysT();
                case "AXAP":
                    return new PacketIdentifierAxiomaCoap();
                case "EDMIP":
                    return new PacketIdentifierDlmsEdmi();
                case "KAMP":
                    return new PacketIdentifierKamstrupCoap();
                default:
                    Type x = Extra.DriverDescriptor.GetPacketIdentifierType(identifier_name);
                    if (x != null && x.IsSubclassOf(typeof(PacketIdentifier)))
                        return Activator.CreateInstance(x) as PacketIdentifier;
                    return null;
            }
        }

        /// <summary>
        /// Identifica il MACAddress del mittente
        /// </summary>
        /// <param name="packet">Messaggio ricevuto da analizzare</param>
        /// <returns></returns>
        public MacAddress GetIdentificationPacket(byte[] packet)
        {
            return (isFormallyCorrect(packet)) ? getMacAddress(packet) : null;
        }
        /// <summary>
        /// Verifica della correttezza formale del messaggio rispoetto al corrente protocollo
        /// </summary>
        /// <param name="packet">Messaggio controllare</param>
        /// <returns></returns>
        protected abstract bool isFormallyCorrect(byte[] packet);
        /// <summary>
        /// Recupero del MACAddress secondo le regole del corrente protocollo
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        protected abstract MacAddress getMacAddress(byte[] packet);

        public virtual string PseudoProtocolForSincronousCommunication => "NotAvailableProtocol";
    }

    public class PacketIdentifierDlms : PacketIdentifier
    {
        //Composizione pacchetto
        //
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+-..
        // |      UDP Wrapper      |DB|08|     System Title      | ..
        // |                       |CA|  |                       | ..
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+-..
        // |            8          | 1| 1|          8            |
        //
        protected override bool isFormallyCorrect(byte[] packet)
        {
            int size = packet.Length;
            if (size <= 18)
                return false;
            if (packet[6] * 256 + packet[7] + 8 != size)
                return false;
            if ((packet[8] != 0xDB && packet[8] != 0xCA) || packet[9] != 0x08)
                return false;
            return true;
        }
        protected override MacAddress getMacAddress(byte[] packet)
        {
            const int ID_SIZE = 8;
            byte[] system_title = new byte[ID_SIZE];
            Array.Copy(packet, 10, system_title, 0, ID_SIZE);
            return new MacAddress(system_title);
        }

        public override string PseudoProtocolForSincronousCommunication => "DlmsUNITSProtocol";
    }

    //Aggiunta per gestione con il Wrapper DLMS Terranova
    public class PacketIdentifierDlmsTnv : PacketIdentifier
    {
        //Composizione pacchetto
        //
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+-..
        // |      UDP Wrapper      |DB|08|     System Title      | ..
        // |                       |CA|  |                       | ..
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+-..
        // |            8          | 1| 1|          8            |
        //
        protected override bool isFormallyCorrect(byte[] packet)
        {
            int size = packet.Length;
            if (size <= 18)
                return false;
            if (packet[6] * 256 + packet[7] + 8 != size)
                return false;
            if ((packet[8] != 0xDB && packet[8] != 0xCA) || packet[9] != 0x08)
                return false;
            return true;
        }
        protected override MacAddress getMacAddress(byte[] packet)
        {
            const int ID_SIZE = 8;
            byte[] system_title = new byte[ID_SIZE];
            Array.Copy(packet, 10, system_title, 0, ID_SIZE);
            return new MacAddress(system_title);
        }

        public override string PseudoProtocolForSincronousCommunication => "DlmsUniTsProtocolTnv";
    }

    public class PacketIdentifierDlmsEdmi : PacketIdentifierDlms
    {
        protected override MacAddress getMacAddress(byte[] packet)
        {

            //Composition from SN: Manufacturer (“EDM”)    - R - Type (“03”) -    Version (“00”) - Serial number (as a string)
            // +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            // | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 |
            // -----------------------------------------------------------------------
            // | E | D | M | R | 0 | 3 | 0 | 0 | 0 | 3 | 1  |  1 |  0 |  0 |  0 | 1  |
            // +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //Manufacturer (“EDM”)    R    Type (“03”)    Version (“00”)


            //System title compression
            // +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            // |  0   |  1    |     2    |     3      |     4      |     5      |     6    |   7   | 
            // | Manufacturer | LDN[8-9] | LDN[10-11] | LDN[12-13] | LDN[14-15] | Version  |  Type |
            // -------------------------------------------------------------------------------------
            // | 14   |  8D   |    03    |    11      |     00     |     01     |    00    |  03   |
            // +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            const int ID_SIZE = 8;
            byte[] tmp = new byte[ID_SIZE];
            Array.Copy(packet, 10, tmp, 0, ID_SIZE);
            byte[] man = tmp.Take(2).ToArray();
            byte[] sn = tmp.Skip(2).Take(4).ToArray();
            byte[] vertype = tmp.Skip(6).Take(2).ToArray();
            Array.Reverse(man);
            Array.Reverse(sn);

            byte[] system_title = man.Concat(sn).Concat(vertype).ToArray();
            return new MacAddress(system_title);
        }

        public override string PseudoProtocolForSincronousCommunication => "DlmsEdmiProtocol";
    }



    public class PacketIdentifierCjt188 : PacketIdentifier
    {
        //Composizione pacchetto
        //
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--..-+--+--+
        // |68|30|      Address       |xx|NN|   Data Field .. |CS|16|
        // +--+--+--+--+--+--+--+--+--+--+--+--+--+--+--+--..-+--+--+
        // | 1| 1|          7         | 1| 1|       NN     .. | 1| 1|
        //
        //Carino! I byte di apertura e chiusura sono simmetrici.
        public const byte StartMessage = 0x68;  //0110 1000
        public const byte NaturGasCode = 0x30;
        public const byte EndMessage = 0x16;    //0001 0110
        protected override bool isFormallyCorrect(byte[] packet)
        {
            return (packet[0] == StartMessage) && (packet[1] == NaturGasCode) && (packet[packet.Length - 1] == EndMessage);
        }

        protected override MacAddress getMacAddress(byte[] packet)
        {
            const int ID_SIZE = 7;
            byte[] addressBa = new byte[ID_SIZE];
            Array.Copy(packet, 2, addressBa, 0, ID_SIZE);
            string strAddress = StringByteHelper.ByteArrayToString(addressBa);
            LoggerManager.Debug("Creating MacAddress for ID: {0}", strAddress);
            return new Binary_MacAddress(addressBa);
        }
    }

    public class PacketIdentifierSysT : PacketIdentifier
    {
        //Composizione pacchetto
        //Il pacchetto di keep alive contiene solo il SysT del meter
        //
        // +--+--+--+--+--+--+--+--+
        // |        S y s T        |
        // +--+--+--+--+--+--+--+--+
        // |           8           |
        //
        protected override bool isFormallyCorrect(byte[] packet)
        {
            //Dovrei testare che l'LDN sia compatibile con UNI/TS???? L'utilizzo della classe MacAddress lo presuppone
            return (packet.Length == 8);    //Pacchetto KeepAlive degli elettrici CONTAR
        }

        protected override MacAddress getMacAddress(byte[] packet)
        {
            return new MacAddress(packet);
        }

    }

    public abstract class PacketIdentifierCoap : PacketIdentifier
    {
        //Composizione pacchetto
        //
        // +--+--+--+--+--+--+--+--+--+--+--+--+
        // |AABBCCCC|DDDDDDDD|EEEEEEEE|EEEEEEEE|
        // +--+--+--+--+--+--+--+--+--+--+--+--+
        // |          T O K E N                |
        // ~                                   ~
        // +--+--+--+--+--+--+--+--+--+--+--+--+
        // |         O P T I O N S             |
        // ~                                   ~
        // +--+--+--+--+--+--+--+--+--+--+--+--+
        // |11111111| PAYLOAD 
        //
        // AA               Ver
        // BB               Type
        // CCCC             Token length
        // DDDDDDDD         Code
        // EEEEEEEEEEEEEEEE Message ID
        // 
        // PAYLOAD
        // AABBCCDDEExxxxxxxx

        protected override bool isFormallyCorrect(byte[] packet)
        {
            CoapMessage tmp = new CoapMessage(packet);
            //Verifica Coap
            return IsValidCoap(tmp);
        }

        protected override MacAddress getMacAddress(byte[] packet)
        {
            CoapMessage tmp = new CoapMessage(packet);
            return GetMac(tmp);
        }

        protected virtual bool IsValidCoap(CoapMessage tmp)
        {
            return tmp.IsValid();
        }

        protected abstract MacAddress GetMac(CoapMessage tmp);
    }

    public class PacketIdentifierAxiomaCoap : PacketIdentifierCoap
    {
        protected override bool IsValidCoap(CoapMessage tmp)
        {
            return base.IsValidCoap(tmp) && tmp.Payload.Length > 2 && tmp.Payload[0] == 0x01 && (tmp.Payload[1] == 0x50 || tmp.Payload[1] == 0x40  || tmp.Payload[1] == 0x00);
        }

        protected override MacAddress GetMac(CoapMessage tmp)
        {
            byte[] tmpMacAddress = tmp.Payload.Skip(5).Take(4).Reverse().ToArray();
            return new CustomMacAddress(tmpMacAddress);
        }

        public override string PseudoProtocolForSincronousCommunication => "AXAPProtocol";
    }

    public class PacketIdentifierKamstrupCoap : PacketIdentifierCoap
    {
        protected override bool IsValidCoap(CoapMessage tmp)
        {
            return tmp.IsValid() && tmp.Payload.Length > 2 && tmp.Payload[0] == 0x83; // Mi aspetto 0x83 Array di 3 elementi 
        }

        protected override MacAddress GetMac(CoapMessage tmp)
        {
            CborFormatStructure tmpCbor = new CborFormatStructure(tmp.Payload);
            return new MacAddress(tmpCbor.UnProtectedHeader.DeviceTypeNumber);
        }

        public override string PseudoProtocolForSincronousCommunication => "KAMPProtocol";
    }
}
