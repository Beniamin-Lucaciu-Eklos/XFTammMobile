using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.DataManagers
{
    public class NmsDlmsMetergateDataManagerTnv : NmsDlmsUniTsDataManagerTnv
    {
        public NmsDlmsMetergateDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base(OFG, TimeZoneCode, AutomaticDST) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsDottedNumbers(buffer);
        }

        protected override CurrentAssociation BuildAssociatedPartnersId(object a, object b)
        {
            AssociatedPartnersType result = new AssociatedPartnersType();
            result.client_SAP = (sbyte)((byte)a);   //Il tipo del ClientSAP è sbagliato: Unsigned anziché Integer
            result.server_SAP = (UInt16)b;
            return result;
        }

        #endregion

        #region Eventi ----------------------------------------------------------------------------

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (CustomDigicom_EventDescription.TryGetValue(id, out Result))
                return Result;
            return base.GetEventDescription(id, logSrc);
        }

        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> CustomDigicom_EventDescription = new ReadOnlyDictionary<int, EgId.EInfoBase>(
            new Dictionary<int, EgId.EInfoBase>()
        {
            { 205, new EgId.EInfoBase("Apertura finestra cambio batteria", EventStartEnd.Inizio) },
            { 206, new EgId.EInfoBase("Apertura finestra cambio batteria", EventStartEnd.Fine) },
            { 207, new EgId.EInfoBase("Apertura finestra GSM", EventStartEnd.Inizio) },
            { 208, new EgId.EInfoBase("Apertura finestra GSM", EventStartEnd.Fine) },
            { 210, new EgId.EInfoBase("Apertura finestra I/M", EventStartEnd.Inizio) },                                                      //Custom NB-IoT
            { 211, new EgId.EInfoBase("Apertura finestra I/M", EventStartEnd.Fine) },                                                        //Custom NB-IoT
        });

        #endregion
    }
}
