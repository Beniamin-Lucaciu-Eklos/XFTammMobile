using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using SharedDataStore.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTsPxxDataManagerTnv : DlmsUniTsDataManagerTnv
    {
        #region Profili

        static readonly DlmsProfileElement UNITSbilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None, DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None, DlmsDataType.LongUnsigned),            //Diagnostica corrente
                    new CapturedEntityDescriptor(OutType.None,             OutType.None, DlmsDataType.Unsigned),
                    new CapturedEntityDescriptor(OutType.PeriodoFatturaz,  OutType.None, DlmsDataType.Unsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Qbc_max_pf,       OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Qmax_time,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Diagnostica,      OutType.DFA,  DlmsDataType.LongUnsigned),            //Diagnostica di snapshot
                    new CapturedEntityDescriptor(OutType.None,             OutType.None, DlmsDataType.OctetString),
                });
        static readonly DlmsProfileElement UNITSday_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, -3), //Tot_Vbe_g finchè non capiamo come si differenza da Tot_Vme_g, non si usa (al suo posto Tot_Vme_g)
                });

        #endregion

        #region Costruttori

        //Costruttore standard con OFG = 6, Remote Zone = Italia, Device Zone = UTC
        public DlmsUniTsPxxDataManagerTnv() : base()
        {
            BaseTime.SetDeviceToUTC();
            //ActualDBases.Add(UNITSbilling_ProfileElement);
            ActualDBases.Add(UNITSday_ProfileElement);
            //L'ordine di inserimento indica il numero di SourceQueue riportato dall'evento
            ActualLogSources.Insert(DlmsObjectId.EventLog2, DlmsObjectId.MetrologicalEventCounter, LogSource.metrological);//Indice recuperato dalla CF17
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, DlmsObjectId.EventCounter, LogSource.standard);
        }

        //Costruttore standard con OFG e Remote Zone configurabili ma Device Zone = UTC
        public DlmsUniTsPxxDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone) : this()
        {
            BaseTime = new TimeZoneHelper(OFG, RemoteZone, TimeZoneHelper.Zone.UTC);
        }

        //Costruttore standard con OFG, Remote Zone e Device Zone configurabili
        public DlmsUniTsPxxDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, TimeZoneHelper.Zone DeviceZone) : this()
        {
            BaseTime = new TimeZoneHelper(OFG, RemoteZone, DeviceZone);
        }

        public List<MeasureDescriptor> EoBExtraction(string sIDTLT, DlmsReceivedData dlmsReceivedData)
        {
            List<MeasureDescriptor> lTmp = AutoEstrazione(UNITSbilling_ProfileElement, dlmsReceivedData);
            return lTmp;
        }

        #endregion

        #region Options

        protected override bool IsPgvSupported { get { return true; } }

        #endregion

        #region Estrazione custom

        public static class ValidationMask
        {
            private static readonly byte VMask = 0xFF;

            public static byte Mask
            {
                get { return VMask; }
            }

            static ValidationMask()
            {
                var appOptions = SacApplication.Current.Options;

                if (appOptions.HideFlowValidation)
                    VMask = 0xDF;                   //B05: Errore portata: rilevato overflow
                if (appOptions.HideClockValidation)
                    VMask &= 0xFE;                  //B00: Sincronizzazione orologio fallita
                if (appOptions.HideInternalErrorValidation)
                    VMask &= 0xF7;                  //B03: Algoritmo di misura in errore
                if (appOptions.HideGenericErrorValidation)
                    VMask &= 0xEF;                  //B04: Errore generico apparato
            }
        }

        //Molto simile alla EstraiDati si differenzia perchè la Estrai opera su una stringa mentre questa su di un Object che qualcuno ha già estratto
        //In questo modo ho diviso il processo di Estrazione dalla trama dal processo di memorizzazione nella strategy result
        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - No object to extract for {oID}/{attrIDforLog}");
                return false;
            }
            try
            {
                //In caso di necessità switchare ulteriormente per attributo
                switch (oID)
                {
                    case DlmsObjectId.CompactFrame01:
                    case DlmsObjectId.CompactFrame02:
                    case DlmsObjectId.CompactFrame03:
                    case DlmsObjectId.CompactFrame04:// Fiorentini Aquo NBioT
                    case DlmsObjectId.CompactFrame05:// Fiorentini Aquo NBioT
                    case DlmsObjectId.CompactFrame10:
                    case DlmsObjectId.CompactFrame11:
                    case DlmsObjectId.CompactFrame06:// Fiorentini Aquo NBioT
                    case DlmsObjectId.CompactFrame17:
                    case DlmsObjectId.CompactFrame18:
                    case DlmsObjectId.CompactFrame19:
                    case DlmsObjectId.CompactFrame20:
                    case DlmsObjectId.CompactFrame25:
                    case DlmsObjectId.CompactFrame47:
                    case DlmsObjectId.CompactFrame48:
                    case DlmsObjectId.CompactFrame49:
                    case DlmsObjectId.CompactFrame51:
                    case DlmsObjectId.CompactFrame61:
                    case DlmsObjectId.CompactFrame62:
                    case DlmsObjectId.CompactFrame63:
                    case DlmsObjectId.CompactFrame64:
                    case DlmsObjectId.CompactFrame65:
                    case DlmsObjectId.CompactFrame73:
                    case DlmsObjectId.CompactFrame74:
                    case DlmsObjectId.CompactFrame97:
                    case DlmsObjectId.CompactFrame100:
                    case DlmsObjectId.CompactFrame101:
                        return Store_CompactFrame(sr, oResult as byte[]);
                    default:
                        return base.StoreObject(sr, oID, attrIDforLog, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID} - Possible different implementation: {ex.Message}", ex);
            }
            return false;
        }

        /// <summary>
        /// Converte il valore  uint in m3. Potrebbe tener conto di conversioni da un sistema di misura ad un altro
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected double ConvertToM3(uint value)
        {
            return ConvertToM3((double)value);
        }

        /// <summary>
        /// Converte il valore double in m3. Potrebbe tener conto di conversioni da un sistema di misura ad un altro
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual double ConvertToM3(double value)
        {
            //Conversione da litri a m3
            return value / 1000.0;
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
            if (oVector.Length > 0)
            {
                List<string> windows = new List<string>(oVector.Length);
                for (int i = 0; i < oVector.Length; i++)
                {
                    DlmsValueAndType[] oVectorElementArray = (DlmsValueAndType[])oVector[i].value;
                    object eltDateTimeOn = oVectorElementArray[0].value;
                    object eltDataTimeOff = oVectorElementArray[1].value;

                    byte[] DateTimeOn = (byte[])eltDateTimeOn;
                    byte[] DateTimeOff = (byte[])eltDataTimeOff;

                    if (DateTimeOn.Length != 12 || DateTimeOff.Length != 12)
                        return false;

                    List<string> autoconnect_timestamp = AutoconnectDateTime(DateTimeOn);
                    int totals = AutoconnectDuration(DateTimeOn, DateTimeOff);
                    windows.Add($"F;{totals};{string.Join(";", autoconnect_timestamp)}");
                }
                string stringData = string.Join("-", windows);
                sr.CurrentDeviceConfiguration.AutoConnect = stringData;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got AUTOCONNECT: {stringData}");
            }
            else
                LoggerManager.Warn($"ID {sr.IDTLT} - Got no data for AUTOCONNECT");
            return true;
        }

        private int AutoconnectDuration(byte[] buf1, byte[] buf2)
        {
            TimeSpan ora_end = new TimeSpan(buf2[5], buf2[6], buf2[7]);
            TimeSpan ora_start = new TimeSpan(buf1[5], buf1[6], buf1[7]);
            return (ora_end != TimeSpan.Zero) ? (int)(ora_end - ora_start).TotalSeconds : 300;
        }
        private List<string> AutoconnectDateTime(byte[] buffer)
        {
            List<string> result = new List<string>(7);
            result.AddRange(AutoconnectDate(buffer));
            result.Add(buffer[5].ToString("00"));
            result.Add(buffer[6].ToString("00"));
            result.Add(buffer[7].ToString("00"));
            return result;
        }
        protected List<string> AutoconnectDate(byte[] buffer)
        {
            int year = buffer[0] * 256 + buffer[1];
            List<string> result = new List<string>(4)
            {
                (year == 0xFFFF) ? "AAAA" : year.ToString("0000"),
                (buffer[2] == 255) ? "MM" : buffer[2].ToString("00"),
                (buffer[3] == 255) ? "GG" : buffer[3].ToString("00"),
                (buffer[4] == 255) ? "W" : buffer[4].ToString()
            };
            return result;
        }

        protected bool Store_CompactFrame(IStrategyResult sr, byte[] buffer)
        {
            CompactFrames.DataPush compactFrame = ExtractCf(buffer);
            UpdateCompactFrameForCustomPushes(compactFrame);
            if (compactFrame is null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error decoding CompactFrame");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                return false;
            }
            LoggerManager.Info($"ID {sr.IDTLT} - CF{compactFrame.NumberOfCF}: {compactFrame}");

            return StoreCompactFrame(sr, compactFrame);
        }

        protected virtual bool StoreCompactFrame(IStrategyResult sr, CompactFrames.DataPush compactFrame)
        {
            // Store Compact Frame 51
            if (compactFrame.FrameCounter_OnLine.HasValue)
            {
                if (sr.CurrentDeviceConfiguration is WaterMeterConfiguration)
                    (sr.CurrentDeviceConfiguration as WaterMeterConfiguration).FCON = (int)compactFrame.FrameCounter_OnLine;
                else
                {
                    (sr.CurrentDeviceConfiguration as GasMeterConfiguration).FCON = (int)compactFrame.FrameCounter_OnLine;
                    // La CF51 non ha altri campi e quindi anticipo l'uscita così evito di importare dati non consistenti 
                    // come ad esempio lo stato della valvola o il numero di eventi che sono valori non nullabili in compactFrame 
                    if (compactFrame.NumberOfCF == 51)
                    {
                        sr.DiagnosticInformation.Add(MeterDiag.Orfano); //Ipotesi: se e solo se è arrivata una CF51 il misuratore è Orfano (non è propriamente verificata ma per i nostri casi dovrebbe andare bene)
                        return true;
                    }
                }
            }

            // Store Compact Frame 17
            sr.InternalInfo ??= new ExtraInfo();
            //Eventi metrologici presenti
            sr.InternalInfo.wNumberOfEventsInQueue = compactFrame.MetrologicalEventCounter;
            //Contatore degli snapshot
            sr.InternalInfo.wSnapshot = compactFrame.SnapshotCounter;
            //Orario per verifica sincronizzazione
            sr.InternalInfo.clockValue = new ClockValue() { Gmt = 0, IsLegal = false, When = compactFrame.UtcClock };
            //Recupero OFG: se il timestamp è compreso tra (X-1):50:00 e (X):50:00 l'OFG viene dichiarata essere X
            //sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = compactFrame.OFG;
            //Informazioni valvola

            bool someDataCollected = false;


            if (compactFrame.Valve != null && (sr.CurrentDeviceConfiguration.ValveStatus?.valveStatus.HasValue != true))
            {
                sr.CurrentDeviceConfiguration.ValveStatus = compactFrame.Valve;
            }

            //DiagnosticInformation

            if (compactFrame.DailyReading != null)
            {
                //Doppia opzione: non avendo una diagnostica instantanea selgo l'opzione che aggrega tutte le disponibili rispetto alla sola più recente
                //OPZIONE 1: OR di tutte le diagnostiche presenti
                sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.DailyReading.Where(t => t != null).Aggregate((UInt16)0, (a, b) => (UInt16)(a | b.DailyDiagnostic)), DiagConverter));
                //OPZIONE 2: solo ultima diagnostica (che non è quella corrente ma quella giornaliera)

                //sr.Diagnostica.AddRange(GetDiagnostic(compactFrame.DailyReading.Aggregate((a, b) => (a.EndOfGasDayTimestamp > b.EndOfGasDayTimestamp) ? a : b).DailyDiagnostic));

                //Letture
                // Il controllo serve per cambiare OutType nel caso dell'acqua
                if (sr.CurrentDeviceConfiguration is WaterMeterConfiguration)
                {
                    foreach (CompactFrames.DataPush.DailyProfile Day in compactFrame.DailyReading.Where(t => t != null))
                    {
                        if (Day.TotVbg.HasValue)
                            //someDataCollected |= UpdateMeasures(kpdr, Day.EndOfGasDayTimestamp, OutType.Tot_Vb_g, Day.TotVbg.Value / 1000.0, Day.DailyDiagnostic);  //Nelle letture occorre usare i m3, nella CF è in litri
                            someDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, OutType.Tot_Vm_g, ConvertToM3(Day.TotVbg.Value), Day.DailyDiagnostic, sr.CommunicationStartTime);  //Nelle letture occorre usare i m3, nella CF è in litri
                        if (Day.TotVag.HasValue)
                            //someDataCollected |= UpdateMeasures(kpdr, Day.EndOfGasDayTimestamp, OutType.Tot_Vme_g, Day.TotVag.Value / 1000.0, Day.DailyDiagnostic); //Nelle letture occorre usare i m3, nella CF è in litri
                            someDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, OutType.Tot_Vme_g, ConvertToM3(Day.TotVag.Value), Day.DailyDiagnostic, sr.CommunicationStartTime); //Nelle letture occorre usare i m3, nella CF è in litri
                    }
                }
                else
                {
                    foreach (CompactFrames.DataPush.DailyProfile Day in compactFrame.DailyReading.Where(t => t != null))
                    {
                        if (Day.TotVbg.HasValue)
                            //someDataCollected |= UpdateMeasures(kpdr, Day.EndOfGasDayTimestamp, OutType.Tot_Vb_g, Day.TotVbg.Value / 1000.0, Day.DailyDiagnostic);  //Nelle letture occorre usare i m3, nella CF è in litri
                            someDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, GetOutType(MeasureType.Daily), ConvertToM3(Day.TotVbg.Value), Day.DailyDiagnostic, sr.CommunicationStartTime);  //Nelle letture occorre usare i m3, nella CF è in litri
                        if (Day.TotVag.HasValue)
                            //someDataCollected |= UpdateMeasures(kpdr, Day.EndOfGasDayTimestamp, OutType.Tot_Vme_g, Day.TotVag.Value / 1000.0, Day.DailyDiagnostic); //Nelle letture occorre usare i m3, nella CF è in litri
                            someDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, GetOutType(MeasureType.DailyError), ConvertToM3(Day.TotVag.Value), Day.DailyDiagnostic, sr.CommunicationStartTime); //Nelle letture occorre usare i m3, nella CF è in litri
                    }
                }

                //sr.DiagnosticInformation.AddRange(GetDiagnostic(compactFrame.DailyReading.Aggregate((a, b) => (a.EndOfGasDayTimestamp > b.EndOfGasDayTimestamp) ? a : b).DailyDiagnostic));
                //sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList(); IMPORTANTE ma SUPERFLUA perchè fatta in ogni caso poche righe sotto
            }

            // Store Compact Frame 18
            if (sr.CurrentDeviceConfiguration is WaterMeterConfiguration)
            {
                if (compactFrame.TotVb.HasValue)
                {
                    StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), OutType.Tot_Vm, ConvertToM3(compactFrame.TotVb.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    someDataCollected = true;
                }
            }
            else
            {
                if (compactFrame.TotVb.HasValue)
                {
                    StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), GetOutType(MeasureType.Current), ConvertToM3(compactFrame.TotVb.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    someDataCollected = true;
                }
            }

            if (compactFrame.TotVme.HasValue)
            {
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), GetOutType(MeasureType.CurrentError), ConvertToM3(compactFrame.TotVme.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                someDataCollected = true;
            }
            // Store Compact Frame 19

            // Store Compact Frame 20 & 49

            someDataCollected |= StoreSnapshot(sr, compactFrame);

            //Store Compact frame 47
            if (compactFrame.DailyDiagnostic.HasValue)
                sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList<MeterDiag>((ulong)compactFrame.DailyDiagnostic, DiagConverter));

            //Store Compact frame 73 Diagnostic
            if (compactFrame.CurrentDiagnostic.HasValue)
                sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList<MeterDiag>((ulong)compactFrame.CurrentDiagnostic, DiagConverter));

            sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList();
            sr.InternalInfo.wNumberOfStandardEventsInQueue = compactFrame.EventCounter;



            // -------------------------------------
            // Store Compact Frame Spare Object
            if (compactFrame.SpareObj != null)
            {
                //gestione spareobject
                StoreSpareObject(compactFrame.SpareObj, sr);
            }

            //Store Compact frame 74
            //Correnti
            if (compactFrame.TotVm.HasValue)
            {
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), OutType.Tot_Vm, compactFrame.TotVm.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime); //Passare la diagnostica? Per annullare le misure? Quella giornaliera?
                someDataCollected = true;
            }
            if (compactFrame.TotVe.HasValue)
            {
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), OutType.Tot_Vme, compactFrame.TotVe.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime); //Passare la diagnostica? Per annullare le misure? Quella giornaliera?
                someDataCollected = true;
            }

            if (compactFrame.TotVmr.HasValue)
            {
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), OutType.Tot_Vmr, compactFrame.TotVmr.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime); //Passare la diagnostica? Per annullare le misure? Quella giornaliera?
                someDataCollected = true;
            }
            if (compactFrame.RSRP != null)
            {
                sr.MeterInfo.RadioSignal1 = ConvertRSRP_dbm((byte)compactFrame.RSRP);
            }

            //Giornalieri
            if (compactFrame.DailyReadingH2O != null)
            {
                foreach (CompactFrames.DataPush.DailyProfileH2O DailyP in compactFrame.DailyReadingH2O)
                {
                    if (DailyP.HourlyArchive == null)
                        continue;  //Caso della trama con il profilo tutto a zero
                    GotMeasure(DailyP.EndOfGasDayTimestamp, OutType.Tot_Vm_g, DailyP.TotVbg, DailyP.DailyDiagnostic, sr.CommunicationStartTime);
                    GotMeasure(DailyP.EndOfGasDayTimestamp, OutType.Tot_Vme_g, DailyP.TotVag, DailyP.DailyDiagnostic, sr.CommunicationStartTime);
                    GotMeasure(DailyP.EndOfGasDayTimestamp, OutType.Tot_Vmr_g, DailyP.TotVrg, DailyP.DailyDiagnostic, sr.CommunicationStartTime);
                    GotMeasure(DailyP.EndOfGasDayTimestamp, OutType.T_min_g, DailyP.Temp, DailyP.DailyDiagnostic, sr.CommunicationStartTime);  //To do refactoring per utilizzare i GetOutType per l'acqua
                    StoreMeasure(DailyP.FlowRateMaxTimestamp, OutType.Qm_max_g, DailyP.FlowRateMax, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(DailyP.FlowRateMinTimestamp, OutType.Qm_min_g, DailyP.FlowRateMin, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    //Versione semplice in attesa di sapere come viene gestito il cambio d'ora legale
                    DateTime tmp = DailyP.EndOfGasDayTimestamp.AddDays(-1).AddHours(1);
                    for (int i = 0; i < 24; i++)
                    {
                        DateTime slot = tmp + TimeSpan.FromHours(i);
                        StoreMeasure(slot, OutType.Qm_1h, DailyP.HourlyArchive[i], ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    }
                }
            }
            if (compactFrame.ConsumiOrari != null)
            {
                //Store Compact frame 97
                if (compactFrame is CompactFrames.DataPushCF97) //Rompe un poco lo schema che le info estratte sono comuni alla CF base
                {
                    StoreCF97(compactFrame, sr.CommunicationStartTime);
                }
                //End store Compact frame 97

                if (compactFrame is CompactFrames.PanasonicDataPushCF40 cF)
                {
                    DateTime tmp = cF.firstSampleClosureTime;
                    for (int i = 0; i < compactFrame.ConsumiOrari.Length; i++)
                    {
                        if (compactFrame.ConsumiOrari[i].HasValue)
                        {
                            DateTime slot = tmp + TimeSpan.FromHours(i + 1);
                            GotMeasure(slot, OutType.Qb_h, ConvertToM3(compactFrame.ConsumiOrari[i].Value), compactFrame.DiagnosticaOraria[i] ?? 0, sr.CommunicationStartTime);
                        }
                    }
                }
                if (compactFrame is CompactFrames.DataPushCf10)
                {
                    DateTime tmp = BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock).Date.AddDays(-1);
                    for (int i = 0; i < compactFrame.ConsumiOrari.Length; i++)
                    {
                        if (compactFrame.ConsumiOrari[i].HasValue)
                        {
                            DateTime slot = tmp + TimeSpan.FromHours(i + 1);
                            GotMeasure(slot, OutType.Qb_h, ConvertToM3(compactFrame.ConsumiOrari[i].Value), 0, sr.CommunicationStartTime);
                        }
                    }
                }
            }

            #region CF 100 e 101
            // CF 100 e 101 (Temperatura Istantanea)
            if (compactFrame.Temp.HasValue)
            {
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(compactFrame.UtcClock), OutType.T, compactFrame.Temp.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                someDataCollected = true;
            }

            if (compactFrame is CompactFrames.DataPushH2OCf100And101 cf)
            {
                StoreAndBuildHourlyConsumptionTraces(cf.UtcClock, cf.NumberOfCF, cf.HourlyArchiveH2O, sr);
            }

            #endregion

            //CF1
            if (compactFrame is CompactFrames.DataPushCF01 Frame)
            {
                if (Frame.Events.Count > 0)
                {
                    someDataCollected = true;
                    List<MeterEvent> lme = new List<MeterEvent>();
                    foreach (var item in Frame.Events.GroupBy(t => t.Source))
                    {
                        foreach (var eve in item)
                        {
                            UniTsGdmEventLog tmp = new UniTsGdmEventLog
                            {
                                Counter = eve.EventNumber,
                                DateTime = BaseTime.ConvertUTCToRemoteTime(eve.EventTimestamp),
                                Diagnostic = eve.Diagnostic,
                                IdEvent = eve.EventCode,
                                TotVb = eve.TotVb,
                                User = $"{eve.TotVb / 10.0}/{eve.TotVa / 10.0};P: {eve.Pressure / 1000.0}, T: {eve.Temperature / 100.0}, D: {eve.Diagnostic:X4}"
                            };
                            //Nota: i valori non sono convertiti perchè sono stringhe visualizzate a portale
                            //Quindi: P = psi, Tot_vb = cubi feet, T = Kelvin (valutare se applicare lo scaler)

                            FillStrategyResultWithEvent(tmp, lme, item.Key);
                        }
                    }
                    sr.Events.AddRange(lme);

                }
                sr.InternalInfo.EventCounters = new uint?[1];
                sr.InternalInfo.EventCounters[0] = compactFrame.AlarmCounter; // Contatore allarmi letto dalla CF01 
            }
            //CF3
            if (compactFrame is CompactFrames.DataPushCF03)
            {
                sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.CurrentDiagnostic.Value, DiagConverter));
                sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList();
            }

            if (compactFrame is CompactFrames.DataPushCF73 cf73)
            {
                CompactFrames.DailyStatistics DailyStats = cf73.DailyStat;
                if (DailyStats != null)
                {
                    DateTime timestamp = DateTime.Now.Date.AddHours(BaseTime.OFG.Hours);
                    StoreMeasure(timestamp, OutType.P_avg_g, DailyStats.P_avg_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_std_g, DailyStats.P_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_max_g, DailyStats.P_max_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_min_g, DailyStats.P_min_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.T_avg_g, DailyStats.T_avg_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.T_std_g, DailyStats.T_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.T_max_g, DailyStats.T_max_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.T_min_g, DailyStats.T_min_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.P_max_g, DailyStats.P_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_max_g, DailyStats.P_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_max_g, DailyStats.P_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.P_max_g, DailyStats.P_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.Qbc_avg_g, ConvertToM3(DailyStats.Qbc_avg_g.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.Qbc_std_g, ConvertToM3(DailyStats.Qbc_std_g.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.Qbc_max_g, ConvertToM3(DailyStats.Qbc_max_g.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.Qbc_min_g, ConvertToM3(DailyStats.Qbc_min_g.Value), ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.GU_avg_g, DailyStats.GU_avg_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GU_std_g, DailyStats.GU_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GU_max_g, DailyStats.GU_max_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GU_min_g, DailyStats.GU_min_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.GD_avg_g, DailyStats.GD_avg_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GD_std_g, DailyStats.GD_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GD_max_g, DailyStats.GD_max_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.GD_min_g, DailyStats.GD_min_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.SS_avg_g, DailyStats.SS_avg_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.SS_std_g, DailyStats.SS_std_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.SS_max_g, DailyStats.SS_max_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    StoreMeasure(timestamp, OutType.SS_min_g, DailyStats.SS_min_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

                    StoreMeasure(timestamp, OutType.Umu_error_g, DailyStats.Umu_error_g.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                }
            }


            if (compactFrame is CompactFrames.DataPushFiorentiniAquoNbioTCf03040506 cf3456)
            {

                DateTime remoteTimestamp = BaseTime.ConvertUTCToRemoteTime(cf3456.UtcClock);
                DateTime BaseTraceDate = remoteTimestamp.Date.AddDays(-1);

                // Misure istantanee e totalizzatori
                StoreIfHasValue(remoteTimestamp, OutType.T, cf3456.Temp, sr);
                if (cf3456.NumberOfCF != 6)
                {
                    StoreIfHasValue(remoteTimestamp.Date, OutType.Tot_Vm_h, cf3456.TotVm_Prev, sr);
                    StoreIfHasValue(remoteTimestamp.Date, OutType.Tot_Vm_g, cf3456.TotVm_Prev, sr);
                }
                else
                {
                    // Aggiungo il totalizzatore del giorno precedente all'array DailyArchives
                    if (cf3456.DailyArchives is not null)
                    {
                        int oldLength = cf3456.DailyArchives.Length;
                        double?[] extended = new double?[oldLength + 1];

                        Array.Copy(cf3456.DailyArchives, extended, oldLength);
                        extended[oldLength] = cf3456.TotVm_Prev;

                        cf3456.DailyArchives = extended;
                    }
                }
                StoreIfHasValue(remoteTimestamp.Date, OutType.Tot_Vmr_g, cf3456.TotVmr_Prev, sr);
                StoreIfHasValue(remoteTimestamp.Date, OutType.T_max_g, cf3456.MaxTemp_Prev, sr);
                StoreIfHasValue(remoteTimestamp.Date, OutType.T_min_g, cf3456.MinTemp_Prev, sr);

                // Archivio orario
                if (cf3456.HourlyArchiveH2O is not null)
                {
                    BaseTraceDate = cf3456.NumberOfCF switch
                    {
                        4 => BaseTraceDate.AddDays(-1),
                        5 => BaseTraceDate.AddDays(-2),
                        _ => BaseTraceDate
                    };

                    StoreAndBuildHourlyConsumptionTraces(BaseTraceDate, cf3456.NumberOfCF, cf3456.HourlyArchiveH2O, sr);
                }

                // Archivio giornaliero
                if (cf3456.DailyArchives is not null)
                {
                    DateTime startDate = remoteTimestamp.Date.AddDays(-cf3456.DailyArchives.Length + 1);
                    StoreAndBuildHourlyConsumptionTraces(startDate, cf3456.NumberOfCF, cf3456.DailyArchives, sr);
                }

                // Stato batteria
                if (cf3456.BatteryRemain is not null)
                    sr.MeterInfo.BatteryDataLogger = cf3456.BatteryRemain.Value * 720;
            }

            if (compactFrame is CompactFrames.DataPushCf10 cf10) // Mettere Insieme alla CF11 Edmi
            {
                if (cf10.SignalQuality.HasValue)
                    sr.MeterInfo.RadioSignal1 = cf10.SignalQuality.Value;
                if (cf10.BatteryCapacity.HasValue)
                    sr.MeterInfo.BatteryDataLogger = cf10.BatteryCapacity * 720;  // In attesa della quantita di ore
                // OFG??
                if (cf10.EventArray.Count > 0)
                {
                    //Store degli eventi
                    StoreCustomEvent(cf10.EventArray, sr);
                }
            }

            if (compactFrame is CompactFrames.DataPushCf11 cf11)
            {
                if (cf11.SignalQuality.HasValue)
                    sr.MeterInfo.RadioSignal1 = cf11.SignalQuality.Value;
                if (cf11.FmwVersion != null)
                    Store_Firmware_version(sr, cf11.FmwVersion, FirmwareCategory.non_metrological);
                if (cf11.BatteryCapacity.HasValue)
                    sr.MeterInfo.BatteryDataLogger = cf11.BatteryCapacity * 720;  // In attesa della quantita di ore
                if (sr.InternalInfo.NetMonitoring == null)
                {
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring
                    {
                        CellId = cf11.CellId,
                        LocationID = cf11.Location
                    };
                }
                //SerialNumber, FmwVersion, DeviceConfig, SimCardId, MeterType, HwdVersion, ModemSerial, ModemModel, CellId 
            }
            if (compactFrame is CompactFrames.DataPushCf25 cf25 && cf25.EventArray.Count > 0)
            {
                //Store degli eventi
                StoreCustomEvent(cf25.EventArray, sr);
            }


            return someDataCollected;
        }

        protected virtual CompactFrames.DataPush ExtractCf(byte[] buffer)       //Da rimuovere o almeno rinominare non è una Store_ !
        {
            return CompactFrames.DataPush.Extract(buffer, BaseTime);
        }

        protected virtual void StoreCF97(CompactFrames.DataPush compactFrame, DateTime communicationTimestamp)
        {
            DateTime tmp = (compactFrame as CompactFrames.DataPushCF97).UtcLoadProfileTimestamp;
            if (BaseTime.IsDstBeginDay(tmp))
                tmp = BaseTime.ConvertRemoteToUTC(tmp); //La necessità di utilizzare il riferimento UTC c'è solo nel giorno di inizio del DST
            for (int i = 0; i < compactFrame.ConsumiOrari.Length; i++)
                if (compactFrame.ConsumiOrari[i].HasValue)
                {
                    DateTime slot = tmp - TimeSpan.FromHours(i);
                    if (tmp.Kind == DateTimeKind.Utc)   //Converto solo se necessario
                        slot = BaseTime.ConvertUTCToRemoteTime(slot);
                    GotMeasure(slot, GetOutType(MeasureType.HourlyFlowrate), ConvertToM3(compactFrame.ConsumiOrari[i].Value), compactFrame.DiagnosticaOraria[i] ?? 0, communicationTimestamp);
                }
        }

        protected virtual OutType GetOutType(MeasureType Type)
        {
            return Type switch
            {
                MeasureType.Daily => OutType.Tot_Vb_g,
                MeasureType.DailyError => OutType.Tot_Vme_g,
                MeasureType.HourlyFlowrate => OutType.Qb_h,
                MeasureType.Billing => OutType.Tot_Vb_pf,
                MeasureType.BillingError => OutType.Tot_Vme_pf,
                MeasureType.BillingMax => OutType.Qbc_max_pf,
                MeasureType.Current => OutType.Tot_Vb,
                MeasureType.CurrentError => OutType.Tot_Vme,
                _ => OutType.None,
            };
        }

        /// <summary>
        /// Adeguamento dei valori estratti dalle procedure standard che differiscono dalle reali custom
        /// </summary>
        /// <param name="compactFrame"></param>
        protected virtual void UpdateCompactFrameForCustomPushes(CompactFrames.DataPush compactFrame)
        {
            //Nessuna modifica per l'estrazione standard
        }

        /// <summary>
        /// Corrispondenza tra i bit della diagnostica ed i MeterDiag
        /// </summary>
        protected MeterDiag?[] DiagConverter = new MeterDiag?[] {
            MeterDiag.Disallineamento_clock,           //B0
            MeterDiag.Registro_eventi_pieno,           //B1
            MeterDiag.Registro_eventi_90,              //B2
            MeterDiag.Algoritmo_in_errore,             //B3
            MeterDiag.Allarme_generico,                //B4
            MeterDiag.Portata_contatore_fuori_limite,  //B5 Errore portata: rilevato overflow oppure flusso inverso
            MeterDiag.Allarme_hardware,                //B6 Errore di memoria
            MeterDiag.Errore_bit_UNITS,                //B7 copia bit meno significativo del registro (device status)
            MeterDiag.Low_battery,                     //B8
            MeterDiag.Livello_batteria_Critico,        //B9 livello batt critico
            MeterDiag.Tampering,                       //B10
            MeterDiag.Ora_Legale_Attiva,               //B11  
            MeterDiag.Perdita_rilevata,                //B12 diversi possibili problemi alla valvola
            MeterDiag.Sincronizzazione_In_Corso,       //B13
            MeterDiag.Valvola_Chiusa_Con_Perdite,      //B14
            null,                                      //B15 Riservato
        };

        protected void SetDiagConverter(MeterDiag?[] customDiagConverter)
        {
            DiagConverter = customDiagConverter;
        }

        protected bool StoreSnapshot(IStrategyResult sr, CompactFrames.DataPush compactFrame)
        {
            return StoreSnapshot(sr, compactFrame.SnapshotCounter, compactFrame.SnapshotTimeStamp, compactFrame.TotVbPF, compactFrame.TotVmePF, compactFrame.PFDiagnostic, compactFrame.QbcMaxTimestamp, compactFrame.QbcMax);
        }

        public bool StoreSnapshot(IStrategyResult sr, byte? SnapshotCounter, DateTime? SnapshotTimeStamp, uint? TotVbPF, uint? TotVmePF, ushort? PFDiagnostic, DateTime? QbcMaxTimestamp, uint? QbcMax)
        {
            bool someDataCollected = false;

            if (TotVbPF.HasValue && SnapshotCounter.HasValue)
            {
                //Generazione evento e memorizzazione misure di chiusura
                someDataCollected = StoreNewSnapshot(sr, SnapshotCounter, SnapshotTimeStamp, TotVbPF, TotVmePF, PFDiagnostic);
            }
            if (QbcMax.HasValue && QbcMaxTimestamp.HasValue)
            {
                GotMeasure(QbcMaxTimestamp.Value, GetOutType(MeasureType.BillingMax), ConvertToM3(QbcMax.Value), 0, sr.CommunicationStartTime);
                someDataCollected = true;
            }
            return someDataCollected;
        }

        protected bool StoreNewSnapshot(IStrategyResult sr, byte? SnapshotCounter, DateTime? SnapshotTimeStamp, uint? TotVbPF, uint? TotVmePF, ushort? PFDiagnostic)
        {
            try
            {
                if (SnapshotCounter.HasValue)
                {
                    //Autogenerazione evento
                    MeterEvent mev = new()
                    {
                        DataEvento = SnapshotTimeStamp.Value,
                        Descrizione = "Snapshot",
                        InfoAggiuntive1 = $"{GetOutType(MeasureType.Billing)}={ConvertToM3(TotVbPF.Value)}, {GetOutType(MeasureType.BillingError)}={ConvertToM3(TotVmePF.Value)}",
                        InfoAggiuntive2 = $"Snapshot acquired at {DateTime.Now}",
                        SourceQueue = 3,
                        GlobalID = EgId.EsecuzioneSnapshotPerChiusuraPeriodoDiFatturazione,
                        HexEvento = "FF",
                        ProgressivoEvento = SnapshotCounter.Value,
                        InizioFine = EventStartEnd.NonDefinito
                    };
                    sr.Events.Add(mev);
                    //Nel log inserisco lo SnapshotCounter e non lo PfSnapshotCounter per chiarezza.
                    LoggerManager.Debug($"ID {sr.IDTLT} - Snapshot #{SnapshotCounter} ({SnapshotTimeStamp.Value}) reports: {GetOutType(MeasureType.Billing)}={ConvertToM3(TotVbPF.Value)}, {GetOutType(MeasureType.BillingError)}={ConvertToM3(TotVmePF.Value)}, Diag=0x{(PFDiagnostic ?? -1):X4}");
                    //Memorizzazione misure di chiusura periodo
                    if (TotVbPF.HasValue)
                        GotMeasure(SnapshotTimeStamp.Value, GetOutType(MeasureType.Billing), ConvertToM3(TotVbPF.Value), PFDiagnostic ?? 0, sr.CommunicationStartTime);   //Passo il valore 0 anziché il null per rendere valide le letture in caso di assenza di diagnostica
                    if (TotVmePF.HasValue)
                        GotMeasure(SnapshotTimeStamp.Value, GetOutType(MeasureType.BillingError), ConvertToM3(TotVmePF.Value), PFDiagnostic ?? 0, sr.CommunicationStartTime); //Passo il valore 0 anziché il null per rendere valide le letture in caso di assenza di diagnostica
                    return true;
                }
                else
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Snapshot Counter unknown");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception extracting new snapshot: {ex.Message}", ex);
                return false;
            }
        }

        protected bool Store_PINcode(IStrategyResult sr, object oResult)
        {
            if (oResult is null)
                return false;

            ushort tmp = (ushort)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got valve PIN: {tmp:0000}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).PINcode = tmp;
            return true;
        }

        // Gestione Spare Object
        protected virtual bool StoreSpareObject(object cds, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Costruisce la curva dei consumi orari
        /// </summary>
        /// <param name="cf"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected virtual bool StoreAndBuildHourlyConsumptionTraces(DateTime dtSlot, int cfId, double?[] hourlyProfile, IStrategyResult sr)
        {
            return true;
        }

        protected virtual bool StoreCustomEvent(object cds, IStrategyResult sr)
        {
            return true;
        }

        #endregion

        #region DBASE

        /*
         * B0  Sincronizzazione orologio fallita          NON VALIDO
         * B1  Registro Eventi Metrologici completo         OK
         * B2  Registro Eventi Metrologici ≥ 90%            OK
         * B3  Algoritmo di misura in errore              NON VALIDO
         * B4  Errore generico apparato                   NON VALIDO
         *     Grave errore software
         * B5  Errore portata: rilevato overflow            OK
         *     Errore portata: rilevato flusso inverso
         * B6  Errore di memoria                            OK
         * B7  Copia del bit meno significativo del registro UNI/TS Device Status OK
         * B8  Livello batteria minore del 10%              OK
         * B9  Livello batteria critico                     OK
         * B10 Rilevata manomissione (tamper)             NON VALIDO
         * B11 Ora legale attiva                            OK
         * B12 Valvola chiusa a causa di perdite            OK
         *     Password valvola non valida
         *     Valvola chiusa per mancanza comunicazione
         *     Valvola chiusa ma perdite presenti
         *     La valvola non può essere aperta o chiusa
         *     
         * NON VALIDO = x & 100 0001 1001 = x & 0x419
         */

        //Il parametro di diagnostica non mi pare proprio corretto, sarebbe meglio usare il metodo generico (virtuale) per
        //passare da diagnostica a validità
        protected bool GotMeasure(DateTime timestamp, OutType grandezza, double valore, UInt32 diagnostica, DateTime communicationTimestamp)
        {
            ValidityCheck validity = CheckMeasureWithDiagnostic(BitConverter.GetBytes(diagnostica));
            return StoreMeasure(timestamp, grandezza, valore, validity, 0, communicationTimestamp);
        }

        protected override List<MeterReading> BuildBillingMeterReadings(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        {
            IEnumerable<MeasureDescriptor> vb_pf = letture.Where(q => q.Grandezza == OutType.Tot_Vb_pf);

            if (!vb_pf.Any())
                return null;

            List<MeterReading> result = new List<MeterReading>
            {
                new MeterReading()  //in LET viene salvata come Tot_Vb_g e TLE chiusura mese
                {
                    Value = vb_pf.First().Valore,
                    Check = ValidityCheck.Ok,
                    PhysicalQuantity = OutType.Tot_Vb_pf,
                    Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
                },

                //VALORE VUOTO PER VM_PF (comportamento uguale a come quando c'era la MeterTable: veniva messo in LET una lettura Tot_Vm_g con valore 0 
                new MeterReading()  //in LET viene salvata come Tot_Vm_g e TLE chiusura mese
                {
                    Check = ValidityCheck.Ok,
                    PhysicalQuantity = OutType.Tot_Vm_pf,
                    Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
                }
            };
            return result;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            switch (obisId)
            {
                case DlmsObjectId.Dbase_Billing:
                    return CheckMeasureWithDiagnostic(status);
                case DlmsObjectId.Dbase_Day:
                    return CheckMeasureWithDiagnostic(status);
                case DlmsObjectId.Dbase_Hour:            //Aggiunto per HM_ICON_NBIOT
                    return CheckMeasureWithDiagnostic(status);
            }
            return base.CheckRecordValidity(obisId, status);
        }
        protected virtual ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            //Lettura invalidata se presenti i seguenti BIT
            //B00: Sincronizzazione orologio fallita        0x01
            //B03: Algoritmo di misura in errore            0x08
            //B04: Errore generico apparato                 0x10
            //B05: Errore portata: rilevato overflow        0x20  <-- da rimuovere alla luce della norma 11291-11-2 (o 6?) per cui l'Overflow avviene al 95% della portata di targa (che è il 20% sotto il limite)
            return ((status[0] & 0x19) != 0) ? ValidityCheck.Invalid : ValidityCheck.Ok; //Bit 4,3,0  ->   0x19
        }

        #endregion

        #region Eventi

        protected class UniTsGdmEventLog : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public byte IdEvent { get; set; }
            public ushort Counter { get; set; }
            public uint Diagnostic { get; set; }
            public string User { get; set; }
            public uint TotVb { get; set; }
        }

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            UniTsGdmEventLog eventLog = new UniTsGdmEventLog();
            try
            {
                DlmsValueAndType[] Nodes = (DlmsValueAndType[])dlmsValueAndType.value;

                //Identificare il tipo di log dal numero di campi
                //6 -> Metrologico
                //5 -> Non metrologico

                eventLog.DateTime = EpochLibrary.Unix.ToDateTime((uint)Nodes[0].value);
                eventLog.DateTime = BaseTime.ConvertUTCToRemoteTime(eventLog.DateTime);
                if (Nodes.Length > 5)
                {
                    eventLog.IdEvent = (byte)Nodes[1].value;
                    eventLog.Counter = (ushort)Nodes[2].value;
                    eventLog.User = $"[{(byte)Nodes[3].GetChildNode(0).value}]" + $"{StringByteHelper.StripNonVisibleChar((string)Nodes[3].GetChildNode(1).value)}";
                    eventLog.TotVb = (uint)Nodes[4].value;
                    eventLog.Diagnostic = (ushort)Nodes[5].value;
                }
                else
                {
                    eventLog.Counter = (ushort)Nodes[1].value;
                    eventLog.IdEvent = (byte)Nodes[2].value;
                    eventLog.Diagnostic = (ushort)Nodes[3].value;
                    eventLog.User = $"[{(byte)Nodes[4].GetChildNode(0).value}]" + $"{StringByteHelper.StripNonVisibleChar((string)Nodes[4].GetChildNode(1).value)}"; //Lo user è una struct con un unsigned e una visible-string
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"Error while extracting event logs: {ex.Message}", ex);
            }
            eventLogs.Add(eventLog);
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = BuildUniTsEvent(eventLog, logSrc);

            if (lme.Where(t => t.SourceQueue == (int)logSrc).Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        protected virtual MeterEvent BuildUniTsEvent(EventLog eventLog, LogSource logSrc)
        {
            MeterEvent meterEvent = new MeterEvent();
            UniTsGdmEventLog specificEvent = (UniTsGdmEventLog)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.InfoAggiuntive1 = (specificEvent.TotVb != 0) ? $"{GetOutType(MeasureType.Current)} = {(ConvertToM3(specificEvent.TotVb)):F3}" : string.Empty;
            meterEvent.InfoAggiuntive2 = $"User={specificEvent.User}";
            meterEvent.SourceQueue = (int)logSrc;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);

            DeviceEventInfoV1 EventInfo = GetEventInfoNormalized(specificEvent.IdEvent, logSrc);
            if (EventInfo != null)
            {
                CharacterizeEvent(meterEvent, EventInfo);
            }
            else
            {
                LoggerManager.Warn($"Event ID {specificEvent.IdEvent} not found in EventsInfoMapper for source {logSrc}");
                EgId.EInfoBase EventInformation = GetEventDescription(specificEvent.IdEvent, logSrc);
                meterEvent.Descrizione = EventInformation.description;
                meterEvent.InizioFine = EventInformation.fase;
                meterEvent.GlobalID = EventInformation.globalID;
            }
            return meterEvent;
        }

        #endregion

        //Metodo per il recupero di dati dal MeasureContainer altrimenti irraggiungibile dalla strategia
        public MeasureDescriptor GetLastReading(List<OutType> Grandezze)
        {
            if (!MeasuresContainer.Any(k => Grandezze.Contains(k.Grandezza)))
                return null;
            return MeasuresContainer.Where(k => Grandezze.Contains(k.Grandezza)).Aggregate((i1, i2) => i1.Timestamp_R > i2.Timestamp_R ? i1 : i2);
        }

        /// <summary>
        /// Rimozione delle misure raccolte con istante di campionamento effettivo troppo diverso dal teorico
        /// </summary>
        /// <param name="sIDTLT">ID per log</param>
        /// <param name="lmd">Lista delle misure da selezionare</param>
        protected override void ReadingsCleanUp(string sIDTLT, MeasureDescriptor item)
        {
            // ATTENZIONE che questa sostituzione va bene se il campione è cmq 'vicino' al valore desiderato
            LoggerManager.Warn($"ID {sIDTLT} - Measure out of sync: '{item.Grandezza}' of {item.Valore} at {item.Timestamp_R}");
            switch (item.Grandezza)
            {
                case OutType.Tot_Vb_g:
                    item.Grandezza = OutType.Tot_Vb;  //La misura diventa ISTANTANEA
                    InsertMissingNullResult(sIDTLT, item.Timestamp_R, OutType.Tot_Vb_g);
                    break;
                case OutType.Tot_Vm_g:
                    item.Grandezza = OutType.Tot_Vm;  //La misura diventa ISTANTANEA
                    InsertMissingNullResult(sIDTLT, item.Timestamp_R, OutType.Tot_Vm_g);
                    break;
                case OutType.Tot_Vme_g:
                    item.Grandezza = OutType.Tot_Vme;  //La misura diventa ISTANTANEA
                    InsertMissingNullResult(sIDTLT, item.Timestamp_R, OutType.Tot_Vme_g);
                    break;
                default:
                    MeasuresContainer.Remove(item);
                    break;
            }
        }

        //Se non già presente (perché introdotta dalle richieste storiche), introduco la grandezza che mi aspettavo con valore nullo
        private void InsertMissingNullResult(string idtlt, DateTime timestamp, OutType entity)
        {
            DateTime tmp = timestamp.Date + BaseTime.OFG;
            if (!MeasuresContainer.Any(t => t.Grandezza == entity && t.Timestamp_R == tmp))
            {
                MeasuresContainer.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = entity, Valore = 0, Timestamp_R = tmp });
                LoggerManager.Debug($"ID {idtlt} - Introduced null measure for '{entity}' at {tmp:G}");
            }
        }

        private void StoreIfHasValue(DateTime timestamp, OutType type, double? value, IStrategyResult sr)
        {
            if (value.HasValue)
            {
                StoreMeasure(timestamp, type, value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
            }
        }

        public static List<MacAddress> ExtractWhiteListEnrolled(object white_list)
        {
            List<MacAddress> result = new List<MacAddress>();
            object[] all_enrolled = (object[])white_list;
            foreach (var item in all_enrolled)
            {
                object[] single_enrolled = (object[])item;
                result.Add(AnagraficaMeter.GetOrAdd((byte[])(single_enrolled[0])));
            }
            return result;
        }
    }
}
