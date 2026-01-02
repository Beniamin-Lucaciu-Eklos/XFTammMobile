using SACObjects.Abstractions.SharedHelpers;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class NMS_Dlms_URMET_DataManager : NMS_Dlms_UNITS_DataManager
    {
        public NMS_Dlms_URMET_DataManager(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base (OFG, TimeZoneCode, AutomaticDST)
        { }

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsAsciiString(buffer);
        }
    }
}
