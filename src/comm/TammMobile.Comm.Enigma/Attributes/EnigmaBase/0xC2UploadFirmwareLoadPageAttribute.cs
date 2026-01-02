using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareLoadPageAttribute : UploadFirmwareBaseAttribute
    {
        private ushort _currentPageNumber;
        private byte[] _currentPage;

        public UploadFirmwareLoadPageAttribute()
            : this(null)
        {
        }

        public UploadFirmwareLoadPageAttribute(IDevice device)
            : base(0xC2, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(UploadFirmwareLoadPageAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            _currentPageNumber = valuesForWriting.Enigma.FirmwareToBeUploaded.Value.CurrentPageNumber;
            _currentPage = valuesForWriting.Enigma.FirmwareToBeUploaded.Value.CurrentPage;
        }

        protected override void OnWrite(Stream dst)
        {
            //dst.WriteBEUShort(_currentPageNumber);
            //dst.WriteBytes(_currentPage, _currentPage.Length);
        }
    }
}