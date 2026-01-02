using TammMobile.Comm.Enigma.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareStartAttribute : UploadFirmwareBaseAttribute
    {
        private const string DummyNewFirmwareVersion = "1.0.0";

        private string _imagePathFileName;

        public UploadFirmwareStartAttribute()
            : this(null)
        {
        }

        public UploadFirmwareStartAttribute(IDevice device)
            : base(0xC1, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(UploadFirmwareStartAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            _imagePathFileName = valuesForWriting.FirmwareImagePathFileName.Value;
        }

        protected override void OnWrite(Stream dst)
        {
            byte[] byNewFirmwareVersion = EnigmaHelper.BuildFirmwareVersion(DummyNewFirmwareVersion);

            uint futureActivationUnixSeconds = uint.MaxValue;

            int imageLength = (int)new FileInfo(_imagePathFileName).Length;
            ushort totalPages = (ushort)(imageLength / EnigmaHelper.FixedFirmwarePageLength);
            if (imageLength % EnigmaHelper.FixedFirmwarePageLength > 0)
                totalPages++;

            byte[] image = File.ReadAllBytes(_imagePathFileName);
            byte[] normalizedImage = EnigmaHelper.NormalizeFirmwareImage(image);

            //byte[] subkey = Helper.AES_CMAC_SubKey_Zero(Channel.DefaultKey);
            //byte[] mac = Helper.AES_CMAC(Channel.DefaultKey, subkey, normalizedImage, 0, normalizedImage.Length);

            //dst.WriteBytes(byNewFirmwareVersion, byNewFirmwareVersion.Length);
            //dst.WriteBEUInt(futureActivationUnixSeconds);
            //dst.WriteBEUShort(totalPages);
            //dst.WriteBytes(mac, mac.Length);
        }
    }
}