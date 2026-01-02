using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareForceLoadAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareForceLoadAttribute()
            : this(null)
        {
        }

        public UploadFirmwareForceLoadAttribute(IDevice device)
            : base(0xC3, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(UploadFirmwareForceLoadAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(Stream dst)
        {
            //nothing to do here
        }
    }
}