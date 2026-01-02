using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WfmPackages
{
    public class AndroidPackageInfoV1Repository : MdmV1DbRepository<IMdmUnitOfWork>, IAndroidPackageInfoV1Repository
    {
        private const string ManifestFileName = "AndroidManifest.xml";
        private const int ManifestContentLength = 50 * 1024;
        private const int AttributeWordsCount = 5;
        private const int StringIndexTableOffset = 0x24;
        private const int XmlStartTag = 0x00100102;
        private const int XmlStartTagLength = 9 * 4;
        private const int EndTag = 0x00100103;
        private const int EndTagWordsCount = 6;
        private const int EndDocTag = 0x00100101;

        public WfmPackageInfoV1 LoadPackageInfo(string packagePath)
        {
            try
            {
                string apkPathFile = LoadCurrentApkPathFileName(packagePath);
                WfmPackageInfoV1 packageInfo = FillAndroidPackageInfo(apkPathFile);
                packageInfo.PathForDownload = apkPathFile;      //TODO(J): Modify with the correct path for download

                return packageInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private static string LoadCurrentApkPathFileName(string packagePath)
        {
            const string ApkSearchFilePattern = "*.apk";

            if (string.IsNullOrEmpty(packagePath))
                throw new InvalidOperationException("Missing setting Android Package Path");

            string apkFile = Directory.GetFiles(packagePath, ApkSearchFilePattern).FirstOrDefault();

            if (string.IsNullOrEmpty(apkFile))
                throw new FileNotFoundException("Apk file in " + packagePath + " with pattern: " + ApkSearchFilePattern);

            return apkFile;
        }

        private WfmPackageInfoV1 FillAndroidPackageInfo(string apkFile)
        {
            WfmPackageInfoV1 packageInfo = new WfmPackageInfoV1();

            packageInfo.SizeInBytes = new FileInfo(apkFile).Length;

            byte[] manifestContent = ExtractManifestFromApk(apkFile);
            XmlDocument docManifest = ParseManifestBinaryXmlContent(manifestContent);

            FillPackageInfoWithManifestDocument(packageInfo, docManifest);

            return packageInfo;
        }

        private byte[] ExtractManifestFromApk(string apkPathFileName)
        {
            using (ZipInputStream zipBrowser = new ZipInputStream(File.OpenRead(apkPathFileName)))
            using (FileStream zipFileStream = new FileStream(apkPathFileName, FileMode.Open, FileAccess.Read))
            using (ZipFile zipfile = new ZipFile(zipFileStream))
            {
                ZipEntry item;
                while ((item = zipBrowser.GetNextEntry()) != null)
                {
                    if (item.Name.ToLower() == ManifestFileName.ToLower())
                    {
                        byte[] manifestContent = new byte[ManifestContentLength];
                        using (Stream streamZipFile = zipfile.GetInputStream(item))
                        {
                            streamZipFile.Read(manifestContent, 0, ManifestContentLength);
                            return manifestContent;
                        }
                    }
                }
            }

            throw new ArgumentException(apkPathFileName);
        }

        private void FillPackageInfoWithManifestDocument(WfmPackageInfoV1 packageInfo, XmlDocument docManifest)
        {
            const string manifestLocalName = "manifest";
            const string attrNameVersionCode = "versionCode";
            const string attrNameVersionName = "versionName";
            const string attrNamePackage = "package";

            XmlNodeList nodes = docManifest.GetElementsByTagName(manifestLocalName);

            packageInfo.VersionCode = int.Parse(nodes[0].Attributes[attrNameVersionCode].Value, CultureInfo.InvariantCulture);

            packageInfo.VersionName = nodes[0].Attributes[attrNameVersionName].Value;
            packageInfo.Package = nodes[0].Attributes[attrNamePackage].Value;
        }

        private XmlDocument ParseManifestBinaryXmlContent(byte[] manifestContent)
        {
            string manifestXml = CreateXmlStringFromManifest(manifestContent);

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(manifestXml);
            return doc;
        }

        private string CreateXmlStringFromManifest(byte[] manifestFileData)
        {
            StringBuilder sbXml = new StringBuilder();

            int stringsCount = ExtractLittleEndianInteger(manifestFileData, 4 * 4);

            int StringTableOffset = StringIndexTableOffset + stringsCount * 4;

            int offset = FindXmlStartTagOffset(manifestFileData);
            while (offset < manifestFileData.Length)
            {
                int foundTag = ExtractLittleEndianInteger(manifestFileData, offset);
                int tagNameStringIndex = ExtractLittleEndianInteger(manifestFileData, offset + 5 * 4);

                if (foundTag == XmlStartTag)
                {
                    int attributesCount = ExtractLittleEndianInteger(manifestFileData, offset + 7 * 4);
                    offset += XmlStartTagLength;
                    string tagName = ExtractString(manifestFileData, StringIndexTableOffset, StringTableOffset, tagNameStringIndex);

                    StringBuilder sbAttributes = new StringBuilder();

                    for (int attributeIndex = 0; attributeIndex < attributesCount; attributeIndex++)
                    {
                        string attribute = ExtractXmlAttribute(manifestFileData, StringTableOffset, offset);
                        sbAttributes.Append(" " + attribute);
                        offset += AttributeWordsCount * 4;
                    }

                    sbXml.Append("<" + tagName + sbAttributes.ToString() + ">");
                }
                else if (foundTag == EndTag)
                {
                    offset += EndTagWordsCount * 4;
                    string name = ExtractString(manifestFileData, StringIndexTableOffset, StringTableOffset, tagNameStringIndex);
                    sbXml.Append("</" + name + ">");
                }
                else if (foundTag == EndDocTag)
                {
                    break;
                }
                else
                {
                    throw new InvalidDataException("Unrecognized tag code '" + foundTag.ToString("X") + "' at offset " + offset);
                }
            }

            return sbXml.ToString();
        }

        private int FindXmlStartTagOffset(byte[] manifestFileData)
        {
            int thirdWord = ExtractLittleEndianInteger(manifestFileData, 3 * 4);

            for (int offset = thirdWord; offset < manifestFileData.Length - 4; offset += 4)
            {
                if (ExtractLittleEndianInteger(manifestFileData, offset) == XmlStartTag)
                {
                    return offset;
                }
            }

            return thirdWord;
        }

        private string ExtractXmlAttribute(byte[] manifestFileData, int StringTableOffset, int offset)
        {
            int attributeNameNamespaceIndex = ExtractLittleEndianInteger(manifestFileData, offset);
            int attributeNameStringIndex = ExtractLittleEndianInteger(manifestFileData, offset + 1 * 4);
            int attributeValueStringIndex = ExtractLittleEndianInteger(manifestFileData, offset + 2 * 4);
            int attributeValueResourceID = ExtractLittleEndianInteger(manifestFileData, offset + 4 * 4);

            string attrName = ExtractString(manifestFileData, StringIndexTableOffset, StringTableOffset, attributeNameStringIndex);
            string attrValue = attributeValueStringIndex != -1 ? ExtractString(manifestFileData, StringIndexTableOffset, StringTableOffset, attributeValueStringIndex) : attributeValueResourceID.ToString();

            return string.Format("{0}=\"{1}\"", attrName, attrValue);
        }

        private string ExtractString(byte[] content, int stringIndexTableOffset, int stringTableOffset, int stringIndex)
        {
            if (stringIndex < 0)
                return null;

            int strOff = stringTableOffset + ExtractLittleEndianInteger(content, stringIndexTableOffset + stringIndex * 4);
            return ExtractString(content, strOff);
        }

        private string ExtractString(byte[] content, int offset)
        {
            int stringLength = content[offset + 1] << 8 & 0xff00 | content[offset] & 0xff;
            byte[] chars = new byte[stringLength];

            for (int i = 0; i < stringLength; i++)
            {
                chars[i] = content[offset + 2 + i * 2];
            }

            string utf8Text = Encoding.UTF8.GetString(chars);
            return utf8Text;
        }

        private int ExtractLittleEndianInteger(byte[] content, int offset)
        {
            return (int)(((uint)content[offset + 3]) << 24 & 0xff000000 | ((uint)content[offset + 2]) << 16 & 0xff0000 | ((uint)content[offset + 1]) << 8 & 0xff00 | ((uint)content[offset]) & 0xFF);
        }
    }
}
