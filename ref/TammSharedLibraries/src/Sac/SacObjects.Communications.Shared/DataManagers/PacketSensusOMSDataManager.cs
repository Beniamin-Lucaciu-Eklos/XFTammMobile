using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketSensusOmsDataManager : MBusDataManager  // Clyde CS
    {
        public PacketSensusOmsDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
        }

        protected override bool CheckDiagnosticValue(Drh[] meterDiagDiagnostic, IStrategyResult sr)
        {
            try
            {
                foreach (var drh in meterDiagDiagnostic)
                {
                    UInt16 sWord = Convert.ToUInt16(drh.DIB.DATA_FIELD);
                    List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, SensusCatDataManager.SensusMeterDiag);
                    sr.DiagnosticInformation.AddRange(mInsDiag);
                    LoggerManager.Debug($"ID {sr.IDTLT} - Add Meter Diagnostic Data of storage: {drh.DIB.STORAGE_NUMBER} : {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }
    }
}
