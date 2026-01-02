using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsAemProtocolTnv : DlmsProtocolTnv
    {
        /// <summary>
        /// Il protocollo Aem viene creato con un connettore HDLC diverso da quello standard
        /// </summary>
        /// <param name="device"></param>
        public DlmsAemProtocolTnv(IBaseDevice device)
            : base(device, new HDLC_Connector(HDLC_Connector.AddressSize.Byte4, 1024, 1024, 1, 1, null), new DlmsLogicalNameReferenceTnv())
        {
            //Nel costruttore del DlmsProtocol in caso di wrapper HDLC il cmod viene messo a StrategyMode.GSM_Outbound.
            cmod = StrategyMode.GPRS_Inbound;            //qui viene corretto.
            MAX_TRIES = 1;
            PublicAssociationRequiredForIdentification = false;
            SERVER_SAP_PHYSICALDEVICE = 0x50;
            SERVER_SAP_LOGICALDEVICE = 1;
            CLIENT_SAP_PUBLIC_PROFILE = 1;
        }

        public DlmsReceivedData ReadOut { get; set; }

        protected override string RequestLDN(string HeaderLog, out MeterCommunicationResult commResult)
        {
            const int DIMENSIONE_READ_OUT = 237;
            commResult = MeterCommunicationResult.OK_OK;
            CreateNoSecurityDlmsDecoder();
            //Anche in caso di riconnessione (che cmq dubito il device G4 sia in grado di fare), occorre procedere alla ricezione del ReadOut

            //Simone// Verificare il caso in cui non arrivino tutti i byte desiderati
            int nReceivedByte = _device.Receive(out byte[] ReadOut, DIMENSIONE_READ_OUT, 3000);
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

            DlmsReceivedData RecvData = DecodeReceivedPacket(ReadOut);
            if (RecvData == null)
                return null;

            this.ReadOut = RecvData; //Verrà usato dalla strategia

            //Estrazione LDN
            DlmsValueAndType Result = RecvData.dlmsValueAndType;

            //So che il risultato è una struttura: cerco tra i figli tutti i nodi struttura: devono essere 5
            DlmsValueAndType[] Nodes = Result.SelectNodes(DataManagers.DlmsObjectInfo.DlmsDataType.Structure); //Tutte le strutture nella prima struttura
            if (Nodes == null || Nodes.Length != 5)
            {
                commResult = MeterCommunicationResult.NOK_MalformedPacket;
                return null;
            }
            //La prima struttura ha come primo figlio l'octet string che consiste nell'LDN
            string OctetStringValue = StringByteHelper.ByteArrayToString((byte[])Nodes[0].GetChildNode(0).value);
            string Ldn = StringByteHelper.DecodeOctetStringAsAsciiString(OctetStringValue, true);
            return Ldn;
        }
    }
}
