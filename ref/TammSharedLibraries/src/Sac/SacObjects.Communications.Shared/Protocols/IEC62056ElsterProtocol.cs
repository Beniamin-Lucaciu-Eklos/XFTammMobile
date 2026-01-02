using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class IEC62056ElsterProtocol : IEC62056Protocol
    {
        public IEC62056ElsterProtocol(IBaseDevice device) : base(device)
        {
            RequestWithIECPhysicalAddress = false;  //Questo evita di rifare la richiesta iniziale nel caso di timeout
        }

        public IEC62056ElsterProtocol(IBaseDevice device, StrategyMode SM, string idtlt) : base(device, SM, idtlt) { }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);

            ParityCheck = ParityCheckType.pcNone;
            identifData.idtlt = FastSwitchCommandMode(1500);
            if (identifData.idtlt != null)
            {
                LoggerManager.Info("ID {0} - Device reports to be {1}", _device.sHeaderLog, identifData.idtlt);
                _device.sHeaderLog = identifData.idtlt;
                return MeterCommunicationResult.OK_OK;
            }
            identifData.idtlt = PersistentStoreGlobals.UNKNOWN_IDENTIFIER;
            return (_device.ErrorCode == 10060) ? MeterCommunicationResult.NOK_HostNotResponding : MeterCommunicationResult.NOK_MalformedPacket;
        }

        protected override byte[] BuildRequestMessage()
        {//Attenzione, gli Elster non vogliono la matricola come gli altri IEC. Se servisse il multidrop bisogna sentire Elster per capire in che modo inserire la matricola nel messaggio
            return Encoding.ASCII.GetBytes("/?!\r\n");
        }
        public override string FastSwitchCommandMode(int iDelay)
        {
            SendIdentificationMessage();
            if (WaitForIdentificationReply() != MeterCommunicationResult.OK_OK)
                return null;

            SendOptionRequest(ProtocolProcedure.normal_protocol_procedure, ModeProcedure.manufacturer_mode6);
            byte[] byAnswer;
            if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
                return null;

            LoggerManager.Debug("ID {0} - Entered programming mode", _device.sHeaderLog);
            bProgrammingModeActive = true;

            // il device risponde con un P0(0B152A73A731BC0D) che serve a criptare la password
            ExtractAuthSeed(Encoding.ASCII.GetString(byAnswer));

            // IDTLT
            SendCommand((byte)'R', (byte)'1', Encoding.ASCII.GetBytes("798001(10)"));
            if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
                return null;

            string sResult;
            // da "STX(2D2D2D2D2D2D2D2D3436323037383031)ETX" -> --------46207801 -> 46207801
            sResult = StringByteHelper.ConvertHexToAscii(Encoding.ASCII.GetString(byAnswer, 2, byAnswer.Length - 4)).Replace("-", "");
            LoggerManager.Debug("ID {0} - Received command result: {1}", _device.sHeaderLog, sResult);

            return sResult;
        }

        public override String SecureAlgorithm(String password, String seed)
        {
            char[] d = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
            char[] b = new char[8];
            for (int i = 0; i < 16; i += 2)
            {
                int f = top(seed[i]);
                int s = top(seed[i + 1]);
                b[(i / 2)] = ((char)(f * 16 + s));
            }
            char[] v = new char[16];
            char[] r = new char[16];
            for (int i = 0; i < 8; i++)
            {
                v[i] = ((char)(b[i] ^ password[i]));
            }
            for (int i = 0; i < 8; i++)
            {
                int u = v[i] + v[(i + 7)];
                u %= 256;
                v[(i + 8)] = ((char)u);

                r[(i * 2)] = d[(u / 16)];
                r[(i * 2 + 1)] = d[(u % 16)];
            }
            return new String(r);
        }

        private int top(char c)
        {
            char[] d = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
            String s = c.ToString();
            char x = s.ToUpper()[0];
            int r = 0;
            for (int i = 0; i < 16; i++)
            {
                if (x == d[i])
                {
                    r = i;
                    break;
                }
            }
            return r;
        }
    }
}
