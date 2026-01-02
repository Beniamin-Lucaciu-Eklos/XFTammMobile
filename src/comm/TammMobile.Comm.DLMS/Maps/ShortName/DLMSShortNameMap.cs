using PersistentStore.FileStore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Dlms.ShortName;
using Tsm.Dlms.Type;
using static SACObjects.Communications.Protocols.DlmsShortNameReference;

namespace TammMobile.Comm.Dlms.Maps
{
    //TMBL [GME_CODE_REVIEW] [ShortName] Map
    public class DLMSShortNameMap
    {
        private static readonly Lazy<DLMSShortNameMap> _map = new Lazy<DLMSShortNameMap>(() => new DLMSShortNameMap());

        public static DLMSShortNameMap Instance { get { return _map.Value; } }

        public const ushort LdnShortName = 0xFD08;
        public const ushort FirmwareShortName = 0xFF08;
        public const ushort MapShortName = 0xFA08;

        private readonly ConcurrentDictionary<string, ShortNameReference> ShortNameReferences;

        private DLMSShortNameMap()
        {
            ShortNameReferences = new ConcurrentDictionary<string, ShortNameReference>();
            //TMBL [GME_CODE_REVIEW] to be checked
            //DlmsObjectId.Dbase_Billing_Period_Schema1_L
            //in xml del SAC, cercare con Obis lungo il campo ObisCode (OctetString)
            // ricavare iAddress e sommarci 8 -> do al wrapper come shortname
        }

        public static string WorkingPath { get; set; }

        public bool ExistsMap(ITMDevice device)
        {
            string key = ComposeKey(device);

            if (!ShortNameReferences.ContainsKey(key))
            {
                var sacMap = LoadXml(device.Model.Kind, device.FirmwareVersion.Value);

                if (sacMap != null)
                {
                    return true;
                }
                else
                {
                    string pathFileName = ComposePathFileName(device);
                    return File.Exists(pathFileName);
                }
            }

            return false;
        }

        public void Clear()
        {
            ShortNameReferences.Clear();
        }

        public Task StoreMapIfNeeded(ITMDevice device, DlmsData[] records)
        {
            string key = ComposeKey(device);

            if (ShortNameReferences.ContainsKey(key))
            {
                return Task.CompletedTask;
            }

            var output = new StringBuilder();
            var settings = new XmlWriterSettings { NewLineHandling = NewLineHandling.None };

            int responsesCount = records.Length;

            using (ShortNameLandisWriter writer = new ShortNameLandisWriter(output, settings, responsesCount))
            {
                foreach (DlmsData record in records)
                {
                    DlmsData[] recordData = (DlmsData[])record.Value;

                    int dataLength = recordData.Length;

                    writer.Write(item =>
                    {
                        item.First = ((DlmsLong)recordData[0]).Value;
                        item.Second = ((DlmsLongUnsigned)recordData[1]).Value;
                        item.Third = ((DlmsUnsigned)recordData[2]).Value;
                        item.Fourth = ((DlmsOctetString)recordData[3]).Value;
                    });
                }
            }

            XmlDocument xml = new XmlDocument();
            xml.LoadXml(output.ToString());

            ShortNameReference reference = new ShortNameReference(xml);

            SaveToFile(device, reference);

            return Task.CompletedTask;
        }

        public ushort Get(ITMDevice device, byte[] logicalObisCode, byte attributeId)
        {
            string key = ComposeKey(device);

            ShortNameReference reference;

            if (!ShortNameReferences.TryGetValue(key, out reference))
            {
                reference = LoadFromSacOrFromFile(device);
                ShortNameReferences.TryAdd(key, reference);
            }

            var referenceItem = reference.Get(logicalObisCode);
            int address = referenceItem.iAddress;

            int computedObisCode = address + 8 * (attributeId - 1);
            string hexShortName = computedObisCode.ToString("X").Replace("FFFF", string.Empty);

            ushort shortName = Convert.ToUInt16(hexShortName, 16);

            return shortName;
        }

        private static string ComposeKey(ITMDevice device)
        {
            return $"{device.SerialNumber.Value}_{device.Model.Kind}_{device.FirmwareVersion.Value}";
        }

        private string ComposePathFileName(ITMDevice device)
        {
            string key = ComposeKey(device);
            string pathFileName = Path.Combine(WorkingPath, $"{key}.map");
            return pathFileName;
        }

        private ShortNameReference LoadFromSacOrFromFile(ITMDevice device)
        {
            ShortNameReference reference = LoadXml(device.Model.Kind, device.FirmwareVersion.Value);

            if (reference == null)
            {
                string pathFileName = ComposePathFileName(device);

                string json = File.ReadAllText(pathFileName);
                var data = json.DeserializeJson<Dictionary<ulong, CosemObjInfo>>(TrnJsonSettings.Legacy);
                reference = new ShortNameReference(data);
            }

            return reference;
        }

        private void SaveToFile(ITMDevice device, ShortNameReference reference)
        {
            string pathFilePath = ComposePathFileName(device);
            string json = reference.Data.SerializeAsJson(TrnJsonSettings.Legacy);
            File.WriteAllText(pathFilePath, json);
        }

        private static ShortNameReference LoadXml(DeviceModelKind kind, string firmwareVersion)
        {
            string deviceId = $"{kind}";

            XmlDocument doc;

            using (Stream stream = FileOperations.CAT_InputStream(deviceId, firmwareVersion))
            {
                if (stream == null)
                { return null; }

                doc = new XmlDocument();
                doc.Load(stream);
            }

            var reference = new ShortNameReference(doc);
            return reference;
        }
    }
}
