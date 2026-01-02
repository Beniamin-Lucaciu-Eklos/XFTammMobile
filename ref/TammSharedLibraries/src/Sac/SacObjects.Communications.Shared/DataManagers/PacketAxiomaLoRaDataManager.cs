using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketAxiomaLoRaDataManager : Packet_DataManager
    {
        public PacketAxiomaLoRaDataManager(string idtlt, TimeZoneHelper.Zone zona, bool DSTenabled, TimeSpan OFG)
            : base(zona, DSTenabled, OFG)
        {
            SetStandardDataRetention(idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            DateTime dtPush = ((PushMessage)dataPack).UtcTimestamp;
            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);

            return DataManagment(myStream, dtPush, sr);
        }

        private bool DataManagment(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            bool extract = myStream.Length switch
            {
                5 => EstraiDatiQalcosonicStatus(dtPush, myStream, sr),
                47 or 48 => EstraiDatiQalcosonicH16(dtPush, myStream, sr),
                51 => EstraiDatiQualconicH24AndFrameVersion(dtPush, myStream, sr),
                _ => LogUnknownPayload(sr)
            };

            //AdjustOutTypes1();
            //ReadingsAggregation(sr);
            //ReadingsCleanUp(sr.IDTLT);

            return extract;
        }

        /// <summary>
        /// Lettura intestazione comune a tutti i frame (timestam e diagnostica)
        /// </summary>
        /// <param name="myStream">Contiene il payload del dispositivo</param>
        /// <param name="dtPush">Orario di ricezione del payload (UTC)</param>
        /// <param name="sr">Strategy Result per contenere la diagnostica e lo sfasamento del clock</param>
        /// <returns></returns>
        private DateTime EstraiDatiComuni(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            //Timestamp
            DateTime? sResult = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
            sr.MeterInfo.ClockDisplacement = (sResult.Value - dtPush).TotalSeconds;
            //Diagnostics
            List<MeterDiag> tmp = GetDiagnostics(myStream.ReadUByte(), sr.IDTLT);
            LoggerManager.Debug($"ID {sr.IDTLT} - Push timestamp: {sResult} UTC; Current diagnostic:  {(tmp.Count > 0 ? string.Join(", ", tmp) : "none")}");
            sr.DiagnosticInformation.AddRange(tmp);
            return sResult.Value;
        }

        private bool EstraiDatiQualconicH24AndFrameVersion(DateTime dtPush, PacketStream myStream, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Frame Version: {myStream.ReadByte()}");
            return EstraiDatiQalcosonicH24(dtPush, myStream, sr);
        }

        private bool LogUnknownPayload(IStrategyResult sr)
        {
            LoggerManager.Error($"ID {sr.IDTLT} - Unknown Payload type");
            return false;
        }

        private bool EstraiDatiQalcosonicStatus(DateTime dtPush, PacketStream mystream, IStrategyResult sr)
        {
            try
            {
                EstraiDatiComuni(mystream, dtPush, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - {ex.Message}");
                return false;
            }
        }

        private bool EstraiDatiQalcosonicH16(DateTime dtPush, PacketStream myStream, IStrategyResult sr)
        {
            try
            {
                DateTime UTCTimestamp = EstraiDatiComuni(myStream, dtPush, sr);

                // Current volume
                double CurrentVolume = myStream.ReadUInt32() / 1000.0;
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(UTCTimestamp), OutType.Tot_Vm, CurrentVolume, ValidityCheck.Ok, sr.CommunicationStartTime);

                //Log Date and Time
                DateTime RefDate = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32()));

                // Volume at log date and time
                UInt32 Totalizzatore = myStream.ReadUInt32();
                StoreMeasure(RefDate, OutType.Tot_Vm_h, Totalizzatore / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);

                //Lettura dei 15 volumi e trasformazione in totalizzatori orari
                for (int i = 0; i < 15; i++)
                {
                    UInt16 Delta = myStream.ReadUInt16();
                    Totalizzatore += Delta;
                    StoreMeasure(RefDate.AddHours(1 + i), OutType.Tot_Vm_h, Totalizzatore / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - {ex.Message}");
                return false;
            }
        }

        private bool EstraiDatiQalcosonicH24(DateTime dtPush, PacketStream myStream, IStrategyResult sr)
        {
            DateTime UtcTimestamp = EstraiDatiComuni(myStream, dtPush, sr);
            DateTime RefDate = BaseTime.ConvertUTCToRemoteTime(UtcTimestamp.Date.AddDays(-1));

            // Totalizzatore alle 01.00 convertito da litri a m3 
            //Dalle mail che Clyde si è scambiato con Axioma si capisce che quanto riportato sul manuale è 
            //da intendersi che il meter chiude la giornata alle 00:00 UTC e quindi, d'inverno, il
            //primo totalizzatore equivale alle 01:00 italiane, d'estate ovviamente sono le 02:00 

            double Totalizzatore = myStream.ReadUInt32();
            //sr.Readings.Add(CreateMeterReading(refDate, Totalizzatore));

            Int32[] DeltaValues = ExtractListTrace(myStream.ReadAllRemainingBytes());
            if (DeltaValues.Length == 0)
                LoggerManager.Warn($"ID {sr.IDTLT} - Push without Trace");
            else
            {
                StoreMeasure(RefDate, OutType.Tot_Vm_h, Totalizzatore / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                for (int i = 0; i < DeltaValues.Length; i++)
                {
                    RefDate += TimeSpan.FromHours(1);
                    Totalizzatore += DeltaValues[i];
                    StoreMeasure(RefDate, OutType.Tot_Vm_h, Totalizzatore / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
            }
            return true;
        }

        private Int32[] ExtractListTrace(byte[] buffer)
        {
            List<string> allValue = new List<string>();
            try
            {
                List<byte[]> listTrace = ListHelper.SplitArray(buffer, 7).ToList();
                for (int i = 0; i < listTrace.Count; i++)
                {
                    byte[] tmp = listTrace[i];
                    Array.Reverse(tmp);
                    string stringBinary = string.Concat(tmp.Select(x => Convert.ToString(x, 2).PadLeft(8, '0')));
                    if (i == listTrace.Count - 1)
                    {
                        // L'ultimo blocco è di sono 42 bit invece di 56
                        stringBinary = stringBinary.Substring(6);
                    }
                    IEnumerable<string> values = StringBitHelper.Split(stringBinary, 14).Reverse();
                    allValue.AddRange(values);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception parsing push: {ex.Message}", ex);
                return new Int32[0];
            }
            return allValue.Select(t => Convert.ToInt32(t, 2)).ToArray();
        }


        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            throw new NotImplementedException();
        }
    }
}
