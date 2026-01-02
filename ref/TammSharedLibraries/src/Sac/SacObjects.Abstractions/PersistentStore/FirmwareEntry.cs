using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    [Serializable]
    public class FirmwareEntry
    {
        public string FileName { get; set; }
        public Byte[] DAT { get; set; }
    }
}
