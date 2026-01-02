using System;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1SamgasDataManagerTnv : DlmsUniTspm1FiorentiniSsm169DataManagerTnv
    {
        public DlmsUniTspm1SamgasDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona, DeviceFirmwareVersion Version) : base(OFG, Zona, Version)
        {
        }

        //Come da mail di (Angela Becattini) Simon Williams del 7/3/2018 11.20 i Samgas invertono il significato del B6
        protected override UInt16 SetPgvBit6(UInt16 oResult)
        {
            return (UInt16)(oResult ^ 0x40);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            try
            {
                byte[] Bytes = (oResult as byte[]);
                return StoreVFAsTwoDottedNumbers(sr, Bytes, objId);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
