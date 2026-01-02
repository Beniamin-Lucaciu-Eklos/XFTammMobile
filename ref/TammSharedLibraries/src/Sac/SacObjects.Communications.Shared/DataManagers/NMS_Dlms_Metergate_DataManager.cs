using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.DataManagers
{
    public class NMS_Dlms_Metergate_DataManager : NMS_Dlms_UNITS_DataManager
    {
        public NMS_Dlms_Metergate_DataManager(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base(OFG, TimeZoneCode, AutomaticDST) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsDottedNumbers(buffer);
        }

        protected override current_association BuildAssociatedPartnersId(object a, object b)
        {
            associated_partners_type result = new associated_partners_type();
            result.client_SAP = (sbyte)((byte)a);   //Il tipo del ClientSAP è sbagliato: Unsigned anziché Integer
            result.server_SAP = (UInt16)b;
            return result;
        }

        #endregion
     
    }
}
