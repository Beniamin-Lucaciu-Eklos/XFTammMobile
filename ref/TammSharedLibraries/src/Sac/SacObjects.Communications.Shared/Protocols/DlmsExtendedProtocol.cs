using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class DlmsExtendedProtocol : DlmsProtocol, IInitialMessage
    {
        public DlmsExtendedProtocol(IBaseDevice device)
            : base(device, new TCP_Connector(), new DlmsLogicalNameReference())
        {
            IsUNITSPP = true;
            PublicAssociationRequiredForIdentification = false;
            FirstAssociationDone = true;
        }

        /// <summary>
        /// Contiene la push completa ricevuta dal device (compreso il TCP wrapper)
        /// </summary>
        public byte[] Datagram { get; private set; }

        public void SetTestDatagram(string datagram)
        {
            Datagram = StringByteHelper.StringToByteArray(datagram);
        }

        public object ExtractXmlFromDatagram()
        {
            if (Datagram != null)
            {
                string xmlResponse = PduToXml(Datagram.Skip(8).ToArray(), sm);
                xmlResponse = LogHelper.StripXmlText(xmlResponse);
                if (xmlResponse != DataManagers.DlmsObjectInfo.XML_SPECIAL_ANSWER)
                    LoggerManager.Debug($"ID {RemoteID} - Received response XML: {xmlResponse}");

                XmlDocument docResponse = new XmlDocument();
                docResponse.PreserveWhitespace = false;
                docResponse.LoadXml(xmlResponse);
                return DataManagers.Dlms_DataManager.ExtractObjectValueFromNormalResponse(docResponse);
            }
            return false;
        }

        public abstract MacAddress GetIdentification();

        /// <summary>
        /// Estrae il LDN dalla push iniziale ricevuta. Deve tornare LDN per coparire nei log ed in RDB
        /// </summary>
        /// <param name="HeaderLog"></param>
        /// <param name="commResult"></param>
        /// <returns></returns>
        protected override string RequestLDN(string HeaderLog, out MeterCommunicationResult commResult)
        {
            //Non posso usare la Receive del TCP_Wrapper perchè ho bisogno anche dell'header
            //Header utile in seguito per processare il datagramma come se fosse appena arrivato

            //Do per scontato che sia un TCP_Wrapper
            ReceiveDatagram();
            traficMeter.Rx.Increment(Datagram.Length);

            MacAddress addr = GetIdentification();

            if (addr != null)
            {
                commResult = MeterCommunicationResult.OK_OK;
                return addr.AsIDTLT; //<---- Dovrebbe evitare la necessità della cache per SystemTitle (vero ma attenzione ai meter aem di 2i)
            }
            else
            {
                //Uscendo con KO_MalformedPacket sono sicuro che la strategia finisce qua e non viene chiesto altro
                commResult = MeterCommunicationResult.KO_MalformedPacket;
                return null;
            }
        }

        private void ReceiveDatagram()
        {
            try
            {
                int nReceivedByte = _device.Receive(out byte[] TCPWrapper, 8, 3000);
                if (nReceivedByte != 8)
                    throw new FormatException("TCP Wrapper head error");
                int CFLenght = TCPWrapper[6] * 256 + TCPWrapper[7];
                nReceivedByte = _device.Receive(out byte[] CFpayload, CFLenght, 3000);
                if (nReceivedByte != CFLenght)
                    throw new FormatException("TCP Wrapper body error");
                Datagram = new byte[nReceivedByte + 8];
                Array.Copy(TCPWrapper, 0, Datagram, 0, 8);
                Array.Copy(CFpayload, 0, Datagram, 8, CFpayload.Length);
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"Device at {_device.sHeaderLog} - {ex.Message}");
                throw;
            }
        }

        public override bool PresetPublicAssociation(string sID)
        {
            // Utile solo se devo chiedere il device status o la CF17 ed il FC letto dalla push è sbagliato. 
            // Siccome se fosse sbagliato solo il frame counter non è detto che la prima richiesta sia questa
            // ma potrebbe essere gli eventi o le periodiche andrebbe prevista la richiesta del FC ogni volta.

            // In questo protocollo l'associazione pubblica con No Security non è stata fatta per cui se servisse
            // chiedere il frame counter non basterebbe settare il SetupEndPoints ma occorrerebbe fare anche l'associazione
            // Rimane da capire se questa associazione va terminata prima di continuare con la prestabilita di management o possono convivere

            if (AssociationWithSecurityLevelNone(16) == MeterCommunicationResult.OK_OK)
                return base.PresetPublicAssociation(sID);
            else
                return false;
        }
    }
}
