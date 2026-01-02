using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketWatertechBDataManager : MBusDataManager  // Clyde CS
    {
        private static readonly Dictionary<uint, Tuple<string, OutType>> WatertechSpecificTableDiz = new Dictionary<uint, Tuple<string, OutType>>()
        {
            [0x52] = new Tuple<string, OutType>("Consecutive inactivity days of the counter", OutType.None)
        };

        public PacketWatertechBDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            ManufacturerSpecificTableDiz = WatertechSpecificTableDiz;
        }

        protected override OutType CustomizeOutType(Drh item)
        {
            // Da Parlarne con Simone, Abbiamo Qbc_Max (Portata massima istantanea) e ci manca la Portata Minima Istantane.(Motivo per il qaule non si vede al portale)
            switch (item.DIB.FUNCTION_FIELD)
            {
                case FunctionField.Max:
                    return OutType.Qm_max_g;
                case FunctionField.Min:
                    return OutType.Qm_min_g;
                default:
                    if (item.DIB.STORAGE_NUMBER == 1)
                        return OutType.Tot_Vm_pf;
                    if (item.DIB.STORAGE_NUMBER == 8)
                        return OutType.Tot_Vm_g;
                    if (item.DIB.STORAGE_NUMBER == 0 && item.DIB.DataLenght == 2 && item.VIB.Out_Type == OutType.Tot_Vm) 
                        return OutType.Vm_night_g;
                    return item.VIB.Out_Type;
            }
        }

        protected override void MeasureToStore(string idtlt, DateTime timestamp, OutType entity, Drh drh, ValidityCheck validity, DateTime communicationTimestamp)
        {
            switch (entity)
            {
                case OutType.Vm_night_g:
                    if (timestamp.TimeOfDay < TimeSpan.FromHours(2))
                    {
                        timestamp = timestamp.Date - TimeSpan.FromDays(1);
                    }
                    else if (timestamp.TimeOfDay >= TimeSpan.FromHours(5))
                    {
                        timestamp = timestamp.Date;
                    }
                    else
                        return;
                    timestamp += BaseTime.OFG;
                    break;
                case OutType.Qm_min_g:
                case OutType.Qm_max_g:
                    timestamp = timestamp.Date;
                    break;
                default:
                    break;
            }
            base.MeasureToStore(idtlt, timestamp, entity, drh, validity, communicationTimestamp);
        }


        protected override void CustomDecode(MBusDataRecord datarecord, IStrategyResult sr)
        {
            //Il livello di segnale riportato nella trama dal meter è quello da lui ricevuto
            //Nel campo RadioSignal1 abbiamo deciso (call con Cosimo e Antonio del 26/7/21) di inserire solo il livello di segnale con cui il meter
            //è ricevuto dal GW (per uniformità con tutto il 169MHz)
            // Store RSSI signal
            double? rdSignal = RadioLevel.ConvertRSSI(datarecord.DataBlock[0]);
            //sr.MeterInfo.RadioSignal1 = rdSignal;
            LoggerManager.Debug($"Id {sr.IDTLT} - Last RSSI level value: {rdSignal} dBm");

            // Store Battery Remain
            // <!-- è la percentuale di consumo della batteria da 15 anni convertita in ore residue -->
            double? BatCharge = 131400 - ((datarecord.DataBlock[1] * 131400) / 100);
            sr.MeterInfo.BatteryDataLogger = BatCharge;
            LoggerManager.Debug($"Id {sr.IDTLT} - Battery Charge Remain: {BatCharge}");
        }

        protected override void ExtractRSSISignal(IStrategyResult sr, Drh item)
        {
            // left empty on purpose
        }

        protected override void StoreCustomUnstructured(Drh datarecord, IStrategyResult sr)
        {
            LoggerManager.Debug($"Id {sr.IDTLT} - consecutive days of counter inactivity: {datarecord.NumericValue}");
        }

        //protected override void StoreCustomSManufactureString(Drh l, Dictionary<int, DateTime> StoragesTimeStamps, StrategyResult sr)
        //{
        //    LoggerManager.Debug($"ID {sr.IDTLT} - Ortogonal Value (Do not Save into DB) Data Record");
        //}
        protected override void StoreCustomSManufactureString(Drh DataRecordHeader, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Ortogonal Value (Do not Save into DB) Data Record");
        }
        protected override SpacingUnit GetSpacingUnit(byte SpacingControl)
        {
            // Da farecontrollo sullo SpacingCntrol. Per ora lo lascio cosi.
            return (SpacingControl == 0x34) ? SpacingUnit.days : base.GetSpacingUnit(SpacingControl); 
        }

        protected override MeterDiag?[] SpecificDiagnosticDescriptor { get { return WatertechStatusByte; } }

        private static readonly MeterDiag?[] WatertechStatusByte = new MeterDiag?[]
        {
            null,
            MeterDiag.Allarme_generico,
            MeterDiag.Low_battery,
            MeterDiag.Permanent_Error,
            MeterDiag.Temporary_Error, 
            MeterDiag.Tampering,  // Da chiedere a Watertech
            MeterDiag.Anomalia_Lancia_Impulsi,
            MeterDiag.Portata_contatore_fuori_limite  // Questo è un overflow.
        };
    }
}