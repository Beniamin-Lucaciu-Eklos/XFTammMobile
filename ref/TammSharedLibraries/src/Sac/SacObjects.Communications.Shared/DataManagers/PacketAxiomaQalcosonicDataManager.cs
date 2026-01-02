using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketAxiomaQalcosonicDataManager : Packet_DataManager
    {
        public PacketAxiomaQalcosonicDataManager(string idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            SetStandardDataRetention(idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            PacketStream myStream = new(((PushMessage)dataPack).Payload);

            // ID Del meter
            UInt32 idMeter = BitConverter.ToUInt32(myStream.ReadBytes(4), 0);

            //Push DateTime
            DateTime dtDevice = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
            sr.MeterInfo.ClockDisplacement = (dtDevice - ((PushMessage)dataPack).UtcTimestamp).TotalSeconds;
            dtDevice = BaseTime.ConvertUTCToRemoteTime(dtDevice);
            LoggerManager.Debug($"ID {sr.IDTLT} - Push timestamp: {dtDevice}");

            //Diagnostics
            sr.DiagnosticInformation.AddRange(GetDiagnostics(myStream.ReadUByte(), sr.IDTLT));

            //Totalizzatore istantaneo
            double CurrentVolume = myStream.ReadUInt32() / 1000.0;
            //sr.Readings.Add(CreateMeterReading(dtDevice, CurrentVolume, OutType.Tot_Vm));
            StoreMeasure(dtDevice, OutType.Tot_Vm, CurrentVolume, ValidityCheck.Ok, sr.CommunicationStartTime);

            //POSITIVE_VOLUME
            double posVol = myStream.ReadUInt32() / 1000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Positive Volume: {posVol}");

            //NEGATIVE_VOLUME
            double negVol = myStream.ReadUInt32() / 1000.0;
            //sr.Readings.Add(CreateMeterReading(dtDevice, negVol, OutType.Tot_Vmr));
            StoreMeasure(dtDevice, OutType.Tot_Vmr, negVol, ValidityCheck.Ok, sr.CommunicationStartTime);

            //Data Totalizzatore Di fine mese 
            DateTime pfDateTime = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32()));
            double pfVolume = myStream.ReadUInt32() / 1000.0;
            //sr.Readings.Add(CreateMeterReading(pfDateTime, pfVolume, OutType.Tot_Vm_pf));
            StoreMeasure(pfDateTime, OutType.Tot_Vm_pf, pfVolume, ValidityCheck.Ok, sr.CommunicationStartTime);
            LoggerManager.Debug($"ID {sr.IDTLT} - Billing index: {pfVolume}");

            // Portata
            double volFlow = myStream.ReadUInt32() / 1000.0;
            //sr.Readings.Add(CreateMeterReading(dtDevice, volFlow, OutType.Qm));
            StoreMeasure(dtDevice, OutType.Qm, volFlow, ValidityCheck.Ok, sr.CommunicationStartTime);

            //TEMP in K
            double temp = (myStream.ReadInt32() / 100.0) + 273.1;
            sr.Readings.Add(CreateMeterReading(dtDevice, temp, OutType.T));
            StoreMeasure(dtDevice, OutType.T, temp, ValidityCheck.Ok, sr.CommunicationStartTime);
            LoggerManager.Debug($"ID {sr.IDTLT} - Istantanous Temp: {temp}");

            //ERROR 
            myStream.SkipBytes(2);

            // OLDEST_ENTRY_DATEIME
            DateTime oldEntry = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32()));

            // OLDEST_ENTRY_VOLUME
            double oldVolume = myStream.ReadUInt32();

            //Estrazione campioni orari
            //if (oldEntry.TimeOfDay == BaseTime.OFG)
            //sr.Readings.Add(CreateMeterReading(oldEntry, oldVolume, OutType.Tot_Vm_g));

            if (oldEntry.TimeOfDay.Minutes == 0) //Deve essere un campione orario (tollerando eventuali secondi)
            {
                DateTime baseProfileTime = oldEntry - TimeSpan.FromSeconds(oldEntry.TimeOfDay.Seconds);
                StoreMeasure(baseProfileTime, OutType.Tot_Vm_h, oldVolume / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                //baseProfileTime += TimeSpan.FromHours(1);

                //Alcuni profili mandano 96 campioni
                //Devo leggere finchè non ricevo almeno un 0xAAAA

                while(true)
                {
                    UInt16 tmp = myStream.ReadUInt16();
                    if (tmp == 0xAAAA)
                    {
                        break;
                    }
                    oldVolume += tmp;
                    baseProfileTime += TimeSpan.FromHours(1);
                    StoreMeasure(baseProfileTime, OutType.Tot_Vm_h, oldVolume / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                }

                myStream = new PacketStream(myStream.ReadAllRemainingBytes().SkipWhile(t => t == 0xAA).ToArray());

                //for (int i = 0; i < 96; i++)
                //{
                //    UInt16 tmp = myStream.ReadUInt16();
                //    if (tmp == 0xAAAA)
                //    {
                //        myStream.SkipBytes((96 - i - 1) * 2);
                //        break;
                //    }
                //    oldVolume += tmp;
                //    //StoreMeasure(oldEntry + TimeSpan.FromHours(1), OutType.Qm_1h, tmp / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                //    StoreMeasure(baseProfileTime + TimeSpan.FromHours(i), OutType.Tot_Vm_h, oldVolume / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                //}
            }
            else
                myStream.SkipBytes(96 * 2);


            //PERIOD_95_ENTRY_VOLUME sono 95 valori di consumo orario
            //(DateTime? DstBegin, DateTime? DstEnd) = BaseTime.Remote.GetCachedDaylightTransitionForYear(oldEntry.Year);

            //bool ultima;
            //do
            //{
            //    ultima = EstraiCurvaGiorno(myStream, oldEntry, DstBegin, DstEnd, sr.CommunicationStartTime, out MeterTrace x);
            //    if (x != null)
            //    {
            //        sr.Trace.Add(x);

            //        oldVolume += x.Values.Sum();
            //        sr.Readings.Add(CreateMeterReading(oldEntry, oldVolume, OutType.Tot_Vm_g));
            //    }
            //    oldEntry = oldEntry.Date + BaseTime.OFG + TimeSpan.FromHours(24);
            //} while (!ultima);




            //foreach (MeterReading mt in sr.Readings)
            //{
            //    StoreMeasure(mt.Timestamp, mt.PhysicalQuantity, mt.Value.Value, mt.Check, 0, sr.CommunicationStartTime);
            //}

            //MeterTrace last = sr.Trace.Aggregate((i1, i2) => i1.ReferenceDate > i2.ReferenceDate ? i1 : i2);
            //if (last.Check[23] == ValidityCheck.Null)
            //    sr.Trace.Remove(last);

            //for (int i = 0; i < 95 && dataMessage[index + (i << 1)] != 0xAA && dataMessage[index + (i << 1) + 1] != 0xAA; i++)
            //{
            //    MeasureDescriptor tmp = new MeasureDescriptor() { Check = ValidityCheck.Ok, Grandezza = OutType.Qm_1h, Timestamp_R = oldEntry + TimeSpan.FromHours(i), Valore = BitConverter.ToInt16(dataMessage, index + (i << 1)) };
            //    MeasuresContainer.Add(tmp);
            //}

            sr.InternalInfo.NetMonitoring ??= new NetworkMonitoring();

            ExtractManufacturerSpecificData(myStream, idMeter, sr);  // V0, V1 e V2 

            // ECL
            sr.InternalInfo.NetMonitoring.Ecl = (byte)myStream.ReadByte();

            // RSSI
            int rSignal = myStream.ReadInt16();
            sr.MeterInfo.RadioSignal1 = rSignal / 10.0;

            return true;
        }

        private void ExtractManufacturerSpecificData(PacketStream myStream, UInt32 idMeter, IStrategyResult sr)
        {
            if (idMeter < 102834965)
            {
                // V0 No Extraction
                myStream.SkipBytes(42);
            }
            else
            {
                myStream.SkipBytes(8);
                if (idMeter >= 102834965 && idMeter < 122705431)
                {
                    // V1 Extraction
                    sr.MeterInfo.RadioSignal2 = BitConverter.ToUInt16(myStream.ReadBytes(2), 0); // Csq
                    myStream.SkipBytes(2);
                    sr.InternalInfo.NetMonitoring.RSRQ = ExtractRSRQ(myStream);
                }
                else
                {
                    //V2 Extraction
                    sr.InternalInfo.NetMonitoring.CellId = BitConverter.ToUInt32(myStream.ReadBytes(4), 0);
                    myStream.SkipBytes(6);
                    sr.MeterInfo.RadioSignal2 = BitConverter.ToUInt16(myStream.ReadBytes(2), 0); // Csq
                    myStream.SkipBytes(2);
                    sr.InternalInfo.NetMonitoring.RSRQ = ExtractRSRQ(myStream);
                }
                myStream.SkipBytes(18);
            }
        }

        private double? ExtractRSRQ(PacketStream myStream)
        {
            return BitConverter.ToInt16(myStream.ReadBytes(2), 0);
        }

        const int TOP_VALUES_INDEX = 240;

        /// <summary>
        /// Creazione della trace dalla sequenza di valori
        /// </summary>
        /// <param name="myStream">buffer</param>
        /// <param name="oldEntry">data corrispondente al campione indicato dal'indice di estrazione</param>
        /// <param name="DstBegin">Giorno di iniso DST</param>
        /// <param name="DstEnd">Giorno di fine DST</param>
        /// <param name="x">Trace riempita con i valori estratti</param>
        /// <returns>indica se è l'ultima</returns>
        private bool EstraiCurvaGiorno(PacketStream myStream, DateTime oldEntry, DateTime? DstBegin, DateTime? DstEnd, DateTime communicationTimestamp, out MeterTrace x)
        {
            DateTime mtDay = BaseTime.ConvertRemoteToConventionalTime(oldEntry);
            x = new MeterTrace
            {
                Period = 1,
                PhysicalQuantity = OutType.Qm_1h,
                ReferenceDate = mtDay.Date,
                SummerTime = (oldEntry > DstBegin && oldEntry < DstEnd),
                TraceReadingTime = DateTime.Now, //orario del SAC
                Check = new ValidityCheck[25],
                Values = new double[25]
            };

            //Numero di campioni da estrarre in base a oldentry, dstbegin e dstend
            int nCampioni;
            if (oldEntry == DstBegin)
                nCampioni = 23;
            else if (oldEntry == DstEnd)
                nCampioni = 25;
            else
                nCampioni = 24;
            //Giorno della trace da oldEntry
            //calcolo primo indice da oldEntry
            int iTrace = (int)mtDay.TimeOfDay.TotalHours;
            for (int i = 0; i < iTrace; i++)
            {
                x.Check[i] = ValidityCheck.Null;
            }
            //estrazione con verifica di pesenza dato valido (0xAAAA)
            for (int i = iTrace; i < nCampioni; i++)
            {
                UInt16 tmp = myStream.ReadUInt16();

                if (tmp == 0xAAAA || myStream.Position >= TOP_VALUES_INDEX)
                {
                    for (int j = i; j < 25; j++)
                        x.Check[j] = ValidityCheck.Null;
                    return true; //Ultimo
                }
                x.Values[i] = tmp / 1000.0;
                x.Check[i] = ValidityCheck.Ok;
                //StoreMeasure(x.ReferenceDate, OutType.Qm_1h, x.Values[i], x.Check[i], 0, communicationTimestamp);
            }
            if (nCampioni == 24)
            {
                //Ultimo campione nullo
                x.Values[24] = 0;
                x.Check[24] = ValidityCheck.Null;
            }
            else if (nCampioni == 23)
            {
                //Shift dal campione mancante ed inserimento dello 0-NULL nello slot
                //int MissingIndex = BaseTime.ConvertRemoteToConventionalTime(BaseTime.Remote.GetDaylightTransitionStartForYear(2021) ?? DateTime.MinValue).Hour;
                int MissingIndex = DstBegin.Value.Hour;

                Array.Copy(x.Values, MissingIndex, x.Values, MissingIndex + 1, 23 - MissingIndex);
                x.Values[MissingIndex] = 0;

                Array.Copy(x.Check, MissingIndex, x.Check, MissingIndex + 1, 23 - MissingIndex);
                x.Check[MissingIndex] = ValidityCheck.Null;
            }
            else if (nCampioni == 25)
            {
                //Opero la strana convenzione per cui l'ora ripetuta viene spostata in coda all'array
                //int RepeatedIndex = BaseTime.ConvertRemoteToConventionalTime(BaseTime.Remote.GetDaylightTransitionStartForYear(2021) ?? DateTime.MinValue).Hour + 1;
                int RepeatedIndex = DstEnd.Value.Hour;

                double vRepeat = x.Values[RepeatedIndex];
                Array.Copy(x.Values, RepeatedIndex + 1, x.Values, RepeatedIndex, 24 - RepeatedIndex);
                x.Values[24] = vRepeat;

                ValidityCheck cRepeat = x.Check[RepeatedIndex];
                Array.Copy(x.Check, RepeatedIndex + 1, x.Check, RepeatedIndex, 24 - RepeatedIndex);
                x.Check[24] = cRepeat;
            }
            return (myStream.Position >= TOP_VALUES_INDEX); //Ritorna true se l'indice ha raggiunto il massimo ammesso dalla trama
        }

        #region Trace

        /// <summary>
        /// Estrazione Trace 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractTrace(PushMessage dataMessage, IStrategyResult sr)
        {
            // Qui devo calcolare la trace. Gli ultimi 90 ore.  (Ne parlo con simone se serve.)
            return true;
        }

        private MeterReading CreateMeterReading(DateTime Timestamp, double Value, OutType outType)
        {
            MeterReading Mr = new()
            {
                Value = Value,
                Timestamp = Timestamp,
                PhysicalQuantity = outType,
                Check = ValidityCheck.Ok
            };
            return Mr;
        }

        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}

