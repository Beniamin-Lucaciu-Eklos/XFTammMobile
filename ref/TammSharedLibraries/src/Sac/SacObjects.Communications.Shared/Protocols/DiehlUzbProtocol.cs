using PersistentStore;
using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class DiehlUzbProtocol : FtpCoreProtocol
    {
        public DiehlUzbProtocol(IFileDevice fileDevice) 
            : base(fileDevice)
        {
            protoc = Protocolli.DIEHL_GW; // Protocollo Diehl GW
        }

        protected override IdentifyData IdentifyByFile()
        {
            LoggerManager.Debug("Diehl Uzb Identification Start");
            string fName = Path.GetFileNameWithoutExtension(_device.LocalAddress);
            string[] splitFName = fName?.Split('_');
            if (splitFName?.Length >= 3 && splitFName[2] == "MDP")
                return new IdentifyData(splitFName[0], Costruttore.IZAR_GW);
            return new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
        }

        public override string[] RecvAllData()
        {
            string fileName = (_device as IFileDevice).LocalAddress;
            return fileName.ToLower().EndsWith(".xml") ? RecvXmlData(fileName) : base.RecvAllData();
        }

        private static string[] RecvXmlData(string filename)
        {
            XDocument xdoc = XDocument.Load(filename);
            XNamespace nsp = xdoc.Root.GetDefaultNamespace();
            IEnumerable<XElement> elements = xdoc.Root.Elements(nsp + "mdp").Elements(nsp + "recData").Elements(nsp + "md").Elements(nsp + "ra");
            return elements.Select(t => t.Value).ToArray();
        }

        protected override Encoding MyEncoding => Encoding.UTF8;
    }
}
