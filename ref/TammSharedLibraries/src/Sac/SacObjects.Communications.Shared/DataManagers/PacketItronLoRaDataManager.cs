using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.ObjectModel;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.ItronLoraObjectData;

namespace SACObjects.Communications.DataManagers
{
    public abstract class PacketItronLoRaDataManager : MeasureStorageDataManager
    {
        public ReadOnlyDictionary<int, ObjectInfo> ItronObjectInformation { get; set; }

        protected readonly string ConfigValue;

        public PacketItronLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG, string configValue)
            : base(OFG, Zona, null)
        {
            ConfigValue = configValue;
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);
            ItronDataRecord itronInfo = ItronDataRecord.ExtractRecord(ItronObjectInformation, myStream, ConfigValue);
            if (itronInfo.ObjectValid)
                return DataManagment(itronInfo, sr, ((PushMessage)dataPack).UtcTimestamp);
            else
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Data is not a valid Object ");
                return false;
            }
        }

        protected bool DataManagment(ItronDataRecord listDataRecord, IStrategyResult sr, DateTime dataReadUtcTimeStamp)
        {
            try
            {
                // Oggetti Riservati
                if (listDataRecord.ListReservedObject.Count > 0)
                    listDataRecord.ListReservedObject.ForEach(ro => LoggerManager.Debug($"Id {sr.IDTLT} - Reserved Object ID: {ro.ObjectId} - Data: {StringByteHelper.ByteArrayToString(ro.ObjectData)}"));

                // Date Time
                if (listDataRecord.DateTime.HasValue)
                    listDataRecord.DateTime = listDataRecord.DateTime - BaseTime.Remote.BaseUtcOffset;
                else
                {
                    // Inverno
                    // 0 -> DataArrivo + 0   6 -> DataArrivo + 6   12 -> DataArrivo + 12  18 -> DataArrivo + 18
                    // Converto in UTC togliendo il BaseUtcOffset 
                    var TimeDevice = dataReadUtcTimeStamp + BaseTime.Remote.BaseUtcOffset;
                    var StartingTimeDevice = listDataRecord.ObjectPreamble.FrameGenerationTimeNumber == 0 ? TimeDevice.Date : TimeDevice.Date.AddHours(listDataRecord.ObjectPreamble.FrameGenerationTimeNumber);
                    var StartingTimeUTC = StartingTimeDevice - BaseTime.Remote.BaseUtcOffset;
                    listDataRecord.DateTime = StartingTimeUTC;    
                }

                LoggerManager.Debug($"Id {sr.IDTLT} - UTC Starting Time: {listDataRecord.DateTime}");

                // Diagnostica
                if (listDataRecord.ListMeterDiag != null)
                    sr.DiagnosticInformation.AddRange(listDataRecord.ListMeterDiag);

                // Totalizzatore
                if (listDataRecord.MeterReadingCol.VolumeIndex.HasValue)
                {
                    //sr.Readings.Add(CreateMeterReading(listDataRecord.DateTime.Value, listDataRecord.MeterReadingCol.VolumeIndex.Value, listDataRecord.MetRegConfig.PulseOrUnitValue, OutType.Tot_Vm));
                    DateTime timestamp = BaseTime.ConvertUTCToRemoteTime(listDataRecord.DateTime.Value);
                    double valore = listDataRecord.MeterReadingCol.VolumeIndex.Value * listDataRecord.MetRegConfig.PulseOrUnitValue / 1000.0;
                    StoreMeasure(timestamp, OutType.Tot_Vm, valore, ValidityCheck.Ok, sr.CommunicationStartTime);
                    LoggerManager.Debug($"Id {sr.IDTLT} - Volume Index: {listDataRecord.MeterReadingCol.VolumeIndex.Value} [{valore}]");
                }

                // Backflow
                if (listDataRecord.MeterReadingCol.BackflowIndex.HasValue)
                {
                    DateTime timestamp = BaseTime.ConvertUTCToRemoteTime(listDataRecord.DateTime.Value);
                    double valore = listDataRecord.MeterReadingCol.BackflowIndex.Value * listDataRecord.MetRegConfig.PulseOrUnitValue / 1000.0;
                    StoreMeasure(timestamp, OutType.Tot_Vmr, valore, ValidityCheck.Ok, sr.CommunicationStartTime);
                    LoggerManager.Debug($"Id {sr.IDTLT} - Backflow Index: {listDataRecord.MeterReadingCol.VolumeIndex.Value} [{valore}]");
                }

                // Last Volume
                if (listDataRecord.MeterReadingCol.VolumeGlobalLast.HasValue)
                {
                    DateTime timestamp = BaseTime.ConvertUTCToRemoteTime(listDataRecord.DateTime.Value);
                    double valore = listDataRecord.MeterReadingCol.VolumeGlobalLast.Value * listDataRecord.MetRegConfig.PulseOrUnitValue / 1000.0;
                    StoreMeasure(timestamp, OutType.Tot_Vm_h, valore, ValidityCheck.Ok, sr.CommunicationStartTime);
                    LoggerManager.Debug($"Id {sr.IDTLT} - Global Volume Index: {listDataRecord.MeterReadingCol.VolumeGlobalLast.Value} [{valore}]");
                }

                // Curva
                //Le curve sono solo orarie, quelle quartorarie non sono gestite
                if (listDataRecord.FdrConfig.Interval == 1 && listDataRecord.MeterReadingCol.Trace.Values?.Length > 0)
                    ExtractTrace(listDataRecord, sr);

                // Battery Info
                if (listDataRecord.MetInfo.BatteryLifeTime.HasValue)
                {
                    sr.MeterInfo.BatteryDataLogger = listDataRecord.MetInfo.BatteryLifeTime;
                    LoggerManager.Debug($"Id {sr.IDTLT} - Battery Remain: {sr.MeterInfo.BatteryDataLogger}");
                }

                // Product VF Info
                if (!string.IsNullOrEmpty(listDataRecord.MetInfo.ProductVersion))
                {
                    sr.MeterInfo.VF = listDataRecord.MetInfo.ProductVersion;
                    LoggerManager.Debug($"Id {sr.IDTLT} - Firmware Version: {sr.MeterInfo.VF}");
                }

                // Set Meter Config
                sr.AUX = listDataRecord.ConfigValue;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Bad Intelis Data Record: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Crea i totalizzatori orari, li unisce a quelli salvati su Redis e genera le trace
        /// </summary>
        /// <param name="intDataRecord"></param>
        /// <param name="sr"></param>
        private void ExtractTrace(ItronDataRecord intDataRecord, IStrategyResult sr)
        {
            if (intDataRecord.MeterReadingCol.VolumeGlobalLast is null)
                return;

            OutType ot = GetOutTypeForTraces(intDataRecord.MeterReadingCol.Trace.ObjectIdTrace);
            if (ot == OutType.None)
            {
                LoggerManager.Info($"ID {sr.Id} - Meter Trace Id {intDataRecord.MeterReadingCol.Trace.ObjectIdTrace} not implemented.");
                return;
            }

            bool NotReceivedAmbiguousDate = true;
            double TotValue = intDataRecord.MeterReadingCol.VolumeGlobalLast.Value;

            for (int i = 0; i < intDataRecord.MeterReadingCol.Trace.Values.Length; i++)
            {
                double hourOffset = intDataRecord.FdrConfig.Interval * intDataRecord.MeterReadingCol.Trace.StepTrace * (i + 1);
                DateTime TimeStampUTC = intDataRecord.DateTime.Value - TimeSpan.FromHours(hourOffset);
                DateTime TimeStamp = BaseTime.ConvertUTCToRemoteTime(TimeStampUTC);

                //Potrei avere 2 misure con lo stesso timestamp il giorno di fine ora legale, aggiungo un secondo per:
                // - mantenerli entrambi (altrimenti uno potrebbe venire scartato dall'operazione di Union)
                // - mantenerli ordinati (per evitare che l'ordinamento me li inverta e si crei un consumo negativo)
                //Il primo timestamp delle 2 che troviamo lo sposto leggermente                
                if (BaseTime.Remote.IsAmbiguousTime(TimeStamp) && NotReceivedAmbiguousDate)
                {
                    NotReceivedAmbiguousDate = false;
                    TimeStamp = TimeStamp.AddSeconds(1);
                }
                TotValue -= intDataRecord.MeterReadingCol.Trace.Values[i];
                double Total = TotValue * intDataRecord.MetRegConfig.PulseOrUnitValue / 1000.0;

                StoreMeasure(TimeStamp, ot, Total, ValidityCheck.Ok, sr.CommunicationStartTime);
            }
        }
        
        protected override bool FixDstStartInvalid(MeterTrace mt)
        {  //Per le curve costruite con il DataRetantion questa operazione non serve
            return true;
        }

        protected abstract OutType GetOutTypeForTraces(int objectIdTrace);

        public override void ProcessDati(IStrategyResult sr, DeviceParameters dp)
        {
            //ReadingsCleanUp(sr.IDTLT);
            //AdjustOutTypes1();
        }
    }
}
