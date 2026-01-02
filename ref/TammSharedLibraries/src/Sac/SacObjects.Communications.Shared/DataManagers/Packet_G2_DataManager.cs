using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataHelper;

namespace SACObjects.Communications.DataManagers
{
    public class Packet_G2_DataManager : Packet_DataManager
    {
        public Packet_G2_DataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG) : base(Zona, DSTenabled, OFG)
        {
            BaseTime = new TimeZoneHelper(OFG, Zona, DSTenabled); //Va reinizializzata perchè la base ha il device in UTC
            SetStandardDataRetention(Idtlt);
        }

        /// <summary>
        /// Ora di spedizione della push estratta dalla trama 0x70, siccome viene usata più volte la appoggio qui per comodità
        /// </summary>
        DateTime DeviceOfTX;  //UTC+1 (in Italia) senza DST

        #region Comandi
        public bool ExtractCommandResponse(IStrategyResult sr, CommandResponseMessage dataMessage)
        {
            try
            {
                MeterCommandResult mcr = new MeterCommandResult();
                mcr.Ticket = dataMessage.Tkt;
                mcr.FC = dataMessage.FC;
                mcr.LastCMDD = dataMessage.LastOfTkt;
                mcr.DataExe = BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp);
                // se la conversione ha avuto esito negativo, inserisco una data più "plausibile", i.e. quella attuale
                if (mcr.DataExe == DateTime.MinValue)
                    mcr.DataExe = BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

                mcr.Esito = dataMessage.ResponseStatus;
                if (dataMessage.ResponseStatus != StatoComando.Ok)
                    mcr.FailureRson = (dataMessage.Payload?.Length > 0) ? Encoding.ASCII.GetString(dataMessage.Payload) : "Unknown error";
                sr.CommandResults.Add(mcr);
                LoggerManager.Info($"Received command response: IDTLT {dataMessage.IDTLT} - TKT {dataMessage.Tkt} - Result {dataMessage.ResponseStatus}");
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex.Message);
                return false;
            }
        }
        #endregion

        #region Meterinfo

        /// <summary>
        /// Estrazione dell'ora di trasmissione e dello scostamente da recuperare
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public override bool ExtractMeterInfo(PushMessage dataMessage, IStrategyResult sr)
        {
            ///////////////////////////////////////////////////////////////////////////////////////
            //   Il meter non gestisce l'ora legale (mail 26/03/2021 Ing. Trani di G2)
            ///////////////////////////////////////////////////////////////////////////////////////

            //L'ora di trasmissione sembra essere preesente solo sulla trama 0x70
            try
            {
                if (dataMessage.Payload[0] == 0x70)
                {
                    //b0 b1    b2 b3 b4 b5      b6 ...

                    byte[] bTime = new byte[] { dataMessage.Payload[2], dataMessage.Payload[3], dataMessage.Payload[4], dataMessage.Payload[5] };
                    uint Time = BitConverter.ToUInt32(bTime, 0);

                    uint year = Time >> 20;
                    uint month = (Time & 0xF0000) >> 16;
                    uint day = (Time & 0xF800) >> 11;
                    uint hour = (Time & 0x7C0) >> 6;
                    uint minut = (Time & 0x3F);
                    DeviceOfTX = new DateTime((int)year, (int)month, (int)day, (int)hour, (int)minut, 0);

                    //Test DeviceOfTX = new DateTime((int)year, 7, 15, (int)hour, (int)minut, 0);

                    DateTime UtcDeviceOfTX = BaseTime.ConvertDeviceToUTC(DeviceOfTX);
                    //Per calcolare il clock displacement occorre considerare che:
                    // DeviceOfTX è senza ora legale quindi UTC + 1 (in talia)
                    // dataMessage.UtcTimestamp è UTC
                    // Displacement corretto (ora meter - ora vera)
                    sr.MeterInfo.ClockDisplacement = (TimeSpan.FromTicks(UtcDeviceOfTX.Ticks) - TimeSpan.FromTicks(dataMessage.UtcTimestamp.Ticks)).TotalSeconds;
                }

                //Nota: Siccome nella specifica della nostra interfaccia è specificato il formato (EN13757-3:2011 §5.11)
                //mi aspetto che sia così e quindi faccio l'estrazione di conseguenza. Se il dato è raccolto dal nostro MQTTService
                //occorre che lì sia convertito in questo formato
                if (dataMessage.Info169 != null)
                    sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertRSSI(dataMessage.Info169.RSSI);    //In dbm come da 5.11 di EN13757-3:2011 (a parte i valori estremi)

                sr.MeterInfo.RxPackets = 1;
                sr.MeterInfo.TxPackets = 0;
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex.Message);
                return false;
            }
        }

        #endregion

        #region Readings

        /// <summary>
        /// Estrazione totalizzatore
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <param name="UTCofRX">timestamp di ricezione del pacchetto da parte del server, è quindi l'ora di raccolta della push</param>
        /// <returns>---</returns>
        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            //Nel caso di trama con storico (0x70) è il totalizzatore alle 12:00 o alle 00:00
            //(dipende da quando è stata ricevuta la trama)
            //Nel caso di trama 0x50 non è presente (sembra) il timestamp quindi prendiamo quello di 
            //ricezione della push commettendo un errore da valutare

            switch (buffer[0])
            {
                case 0x70:
                    return ExtractReadingFrom70(buffer, DeviceOfTX);
                case 0x50:
                    return ExtractReadingFrom50(buffer, UTCofRX);
                default:
                    LoggerManager.Warn($"Frame 0x{buffer[0]:X2} doesn't contain readings");
                    return null;
            }
        }

        private void ReadingFrom70(byte[] payload, DateTime DeviceOfTX, out double Valore, out DateTime Timestamp, out OutType Ot)
        {
            //Il totalizzatore è su 4 byte in Little Endian
            //Es tratto dal manuale: 7F 05 00 00  -> 00 00 05 7F -> 1407 litri
            //Payload = b0 b1 b2 b3 b4 b5    b6 b7 b8 b9   b10 b11 ..


            byte[] Reading = new byte[] { payload[6], payload[7], payload[8], payload[9] };
            Valore = BitConverter.ToUInt32(Reading, 0);

            //Se è stata spedita tra le 00:00 e le 11:59:59 sono i consumi del giorno prima tra le 12:00 e le 23:59:58
            //Se è stata spedita tra le 12:00 e le 23:59:59 sono i consumi del giorno attuale tra le 00:00 e le 11:59:59

            TraceType Type = CheckType(DeviceOfTX);
            DateTime DeviceDate = DeviceOfTX.Date;
            if (Type == TraceType.Pomeriggio)
            {
                DeviceDate = DeviceDate.AddDays(-1);
                DeviceDate = DeviceDate.AddHours(12);
            }

            Timestamp = BaseTime.ConvertUTCToRemoteTime(BaseTime.ConvertDeviceToUTC(DeviceDate));
            Ot = (Type == TraceType.Pomeriggio) ? OutType.Tot_Vm : OutType.Tot_Vm_g; //Volume giornaliero se alle 00:00 altrimenti istantaneo misurato
        }


        private List<MeterReading> ExtractReadingFrom70(byte[] payload, DateTime DeviceOfTX)
        {
            ReadingFrom70(payload, DeviceOfTX, out double Valore, out DateTime Timestamp, out OutType Ot);
            //Valore converto da litri a m3 
            return CreateMeterReading(ValidityCheck.Ok, Ot, Timestamp, Valore);
        }

        private MeasureDescriptor ExtractMeasureDescript(byte[] payload, DateTime DeviceOfTX)
        {
            ReadingFrom70(payload, DeviceOfTX, out double Valore, out DateTime Timestamp, out OutType Ot);
            //Valore in litri
            return CreateMeasureDescriptor(ValidityCheck.Ok, Ot, Timestamp, Valore, 0, null);
        }

        private List<MeterReading> CreateMeterReading(ValidityCheck Check, OutType Ot, DateTime Timestamp, double Valore)
        {
            MeterReading mr = new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = Ot, Timestamp = Timestamp, Value = Valore / 1000 };

            return new List<MeterReading>() { mr };
        }

        private MeasureDescriptor CreateMeasureDescriptor(ValidityCheck Check, OutType Ot, DateTime Timestamp, double Valore, int Fascia, DateTime? DateNow)
        {
            return new MeasureDescriptor() { Check = ValidityCheck.Ok, Timestamp_R = Timestamp, Grandezza = Ot, Valore = Valore, Fascia = Fascia, FirstTimeRead = DateNow ?? DateTime.MinValue };
        }



        private List<MeterReading> ExtractReadingFrom50(byte[] payload, DateTime UTCofRX)
        {
            //b0 b1    b2 b3 b4 b5    b6 ..
            MeterReading mr = new MeterReading();
            byte[] Reading = new byte[] { payload[2], payload[3], payload[4], payload[5] };
            //Converto da litri a m3 
            mr.Value = BitConverter.ToInt32(Reading, 0) / 1000.0;
            mr.Timestamp = BaseTime.ConvertUTCToRemoteTime(UTCofRX); //E' l'ora di ricezione della push da parte del Network Server
            mr.PhysicalQuantity = OutType.Tot_Vm; //Volume istantaneo misurato

            return new List<MeterReading>() { mr };
        }

        #endregion

        #region Trace

        /// <summary>
        /// Estrazione Trace 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractTrace(PushMessage dataMessage, IStrategyResult sr)
        {
            try
            {
                if (dataMessage.Payload[0] == 0x70)
                {
                    if (dataMessage.Payload.Length == 34 || dataMessage.Payload.Length == 32) //Se la trama è cifrata ci sono 2 byte in più in fondo (sono solo un riempitivo)
                    {

                        //Ricostruisco i totalizzatori e li inserisco nel DataRetains
                        //Per ricostruirli mi serve il primo 

                        MeasureDescriptor MD_Litri = ExtractMeasureDescript(dataMessage.Payload, DeviceOfTX);

                        //Estraggo i consumi e li converto in m3
                        using (G2Stream memory = new G2Stream(dataMessage.Payload, 10, dataMessage.Payload.Length - 10))
                        {
                            double Accumulatore = MD_Litri.Valore;
                            DateTime Reference = MD_Litri.Timestamp_R;
                            DateTime Ora = DateTime.Now;
                            for (int i = 0; i < 12; i++)
                            {
                                DataStore.Insert(CreateMeasureDescriptor(ValidityCheck.Ok, OutType.Tot_Vm_h, Reference, Accumulatore / 1000, 0, Ora));
                                Accumulatore += memory.ReadShort();
                                Reference = Reference.AddHours(1);
                            }
                        }

                        List<MeterTrace> Completed = DataStore.BuildTrace(OutType.Tot_Vm_h, OutType.Qm_1h, false);

                        //Inserisco nel MeasureContainer le informazioni necessarie per creare correttamente le traceMeasure
                        //Se in Completed mi aspetto anche la curva parziale del giorno attuale (GetTodayIncompleteTrace = true) non devo inserirla nello StoreMeasure
                        //Inserisco solo un campione, dovrebbe bastare
                        foreach (MeterTrace Mt in Completed)
                        {
                            TimeSpan period = GetSamplePeriod(Mt.PhysicalQuantity);
                            StoreMeasure(Mt.ReferenceDate.AddTicks(period.Ticks), Mt.PhysicalQuantity, 0, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                        }

                        sr.Trace.AddRange(Completed);

                        return true;
                    }
                    else
                    {
                        //Errore
                        LoggerManager.Error($"Error: Payload is {dataMessage.Payload.Length} bytes instead of 34");
                        return false;
                    }
                }
                else
                    return true; //Se non è la 0x70 non c'è la trace
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error parsing push: {0}", ex.Message);
                return false;
            }
        }

        #endregion

        #region Diagnostic

        /// <summary>
        /// Corrispondenza tra i bit della diagnostica ed i MeterDiag
        /// </summary>
        static readonly MeterDiag?[] DiagConverter = new MeterDiag?[] {
            MeterDiag.Allarme_generico,
            MeterDiag.Flusso_inverso,
            MeterDiag.Tampering,
            MeterDiag.Low_battery,
            null,
            null,
            null,
            MeterDiag.Perdita_rilevata,

            };

        /// <summary>
        ///Estrae la diagnostica dal byte di Stato (il secondo byte nella payload)
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractDiag(PushMessage dataMessage, IStrategyResult sr)
        {
            try
            {
                ulong diag = (ulong)dataMessage.Payload[1];
                List<MeterDiag> LMD = StringBitHelper.BitmappedFlagsToList<MeterDiag>(diag, DiagConverter);
                sr.DiagnosticInformation.AddRange(LMD);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Error parsing push: {1}", sr.IDTLT, ex.Message);
                return false;
            }
        }

        #endregion

        #region Utility

        enum TraceType
        {
            Mattina,
            Pomeriggio
        }

        private TraceType CheckType(DateTime dt)
        {
            if (dt.Hour < 12)
                return TraceType.Pomeriggio;
            else
                return TraceType.Mattina;
        }

        public class G2Stream : MemoryStream
        {
            /// <summary>
            /// Crea una istanza non scrivibile associata al <paramref name="source"/> specificato.
            /// </summary>
            /// <param name="source">Il byte array sourgente</param>
            /// <param name="index">La posizione iniziale nel byte array</param>
            /// <param name="count">Il numero di bytes leggibili</param>
            public G2Stream(byte[] source, int index, int count) : base(source, index, count, false) { }

            /// <summary>
            /// Legge un big-endian ushort
            /// </summary>
            /// <returns>Lo ushort letto</returns>
            public ushort ReadSwapShort() { return BitConverter.ToUInt16(ReadSwapBytes(sizeof(ushort)), 0); }


            /// <summary>
            /// Legge un little-endian ushort
            /// </summary>
            /// <returns>Lo ushort letto</returns>
            public ushort ReadShort() { return BitConverter.ToUInt16(ReadBytes(sizeof(ushort)), 0); }


            /// <summary>
            /// Legge un array di <paramref name="fieldSize"/> bytes ordinati in big-endian.
            /// </summary>
            /// <param name="fieldSize">La lunghezza (in bytes) del campo contenente la stringa</param>
            /// <returns>L'array letto e portato nell'endianess di sistema</returns>
            public byte[] ReadSwapBytes(int fieldSize)
            {
                byte[] Buf = ReadBytes(fieldSize);
                Array.Reverse(Buf);
                return Buf;
            }

            /// <summary>
            /// Legge un array di <paramref name="fieldSize"/> bytes.
            /// </summary>
            /// <param name="fieldSize">La lunghezza (in bytes) del campo contenente la stringa</param>
            /// <returns>L'array letto</returns>
            public byte[] ReadBytes(int fieldSize)
            {
                byte[] Buf = new byte[fieldSize];

                if (Read(Buf, 0, fieldSize) != fieldSize)
                    throw new EndOfStreamException();

                return Buf;
            }

        }

        #endregion

    }
}
