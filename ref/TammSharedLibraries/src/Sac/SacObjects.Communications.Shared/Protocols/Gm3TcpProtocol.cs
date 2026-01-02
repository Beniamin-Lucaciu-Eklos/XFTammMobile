using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.Protocols
{
    public class Gm3TcpProtocol : Gm3Protocol
    {
        public Gm3TcpProtocol(IBaseDevice device) : base(device)
        {
            protoc = Protocolli.GM3;
            cmod = StrategyMode.GPRS_Inbound;
        }

        private int ReceiveTimeout = 600000;
        public byte[] IdentificationPacket;

        public List<(byte[] p, Gm3MessageType t)> AsyncPackets = new List<(byte[] p, Gm3MessageType t)>();
        private readonly Gm3MessageType[] Acceptables = new Gm3MessageType[]
        {
            Gm3MessageType.DpTableStructAnswer,
            Gm3MessageType.ZdTableStructAnswer,
            Gm3MessageType.IdentificationAnswer,
            Gm3MessageType.CurrentValuesAnswer,
            Gm3MessageType.RegisteredDataAnswer,
            Gm3MessageType.RegisteredDataNextAnswer,
            Gm3MessageType.CurrentEventsAnswer,
        };


        public string NO_HEADER_DEVICE = "[GM3 No Header Device]";

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(_device.RemoteAddress);
            _device.sHeaderLog = identifData.idtlt;

            //Il primo pacchetto che arriva può essere il pacchetto di DPTable o il pacchetto dei dati correnti.
            //Estraggo l'header e dall'header estraggo l'idtlt
            int nRx = ReceivePacket(out IdentificationPacket, ReceiveTimeout);

            //Nel caso di Ewebtel potrei distinguere tra -1 e -2 ma nel caso di Http no perchè entrano in gioco
            //diversi metodi di ricezione del device
            if (nRx < 0)
                return MeterCommunicationResult.KO_HostNotResponding;

            if (currHeaderInfo.HeaderType == Gm3HeaderType.NoHeader)
                return LoopIdentification();

            return StandardIdentification(IdentificationPacket);
        }

        private MeterCommunicationResult StandardIdentification(byte[] identificationPacket)
        {
            string idtlt = GetPacketIdtlt(identificationPacket);

            return StandardIdentification(idtlt);
        }

        private MeterCommunicationResult StandardIdentification(string idtlt)  //Simone ***
        {
            //identifData.idtlt = idtlt;
            IdentifyData identifData = new IdentifyData(idtlt);

            IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
            if (!pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
            {
                //PDR non presente nel DB
                LoggerManager.Warn($"ID {idtlt} - Dati misuratore {IDTLT} non presenti nel DB");
                return MeterCommunicationResult.KO_UnknownDevice;
            }

            return MeterCommunicationResult.OK_OK;
        }

        private MeterCommunicationResult LoopIdentification()
        {
            int nRx;
            Gm3MessageType PacketType = GetGm3MessageType(IdentificationPacket);
            AsyncPackets.Add((IdentificationPacket, PacketType));

            //Inizia un ciclo di ricezione dei pacchetti, fino a che non arriva l'identification
            bool DoIdentification = false;
            while (!DoIdentification)
            {
                nRx = ReceivePacket(out byte[] Gm3Frame, ReceiveTimeout);
                if (nRx <= 0)
                {
                    LoggerManager.Info($"ID {_device.sHeaderLog} - Device stop responding. Skipping Identification");
                    return MeterCommunicationResult.KO_HostNotResponding;
                };

                if (!IsGm3FormallyCorrect(Gm3Frame))
                {
                    LoggerManager.Info($"ID {_device.sHeaderLog} - GM3 frame is not formally correct: {LogHelper.HexFormat(Gm3Frame)}");
                    continue;
                }

                if (!CheckGm3Crc(Gm3Frame))
                    continue;

                //Da qui è corretto
                PacketType = GetGm3MessageType(Gm3Frame);

                if (!Acceptables.Contains(PacketType))
                    continue;

                AsyncPackets.Add((Gm3Frame, PacketType));

                if (PacketType == Gm3MessageType.IdentificationAnswer)
                {
                    LoggerManager.Info($"ID {_device.sHeaderLog} - RECEIVED IDENTIFICATION ANSWER. PROCEED FOR IDENTIFICATION");
                    DoIdentification = true;
                    currHeaderInfo = GetHeaderInfoFromGm3Frame89(Gm3Frame);
                }
            }

            //Quando esco dal while, devo fare l'identificazione
            return StandardIdentification(currHeaderInfo.SerialNumber);
        }

        private HeaderInfo GetHeaderInfoFromGm3Frame89(byte[] gm3Frame)
        {
            byte[] payload = gm3Frame.Skip(8).Take(gm3Frame.Length - 11).ToArray();
            List<byte[]> splitted = ByteArrayHelper.SplitByteArray(payload, 0);

            string DeviceType = Encoding.UTF8.GetString(splitted[1]);

            IDTLT = Encoding.UTF8.GetString(splitted[2]);
            LoggerManager.Info($"ID {_device.sHeaderLog} Extracted IDTLT {IDTLT} and Device type \"{DeviceType}\" from frame: {LogHelper.HexFormat(gm3Frame)}");

            PlumDeviceType plumDeviceType = HeaderInfo.GetDeviceTypeFromString(DeviceType);

            HeaderInfo retVal = new HeaderInfo()
            {
                SerialNumber = IDTLT,
                headerType = Gm3HeaderType.NoHeader,
                plumDeviceType = plumDeviceType
            };

            return retVal;
        }


        public int ReceivePacket(out byte[] packet, int timeOut)
        {
            int nRx = -2;
            if (lowerLayer == null)
                nRx = SetupLowerLayerAndReceivePacket(out packet, timeOut);
            else
                nRx = lowerLayer.ReceivePacket(out packet, timeOut);

            //Attenzione! Nel caso TCP il currDevicetype potrebbe essere fermo al pacchetto
            //precedente se la ricezione del pacchetto corrente ha restituito un nRx negativo.
            //Nel caso EWebtel invece la PrecessReceivedPacket fallisce nel caso in cui sia
            //il pacchetto con il solo header
            if (nRx > 0)
                ProcessReceivedPacket(packet);
            return nRx;
        }

        public int SetupLowerLayerAndReceivePacket(out byte[] packet, int timeOut)
        {
            int expectedLen = 4;
            packet = new byte[0];
            int nRx = _device.Receive(out byte[] fourBytes, expectedLen, timeOut);
            if (nRx != expectedLen)
                return nRx;

            if (EwebtelLowerLayer.IsPacketWithEwebtelHeader(fourBytes))
            {
                lowerLayer = new EwebtelLowerLayer(_device);
                nRx = lowerLayer.CompletePacketReception(fourBytes, out packet, timeOut);
                return nRx;
            }


            //if (Encoding.UTF8.GetString(fourBytes).ToUpper() == "POST")
            //string HttpRequestType = httpRequests.First(s => s.Substring(0, 4) == Encoding.UTF8.GetString(fourBytes).ToUpper())?.TrimEnd(' ');
            //if (!string.IsNullOrEmpty(HttpRequestType))

            if (HttpLowerLayer.IsPacketWithHttpHeader(fourBytes))
            {
                lowerLayer = new HttpLowerLayer(_device);
                nRx = lowerLayer.CompletePacketReception(fourBytes, out packet, timeOut);
                return nRx;
            }

            if (NoLowerLayer.IsPacketWithNoHeader(fourBytes))
            {
                lowerLayer = new NoLowerLayer(_device);
                nRx = lowerLayer.CompletePacketReception(fourBytes, out packet, timeOut);
                return nRx;
            }

            return -2;
        }

        public void Send(byte[] packet)
        {
            _device.Send(packet);
        }

        public override void EndSession(bool waitForAnswer)
        {
            throw new System.NotImplementedException();
        }

        internal byte[] IdentificationPackets()
        {
            if (!AsyncPackets.Any())
                return IdentificationPacket;
            else
            {
                List<byte> ConcatenatedPackets = new List<byte>();
                foreach (var (p, t) in AsyncPackets)
                {
                    ConcatenatedPackets.AddRange(p);
                }
                return ConcatenatedPackets.ToArray();
            }
        }
    }
}
