using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    //Protocollo usato nella comunicazione con il Receiving Service per comunicazioni di servizio
    public class TerranovaServiceProtocol : TerranovaNetworkSocketProtocol
    {
        public TerranovaServiceProtocol(ISocketDevice bd) : base(bd)
        { }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData("SERVICE");
            byte[] byteResult = WaitBuffer(TimeSpan.FromSeconds(20));
            if (byteResult == null)
            {
                LoggerManager.Warn($"ID at {_device.RemoteAddress} - Device NOT identified for timeout");
                return MeterCommunicationResult.NOK_HostNotResponding;
            }

            if (byteResult.Length == 8)
            {
                if (ValidityCheck(byteResult))
                {
                    switch (byteResult[7])
                    {
                        case 0x52: //'R' (Reload)
                            LoggerManager.Info($"Service request: Reload cache from file");
                            PDRCache.ReloadFromServiceRequest();
                            break;
                        case 0x4C: //'L' (Load)
                            LoggerManager.Info($"Service request: Reload cache from SACRT");
                            PDRCache.Rinnova();
                            break;
                        case 0x43: //'C' (Clear)
                            LoggerManager.Info($"Service request: Initial condition for Stress Test");
                            PDRCache.CondizioniInzialiPerStressTest();
                            DTMCache.CondizioniInzialiPerStressTest();
                            break;
                        default:
                            LoggerManager.Error($"Service request: Command {byteResult[7]} is not valid");
                            break;
                    }
                }
                else
                    LoggerManager.Error($"Service request: Received wrong key");
            }
            else
            {
                LoggerManager.Error($"Service request: Received wrong number of bytes");
            }

            //Uscendo con un errore si interrompe la comunicazione. Rimane traccia nell'RDB (RDB.SRC='SERVICE') 
            return MeterCommunicationResult.KO_UnknownDevice;
        }

        protected bool ValidityCheck(byte[] Key)
        {
            return System.Text.Encoding.Default.GetString(Key).Substring(0, 7) == "SERVICE";
        }

    }
}
