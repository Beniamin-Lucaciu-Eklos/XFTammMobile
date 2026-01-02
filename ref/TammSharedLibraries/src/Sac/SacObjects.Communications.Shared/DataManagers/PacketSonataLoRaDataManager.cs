using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketSonataLoRaDataManager : Packet_DataManager
    {
        public PacketSonataLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) 
        {
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }


        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            if (dataPack is null)
            {
                throw new ArgumentNullException(nameof(dataPack));
            }

            if (sr is null)
            {
                throw new ArgumentNullException(nameof(sr));
            }

            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);

            return DataManagment(myStream, ((PushMessage)dataPack), sr);
        }

        private bool DataManagment(PacketStream myStream, PushMessage dataPack, IStrategyResult sr)
        {
            bool extract = myStream.ReadByte() switch
            {
                0x9A => EstraiDati_Sonata_9A(myStream, sr),
                0x9D => Estrai_Sonata_9D_BigEndian(myStream, sr),
                0x80 => Estrai_Sonata_80_BigEndian(myStream, dataPack.UtcTimestamp, sr),
                0x81 => Estrai_Sonata_81_BigEndian(myStream, dataPack.UtcTimestamp, sr),
                _ => LogUnknownPayload(sr)
            };

           // AdjustOutTypes1();
           // ReadingsAggregation(sr);
           // ReadingsCleanUp(sr.IDTLT);

            return extract;
        }

        private bool Estrai_Sonata_9D_BigEndian(PacketStream myStream, IStrategyResult sr)
        {
            myStream.DefaultEndianess = PacketStream.Endianness.BigEndian;
            return EstraiDati_Sonata_9D(myStream, sr);
        }

        private bool Estrai_Sonata_80_BigEndian(PacketStream myStream, DateTime UtcTimeStamp, IStrategyResult sr)
        {
            myStream.DefaultEndianess = PacketStream.Endianness.BigEndian;
            return EstraiDati_Sonata_80(myStream, UtcTimeStamp, sr);
        }
        private bool Estrai_Sonata_81_BigEndian(PacketStream myStream, DateTime UtcTimeStamp, IStrategyResult sr)
        {
            myStream.DefaultEndianess = PacketStream.Endianness.BigEndian;
            return EstraiDati_Sonata_81(myStream, UtcTimeStamp, sr);
        }

        private bool LogUnknownPayload(IStrategyResult sr)
        {
            LoggerManager.Error($"ID {sr.IDTLT} - Unknown Payload type");
            return false;
        }


        /// <summary>
        /// Estrazione trama 9A
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool EstraiDati_Sonata_9A(PacketStream myStream, IStrategyResult sr)
        {
            try
            {
                sr.MeterInfo.RadioSignal1 = ExtractSignal(myStream, sr.IDTLT);
                sr.MeterInfo.VF = ExtractSoftwareVersion(myStream, sr.IDTLT);

                //Current Read
                UInt32 CurrentVolume = myStream.ReadUInt32();
                LoggerManager.Debug($"ID {sr.IDTLT} - Current Read: {CurrentVolume}");

                //Diagnostics
                ExtractDiagnostic(myStream, sr, Sonata_Lora_MeterDiag);

                //byte ConversionIndex = myStream.ReadUByte();
                double ConvertToM3 = Math.Pow(10, myStream.ReadUByte() - 8);
                //MeterReading tmpR = CreateMeterReading(BaseTime.RemoteNow, CurrentVolume, Math.Pow(10, ConversionIndex - 5));
                //sr.Readings.Add(tmpR);
                StoreMeasure(BaseTime.RemoteNow, OutType.Tot_Vm, CurrentVolume * ConvertToM3, ValidityCheck.Ok, sr.CommunicationStartTime);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione trama 9D
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool EstraiDati_Sonata_9D(PacketStream myStream, IStrategyResult sr)
        {
            try
            {
                ExtractDeviceID(myStream, sr.IDTLT);

                //Diagnostics
                ExtractDiagnostic(myStream, sr, Sonata_Lora_Status_A_MeterDiag);

                //Diagnostics Extender
                ExtractDiagnostic(myStream, sr, Sonata_Lora_Status_A_Extender_MeterDiag);

                //Current Read
                UInt32 CurrentVolume = myStream.ReadUInt32();
                LoggerManager.Debug($"ID {sr.IDTLT} - Current Read: {CurrentVolume}");

                // Add Meter Reading
                //byte ConversionIndex = myStream.ReadUByte();
                double ConversionFactorToM3 = Math.Pow(10, myStream.ReadUByte() - 10);
                //sr.Readings.Add(CreateMeterReading(BaseTime.RemoteNow, CurrentVolume, Math.Pow(10, ConversionIndex - 7)));
                StoreMeasure(BaseTime.RemoteNow, OutType.Tot_Vm, CurrentVolume * ConversionFactorToM3, ValidityCheck.Ok, sr.CommunicationStartTime);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione trama 80
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool EstraiDati_Sonata_80(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                ExtractDeviceID(myStream, sr.IDTLT);
                sr.MeterInfo.VF = ExtractSoftwareVersion(myStream, sr.IDTLT);
                sr.MeterInfo.RadioSignal1 = ExtractSignal(myStream, sr.IDTLT);

                //Push DateTime
                DateTime UtcTimestamp = ExtractUtcTimeOfPush(myStream, dtPush, sr);
                DateTime RemoteTimestamp = BaseTime.ConvertUTCToRemoteTime(UtcTimestamp);

                //Current Read
                UInt32 CurrentVolume = myStream.ReadUInt32();
                LoggerManager.Debug($"ID {sr.IDTLT} - Current Read: {CurrentVolume}");

                //Fattore di conversione tabella2
                //byte ConversionIndex = myStream.ReadUByte();
                double ConversionFactorToM3 = Math.Pow(10, myStream.ReadUByte() - 10);
                StoreMeasure(RemoteTimestamp, OutType.Tot_Vm, CurrentVolume * ConversionFactorToM3, ValidityCheck.Ok, sr.CommunicationStartTime);

                //Diagnostics
                ExtractDiagnostic(myStream, sr, Sonata_Lora_Status_A_MeterDiag);

                //Battery level
                //Mail Umberto Manzoli 16-02-2024
                //Mmetto -1 per indicare che la batteria è scarica e 999999 per indicare che la batteria è carica.
                //Essendo la batteria è espressa in millivolt e scarica quando il valore è al di sotto 2.8-2.9 volt

                int bat = myStream.ReadInt16();
                sr.MeterInfo.BatteryDataLogger = (bat < 2900) ? -1 : 999999;
                LoggerManager.Debug($"ID {sr.IDTLT} - Battery Level: {bat / 1000.0}");

                //Hourly Archive  (Totalizzatori orari)
                ExtractHourlyTotalizer(myStream, CurrentVolume, ConversionFactorToM3, UtcTimestamp, sr.CommunicationStartTime);

                //BuildTraces(sr);
                //DataManagerTracesBuilder.BuildDataTraces(DataStore, BaseTime.OFG, sr, IsTotalizerTraceModuleActive, false);

                //Weekly Archive
                //ExtractDailyTotalizer(myStream, ConversionFactorToM3, UtcToRemoteTimestamp, sr);
                //Non posso fare prima la conversione UTC->remoto perché avrei problemi con il DST
                for (int i = 0; i < 5; i++)
                {
                    UInt32 x = myStream.ReadUInt32();
                    StoreMeasure(BaseTime.ConvertUTCToRemoteTime(UtcTimestamp.Date.AddDays(-i * 7)), OutType.Tot_Vm_h, x * ConversionFactorToM3, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione trama 81
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool EstraiDati_Sonata_81(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                ExtractDeviceID(myStream, sr.IDTLT);
                sr.MeterInfo.RadioSignal1 = ExtractSignal(myStream, sr.IDTLT);

                //Push DateTime
                DateTime UtcTimestamp = ExtractUtcTimeOfPush(myStream, dtPush, sr);
                DateTime UtcToRemoteTimestamp = BaseTime.ConvertUTCToRemoteTime(UtcTimestamp);
                //Current Read
                UInt32 CurrentVolume = myStream.ReadUInt32();
                LoggerManager.Debug($"ID {sr.IDTLT} - Current Read: {CurrentVolume}");

                //Fattore di conversione tabella2
                //byte ConversionIndex = myStream.ReadUByte();
                double ConversionFactorToM3 = Math.Pow(10, myStream.ReadUByte() - 10);
                //sr.Readings.Add(CreateMeterReading(UtcToRemoteTimestamp, CurrentVolume, Math.Pow(10, ConversionIndex - 7)));
                StoreMeasure(UtcToRemoteTimestamp, OutType.Tot_Vm, CurrentVolume * ConversionFactorToM3, ValidityCheck.Ok, sr.CommunicationStartTime);

                //Diagnostics
                ExtractDiagnostic(myStream, sr, Sonata_Lora_Status_A_MeterDiag);

                //Flusso inverso
                UInt32 BackwardCurrentVolume = myStream.ReadUInt32();
                //sr.Readings.Add(CreateMeterReading(UtcToRemoteTimestamp, BackwardCurrentVolume, Math.Pow(10, ConversionIndex - 7), OutType.Tot_Vmr));
                StoreMeasure(UtcToRemoteTimestamp, OutType.Tot_Vmr, BackwardCurrentVolume * ConversionFactorToM3, ValidityCheck.Ok, sr.CommunicationStartTime);

                //Hourly Archive  (Totalizzatori Orari)
                ExtractHourlyTotalizer(myStream, CurrentVolume, ConversionFactorToM3, UtcTimestamp, sr.CommunicationStartTime);

                //Ci sono altre grandezze in coda che non vengono estratte perchè non significative

                //BuildTraces(sr);
                //DataManagerTracesBuilder.BuildDataTraces(DataStore, BaseTime.OFG, sr, IsTotalizerTraceModuleActive, false);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }


        //private MeterReading CreateMeterReading(DateTime Timestamp, double Value, double Multiplier)
        //{
        //    return CreateMeterReading(Timestamp, Value, Multiplier, OutType.Tot_Vm);
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Timestamp"></param>
        /// <param name="Value">Current volume</param>
        /// <param name="cf">conversion factor id</param>
        /// <param name="ConversionFactTableValue"> Conversion factor table</param>
        /// <returns></returns>
        //private MeterReading CreateMeterReading(DateTime Timestamp, double Value, double Multiplier, OutType Type)
        //{
        //    MeterReading mr = new MeterReading
        //    {
        //        Value = Value * Multiplier,
        //        Timestamp = Timestamp,
        //        PhysicalQuantity = Type,
        //        Check = ValidityCheck.Ok
        //    };
        //    return mr;
        //}

        private void ExtractDeviceID(PacketStream myStream, string idtlt)
        {
            int deviceType = myStream.ReadUByte();
            LoggerManager.Debug($"ID {idtlt} - Device ID: {deviceType}");
        }

        private string ExtractSoftwareVersion(PacketStream myStream, string idtlt)
        {
            UInt16 x = myStream.ReadUInt16();
            int hig = x >> 8;
            int low = x & 0xFF;
            string result = $"{hig:X}.{low:X}";
            LoggerManager.Debug($"ID {idtlt} - Software Versione: {result}");
            return result;
        }

        private sbyte ExtractSignal(PacketStream myStream, string idtlt)
        {
            //RSSI Signal
            sbyte result = myStream.ReadSByte();
            LoggerManager.Debug($"ID {idtlt} - RSSI Signal: {result}");
            return result;
        }

        /// <summary>
        /// Orario di invio della push in orario UTC
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="rxtime"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private DateTime ExtractUtcTimeOfPush(PacketStream myStream, DateTime rxtime, IStrategyResult sr)
        {
            DateTime UTCTimestamp = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
            sr.MeterInfo.ClockDisplacement = (UTCTimestamp - rxtime).TotalSeconds;
            LoggerManager.Debug($"ID {sr.IDTLT} - Utc Push timestamp: {UTCTimestamp}");
            return UTCTimestamp;
        }

        private void ExtractHourlyTotalizer(PacketStream myStream, UInt32 volume, double conversionToM3, DateTime deviceDt, DateTime communicationStartTime)
        {
            //Per poter gestire correttamente i cambi ora solare-legale occorre creare i totalizzatori partendo dai valori UTC
            DateTime firstUTCArchiveTime = new DateTime(deviceDt.Year, deviceDt.Month, deviceDt.Day, deviceDt.Hour, 0, 0);
            UInt32 valueSum = 0;
            bool NotReceivedAmbiguousDate = true;

            for (int i = 0; i < 6; i++)
            {
                valueSum += myStream.ReadUInt16();
                DateTime RemoteTime = BaseTime.ConvertUTCToRemoteTime(firstUTCArchiveTime.AddHours(-i));

                //Potrei avere 2 misure con lo stesso timestamp il giorno di fine ora legale, aggiungo un secondo per:
                // - mantenerli entrambi (altrimenti uno potrebbe venire scartato dall'operazione di Union)
                // - mantenerli ordinati (per evitare che l'ordinamento me li inverta e si crei un consumo negativo)
                //Il primo timestamp delle 2 che troviamo lo sposto leggermente                
                if (BaseTime.Remote.IsAmbiguousTime(RemoteTime) && NotReceivedAmbiguousDate)
                {
                    NotReceivedAmbiguousDate = false;
                    RemoteTime = RemoteTime.AddSeconds(1);
                }

                //DataStore.Insert(DataHelper.CreateMeasureDescriptor(RemoteTime, OutType.Tot_Vm_h, volume - valueSum, ValidityCheck.Ok, Ora));
                StoreMeasure(RemoteTime, OutType.Tot_Vm_h, (volume - valueSum) * conversionToM3, ValidityCheck.Ok, communicationStartTime);
            }
        }

        //private void ExtractDailyTotalizer(PacketStream myStream, DateTime deviceDt, IStrategyResult sr)
        //{
        //    int indexPos = (int)myStream.Position;
        //    int j = 0;
        //    for (int i = indexPos; i < (indexPos + 5); i++)
        //    {
        //        UInt32 x = myStream.ReadUInt32();
        //        MeterReading mr = new MeterReading
        //        {
        //            //Daily Totalizer
        //            Value = x / 1000.0,
        //            Timestamp = deviceDt.Date.AddDays(-j * 7),
        //            PhysicalQuantity = OutType.Tot_Vm_g,
        //            Check = ValidityCheck.Ok
        //        };
        //        sr.Readings.Add(mr);
        //        j++;
        //    }
        //}

        private void ExtractDiagnostic(PacketStream myStream, IStrategyResult sr, MeterDiag?[] Sonata_Lora_MeterDiag)
        {
            UInt16 diag = myStream.ReadUInt16();
            LoggerManager.Debug($"ID {sr.IDTLT} - Add Meter Diagnostic Data : {Convert.ToString(diag, 2).PadLeft(16, '0')}");
            List<MeterDiag> meterDiag = StringBitHelper.BitmappedFlagsToList(diag, Sonata_Lora_MeterDiag);
            sr.DiagnosticInformation.AddRange(meterDiag);
        }

        private static readonly MeterDiag?[] Sonata_Lora_MeterDiag = new MeterDiag?[]
        {
            MeterDiag.Tampering,                        //0: Temper
            null,                                       //1: Bad IR scan sequence
            MeterDiag.Low_battery,                      //3: low battery,
            MeterDiag.Perdita_rilevata,                 //4: leakage, 
            MeterDiag.Flusso_inverso,                   //5: Reverse Flow detected
            MeterDiag.Reset,                            //6: Power down none watchdog reset, update network parameters
            null,                                       //7: Field configuration VTR programming on ACTIVE mode
            null,                                       //8: Res Reserve
            MeterDiag.Temperatura_fuori_range,          //9: Low temp Temperature below a fixed threshold
            null,                                       //10: Qmax Flow higher than Qmax
            null,                                       //11: Poor RF Too many join requests
            null,                                       //12: DL Active Data Logger is active
            null,                                       //13: DL Mem Err Data logger memory (EEPROM) problem
            null,                                       //14: DL Delta OF Data logger Delta over flow
            null,                                       //15: DL Delta Size Data logger Delta size (0 - signed word, 1 - signed byte)
            null,                                       //16: Reserved Reserved
        };

        private static readonly MeterDiag?[] Sonata_Lora_Status_A_MeterDiag = new MeterDiag?[]
        {
            MeterDiag.Tampering,                        //0 Tamper 
            MeterDiag.Errore_comunicazione,             //1 Failed to Communicate 
            MeterDiag.Flusso_inverso,                   //2 Back flow 
            MeterDiag.Perdita_rilevata,                 //3 Leak Alarm 
            MeterDiag.Allarme_Network,                  //4 Poor Communication network
            MeterDiag.Low_battery,                      //5 Low battery 
            MeterDiag.Variazione_Configurazione,        //6 programming detected detect change
            MeterDiag.Allarme_generico,                 //7 system alert 
            MeterDiag.Temperatua_Acqua_Bassa,           //8 Temperature below threshold
            null,                                       //9 Tilt alert
            MeterDiag.Portata_contatore_fuori_limite,   //10 Qmax threshold 
            MeterDiag.Burst,                            //11 Burst
            MeterDiag.No_Water,                         //12 Empty Pipe
            MeterDiag.Batteria_Metrologica_Bassa,       //13 Slave device low battery
            MeterDiag.Lettura_Invalida,                 //14 Invalid 
            null,                                       //15 Reserved
        };

        private static readonly MeterDiag?[] Sonata_Lora_Status_A_Extender_MeterDiag = new MeterDiag?[]
        {
            MeterDiag.Tampering,                        //0 Watch Dog Reset
            MeterDiag.Reset,                            //1 Hardware reset 
            MeterDiag.Perdita_rilevata,                 //2 Power On Reset
            MeterDiag.Perdita_rilevata,                 //3 Hardware Failure
            null,                                       //4 Indicate that the Box switch is open
            MeterDiag.Low_battery,                      //5 In case of battery charger, 
            null,                                       //6 indicate power line problem
            MeterDiag.Pressione_fuori_range,            //7 Measured pressure is below threshold
            MeterDiag.Pressione_fuori_range,            //8 Measured pressure is Above threshold
        };

        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            throw new NotImplementedException();
        }

        protected override bool FixDstStartInvalid(MeterTrace mt)
        {  //Per le curve costruite con il DataRetantion questa operazione non serve
            return true;
        }
    }
}
