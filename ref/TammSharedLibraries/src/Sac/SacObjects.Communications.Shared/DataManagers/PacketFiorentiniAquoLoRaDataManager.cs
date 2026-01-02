using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketFiorentiniAquoLoRaDataManager : Packet_DataManager  // Clyde CS
    {
        public PacketFiorentiniAquoLoRaDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) { }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            //Converto in ora remote perchè il meter ha il timestamp in ora locale e dtPush serve solo per calcolare il clock displacmente
            DateTime dtPush = BaseTime.ConvertUTCToRemoteTime(((PushMessage)dataPack).UtcTimestamp);

            PacketStream mystream = new PacketStream(((PushMessage)dataPack).Payload);
            byte FrameType = mystream.ReadUByte();
            switch (FrameType)
            {
                case 0x01:
                    return ExtractGen1Packet(mystream, dtPush, sr);
                case 0x02:
                    return ExtractGen2Packet(mystream, dtPush, sr);
                case 0x03:
                    return ExtractGen3Packet(mystream, dtPush, sr);
                case 0x04:
                    return ExtractGen4Packet(mystream, dtPush, sr);
                case 0x07:
                    return ExtractGen7Packet(mystream, dtPush, sr);  // Spread factor Da SF12 a SF10
                case 0x08:
                    return ExtractGen8Packet(mystream, dtPush, sr);
                case 0x09:
                    return ExtractGen9Packet(mystream, dtPush, sr);
                default:
                    LoggerManager.Error($"ID {sr.IDTLT} - Frame {FrameType} not implemented yet");
                    return false;
            }
        }

        #region Estrazione dei pacchetti

        /// <summary>
        /// Estrazione Pacchetto con Frame Generation 1
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen1Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                ExtractCommonData(myStream, sr, dtPush, out MeterReading mr, out double TotValue, out DateTime? dtDevice);
                ExtractDiagnostic(myStream, sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione Pacchetti con Frame Generation 2
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen2Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                ExtractCommonData(myStream, sr, dtPush, out MeterReading mr, out double TotValue, out DateTime? dtDevice);
                ExtractDiagnostic(myStream, sr);
                ExtractType2And3CommonData(myStream, sr, dtDevice);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione Pacchetti con Frame Generation 3
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen3Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                ExtractCommonData(myStream, sr, dtPush, out MeterReading mr, out double TotValue, out DateTime? dtDevice);
                ExtractDiagnostic(myStream, sr);
                ExtractType2And3CommonData(myStream, sr, dtDevice);
                ExtractMeterTrace(myStream, sr, dtDevice);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione Pacchetti con Frame Generation 4
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen4Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            ExtractCommonData(myStream, sr, dtPush, out MeterReading mr, out double TotValue, out DateTime? dtDevice);
            return ExtractValveState(myStream, sr);
        }

        /// <summary>
        /// Estrazione Pacchetti con Frame Generation 7 (Spread Factor da 12 a 10)
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen7Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                DateTime? dtDevice = ExtractDateTime(myStream);
                LoggerManager.Debug($"ID {sr.IDTLT} - Push timestamp: {dtDevice}");
                sr.MeterInfo.ClockDisplacement = (dtDevice.Value - dtPush).TotalSeconds;
                ExtractDiagnostic(myStream, sr);

                // Midnight Totalizer
                MeterReading mr = CreateMR(myStream.ReadUInt32(), dtDevice.Value.Date, OutType.Tot_Vm_g);
                sr.Readings.Add(mr);
                StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                ExtractMeterTrace(myStream, sr, dtDevice);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione Pacchetti con Frame Generation 8  (Spread Factor da 12 a 10)
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen8Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                // Midnight Totalizer
                MeterReading mr = CreateMR(myStream.ReadUInt32(), dtPush.Date, OutType.Tot_Vm_g);
                sr.Readings.Add(mr);
                StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                ExtractMeterTrace(myStream, sr, dtPush.Date);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Estrazione dei pacchetti con Frame Generation 9  (Spread Factor da 12 a 10)
        /// </summary>
        /// <param name="myStream"></param>
        /// <param name="dtPush"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        private bool ExtractGen9Packet(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            bool extracted;
            try
            {
                // Midnight Totalizer
                MeterReading mr = CreateMR(myStream.ReadUInt32(), dtPush.Date, OutType.Tot_Vm_g);
                sr.Readings.Add(mr);
                StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                extracted = ExtractGen9MeterTrace(myStream, sr, dtPush.Date);  // 15bit
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Extract Measures error: {ex.Message}");
                return false;
            }
            return extracted;
        }

        #endregion

        #region Vlave State

        private bool ExtractValveState(PacketStream myStream, IStrategyResult sr)
        {
            try
            {
                //Lettura stato valvola
                byte ValveState = (byte)(myStream.ReadBytes(1)[0] & 0x0F);

                // ValveState = 0xAB  -> A: higher nibble contenente lo stato iniziale della valvola 
                //                    -> B: lower nibble contenente lo stato finale della valvola

                //C = Connect = valvola aperta
                //D = Disconnect = valvola chiusa

                //Stato                           Fisico      Logico
                //0x00: VALV_ERR_UNDEF            C           D
                //0x01: VALV_CLOSE                D           D
                //0x02: VALV_OPEN                 C           C
                //0x03: VALV_ERR_OPENING          D           C
                //0x04: VALV_ERR_CLOSING          C           D
                //0x05: VALV_ERR_OPENING_BLOCK    D           C
                //0x06: VALV_ERR_CLOSING_BLOCK    C           D
                //0x07: VALV_ERR_OPENED_BLOCK     C           D
                //0x08: VALV_ERR_CLOSED_BLOCK     D           C
                //0x09: VALV_ERR_REOPEN           C           D
                //0x0A: VALV_OPERATING            C           D

                if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                    sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();

                switch (ValveState)
                {
                    case 0x01:
                        sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;   //Fisico
                        sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Disconnected; //Logico
                        break;
                    case 0x02:
                        sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.CONNECTED;
                        sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Connected;
                        break;
                    case 0x00:
                    case 0x04:
                    case 0x06:
                    case 0x07:
                    case 0x09:
                    case 0x0A:
                        sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.CONNECTED;
                        sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Disconnected;
                        break;
                    case 0x03:
                    case 0x05:
                    case 0x08:
                        sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
                        sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Connected;
                        break;
                    default:
                        sr.CurrentDeviceConfiguration.ValveStatus = null;
                        break;
                }

                sr.Events = new List<MeterEvent>
                {
                    CreaEvento(ValveState)
                };
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error extracting 0x04 frame: {ex.Message}");
                return false;
            }
            return true;
        }

        #endregion

        #region Event

        private MeterEvent CreaEvento(byte ValveState)
        {
            EgId.EInfoBase EventInformation = GetEventDescription(ValveState);

            MeterEvent Me = new MeterEvent();
            Me.DataEvento = DateTime.Now;
            Me.Descrizione = EventInformation.description;
            Me.GlobalID = EventInformation.globalID; //Da decidere gli EGID
            Me.HexEvento = ValveState.ToString();
            Me.InizioFine = EventInformation.fase;
            Me.ExcludeFromCodeve = true;
            Me.SourceQueue = 0;
            Me.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(Me.DataEvento);
            return Me;
        }

        protected EgId.EInfoBase GetEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (Descriptions.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN VALVE STATUS]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        protected readonly static Dictionary<int, EgId.EInfoBase> Descriptions = new Dictionary<int, EgId.EInfoBase>()
        {
            [0x00] = new EgId.EInfo("VALV_ERR_UNDEF", EventStartEnd.NonDefinito, EgId.StatoValvolaSconosciuto),
            [0x01] = new EgId.EInfo("VALV_CLOSE", EventStartEnd.NonDefinito, EgId.ValvolaChiusa),
            [0x02] = new EgId.EInfo("VALV_OPEN", EventStartEnd.NonDefinito, EgId.ValveApertura),
            [0x03] = new EgId.EInfo("VALV_ERR_OPENING", EventStartEnd.NonDefinito, EgId.ErroreValvolaInApertura),
            [0x04] = new EgId.EInfo("VALV_ERR_CLOSING", EventStartEnd.NonDefinito, EgId.ErroreValvolaInChiusura),
            [0x05] = new EgId.EInfo("VALV_ERR_OPENING_BLOCK", EventStartEnd.NonDefinito, EgId.ValveBloccata),
            [0x06] = new EgId.EInfo("VALV_ERR_CLOSING_BLOCK", EventStartEnd.NonDefinito, EgId.ValveBloccata),
            [0x07] = new EgId.EInfo("VALV_ERR_OPENED_BLOCK", EventStartEnd.NonDefinito, EgId.ValveBloccata),
            [0x08] = new EgId.EInfo("VALV_ERR_CLOSED_BLOCK", EventStartEnd.NonDefinito, EgId.ValveBloccata),
            [0x09] = new EgId.EInfo("VALV_ERR_REOPEN", EventStartEnd.NonDefinito, EgId.ErroreValvolaInRiapertura),
            [0x0A] = new EgId.EInfo("VALV_OPERATING", EventStartEnd.NonDefinito, EgId.ValvolaInMovimento),

        };

        #endregion

        #region Metodi di supporto

        private MeterReading CreateMR(double TotValue, DateTime Date, OutType outType)
        {

            return new MeterReading
            {
                Value = TotValue / 1000.0,
                Timestamp = Date,
                PhysicalQuantity = outType,
                Check = ValidityCheck.Ok
            };
        }

        private void ExtractCommonData(PacketStream myStream, IStrategyResult sr, DateTime dtPush, out MeterReading mr, out double TotValue, out DateTime? dtDevice)
        {
            // Instant Totalizer
            TotValue = myStream.ReadUInt32();

            // Push DateTime
            dtDevice = MBusHelper.DecodeDateTimeTypeF(myStream.ReadBytes(4), 0);

            //BaseTime.ConvertUTCToRemoteTime(dtPush);
            sr.MeterInfo.ClockDisplacement = (dtDevice.Value - dtPush).TotalSeconds;

            // Se il clockDisplacement è > 5 giorni buttiamo il pacchetto
            //if (Math.Abs(sr.MeterInfo.ClockDisplacement.Value) > 432000) 
            //{
            //    LoggerManager.Debug($"ID {sr.IDTLT} - Clock Displacment value {sr.MeterInfo.ClockDisplacement}. Malformet Packet");
            //    mr = null;
            //    return;
            //}
            // Ho deciso di mantenere comunque le misure anche se il clock è molto sfasato per 

            LoggerManager.Debug($"ID {sr.IDTLT} - Push timestamp: {dtDevice}");
            mr = CreateMR(TotValue, dtDevice.Value, OutType.Tot_Vm);
            sr.Readings.Add(mr);
        }

        private DateTime? ExtractDateTime(PacketStream myStream)
        {
            return MBusHelper.DecodeDateTimeTypeF(myStream.ReadBytes(4), 0);
        }

        private void ExtractDiagnostic(PacketStream myStream, IStrategyResult sr)
        {
            //Diagnostics
            sr.DiagnosticInformation.AddRange(GetDiagnostics(myStream.ReadBytes(2), sr.IDTLT));
        }

        private void ExtractType2And3CommonData(PacketStream myStream, IStrategyResult sr, DateTime? dtDevice)
        {
            // Midnight index
            MeterReading mr = CreateMR(myStream.ReadUInt32(), dtDevice.Value.Date, OutType.Tot_Vm_g);
            sr.Readings.Add(mr);
            StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
            // Midnight backflow
            byte[] mbf = myStream.ReadBytes(3);
            mr = CreateMR(((mbf[2] << 16) + (mbf[1] << 8) + mbf[0]), dtDevice.Value.Date, OutType.Tot_Vmr_g);
            sr.Readings.Add(mr);
            StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
            // Flow Temp max
            //Il Timestamp di una grandezza prolungata è l'inizio del periodo [L'ho deciso io :-)]
            mr = CreateMR(BcdHelper.BCDtoINT(myStream.ReadUByte()), dtDevice.Value.Date, OutType.T_max_g);
            sr.Readings.Add(mr);
            LoggerManager.Warn($"ID {sr.IDTLT} - Flow Temp max {mr.Value}");

            // Flow Temp min
            //Il Timestamp di una grandezza prolungata è l'inizio del periodo [L'ho deciso io :-)]
            mr = CreateMR(BcdHelper.BCDtoINT(myStream.ReadUByte()), dtDevice.Value.Date, OutType.T_min_g);
            sr.Readings.Add(mr);
            LoggerManager.Warn($"ID {sr.IDTLT} - Flow Temp min {mr.Value}");

            // Batt Credit %  In base alla scambio di mail di Cosimo con Fiorentini 100% della 
            // batteria valgono 13 anni quindi 113880 ore (in realtà ci sono gli anni bisestili, sarebbe più 113958)
            sr.MeterInfo.BatteryDataLogger = (myStream.ReadUByte() * 113880) / 100;
            LoggerManager.Debug($"ID {sr.IDTLT} - Battery remain: {sr.MeterInfo.BatteryDataLogger}");
        }

        private void ExtractMeterTrace(PacketStream myStream, IStrategyResult sr, DateTime? dtDevice)
        {
            MeterTrace MT;
            DateTime mtDay = dtDevice.Value.Date;
            MT = new MeterTrace
            {
                ReferenceDate = mtDay.AddDays(-1),
                TraceReadingTime = DateTime.Now,
                SummerTime = false,
                Period = (byte)DataHelper.Period.Hour,
                PhysicalQuantity = OutType.Qm_1h,
                Check = new ValidityCheck[24],
                Values = new double[24]
            };

            for (int j = 23; j >= 0 && myStream.Position < myStream.Length; j--)
            {
                byte mS = myStream.ReadUByte();
                if (mS <= 0x7F)
                    WriteMeterTrace(mS, mtDay, MT, j, sr.CommunicationStartTime);
                else
                {
                    mS &= 0x0F;
                    byte lS = myStream.ReadUByte();
                    Int16 deltaValue = BitConverter.ToInt16(new byte[] { lS, mS }, 0);
                    WriteMeterTrace(deltaValue, dtDevice.Value, MT, j, sr.CommunicationStartTime);
                }
            }
            //Se ci sono meno campioni del previsto la trace viene comunque acquisita come discusso tra Clyde e Cosimo (19/11/2022)
            sr.Trace.Add(MT);
        }

        private bool ExtractGen9MeterTrace(PacketStream myStream, IStrategyResult sr, DateTime? dtDevice)
        {
            List<double> TraceValues = ReadGen9RemainByte(myStream);
            if (TraceValues.Count > 0)
            {
                MeterTrace MT;
                DateTime mtDay = dtDevice.Value.Date;
                MT = new MeterTrace
                {
                    ReferenceDate = mtDay.AddDays(-1),
                    TraceReadingTime = DateTime.Now,
                    SummerTime = false,
                    Period = (byte)DataHelper.Period.Hour,
                    PhysicalQuantity = OutType.Qm_1h,
                    Check = new ValidityCheck[24],
                    Values = new double[24]
                };
                for (int j = 23; j >= 0 && j < TraceValues.Count; j--)
                    WriteMeterTrace(TraceValues[j], mtDay, MT, j, sr.CommunicationStartTime);
                sr.Trace.Add(MT);
                return true;
            }
            return false;
        }

        private static List<double> ReadGen9RemainByte(PacketStream myStream)
        {
            byte[] Buffer = myStream.ReadAllRemainingBytes();
            if (Buffer.Length != 45)
                return new List<double>();
            List<double> TraceValues = new List<double>();
            try
            {
                int bitsToRead = 15;
                int currentIndex = 0;

                while (currentIndex < Buffer.Length * 8)
                {
                    int byteIndex = currentIndex / 8;
                    int bitOffset = currentIndex % 8;

                    // Quanti bit nel byte corrente
                    int bitsFromCurrentByte = Math.Min(8 - bitOffset, bitsToRead);

                    // Lettura dei bits nel byte corrente
                    int value = (Buffer[byteIndex] >> bitOffset) & ((1 << bitsFromCurrentByte) - 1);

                    // Se ci sono altri bits da leggere, prossimo byte
                    if (bitsFromCurrentByte < bitsToRead)
                    {
                        int bitsFromNextByte = bitsToRead - bitsFromCurrentByte;
                        int bitsReadFromNextByte = Math.Min(bitsFromNextByte, 8);

                        byteIndex++;
                        // leggo i bits rimasti nbel prossimo byte
                        value |= (Buffer[byteIndex] & ((1 << bitsReadFromNextByte) - 1)) << bitsFromCurrentByte;
                    }
                    TraceValues.Add(value);
                    // Prossimi 15 bits
                    currentIndex += bitsToRead;
                }
                return TraceValues;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error when extracting Trace Values {ex.Message}");
                return new List<double>();
            }

        }

        private void WriteMeterTrace(double value, DateTime dtDevice, MeterTrace MT, int j, DateTime communicationTimestamp)
        {
            MT.Values[j] = value / 1000.0;
            MT.Check[j] = ValidityCheck.Ok;
            StoreMeasure(dtDevice.Date.AddHours(-j), OutType.Qm_1h, value, ValidityCheck.Ok, 0, communicationTimestamp);
            //LoggerManager.Debug($" Trace of {dtDevice.Date.AddHours(-1 - j)} , with Outtype { OutType.Qm_1h}, and Value { (double)value/1000}, ValidityCheck.Ok");
        }

        private static List<MeterDiag> GetDiagnostics(byte[] diag, string idtlt)
        {
            try
            {
                UInt16 sWord = BitConverter.ToUInt16(diag, 0);
                LoggerManager.Debug($"ID {idtlt} - Add Meter Diagnostic Data : {Convert.ToString(sWord, 2).PadLeft(16, '0')}");
                return StringBitHelper.BitmappedFlagsToList(sWord, Fiorentini_AQUO_Lora_MeterDiag);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {idtlt} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return new List<MeterDiag>();
        }

        private static readonly MeterDiag?[] Fiorentini_AQUO_Lora_MeterDiag = new MeterDiag?[]
        {
            MeterDiag.Perdita_rilevata,                 //0: Leakage
            MeterDiag.Burst,                            //1: Burst
            MeterDiag.HighConsumption,                  //2: Overflow
            MeterDiag.Flusso_inverso,                   //3: Flusso Inverso
            MeterDiag.Tampering,                        //4: Tamper error, 
            MeterDiag.Reverse_Installation,             //5: reverse installation 
            MeterDiag.Low_battery,                      //6: low battery, 
            MeterDiag.Errore_Scheda,                    //7: Measure board error
            MeterDiag.Temperatura_fuori_range,          //8: Water Temp Below 0.5 degre
            MeterDiag.No_Water,                         //9: No water
            null,                                       //10: Not trasmitted
            MeterDiag.Night_Consumption_Active,         //11: Night Cons Active
            MeterDiag.Night_Consumption_Alarm,          //12: Night Cons Alarm
        };

        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}


