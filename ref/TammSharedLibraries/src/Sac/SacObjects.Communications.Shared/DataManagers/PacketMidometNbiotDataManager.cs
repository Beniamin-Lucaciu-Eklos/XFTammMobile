using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketMidometNbiotDataManager : Packet_DataManager  // Clyde CS
    {
        public PacketMidometNbiotDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) { }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            try
            {
                DateTime pushDateTime = ((PushMessage)dataPack).UtcTimestamp;
                PacketStream mystream = new PacketStream(((PushMessage)dataPack).Payload, PacketStream.Endianness.BigEndian);
                ExtractHeader(mystream, pushDateTime, sr);
                ExtractSubHeader(mystream, sr);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Data error: {ex.Message}", ex);
                return false;
            }
        }

        private void ExtractHeader(PacketStream mystream, DateTime pushDateTimeUtc, IStrategyResult sr)
        {
            //Seriale MiDo
            UInt32 midoSN = mystream.ReadUInt32();
            LoggerManager.Debug($"ID {sr.IDTLT} - Seriale Mido: {midoSN}");

            //Matricola contatore
            UInt32 matContatore = mystream.ReadUInt32();
            LoggerManager.Debug($"ID {sr.IDTLT} - Matricola Contatore: {matContatore}");

            //Versione Protocollo 
            int verProt = mystream.ReadUByte();
            LoggerManager.Debug($"ID {sr.IDTLT} - Protocollo: {verProt}");

            //V Batteria. In attesa di conversione da tensione a ore residui
            double Batteria = mystream.ReadUByte();
            sr.MeterInfo.BatteryDataLogger = (Batteria + 125) / 100.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Batteria: {Batteria}");

            DateTime UTCTimestamp = EpochLibrary.Unix.ToDateTime(mystream.ReadUInt32());
            sr.MeterInfo.ClockDisplacement = (UTCTimestamp - pushDateTimeUtc).TotalSeconds;
            LoggerManager.Debug($"ID {sr.IDTLT} - UTC Push timestamp: {UTCTimestamp}");

            //Channel bit error rate(0..7)  
            int Channel = mystream.ReadUByte();
            //sr.DiagnosticInformation.AddRange(ExtractDiagnostic(Channel, sr.IDTLT));
            LoggerManager.Debug($"ID {sr.IDTLT} - Channel bit Error: {Channel}");

            //Segnale RSSI dBm
            sr.MeterInfo.RadioSignal1 = mystream.ReadSByte();
            LoggerManager.Debug($"ID {sr.IDTLT} - RSSI Signal: {sr.MeterInfo.RadioSignal1}");
        }

        private void ExtractSubHeader(PacketStream mystream, IStrategyResult sr)
        {
            //Data 0
            DateTime dt_Data_0 = EpochLibrary.Unix.ToDateTime(mystream.ReadUInt32());
            DateTime UtcToRemote_0 = BaseTime.ConvertUTCToRemoteTime(dt_Data_0);
            LoggerManager.Debug($"ID {sr.IDTLT} - Data 0: {UtcToRemote_0}");

            //Frequenza min
            int freq = mystream.ReadUInt16();

            //numero ingresso: sarà sempre 1
            int ning = mystream.ReadUByte();

            //stato disp alla data 0
            byte stato_Dtaa0 = mystream.ReadUByte();
            List<MeterDiag> DiagData0 = ExtractDiagnostic(stato_Dtaa0, sr.IDTLT, Midomed_Nbiot_Meter_Status);
            sr.DiagnosticInformation.AddRange(DiagData0);

            //Numero Letture
            int numLett = mystream.ReadUByte();

            //Conteggio (usando l'ingresso 1 sarà sempre avanti) 
            int Conteggio = mystream.ReadUByte();

            //Unità. per ora gestiamo solo il val=2 --> m3
            int Unità = mystream.ReadUByte();

            //Coef di moltiplica
            double coef = mystream.ReadFloat();

            //Impulsi alla Data 0
            double impulsi_Data0 = mystream.ReadUInt32();
            sr.Readings.Add(CreateReading(UtcToRemote_0, impulsi_Data0, coef, ValidityCheck.Ok, OutType.Tot_Vm));

            //Portata alla Data 0 
            double Portata_Data0 = mystream.ReadUInt16();
            sr.Readings.Add(CreateReading(UtcToRemote_0, Portata_Data0, coef, (DiagData0.Contains(MeterDiag.Portata_Media_Non_Valida) ? ValidityCheck.Invalid : ValidityCheck.Ok), OutType.Qm));

            //Portata Max istantanea. In attesa di risposta alla mail di Giorgio da Midomet
            _ = mystream.ReadFloat();

            //Portata Min istantanea. In attesa di risposta alla mail di Giorgio da Midomet
            _ = mystream.ReadFloat();

            //stato Ing/ Allarmi alla data 0
            _ = mystream.ReadUByte();
            //sr.DiagnosticInformation.AddRange(ExtractDiagnostic(ingAllState, sr.IDTLT));

            ExtractBody(mystream, numLett, freq, impulsi_Data0, UtcToRemote_0, coef, sr);
        }

        private void ExtractBody(PacketStream mystream, int numLet, int freq, double valueData0, DateTime data0, double coef, IStrategyResult sr)
        {
            //Trasformazione letture in totalizzatori
            for (int i = 0; i < numLet; i++)
            {
                // byte di validita lettura 
                byte valLett = mystream.ReadUByte();
                LoggerManager.Debug($"ID {sr.IDTLT} - Validity Byte: {valLett}");
                List<MeterDiag> deltaMDiag = ExtractDiagnostic(valLett, sr.IDTLT, Midomed_Nbiot_Meter_Status);
                sr.DiagnosticInformation.AddRange(deltaMDiag);
                double Val = mystream.ReadUInt16();
                LoggerManager.Debug($"ID {sr.IDTLT} - Delta Value: {Val}");
                // + un byte per la diag Stao/Ing
                _ = mystream.ReadUByte();
                valueData0 += Val;
                sr.Readings.Add(CreateReading(data0.AddMinutes(freq + i), valueData0, coef, (deltaMDiag.Contains(MeterDiag.Lettura_Invalida) ? ValidityCheck.Invalid : ValidityCheck.Ok), OutType.Tot_Vm));
            }
        }

        private MeterReading CreateReading(DateTime Timestamp, double Value, double coef, ValidityCheck isValid, OutType outype)
        {
            MeterReading mr = new MeterReading
            {
                Value = Value * coef,
                Timestamp = Timestamp,
                Check = isValid,
                PhysicalQuantity = outype,
            };
            return mr;
        }

        private List<MeterDiag> ExtractDiagnostic(byte diag, string idtlt, MeterDiag?[] meterDiag)
        {
            try
            {
                ushort sWord = diag;
                LoggerManager.Debug($"ID {idtlt} - Add Meter Diagnostic Data : {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
                return StringBitHelper.BitmappedFlagsToList(sWord, meterDiag);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {idtlt} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return new List<MeterDiag>();
        }

        private static readonly MeterDiag?[] Midomed_Nbiot_Meter_Status = new MeterDiag?[]
        {
            MeterDiag.Allarme_generico,                 //0 Allarme Stato ???
            MeterDiag.Perdita_rilevata,                 //1 Allarme_Leakage  ???
            null,                                       //2 Allarme_Soglia  ???
            MeterDiag.Portata_Max_Min_Non_Valide,       //3 Portate_max_minime_non_valide
            MeterDiag.Portata_Media_Non_Valida,         //4 Portate_non_Valide ???
            MeterDiag.Lettura_Invalida,                 //5 Lettura_non_Valida 
            MeterDiag.Low_battery,                      //6 Batteria_Bassa
            MeterDiag.Allarme_generico,                 //7 Reset_Anomalia_Interna
        };


        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            throw new NotImplementedException();
        }
    }
}

