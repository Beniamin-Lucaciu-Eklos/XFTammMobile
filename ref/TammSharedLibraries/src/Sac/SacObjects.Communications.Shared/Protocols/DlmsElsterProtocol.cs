using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Dlms_Elster_DataManager;

namespace SACObjects.Communications.Protocols
{
    public class DlmsElsterProtocol : DlmsProtocol
    {
        public ElsterDlmsDeviceType elsterDeviceType;

        /// <summary>
        /// Il protocollo Elster viene creato con un connettore HDLC leggermente diverso da quello comune
        /// </summary>
        /// <param name="device"></param>
        public DlmsElsterProtocol(IBaseDevice device)
            : base(device, new HDLC_Connector(HDLC_Connector.AddressSize.Byte4, 0x07EE, 0x07EE, 0x01, 0x01, 3), new DlmsLogicalNameReference())
        {
            //Nel costruttore del DlmsProtocol in caso di wrapper HDLC il cmod viene messo a StrategyMode.GSM_Outbound.
            cmod = StrategyMode.GPRS_Inbound;            //qui viene corretto.
            MAX_TRIES = 1;
        }

        protected override MeterCommunicationResult IdentificationRequest(IdentifyData identifData)
        {
            return (elsterIdentification(identifData)) ? MeterCommunicationResult.OK_OK : MeterCommunicationResult.KO_UnknownDevice;
        }

        private bool elsterIdentification(IdentifyData identifData)
        {
            byte[] elsterMessage;
            int timeout = 15000;
            int nRxBytes = 0;
            string received = string.Empty;
            string response = string.Empty;
            bool retVal = false;
            string elsterSerialNumber = string.Empty;
            //identifData.idtlt = string.Empty;
            identifData.idtlt = _device.RemoteAddress;

            byte[] byteArrStartDelimiter = Encoding.ASCII.GetBytes("<REQUEST>");
            byte[] tmpByteArrEndDelimiter = Encoding.ASCII.GetBytes("</REQUEST>");
            byte[] byteArrEndDelimiter = new byte[tmpByteArrEndDelimiter.Length + 2];
            Array.Copy(tmpByteArrEndDelimiter, byteArrEndDelimiter, tmpByteArrEndDelimiter.Length);
            byteArrEndDelimiter[tmpByteArrEndDelimiter.Length] = 0x0d;
            byteArrEndDelimiter[tmpByteArrEndDelimiter.Length + 1] = 0x0a;

            nRxBytes = ((ISocketDevice)_device).ReceiveByteArrayDelimiter(out elsterMessage, byteArrStartDelimiter, byteArrEndDelimiter, timeout);

            if (nRxBytes > 0)
            {
                //Ho ricevuto qualcosa.
                received = Encoding.ASCII.GetString(elsterMessage);
                //Invio la risposta
                if (received.StartsWith("<REQUEST>"))
                {
                    //Cerco di capire se si tratta di un EK280 o di un themis plus:
                    received = received.Substring(0, received.LastIndexOf('>') + 1);
                    LoggerManager.Debug("Ho ricevuto {0}", received);
                    elsterDeviceType = getElsterDlmsDeviceType(received);
                    LoggerManager.Debug("elsterDeviceType = {0}", elsterDeviceType);
                    switch (elsterDeviceType)
                    {
                        case ElsterDlmsDeviceType.EK280:
                            identifData.cost = Costruttore.ELSTER_EK280;
                            break;

                        case ElsterDlmsDeviceType.ThemisPlus:
                            identifData.cost = Costruttore.ELSTER_THEMISPLUS;
                            break;
                    }

                    elsterSerialNumber = received.Substring(received.IndexOf('=') + 1, received.IndexOf(',') - received.IndexOf('=') - 1);
                    LoggerManager.Debug("elsterSerialNumber = {0}", elsterSerialNumber);
                    identifData.idtlt = elsterSerialNumber;

                    //Suppongo di basarmi sull'ID telelettura
                    IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

                    bool found = pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica);

                    if ((found) || (anagrafica != null))
                    {
                        retVal = true;
                        response = "<REQUEST>OK</REQUEST>";
                        LoggerManager.Debug("identifData.idtlt = {0}", identifData.idtlt);
                    }
                    else
                    {
                        retVal = false;
                        response = "<REQUEST>InvalidData</REQUEST>";
                        LoggerManager.Warn("PDR not found for device with serial number {0}", elsterSerialNumber);
                    }

                    LoggerManager.Debug("Invio la risposta {0}", response);
                    //_device.Send(Encoding.ASCII.GetBytes(response));
                    List<byte> rspBytes = new List<byte>(Encoding.ASCII.GetBytes(response));
                    rspBytes.Add(0x0d);
                    rspBytes.Add(0x0a);
                    _device.Send(rspBytes.ToArray());

                    System.Threading.Thread.Sleep(2000);
                }
            }
            return retVal;
        }

        private ElsterDlmsDeviceType getElsterDlmsDeviceType(string received)
        {
            ElsterDlmsDeviceType retVal;
            if (received.Contains("type="))
            {
                string contenuto = received.Substring(received.IndexOf('>') + 1, received.LastIndexOf('<') - (received.IndexOf('>') + 1));
                LoggerManager.Debug("contenuto = {0}", contenuto);
                string typeString = contenuto.Split(',')[1];
                LoggerManager.Debug("typeString = {0}", typeString);
                string sType = typeString.Substring(typeString.IndexOf("=") + 1);
                LoggerManager.Debug("sType = {0}", sType);

                if (sType.StartsWith("EK280"))
                {
                    retVal = ElsterDlmsDeviceType.EK280;
                }
                else
                {
                    retVal = ElsterDlmsDeviceType.ThemisPlus;
                }
                return retVal;
            }
            else
            {
                throw new Exception("Tipo di device non identificabile");
            }
        }

    }

}
