using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class CtrSmsBaseProtocol : CtrBaseProtocol, ISmsBaseProtocol
    {
        protected CtrPacket lastPacket;
        protected List<SmsToSendData> _messagesToSent;
        protected Feedback feedbackDelegate;


        protected CtrSmsBaseProtocol() : base(null)
        {
            _messagesToSent = new List<SmsToSendData>();
            packetSize = 140;
        }

        public List<SmsToSendData> GetSmsToSendList()
        {
            return _messagesToSent;
        }

        public void EnqueueSmsToSend(byte[] content)
        {
            SmsToSendData smsToEnqueue = new SmsToSendData();
            smsToEnqueue.byteArraySmsData = content.Clone() as byte[];
            smsToEnqueue.feedbackMethod += feedbackDelegate;
            _messagesToSent.Add(smsToEnqueue);
        }

        public void SetFeedbackDelegate(Feedback feedbackMethod)
        {
            feedbackDelegate = feedbackMethod;
        }

        public override int ReceiveUnpack(out CtrPacket packetInfo, int timeOut)
        {
            packetInfo = null;

            // se l'ultimo pacchetto (SMS) ricevuto era stato utilizzato solo per l'identificazione,
            // lo riutilizza direttamente per l'elaborazione vera e propria del contenuto
            if (lastPacket != null)
            {
                packetInfo = lastPacket;
                lastPacket = null;
                return packetSize;
            }
            byte[] packedData;

            // riceve il pacchetto
            int nRxBytes = _device.Receive(out packedData, packetSize, timeOut);
            IncrementMessageReceivedCounter(nRxBytes);

            string sTraceReceived = HexFormat(packedData);
            LoggerManager.Debug($"sTraceReceived (SMS): {sTraceReceived}");

            // verifica se sono stati ricevuti tutti i byte attesi
            //Gestisco questo tipo di pacchetto non valido come gli altri restituendo un valore minore di 0.
            if (nRxBytes != packetSize)
                return -5;

            // controlla il CRC del pacchetto
            if (!VerifyChecksum(packedData, packetSize))
                return -2;

            bool encryptionOn = IsEncrypted(packedData);
            if (encryptionOn)
            {
                PacketDecrypt(packedData);
            }

            string sTraceUncrypted = HexFormat(packedData);
            LoggerManager.Debug($"sTraceUncrypted (SMS): {sTraceUncrypted}");

            return CreateCtrPacketFromBytes(out packetInfo, packedData, encryptionOn);
        }
    }
}
