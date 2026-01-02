using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class IEC62056CEWEProtocol : IEC62056Protocol
    {
        public IEC62056CEWEProtocol(IBaseDevice device, string idTlt) : base(device, idTlt)
        {
        }

        public IEC62056CEWEProtocol(IBaseDevice device, StrategyMode SM, string idTlt) : base(device, SM, idTlt)
        {
        }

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

        public override string FastSwitchCommandMode(int iDelay)
        {
            SendIdentificationMessage();
            if (WaitForIdentificationReply() != MeterCommunicationResult.OK_OK)
                return null;
            SendOptionRequest(ProtocolProcedure.normal_protocol_procedure, ModeProcedure.programming_mode);
            byte[] byAnswer;
            if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
            {// Riproviamo a spedire il programming_mode perchè spesso in GPRS al primo tentativo il device non risponde
                SendOptionRequest(ProtocolProcedure.normal_protocol_procedure, ModeProcedure.programming_mode);
                if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
                    return null;
            }

            LoggerManager.Debug("ID {0} - Entered programming mode", _device.sHeaderLog);
            bProgrammingModeActive = true;

            // il device risponde con un P0(XXXXXX)
            ExtractAuthSeed(Encoding.ASCII.GetString(byAnswer));

            // per procedere con la richiesta di serial number (IDTLT) si deve prima impostare la password
            byte[] byKeyManagement;
            byte[] byKeyGarante;
            byte[] byPassw;
            PDRCache.GetKeysByPDR(deviceAddress, out byKeyManagement, out byKeyGarante, out byPassw);
            if (Login(Encoding.ASCII.GetString(byPassw), true) == false)
            {// Riproviamo a spedire la password perchè spesso in GPRS al primo tentativo il device non risponde
                if (Login(Encoding.ASCII.GetString(byPassw), true) == false)
                    return null;
            }
            // IDTLT
            SendCommand((byte)'R', (byte)'1', Encoding.ASCII.GetBytes("108700(1)"));
            if (WaitForDataMessage(out byAnswer) != MeterCommunicationResult.OK_OK)
                return null;

            string sResult;
            sResult = Encoding.ASCII.GetString(byAnswer, 2, byAnswer.Length - 4);
            LoggerManager.Debug("ID {0} - Received command result: {1}", _device.sHeaderLog, sResult);

            return sResult;
        }
    }
}
