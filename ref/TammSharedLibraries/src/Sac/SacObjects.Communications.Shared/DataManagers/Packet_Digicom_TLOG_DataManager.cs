using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Packet_Digicom_TLOG_DataManager : Packet_DataManager
    {
        public Packet_Digicom_TLOG_DataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG) : base(Zona, DSTenabled, OFG) { }

        /// <summary>
        /// Estrazione lettura (solo per elettrico e rumore)
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <param name="UTCofRX">timestamp di ricezione del pacchetto</param>
        /// <returns>---</returns>
        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            List<MeterReading> lstmr= new List<MeterReading>();
            if (buffer.Length < 10)   // questo controllo ce l'ho trovato ma a che serve?
                return lstmr;
            try
            {               
                if ((buffer[9] == 0x02) && (buffer[10]==0x7A))  //Elettrico, estraggo misura. 
                {
                    MeterReading mr = new MeterReading();

                    // Ricavo la data dalla trama, forse sarebbe meglio usare la data della Push
                    Int32? packet_hextimestamp = MBusHelper.DecodeInt32Bin(buffer, 18, 4);
                    if (!packet_hextimestamp.HasValue)
                        return lstmr;
                    mr.Timestamp = BaseTime.ConvertUTCToRemoteTime(UTCofRX);

                    //Ricavo il numero di impulsi (1 impulso = 1 Wh , EP in Wh, quindi non faccio conversioni). 
                    mr.Value = MBusHelper.DecodeInt32Bin(buffer, 28, 4);
                    mr.PhysicalQuantity = OutType.Tot_EP;

                    //Ricavo diagnostica per validazione lettura (buffer[26] = AllarmeTaglioFilo, se 1 invalido la misura)        
                    mr.Check = (buffer[26] == 0 && mr.Value.HasValue) ? ValidityCheck.Ok : ValidityCheck.Invalid;
                    lstmr.Add(mr);
                }             
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error parsing push: {0}", ex.Message);
            }
            return lstmr;
        }

        /// <summary>
        /// Estrazione Trace (solo per rumore) Il Payload della push contiene solo le 24 misure e nient'altro
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractTrace(PushMessage dataMessage, IStrategyResult sr)
        {
            try
            {
                byte[] buffer = dataMessage.Payload;
                if (buffer.Length == 24)  // Sensore rumore.  La lunghezza della trama si suppone fissa
                {
                    // Il contenuto della trama é relativo al giorno precedente a quando acquisito (dalle 00 alle 23)
                    // (è rinfrescato solo alla fine della giornata).
                    // La misura sono i minuti, all'interno dell'ora, nei quali si è superata la soglia di rumore (se c'è sempre rumore il contenuto = 60)

                    DateTime UTCofRX = dataMessage.UtcTimestamp;
                    DateTime DateOfYesterday = BaseTime.ConvertUTCToRemoteTime(UTCofRX).Date.AddDays(-1);

                    MeterTrace MT = new MeterTrace();
                    MT.ReferenceDate = DateOfYesterday;
                    MT.TraceReadingTime = DateTime.Now;
                    MT.SummerTime = DateOfYesterday.IsDaylightSavingTime();
                    MT.Period = (byte)DataHelper.Period.Hour;
                    MT.PhysicalQuantity = OutType.Threshold_h;
                    //MT.Fascia = new byte[24];
                    MT.Check = new ValidityCheck[24];

                    MT.Values = new double[24];
                    for (int i = 0; i < 24; i++)
                    {
                        byte val = buffer[i];
                        if (val <= 60)
                        {
                            MT.Values[i] = (double)val;
                            MT.Check[i] = ValidityCheck.Ok;
                        }
                        else
                        {
                            MT.Values[i] = 0;
                            MT.Check[i] = ValidityCheck.Null;
                        }
                    }

                    sr.Readings.Add(new MeterReading()
                    {
                        Value = MT.Values.Sum(),
                        PhysicalQuantity = OutType.Tot_Threshold_g,
                        Check = MT.Check.Contains(ValidityCheck.Null) ? ValidityCheck.Invalid : ValidityCheck.Ok,
                        Timestamp = MT.ReferenceDate.Date.AddDays(1).Add(BaseTime.OFG) //verificare se va usato ofgc come orario
                    });

                    //MT.TotalizerValue = MT.Values.Sum();
                    //MT.TotalizerCheck = MT.Check.Contains(ValidityCheck.Null) ? ValidityCheck.Invalid : ValidityCheck.Ok;
                    //MT.TotalizerTariffId=

                    sr.Trace.Add(MT);
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error parsing push: {0}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Il misuratore di pressione (pressostato) ha solo una lista di eventi (max 10) che possono avere valore 0 o 1, 
        /// quindi li mettiamo nella strategy result solo come eventi pressione alta/bassa
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractEvents(PushMessage dataMessage, IStrategyResult sr)
        {
            try
            {
                byte[] buffer = dataMessage.Payload;
                if ((buffer[10] == 0x7A) && (buffer[9] == 0x18))  //0x18=pressione. Quello di rumore ha buffer[10]==0x7D
                {
                    //Ipotesi sfasamento costante secondo documento [TLOG-P Elettrici e Pressostati.pdf] e mail scambiate da Gabriele
                    int? device_time = MBusHelper.DecodeInt32Bin(buffer, 18, 4);
                    if (!device_time.HasValue)
                        return false;
                    DateTime riferimento_orario = EpochLibrary.Unix.ToDateTime(device_time.Value);
                    TimeSpan sfasamento = dataMessage.UtcTimestamp - riferimento_orario;

                    // Gli eventi sono composti da 5 byte: primi 4 ora dell'evento, ed 1 byte il tipo di evento (0 = pressione bassa, 1 = pressione alta)
                    List<eventi> ListEventi= CreaListaEventi(buffer);

                    foreach (eventi ev in ListEventi)
                    {
                        if (ev.Data.HasValue)
                        {
                            DateTime dtEvento = EpochLibrary.Unix.ToDateTime(ev.Data.Value);
                            dtEvento += sfasamento;
                            dtEvento = BaseTime.ConvertUTCToRemoteTime(dtEvento);

                            MeterEvent me = new MeterEvent()
                            {
                                ProgressivoEvento = (uint)ev.Data,
                                DataEvento = dtEvento,
                                Descrizione = "Pressione idrante sotto soglia",
                                HexEvento = ev.Informazione.ToString("X2"),  // valore=0 Pressione bassa (inizio evento), valore=1 pressione alta
                                InizioFine = (ev.Informazione == 0) ? EventStartEnd.Inizio : EventStartEnd.Fine,
                                GlobalID = EgId.SuperamentoSogliaPressioneValleBassa
                            };
                            sr.Events.Add(me);
                            LoggerManager.Debug("Id {0} - Added {1} event for {2}", sr.IDTLT, me.Descrizione, me.DataEvento);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Error parsing events of push: {1}", sr.IDTLT, ex.Message);
                return false;
            }
        }

        public class eventi
        {
            public uint? Data { get; set; }
            public byte Informazione { get; set; }
        }

        public List<eventi> CreaListaEventi(byte[] trama)
        {  //2544 E310 0800 0009 0118 7A0C 0000  000F 0454 50E2 30F6 5600 0143 0050     50E22723 01 50E22720 00
            List<eventi> ListEventi = new List<eventi>();
            int i = 28;
            while ((i + 5) <= trama.Length)
            {
                eventi evento = new eventi();
                evento.Data = (uint?) MBusHelper.DecodeInt32Bin(trama, i, 4);               
                i += 4;
                evento.Informazione = trama[i];
                i++;
                ListEventi.Add(evento);
            }
            return ListEventi;
        }

        /// <summary>
        /// Per Elettrico e Pressione il buffer[26] è l'allarme taglio filo, quello di rumore non ce l'ha
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>False se errore</returns>
        public override bool ExtractDiag(PushMessage dataMessage, IStrategyResult sr)
        {
            try
            {
                byte[] buffer = dataMessage.Payload;
                // Bisogna farlo solo per elettrico e pressione, il sensore di rumore ha buffer[10] == 0x7D
                if (((buffer[9] == 0x18) || (buffer[9] == 0x02)) && (buffer[10] == 0x7A))
                {
                    if ((buffer[26] == 0x01) && (!sr.DiagnosticInformation.Contains(MeterDiag.No_connessione_convertitore)))
                        sr.DiagnosticInformation.Add(MeterDiag.No_connessione_convertitore);
                } 
                return true;             
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Error parsing push: {1}", sr.IDTLT, ex.Message);
                return false;
            }
        }      
    }
}
