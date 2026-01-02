using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    /// <summary>
    /// Datamanager specifico per METERSIT_CI_UNITS13_NBIOT
    /// </summary>
    public class DlmsUniTs13Pp4MetersitCiUniTs13DataManagerTnv : DlmsUniTs13Pp4DataManagerTnv
    {
        public DlmsUniTs13Pp4MetersitCiUniTs13DataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            //Nothing custom for now
            SampleOrder = TraceSampleOrder.NewerFirst;
        }


        #region Store Objects METERSIT_CI_UNITS13_NBIOT====================================================================================

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            if (oResult is byte[] bResult)
                return Store_VF_asAsciiString(sr, bResult.Take(4).ToArray(), objId);
            LoggerManager.Warn($"ID {sr.Id} - Invalid type for {objId} VF: it's not a byte[]!");
            return false;
        }

        /// <summary>
        /// La versione Metersit UNITS13 ha il CellId doublelongunsigned (come versione 1) ma solo 4 elementi come versione 0
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="oResult"></param>
        /// <returns></returns>
        protected override bool StoreGsmDiagnosticExtraV0(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;

                sr.InternalInfo.NetMonitoring.CellId = (uint)oVector[0].value;
                sr.InternalInfo.NetMonitoring.LocationID = (ushort)oVector[1].value;
                byte SignalStrength = (byte)oVector[2].value;
                if (SignalStrength != 99)
                    sr.InternalInfo.NetMonitoring.SignalQuality = RadioLevel.ConvertCSQ(SignalStrength);
                byte Ber = (byte)oVector[3].value;
                if (Ber < 8)
                    sr.InternalInfo.NetMonitoring.Ber = Ber;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got Cell_Info V0: cell_ID {sr.InternalInfo.NetMonitoring.CellId}; location_ID {sr.InternalInfo.NetMonitoring.LocationID};" +
                   $" signal_quality {sr.InternalInfo.NetMonitoring.SignalQuality} dBm; ber {sr.InternalInfo.NetMonitoring.Ber}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        #endregion
    }
}
