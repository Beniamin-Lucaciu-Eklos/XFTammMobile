using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QueryMeterKey.Repository
{
    public class MeterKey
    {
        public string Company { get; set; }
        public string MeterSerial { get; set; }
        public string EncryptedMeterSecurityKey { get; set; }
    }
}