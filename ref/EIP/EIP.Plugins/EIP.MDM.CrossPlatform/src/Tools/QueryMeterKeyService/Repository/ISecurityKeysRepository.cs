using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QueryMeterKey.Repository
{
    public interface ISecurityKeysRepository
    {
        MeterKey Search(string meterSerial);
    }
}