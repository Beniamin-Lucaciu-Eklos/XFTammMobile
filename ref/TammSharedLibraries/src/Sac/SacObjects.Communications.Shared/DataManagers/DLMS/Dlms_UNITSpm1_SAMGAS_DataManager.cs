using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpm1_Samgas_DataManager : Dlms_UNITSpm1_FiorentiniSsm169_DataManager
    {
        public Dlms_UNITSpm1_Samgas_DataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona, DeviceFirmwareVersion Version) : base(OFG, Zona, Version)
        {
        }

        //Come da mail di (Angela Becattini) Simon Williams del 7/3/2018 11.20 i Samgas invertono il significato del B6
        protected override UInt16 SetPgvBit6(UInt16 oResult)
        {
            return (UInt16)(oResult ^ 0x40);
        }
    }
}
