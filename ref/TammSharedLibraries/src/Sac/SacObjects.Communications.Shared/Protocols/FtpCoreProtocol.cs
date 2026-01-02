using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class FtpCoreProtocol : BaseProtocol
    {
        public IFileDevice FDevice { get { return _device as IFileDevice; } }

        public FtpCoreProtocol(IFileDevice fileDevice) 
            : base(fileDevice)
        {
            cmod = StrategyMode.Ftp;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = IdentifyByFile();

            if (identifData.idtlt == PersistentStoreGlobals.UNKNOWN_IDENTIFIER)
                return MeterCommunicationResult.KO_UnknownDevice;
            LoggerManager.Info($"ID {identifData.idtlt} - Identification of {_device.sHeaderLog}");
            _device.sHeaderLog = identifData.idtlt;
            identifData.cost = Costruttore.SENSUS_GW;
            return MeterCommunicationResult.OK_OK;
        }

        protected abstract IdentifyData IdentifyByFile();

        public override void EndSession(bool waitForAnswer)
        {
            _device.CloseComm();
        }

        public virtual string[] RecvAllData()
        {
            return File.ReadAllLines((_device as IFileDevice).LocalAddress, MyEncoding);
        }

        public bool Recv(out string result)
        {
            bool esito = FDevice.Receive(out byte[] data, new byte[] { 0x0a, 0x0d }, 0);
            result = MyEncoding.GetString(data);
            traficMeter.Rx.Increment(data.Length);
            return esito;
        }

        protected virtual Encoding MyEncoding => Encoding.ASCII;
    }
}


