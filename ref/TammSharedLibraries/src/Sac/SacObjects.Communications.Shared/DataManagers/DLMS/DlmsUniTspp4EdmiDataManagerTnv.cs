using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4EdmiDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspp4EdmiDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Autoconnect reading not implemented yet!");
            return false;
        }

        #endregion

        #region Events description ----------------------------------------------------------------

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            switch (logSrc)
            {
                case LogSource.standard:
                    return GetEventDescriptionEDMI(id);
                case LogSource.metrological:
                    return base.GetEventDescription(id, logSrc);
                default:
                    throw new Exception(string.Format("Log source {0} not supported yet", logSrc));
            }
        }

        private EgId.EInfoBase GetEventDescriptionEDMI(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.Edmi_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }


        #endregion
    }
}
