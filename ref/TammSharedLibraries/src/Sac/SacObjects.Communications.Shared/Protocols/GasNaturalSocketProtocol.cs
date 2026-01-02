using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.GasNaturalInfo;

namespace SACObjects.Communications.Protocols
{
    public class GasNaturalSocketProtocol : BaseProtocol
    {
        public GasNaturalSocketProtocol(IBaseDevice socketDev) : base(socketDev)
        {
            protoc = Protocolli.GASNATURAL;
            cmod = StrategyMode.GPRS_Inbound;
        }

        public GNPacket firstPacket = null;
        public bool firstPacketProcessed = false;
        private readonly int timeout = 10000;

        byte[] receivedBytes;

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);
            identifData.cost = Costruttore.GASNATURAL;

            //Ricevo il primo pacchetto inviato dalla remota dovrebbe essere la richiesta di "Puesta en hora" (Impostazione dell'orario)
            GNPacket packet;
            MeterCommunicationResult comRes = ReceivePacket(out packet, out bool _);
            if (comRes != MeterCommunicationResult.OK_OK)
            {
                return comRes;
            }

            //Se il pacchetto è di tipo "Puesta en hora" non contiene l'identificativo e non posso fare la identification.
            //Rispondo con l'ora corretta, al secondo pacchetto farò la identification.
            if ((packet.msgType == "conf") && (packet.getAttribute("pr") == "hora"))
            {
                DateTime nowUTC = DateTime.Now.ToUniversalTime();
                string strTime = string.Format("{0:d4},{1:d2},{2:d2},{3:d2},{4:d2},{5:d2}", nowUTC.Year, nowUTC.Month, nowUTC.Day, nowUTC.Hour, nowUTC.Minute, nowUTC.Second);
                LoggerManager.Debug("invio messaggio sinc orario {0}", strTime);
                byte[] byteArrTime = Encoding.ASCII.GetBytes(strTime);
                _device.Send(byteArrTime);
            }

            //mi metto in attesa del secondo pacchetto
            comRes = ReceivePacket(out packet, out _);
            if (comRes != MeterCommunicationResult.OK_OK)
            {
                return comRes;
            }

            if (firstPacketProcessed == false)
            {
                firstPacket = packet;
                firstPacketProcessed = true;
            }

            identifData.idtlt = packet.remoteID;
            _device.sHeaderLog = packet.remoteID;

            return comRes;
        }

        //public bool ReceivePacket(out GNPacket packet)
        //{
        //    packet = null;
        //    bool received = _device.Receive(out receivedBytes, (byte)'<', (byte)'>', timeOut);
        //    if (received)
        //    {
        //        packet = bitesToPacket(receivedBytes);
        //        if (packet == null)
        //        {
        //            received = false;
        //        }
        //    }
        //    return received;
        //}

        public MeterCommunicationResult ReceivePacket(out GNPacket packet, out bool verified)
        {
            packet = null;
            verified = false;
            //MeterCommunicationResult comRes = MeterCommunicationResult.OK_OK;
            //Ricevo il pacchetto
            bool received = _device.Receive(out receivedBytes, (byte)'<', (byte)'>', timeout);
            if (!received)
            {
                return MeterCommunicationResult.NOK_HostNotResponding;
                //comRes = MeterCommunicationResult.NOK_HostNotResponding;
            }

            string strReceived = Encoding.ASCII.GetString(receivedBytes);

            LoggerManager.Debug("Ho ricevuto il pacchetto {0}", strReceived);

            packet = bitesToPacket(receivedBytes);
            if (packet == null)
            {
                return MeterCommunicationResult.NOK_MalformedPacket;
            }


            //Ricevo la signature
            byte[] byteArrStartDelimiter = Encoding.ASCII.GetBytes("<Signature");
            byte[] byteArrEndDelimiter = Encoding.ASCII.GetBytes($"</{packet.msgType}>");

            int nRxBytes = ((ISocketDevice)_device).ReceiveByteArrayDelimiter(out receivedBytes, byteArrStartDelimiter, byteArrEndDelimiter, timeout);
            if (nRxBytes <= 0)
            {
                return MeterCommunicationResult.NOK_HostDisconnected;
            }

            //Ho ricevuto qualcosa.
            LoggerManager.Debug("receivedBytes {0}", Encoding.ASCII.GetString(receivedBytes));

            byte[] signature = new byte[receivedBytes.Length - byteArrEndDelimiter.Length];
            Array.Copy(receivedBytes, signature, receivedBytes.Length - byteArrEndDelimiter.Length);
            string strSignature = Encoding.ASCII.GetString(signature);
            LoggerManager.Debug("Ho ricevuto la signature {0}", strSignature);

            //Devo verificare la signature
            verified = VerifyXmlMessage(strSignature, "CN=GasNatural");
            LoggerManager.Debug("verified = {0}", verified);

            return MeterCommunicationResult.OK_OK;
        }

        public static Boolean VerifyXmlMessage(string strSignature, string CertificateSubject)
        {
            // Load the certificate from the store
            X509Certificate2 cert = GetCertificateBySubject(CertificateSubject);

            // Create a new XML document
            XmlDocument xmlDocument = new XmlDocument();

            // Load the passed XML file into the document
            TextReader tr = new StringReader(strSignature);
            xmlDocument.Load(tr);

            // Create a new SignedXml object and pass it the XML document class
            SignedXml signedXml = new SignedXml(xmlDocument);

            // Find the "Signature" node and create a new XmlNodeList object
            XmlNodeList nodeList = xmlDocument.GetElementsByTagName("Signature");

            // Load the signature node
            signedXml.LoadXml((XmlElement)nodeList[0]);

            // Check the signature and return the result
            return signedXml.CheckSignature(cert, true);
        }

        public static X509Certificate2 GetCertificateBySubject(string CertificateSubject)
        {
            // Check the args. 
            if (null == CertificateSubject)
                throw new ArgumentNullException("CertificateSubject");


            // Load the certificate from the certificate store.
            X509Certificate2 cert = null;

            X509Store store = new X509Store("GN", StoreLocation.CurrentUser);

            try
            {
                // Open the store.
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                // Get the certs from the store.
                X509Certificate2Collection CertCol = store.Certificates;

                // Find the certificate with the specified subject. 
                foreach (X509Certificate2 c in CertCol)
                {
                    LoggerManager.Debug("c.Subject = {0}", c.Subject);
                    if (c.Subject.Contains(CertificateSubject))
                    {
                        cert = c;
                        break;
                    }
                }

                // Throw an exception of the certificate was not found. 
                if (cert == null)
                {
                    throw new CryptographicException("The certificate could not be found.");
                }
            }
            finally
            {
                // Close the store even if an exception was thrown.
                store.Close();
            }

            return cert;
        }


        private GNPacket bitesToPacket(byte[] bytes)
        {
            GNPacket packet = new GNPacket();
            if (bytes.Length > 3)
            {
                string[] valueParts;
                //Converto i bytes in un array di caratteri ed elimino i delimitatori
                char[] receivedCharArray = new char[bytes.Length - 2];
                for (int i = 1; i < bytes.Length - 2; i++)
                {
                    receivedCharArray[i - 1] = Convert.ToChar(bytes[i]);
                }

                string receivedString = new string(receivedCharArray);
                string[] parts = receivedString.Split(' ', (char)0x09/*TAB*/);

                //Il primo elemento è sempre il tipo di messaggio
                packet.msgType = parts[0];
                for (int i = 1; i < parts.Length; i++)
                {
                    valueParts = parts[i].Split('=');
                    switch (valueParts[0])
                    {
                        case "it":
                            packet.remoteID = valueParts[1].Substring(1, valueParts[1].Length - 2);
                            break;

                        case "um":
                            packet.meterID = valueParts[1].Substring(1, valueParts[1].Length - 2);
                            break;

                        case "fecha":
                        case "fe":
                            packet.dateTime = valueParts[1].Substring(1, valueParts[1].Length - 2);
                            break;

                        default:
                            packet.dataDict.Add(valueParts[0], valueParts[1].Substring(1, valueParts[1].Length - 2));
                            break;
                    }
                }

                if ((packet.remoteID == string.Empty)&&(packet.msgType != "conf"))
                {
                    LoggerManager.Debug("Unidentified sender");
                    packet = null;
                }
            }
            else
            {
                LoggerManager.Debug("Packet too short");
            }
            return packet;
        }

        public void SendResultResponse(bool ok)
        {
            string responseString = ok ? "HTTP/1.1 200 OK" : "HTTP/1.1 400 Bad Request";
            LoggerManager.Debug("Invio la risposta {0}", responseString);
            byte[] tmpByteArray = Encoding.ASCII.GetBytes(responseString);
            byte[] respByteArray = null;
            if (ok)
            {
                respByteArray = new byte[tmpByteArray.Length + 4];
                Array.Copy(tmpByteArray, respByteArray, tmpByteArray.Length);
                respByteArray[respByteArray.Length - 4] = 0x0D;
                respByteArray[respByteArray.Length - 3] = 0x0A;
                respByteArray[respByteArray.Length - 2] = 0x0D;
                respByteArray[respByteArray.Length - 1] = 0x0A;
            }
            else
            {
                respByteArray = new byte[tmpByteArray.Length + 2];
                Array.Copy(tmpByteArray, respByteArray, tmpByteArray.Length);
                respByteArray[respByteArray.Length - 2] = 0x0D;
                respByteArray[respByteArray.Length - 1] = 0x0A;
            }
            _device.Send(respByteArray);
        }

        public StatoComando SendSingleCommand(GNCommandData cmdData)
        {
            //Invio il comando 
            _device.Send(Encoding.ASCII.GetBytes(cmdData.command));

            //Aspetto la risposta al comando
            StatoComando esito = VerifyCommandAnswer(cmdData);

            SendResultResponse(true);
            return esito;
        }

        public StatoComando WaitAndSendSingleCommand(GNCommandData cmdData)
        {
            StatoComando cmdRes = StatoComando.Ko;
            GNPacket receivedPkt;
            MeterCommunicationResult comRes = ReceivePacket(out receivedPkt, out bool _);

            if (comRes == MeterCommunicationResult.OK_OK)
            {
                if ((receivedPkt.remoteID == cmdData.remoteID) &&
                    (receivedPkt.msgType == "cmdo"))
                {
                    //Invio il comando
                    cmdRes = SendSingleCommand(cmdData);
                }
            }
            return cmdRes;
        }

        public StatoComando WaitAndClose(string remoteID)
        {
            StatoComando cmdRes = StatoComando.Ko;
            GNPacket receivedPkt;
            MeterCommunicationResult comRes = ReceivePacket(out receivedPkt, out bool _);

            if (comRes == MeterCommunicationResult.OK_OK)
            {
                if (!((receivedPkt.remoteID == remoteID) && (receivedPkt.msgType == "cmdo")))
                {
                    comRes = MeterCommunicationResult.NOK_MalformedPacket;
                }

                //Invio comunque il comando che indica che ho finito
                SendNoMoreCommandsResponse();
            }
            return cmdRes;
        }


        public StatoComando VerifyCommandAnswer(GNCommandData cmdData)
        {
            //Resto in attesa della risposta del comando

            StatoComando cmdRes = StatoComando.Ko;

            GNPacket packet;
            MeterCommunicationResult comRes = MeterCommunicationResult.OK_OK;
            comRes = ReceivePacket(out packet, out bool _);
            LoggerManager.Debug("comRes = {0}", comRes);
            LoggerManager.Debug("packet.remoteID = {0}", packet.remoteID);
            LoggerManager.Debug("packet.msgType = {0}", packet.msgType);
            LoggerManager.Debug("cmdData.remoteID = {0}", cmdData.remoteID);
            LoggerManager.Debug("cmdData.commandType = {0}", cmdData.commandType);
            LoggerManager.Debug("cmdData.commandCounter = {0}", cmdData.commandCounter);
            LoggerManager.Debug("packet.getAttribute(\"es\") = {0}", packet.getAttribute("es"));
            if (comRes == MeterCommunicationResult.OK_OK)
            {
                if ((packet.remoteID == cmdData.remoteID) &&
                    (packet.msgType == "r_cm") &&
                    (byte.Parse(packet.getAttribute("ic")) == cmdData.commandCounter) &&
                    packet.getAttribute("es").Contains("200"))
                {
                    cmdRes = StatoComando.Ok;
                }
            }
            return cmdRes;
        }



        public void SendNoMoreCommandsResponse()
        {
            string message = "HTTP/1.1 404 Not Found";
            LoggerManager.Debug("Invio la risposta {0}", message);
            byte[] tmpByteArray = Encoding.ASCII.GetBytes(message);
            byte[] respByteArray = new byte[tmpByteArray.Length + 4];
            Array.Copy(tmpByteArray, respByteArray, tmpByteArray.Length);
            respByteArray[respByteArray.Length - 4] = 0x0D;
            respByteArray[respByteArray.Length - 3] = 0x0A;
            respByteArray[respByteArray.Length - 2] = 0x0D;
            respByteArray[respByteArray.Length - 1] = 0x0A;

            _device.Send(respByteArray);
        }

        public override void EndSession(bool waitForAnswer)
        {
        }
    }

    //TODO: Simone - Sarebbe opportuno spstare questa definizione in una classe base delle strategie che la utilizzano
    public class GNCommandData : DataManagers.BaseCommandFromMDM
    {
        public string remoteID;
        public string command;
        public string commandType;
        public byte commandCounter;

        public GNCommandData()
        {
            remoteID = string.Empty;
            command = string.Empty;
            commandType = string.Empty;
        }
    }
}
