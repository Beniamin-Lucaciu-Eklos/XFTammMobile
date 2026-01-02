using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class RestorePreviousFirmwareVersionAttribute : UploadFirmwareBaseAttribute
    {
        public RestorePreviousFirmwareVersionAttribute()
            : this(null)
        {
        }

        public RestorePreviousFirmwareVersionAttribute(IDevice device)
            : base(0xC5, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(RestorePreviousFirmwareVersionAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(Stream dst)
        {
            //nothing to do here
        }
    }
}