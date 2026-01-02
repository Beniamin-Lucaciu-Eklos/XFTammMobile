using PersistentStore;
using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class SensusCatProtocol : FtpCoreProtocol
    {
        public SensusCatProtocol(IFileDevice fileDevice) : base(fileDevice)
        {
            protoc = Protocolli.SENSUS_GW;
        }

        protected override IdentifyData IdentifyByFile()
        {
            LoggerManager.Debug("Sensus Cat Identification Start");
            string fName = FDevice.RemoteAddress;
            if (string.IsNullOrWhiteSpace(fName) || fName.Split('_')[0] != "GTW")
                return new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            return new IdentifyData(fName.Substring(0, 16), Costruttore.SENSUS_GW);
        }
    }
}
