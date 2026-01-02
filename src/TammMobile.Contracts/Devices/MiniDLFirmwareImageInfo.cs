using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class MiniDLFirmwareImageInfo
    {
        public FileInfo ImageFileInfo { get; private set; }

        public MiniDLImageCPU CPU { get; private set; }

        public byte Major { get; private set; }

        public byte Minor { get; private set; }

        private const string ImageHeaderSignature = "MINIDL-";

        public static MiniDLFirmwareImageInfo FromFile(string pathFileName)
        {
            MiniDLFirmwareImageInfo imageInfo = new MiniDLFirmwareImageInfo() { ImageFileInfo = new FileInfo(pathFileName) };

            try
            {
                using (FileStream fs = imageInfo.ImageFileInfo.OpenRead())
                {
                    byte[] byHeader = new byte[ImageHeaderSignature.Length];

                    if (fs.Read(byHeader, 0, byHeader.Length) != byHeader.Length || !ImageHeaderSignature.Equals(Encoding.ASCII.GetString(byHeader)))
                        return null;

                    switch (fs.ReadByte())
                    {
                        case 'L':
                            imageInfo.CPU = MiniDLImageCPU.L;
                            break;

                        case 'H':
                            imageInfo.CPU = MiniDLImageCPU.H;
                            break;

                        default:
                            return null;
                    }

                    int version;

                    if ((version = fs.ReadByte()) < 0)
                        return null;
                    imageInfo.Major = (byte)version;

                    if ((version = fs.ReadByte()) < 0)
                        return null;
                    imageInfo.Minor = (byte)version;

                    return imageInfo;
                }
            }
            catch (IOException)
            {
                // Not an image file
                return null;
            }
        }
    }
}