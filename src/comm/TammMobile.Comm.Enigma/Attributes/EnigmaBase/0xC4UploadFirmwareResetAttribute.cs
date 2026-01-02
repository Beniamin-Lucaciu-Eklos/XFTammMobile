using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareResetAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareResetAttribute()
            : this(null)
        {
        }

        public UploadFirmwareResetAttribute(IDevice device)
            : base(0xC4, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(UploadFirmwareResetAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(Stream dst)
        {
            //nothing to do here
        }
    }
}