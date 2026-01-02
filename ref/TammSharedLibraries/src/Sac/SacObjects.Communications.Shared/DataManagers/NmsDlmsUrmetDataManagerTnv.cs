using SACObjects.Abstractions.SharedHelpers;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class NmsDlmsUrmetDataManagerTnv : NmsDlmsUniTsDataManagerTnv
    {
        public NmsDlmsUrmetDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base(OFG, TimeZoneCode, AutomaticDST)
        { }

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsAsciiString(buffer);
        }
    }
}
