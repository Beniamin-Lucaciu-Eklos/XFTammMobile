using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System.Linq;
using System.Xml;

namespace SACObjects.Communications.Protocols
{
    public class DlmsAemProtocol : DlmsProtocol
    {
        /// <summary>
        /// Il protocollo Aem viene creato con un connettore HDLC diverso da quello standard
        /// </summary>
        /// <param name="device"></param>
        public DlmsAemProtocol(IBaseDevice device)
            : base(device, new HDLC_Connector(HDLC_Connector.AddressSize.Byte4, 1024, 1024, 1, 1, null), new DlmsLogicalNameReference())
        {
            //Nel costruttore del DlmsProtocol in caso di wrapper HDLC il cmod viene messo a StrategyMode.GSM_Outbound.
            cmod = StrategyMode.GPRS_Inbound;            //qui viene corretto.
            MAX_TRIES = 1;
            PublicAssociationRequiredForIdentification = false;
            SERVER_SAP_PHYSICALDEVICE = 0x50;
            SERVER_SAP_LOGICALDEVICE = 1;
            CLIENT_SAP_PUBLIC_PROFILE = 1;
        }

        public XmlDocument XmlReadOut;

        protected override string RequestLDN(string HeaderLog, out MeterCommunicationResult commResult)
        {
            //Anche in caso di riconnessione (che cmq dubito il device G4 sia in grado di fare), occorre procedere alla ricezione del ReadOut
            const int DIMENSIONE_READ_OUT = 237;
            byte[] ReadOut; // = new byte[DIMENSIONE_READ_OUT];
            //Simone// Verificare il caso in cui non arrivino tutti i byte desiderati
            int nReceivedByte = _device.Receive(out ReadOut, DIMENSIONE_READ_OUT, 3000);
            base.IncrementMessageReceivedCounter(nReceivedByte);
            if (nReceivedByte == 0)
            {
                commResult = MeterCommunicationResult.NOK_HostNotResponding;
                return null;
            }
            if (nReceivedByte < DIMENSIONE_READ_OUT)
            {
                commResult = MeterCommunicationResult.NOK_MalformedPacket;
                return null;
            }

            string xml = PduToXml(ReadOut.Skip(3).ToArray(), null);
            XmlReadOut = new System.Xml.XmlDocument();
            XmlReadOut.LoadXml(xml);

            //Estrazione LDN
            XmlNodeList resultNodes = XmlReadOut.DocumentElement.SelectNodes("/GetResponse/GetResponsenormal/Result/Data/Structure/Structure");
            if (resultNodes == null || resultNodes.Count != 5)
            {
                commResult = MeterCommunicationResult.NOK_MalformedPacket;
                return null;
            }
            string ldn = StringByteHelper.DecodeOctetStringAsAsciiString(resultNodes[0].ChildNodes[0].Attributes[0].Value, true);
            commResult = MeterCommunicationResult.OK_OK;
            return ldn;
        }
    }
}
