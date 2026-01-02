using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Enigma
{
    public class EnigmaFirmwareToBeUploaded
    {
        public ushort CurrentPageNumber { get; set; }
        public byte[] CurrentPage { get; set; }
    }
}
