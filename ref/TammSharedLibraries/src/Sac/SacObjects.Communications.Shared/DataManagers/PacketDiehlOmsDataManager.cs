using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;


namespace SACObjects.Communications.DataManagers
{
    public class PacketDiehlOmsDataManager : MBusDataManager  // Clyde CS
    {
        public PacketDiehlOmsDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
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
                    List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, DiehlOmsMeterDiag);
                    sr.DiagnosticInformation.AddRange(mInsDiag);
                    LoggerManager.Debug($"ID {sr.IDTLT} - Add Meter Diagnostic Data of storage: {drh.DIB.STORAGE_NUMBER} : {Convert.ToString(sWord, 2).PadLeft(16, '0')}");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        private static readonly MeterDiag?[] DiehlOmsMeterDiag = new MeterDiag?[]
        {
            MeterDiag.Tampering,   // Mecanical_Tampering_Previously,
            MeterDiag.Tampering,   // Mecanical_Tampering_Currently,
            MeterDiag.Tampering,   // Tampering_Previously,
            MeterDiag.Tampering,   // Tampering_Currently,
            MeterDiag.Misuratore_Bloccato,
            MeterDiag.Pressione_fuori_range,
            MeterDiag.Sotto_Flusso,
            MeterDiag.Flusso_inverso,
            MeterDiag.Perdita_rilevata,  //Perdita_precedente,
            MeterDiag.Perdita_rilevata,
            null,                        // i null sono free secondo il costruttore
            null,
            MeterDiag.Low_battery,       //Power_Low,
            null,
            null,
            MeterDiag.Allarme_generico,
        };
    }
}
