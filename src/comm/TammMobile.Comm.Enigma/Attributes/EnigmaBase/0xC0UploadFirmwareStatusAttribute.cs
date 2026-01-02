using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types.DroneKompact;
using TammMobile.Comm.Enigma.Helpers;
using System.IO;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareStatusAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareStatusAttribute()
            : this(null)
        {
        }

        public UploadFirmwareStatusAttribute(IDevice device)
            : base(0xC0, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(UploadFirmwareStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(Stream dst)
        {
            //nothing to do here
        }
    }
}