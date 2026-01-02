using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketConthidraSmartIoLoRaDataManager : MeasureStorageDataManager
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PacketConthidraSmartIoLoRaDataManager"/> class.
        /// </summary>
        /// <param name="Idtlt">Device identifier.</param>
        /// <param name="Zona">Time zone for the device.</param>
        /// <param name="DSTenabled">Indicates if daylight saving time is enabled.</param>
        /// <param name="OFG">End-of-day offset.</param>
        public PacketConthidraSmartIoLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, DSTenabled)
        {
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }

        /// <summary>
        /// Extracts data from the provided data packet and populates the strategy result.
        /// </summary>
        /// <param name="dataPack">The data packet (expected to be a PushMessage).</param>
        /// <param name="sr">The strategy result to populate.</param>
        /// <returns>True if extraction is successful, false otherwise.</returns>
        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            if (dataPack is not PushMessage pack)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - EstraiDati: dataPack non è un PushMessage");
                return false;
            }

            if (pack.Info169?.ConfWord != 2)
            {
                LoggerManager.Warn($"ID: {sr.IDTLT} - EstraiDati: Comunicazione su porta non valida (porta {pack.Info169?.ConfWord ?? -1}");
                return false;
            }

            return DataManagement(pack, pack.UtcTimestamp, sr);
        }

        /// <summary>
        /// Handles the extraction and processing of measurement data from a PushMessage.
        /// </summary>
        /// <param name="dataPack">The PushMessage containing the payload.</param>
        /// <param name="dataPush">The timestamp of the push.</param>
        /// <param name="sr">The strategy result to populate.</param>
        /// <returns>True if processing is successful, false otherwise.</returns>
        private bool DataManagement(PushMessage dataPack, DateTime utcDataPush, IStrategyResult sr)
        {
            PacketStream myStream = new(dataPack.Payload);

            try
            {
                int unitCode = myStream.ReadByte();
                //unitCode è sicuramente compreso tra 0x10 e 0x16 (16-22 decimale) perhè controllato in fase i validazione formale del pacchetto
                double Kunit = Math.Pow(10, unitCode - 0x16);

                // Precalcolo delle date usate più volte
                DateTime utcHour = new(utcDataPush.Year, utcDataPush.Month, utcDataPush.Day, utcDataPush.Hour, 0, 0);
                DateTime remoteHour = BaseTime.ConvertUTCToRemoteTime(utcHour);
                DateTime remotePush = BaseTime.ConvertUTCToRemoteTime(utcDataPush);
                DateTime yesterdayRemoteMidnight = utcDataPush.Date - TimeSpan.FromDays(1);

                // Lettura e salvataggio misure orarie
                double volumeAtLastRecorded = myStream.ReadUInt32() * Kunit;
                StoreMeasure(remoteHour, OutType.Tot_Vm_h, volumeAtLastRecorded, ValidityCheck.Ok, sr.CommunicationStartTime);

                double actualBackFlow = myStream.ReadUInt32() * Kunit;
                StoreMeasure(remoteHour, OutType.Tot_Vmr, actualBackFlow, ValidityCheck.Ok, sr.CommunicationStartTime);

                _ = myStream.ReadByte(); // Reserved

                // Diagnostica e batteria
                sr.DiagnosticInformation = ExtractDiagnostics(myStream, sr);
                sr.DiagnosticInformation.AddRange(ExtractAlarmSet4WithBatteryLifetime(myStream.ReadByte(), out int batteryLeftHours));
                sr.MeterInfo.BatteryDataLogger = batteryLeftHours;

                LoggerManager.Info($"ID {sr.IDTLT} - Battery Lifetime (Hours): {batteryLeftHours}");

                //_ = myStream.ReadReversedBytes(4); // MeterSerialNumber (unused)
                myStream.SkipBytes(4); // Reserved

                // Temperature (istantanee)
                StoreMeasure(remotePush, OutType.T, ReadTemperatureKelvin(myStream), ValidityCheck.Ok, sr.CommunicationStartTime);
                StoreMeasure(remotePush, OutType.Tenv, ReadTemperatureKelvin(myStream), ValidityCheck.Ok, sr.CommunicationStartTime);

                // Misure giornaliere con timestamp a mezzanotte
                StoreMeasure(yesterdayRemoteMidnight, OutType.Qm_max_g, myStream.ReadUInt16() * Kunit, ValidityCheck.Ok, sr.CommunicationStartTime);
                StoreMeasure(yesterdayRemoteMidnight, OutType.Qm_min_g, myStream.ReadUInt16() * Kunit, ValidityCheck.Ok, sr.CommunicationStartTime);
                StoreMeasure(yesterdayRemoteMidnight, OutType.T_max_g, ReadTemperatureKelvin(myStream), ValidityCheck.Ok, sr.CommunicationStartTime);

                // Delta volumetrici (storico orario se richiesto)
                (double Scaler, int ArchivePeriod) = CompactControl(myStream.ReadByte());

                if (ArchivePeriod == 1)
                {
                    //A questo punto rimangono da leggere 11 delta (consumi)
                    DateTime remoteArchiveTime = remoteHour;
                    ValidityCheck validityCheck = ValidityCheck.Ok;
                    for (int i = 0; i < 11; i++)
                    {
                        remoteArchiveTime -= TimeSpan.FromHours(1);
                        Int16 x = myStream.ReadInt16();
                        if (x > 0x7FF9)
                        {
                            validityCheck = ValidityCheck.Invalid;
                        }
                        else
                        {
                            validityCheck = ValidityCheck.Ok;   //Se commento questa riga tutte le misure successive ad una invalida sono anch'esse invalide (successive nell'ordine => precendenti temporalmente)
                            volumeAtLastRecorded -= x * Scaler;
                        }
                        StoreMeasure(remoteArchiveTime, OutType.Tot_Vm_h, volumeAtLastRecorded, validityCheck, sr.CommunicationStartTime);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Eccezione durante il parsing dati: {ex}", ex);
                return false;
            }
        }


        /// <summary>
        /// Extracts diagnostic information from the packet stream.
        /// </summary>
        /// <param name="myStream">The packet stream.</param>
        /// <param name="sr">The strategy result for context.</param>
        /// <returns>List of detected <see cref="MeterDiag"/> alarms.</returns>
        private List<MeterDiag> ExtractDiagnostics(PacketStream myStream, IStrategyResult sr)
        {
            List<MeterDiag> diags = new();
            for (int i = 1; i <= 3; i++)
                diags.AddRange(GetDiagnostics(i, myStream.ReadByte(), sr));

            return diags;
        }

        /// <summary>
        /// Extracts diagnostic alarms from the provided value and calculates the estimated battery lifetime in hours.
        /// Bit 6 indicates a configuration error, and Bit 7 indicates a generic alarm.
        /// The lower 6 bits (0-5) represent the number of semesters, and bits 1-5 represent the number of years.
        /// The battery lifetime is calculated in hours based on the years or semesters present.
        /// </summary>
        /// <param name="value">The byte value containing alarm and battery information.</param>
        /// <param name="batteryLeftHours">Output parameter for the estimated battery lifetime in hours.</param>
        /// <param name="sr">The strategy result for context (used for logging or further processing).</param>
        /// <returns>List of detected <see cref="MeterDiag"/> alarms.</returns>
        private List<MeterDiag> ExtractAlarmSet4WithBatteryLifetime(int value, out int batteryLeftHours)
        {
            List<MeterDiag> diags = new();

            // Bit 6: configurazione cambiata
            if ((value & (1 << 6)) != 0)
                diags.Add(MeterDiag.Errore_configurazione);

            // Bit 7: schema di risparmio energetico
            if ((value & (1 << 7)) != 0)
                diags.Add(MeterDiag.Allarme_generico);

            int semesters = value & 0x3F;
            // Calcolo delle ore residue batteria:
            batteryLeftHours = semesters * 24 * 365 / 2;

            return diags;
        }

        /// <summary>
        /// Reads a temperature value in Kelvin from the stream.
        /// </summary>
        /// <param name="stream">The packet stream.</param>
        /// <returns>Temperature in Kelvin, rounded to 2 decimals.</returns>
        private double ReadTemperatureKelvin(PacketStream stream)
        {
            return Math.Round((stream.ReadUInt16() * 0.01) + 271.15, 2);
        }


        /// <summary>
        /// Gets the list of diagnostics for a given table and diagnostic value.
        /// </summary>
        /// <param name="tableId">Table identifier.</param>
        /// <param name="diag">Diagnostic value.</param>
        /// <param name="sr">Strategy result for logging.</param>
        /// <returns>List of MeterDiag values.</returns>
        private List<MeterDiag> GetDiagnostics(int tableId, int diag, IStrategyResult sr)
        {
            try
            {
                if (MeterDiagMapping.TryGetValue(tableId, out MeterDiag?[] meterDiags))
                    return StringBitHelper.BitmappedFlagsToList((byte)diag, meterDiags);

                LoggerManager.Error($"{sr.IDTLT}: Unexpected Alarm Set Id");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"{sr.IDTLT}: Error extracting Meter Diagnostic: {ex.Message}");
            }
            return new List<MeterDiag>();
        }

        /// <summary>
        /// Dictionary mapping table IDs to their corresponding MeterDiag arrays.
        /// </summary>
        private static readonly Dictionary<int, MeterDiag?[]> MeterDiagMapping = new()
        {
            [1] = new MeterDiag?[]  //Alarm Set 1
            {
                    null,
                    MeterDiag.Tampering,
                    MeterDiag.Perdita_rilevata,
                    MeterDiag.Burst,
                    MeterDiag.Aria_Rilevata,
                    MeterDiag.EmptyPipeAlarm,
                    MeterDiag.Flusso_inverso,
                    MeterDiag.No_Consumption
            },
            [2] = new MeterDiag?[]  //Alarm Set 2
            {
                    MeterDiag.Low_battery,
                    MeterDiag.Temperatua_Acqua_Bassa,
                    MeterDiag.Temperatura_fuori_range,
                    MeterDiag.USS_alarm,
                    MeterDiag.Allarme_generico,
                    MeterDiag.Allarme_generico,
                    null,
                    null
            },
            [3] = new MeterDiag?[]  //Alarm Set 3
            {
                    MeterDiag.NFC_Corrotta,
                    MeterDiag.Allarme_generico,
                    MeterDiag.Errore_Memoria,
                    MeterDiag.Errore_configurazione,
                    MeterDiag.Disallineamento_clock,
                    MeterDiag.Reset,
                    MeterDiag.Errore_comunicazione,
                    MeterDiag.Livello_batteria_Critico
            },
        };

        /// <summary>
        /// Not implemented. Post-processing of data after communication ends.
        /// </summary>
        /// <param name="sr">Strategy result.</param>
        /// <param name="Dtm">Device parameters.</param>
        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Nibble Information Extractor
        /// </summary>
        private static (double, int) CompactControl(int x)
        {
              double Scaler = (x & 3) switch
                {
                    0 => 0.001,
                    1 => 0.01,
                    2 => 0.1,
                    _ => throw new NotImplementedException()
                };

               int ArchivePeriod = ((x >> 2) & 7) switch
                {
                    0 => 15,
                    1 => 1,
                    2 => 1440,
                    3 => 43200,
                    _ => throw new NotImplementedException(),
                };
            return (Scaler, ArchivePeriod);
        }
    }
}
