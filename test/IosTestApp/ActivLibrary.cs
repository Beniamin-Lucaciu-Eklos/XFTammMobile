using Foundation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Tsm;
using UIKit;

namespace Test.Functional
{
    public static class ActivLibrary
    {
        public static void ActivTsmLibrary(bool persistent) => Tsm.Ios.TsmFactory.Create(persistent);

        public static async Task<byte[]> LookupMeterInfoAsync(byte[] ldn, int index)
        {
            Assembly current = Assembly.GetExecutingAssembly();
            string str = current.GetManifestResourceNames().Single((s) => s.EndsWith("Keys.xml"));
            Stream strm = current.GetManifestResourceStream(str);

            using (var xr = XmlReader.Create(strm, new XmlReaderSettings() { Async = true }))
            {
                try
                {
                    while (xr.Read())
                    {
                        if (xr.NodeType == XmlNodeType.Element)
                        {
                            if (xr.Name == "item")
                            {
                                var elementContent = xr.ReadElementContentAsString();
                                var parts = elementContent.Split(':');
                                if (parts.Length > 0 && ldn.ArrayDeepEqual(Encoding.ASCII.GetBytes(parts[0])))
                                {
                                    parts[index].TryParseHexData(out byte[] foundInfo);
                                    return foundInfo;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }
            }

            throw new KeyNotFoundException();
        }

        public static async Task<byte[]> ReadFirmwareAsync()
        {
            Assembly current = Assembly.GetExecutingAssembly();
            string str = current.GetManifestResourceNames().Single((s) => s.EndsWith("RSE_2_5_LR_9C5F_NLR_241D.bin"));
            Stream strm = current.GetManifestResourceStream(str);

            byte[] buffer = new byte[strm.Length];
            await strm.ReadAsync(buffer, 0, (int)strm.Length).ConfigureAwait(false);

            return buffer;
        }
    }
}