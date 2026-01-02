using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_Elster_ThemisUno_DataManager : Dlms_UNITSpxx_DataManager
    {
        public Dlms_UNITSpp4_Elster_ThemisUno_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn("ID {0} - Autoconnect reading not implemented yet!", sr.IDTLT);
            return false;
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] versione = EstraiVersione(oResult);
            if (versione != null)
                return Store_VF_asDottedNumbers(sr, versione, objId);
            else
                return false;
        }

        private byte[] EstraiVersione(object ObjVersion)
        {  // Esempio: 0x09355FC702AD  Primi 2 byte è la versione (gli altri sono la data ma non c'interessa)
           // major(5 bits:00001) = 1, minor(5 bits: 00100) = 4, fix(6 bits: 110101) = 53
            try
            {

                string SVersion = StringByteHelper.ByteArrayToString(ObjVersion as byte[]);
                uint UVersion;
                byte[] ver = new byte[3];
                if (!uint.TryParse(SVersion.Substring(0, 4), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out UVersion))
                    return null;

                ver[0] = Convert.ToByte((UVersion & 0xF800) >> 11);
                ver[1] = Convert.ToByte((UVersion & 0x07C0) >> 6);
                ver[2] = Convert.ToByte(UVersion & 0x03F);
                return ver;
            }
            catch
            {
                return null;
            }
        }

        // PostProcess

        #endregion

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            base.ProcessDati(sr, Dtm);
            CheckValidMeterInfo(sr.MeterInfo);
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.ThemisUno_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        
    }
}