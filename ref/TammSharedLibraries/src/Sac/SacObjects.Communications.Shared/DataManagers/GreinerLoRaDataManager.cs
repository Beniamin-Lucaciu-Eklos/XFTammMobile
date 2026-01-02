using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class GreinerLoRaDataManager : MeasureStorageDataManager
    {
        public GreinerLoRaDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, null)
        { }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            DateTime dtPush = ((PushMessage)dataPack).UtcTimestamp;
            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);
            bool result = true;

            try
            {
                // Versione
                byte frameVersion = myStream.ReadUByte();

                switch (frameVersion)
                {
                    case 0x00:
                    case 0x20:
                        ExtractData(myStream, dtPush, sr);
                        break;
                    case 0x40:
                        ExtractAlarms(myStream, dtPush, sr);
                        break;
                    default:
                        LoggerManager.Error($"ID {sr.IDTLT} - Frame {frameVersion} not implemented yet");
                        result = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
                result = false;
            }
            return result;
        }

        private void ExtractData(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            (DateTime UtcTimestamp, TimeSpan Delta) = ExtractCommonData(myStream, dtPush);
            sr.MeterInfo.ClockDisplacement = Delta.TotalSeconds;

            // Reverse Volume
            double reverseVolume = myStream.ReadUInt32();
            sr.Readings.Add(CreateMeterReading(UtcTimestamp, reverseVolume, OutType.Tot_Vmr));

            // Diagnostica
            sr.DiagnosticInformation.AddRange(ExtractFlags(myStream, sr.IDTLT));

            //Totalizzatore Istantaneo 
            double istantVolume = myStream.ReadUInt32();
            sr.Readings.Add(CreateMeterReading(UtcTimestamp, istantVolume, OutType.Tot_Vm));

            //Lettura dei 13 volumi e trasformazione in totalizzatori orari
            for (int i = 1; i < 14; i++)
            {
                double tmpTot = myStream.ReadUInt16();
                istantVolume -= tmpTot;
                sr.Readings.Add(CreateMeterReading(UtcTimestamp.AddHours(-i), istantVolume, OutType.Tot_Vm));
            }
        }

        private void ExtractAlarms(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            (_, TimeSpan Delta) = ExtractCommonData(myStream, dtPush);
            sr.MeterInfo.ClockDisplacement = Delta.TotalSeconds;
            sr.DiagnosticInformation.AddRange(ExtractFlags(myStream, sr.IDTLT));
        }

        private MeterReading CreateMeterReading(DateTime Timestamp, double Value, OutType outType)
        {
            return new MeterReading
            {
                Value = Value / 1000.0,
                Timestamp = BaseTime.ConvertUTCToRemoteTime(Timestamp),
                PhysicalQuantity = outType,
                Check = ValidityCheck.Ok
            };
        }

        private static (DateTime UtcTimestamp, TimeSpan Delta) ExtractCommonData(PacketStream myStream, DateTime dtPush)
        {
            (DateTime UtcTimestamp, TimeSpan Delta) Result;
            //Push DateTime  EE26CE5E  may 27 2020 08:38:06 UTC
            Result.UtcTimestamp = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
            Result.Delta = Result.UtcTimestamp - dtPush;
            // ID Del meter
            myStream.SkipBytes(4);
            return Result;
        }

        private IEnumerable<MeterDiag> ExtractFlags(PacketStream myStream, string id)
        {
            //Per ora è solo un segaposto perchè non abbiamo descrizione del significato dei bit (21/11/2023)
            //Resta da chiarire a livello funzionale se le tre diagnostiche (mensile, giornaliera e corrente)
            //Debbano essere riunite come se fossero una solo o se invece teniamo solamente la corrente

            //Current Month Flag
            byte monthFlag = myStream.ReadUByte();
            List<MeterDiag> result = Flag(monthFlag, id);
            //Current Day Flag
            byte dayFlag = myStream.ReadUByte();
            result.AddRange(Flag(dayFlag, id));
            //Current Flags
            byte currentFlag = myStream.ReadUByte();
            result.AddRange(Flag(currentFlag, id));
            return result.Distinct();
        }

        private static List<MeterDiag> Flag(byte diag, string idtlt)
        {
            try
            {
                LoggerManager.Debug($"ID {idtlt} - Add Meter Diagnostic Data : {Convert.ToString(diag, 2).PadLeft(16, '0')}");
                return StringBitHelper.BitmappedFlagsToList(diag, Greiner_Lora_MeterDiag);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {idtlt} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return new List<MeterDiag>();
        }

        private static readonly MeterDiag?[] Greiner_Lora_MeterDiag = new MeterDiag?[]
        {
            //null,                 //0: ???
            //null,                 //1: ???
            //null,                 //2: ???
            //null,                 //3: ???
            //null,                 //4: ???
            //null,                 //5: ???
            //null,                 //6: ???
            //null,                 //7: ???
            //null,                 //8: ???
            //null                  //9: ???
        };

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            //Quando il Measure storage sarà un oggetto fuori dalla gerarchia DataManager andrà invocato per la costruzione delle misure e delle traces
        }
    }
}
