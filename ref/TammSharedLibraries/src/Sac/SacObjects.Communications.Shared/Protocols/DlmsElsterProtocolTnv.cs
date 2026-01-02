using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsElsterDataManagerTnv;


namespace SACObjects.Communications.Protocols
{
    public class DlmsElsterProtocolTnv : DlmsProtocolTnv
    {
        /// <summary>
        /// Definisce se è un EK280 oppure un ThemisPlus
        /// </summary>
        public ElsterDlmsDeviceType ElsterDeviceType { get; set; }

        /// <summary>
        /// Il protocollo Elster viene creato con un connettore HDLC leggermente diverso da quello comune
        /// </summary>
        /// <param name="device"></param>
        public DlmsElsterProtocolTnv(IBaseDevice device)
            : base(device, new HDLC_Connector(HDLC_Connector.AddressSize.Byte4, 0x07EE, 0x07EE, 0x01, 0x01, 3), new DlmsLogicalNameReferenceTnv())
        {
            //Nel costruttore del DlmsProtocol in caso di wrapper HDLC il cmod viene messo a StrategyMode.GSM_Outbound.
            cmod = StrategyMode.GPRS_Inbound;            //qui viene corretto.
            MAX_TRIES = 1;
        }

        #region Identification

        protected override MeterCommunicationResult IdentificationRequest(IdentifyData identifData)
        {
            return ElsterIdentification(identifData) ? MeterCommunicationResult.OK_OK : MeterCommunicationResult.KO_UnknownDevice;
        }

        private bool ElsterIdentification(IdentifyData identifData)
        {
            byte[] ElsterMessage;
            int Timeout = 15000;
            bool RetVal = false;
            identifData.idtlt = _device.RemoteAddress;

            byte[] ByteArrStartDelimiter = Encoding.ASCII.GetBytes("<REQUEST>");
            byte[] TmpByteArrEndDelimiter = Encoding.ASCII.GetBytes("</REQUEST>");
            byte[] ByteArrEndDelimiter = new byte[TmpByteArrEndDelimiter.Length + 2];
            Array.Copy(TmpByteArrEndDelimiter, ByteArrEndDelimiter, TmpByteArrEndDelimiter.Length);
            ByteArrEndDelimiter[TmpByteArrEndDelimiter.Length] = 0x0d;
            ByteArrEndDelimiter[TmpByteArrEndDelimiter.Length + 1] = 0x0a;

            int NRxBytes = ((ISocketDevice)_device).ReceiveByteArrayDelimiter(out ElsterMessage, ByteArrStartDelimiter, ByteArrEndDelimiter, Timeout);

            if (NRxBytes > 0)
            {
                //Ho ricevuto qualcosa.
                string Received = Encoding.ASCII.GetString(ElsterMessage);
                //Invio la risposta
                if (Received.StartsWith("<REQUEST>"))
                {
                    //Cerco di capire se si tratta di un EK280 o di un themis plus:
                    Received = Received.Substring(0, Received.LastIndexOf('>') + 1);
                    LoggerManager.Debug($"Ho ricevuto {Received}");
                    ElsterDeviceType = GetElsterDlmsDeviceType(Received);
                    LoggerManager.Debug($"ElsterDeviceType = {ElsterDeviceType}");
                    switch (ElsterDeviceType)
                    {
                        case ElsterDlmsDeviceType.EK280:
                            identifData.cost = Costruttore.ELSTER_EK280;
                            break;

                        case ElsterDlmsDeviceType.ThemisPlus:
                            identifData.cost = Costruttore.ELSTER_THEMISPLUS;
                            break;
                    }

                    string ElsterSerialNumber = Received.Substring(Received.IndexOf('=') + 1, Received.IndexOf(',') - Received.IndexOf('=') - 1);
                    LoggerManager.Debug($"ElsterSerialNumber = {ElsterSerialNumber}");
                    identifData.idtlt = ElsterSerialNumber;

                    //Suppongo di basarmi sull'ID telelettura
                    IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                    bool Found = pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica);
                    string Response;
                    if (Found || (anagrafica != null))
                    {
                        RetVal = true;
                        Response = "<REQUEST>OK</REQUEST>";
                        LoggerManager.Debug($"identifData.idtlt = {identifData.idtlt}");
                    }
                    else
                    {
                        RetVal = false;
                        Response = "<REQUEST>InvalidData</REQUEST>";
                        LoggerManager.Warn($"PDR not found for device with serial number {ElsterSerialNumber}");
                    }

                    LoggerManager.Debug($"Invio la risposta {Response}");
                    List<byte> RspBytes = new List<byte>(Encoding.ASCII.GetBytes(Response))
                    {
                        0x0d,
                        0x0a
                    };

                    _device.Send(RspBytes.ToArray());

                    System.Threading.Thread.Sleep(2000);
                }
            }
            return RetVal;
        }

        private ElsterDlmsDeviceType GetElsterDlmsDeviceType(string received)
        {
            ElsterDlmsDeviceType RetVal;
            if (received.Contains("type="))
            {
                string Contenuto = received.Substring(received.IndexOf('>') + 1, received.LastIndexOf('<') - (received.IndexOf('>') + 1));
                LoggerManager.Debug($"contenuto = {Contenuto}");
                string TypeString = Contenuto.Split(',')[1];
                LoggerManager.Debug($"typeString = {TypeString}");
                string sType = TypeString.Substring(TypeString.IndexOf("=") + 1);
                LoggerManager.Debug($"sType = {sType}");

                if (sType.StartsWith("EK280"))
                {
                    RetVal = ElsterDlmsDeviceType.EK280;
                }
                else
                {
                    RetVal = ElsterDlmsDeviceType.ThemisPlus;
                }
                return RetVal;
            }
            else
            {
                throw new FormatException("Tipo di device non identificabile");
            }
        }

        #endregion Identification
    }

    //////Commentato perchè già presente nel namespace del protocollo XML.Da scommentare quando verrà eliminato l'XML
    ////private enum ElsterDlmsDeviceType
    ////{
    ////    EK280,
    ////    ThemisPlus
    ////}
}
