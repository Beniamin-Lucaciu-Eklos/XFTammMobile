using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV8ElsterDataManager : CtrV8DataManager
    {
        //Queste costanti prima erano definite nella classe CTRV8_Socket_Elster_Rx_Strategy, ma alcune di esse erano usate anche nel datamanager
        //Per evitare una dipendenza del datamanager dalla strategia ho spostato qui la definizione delle costanti usate nel datamanager.
        //Per omogeneità ho spostato qui anche le costanti dello stesso tipo (CIA) ma che venivano usate solo nella strategia. Tali costanti non
        //avrebbero generato la dipendenza ma ho preferito definire tutte le costanti nello stesso posto.

        public const string ek155Cia = "2yA";
        public const string mx3000Cia = "MX-3K";
        public const string picoCia = "PICO";
        public const string picoMxCia = "picMX";
        public const string mtu155Cia = "DL155";
        public const string immpleCia = "IMPLE";
        public const string immpfcCia = "IMPFC";

        public bool IsMx3000S { get; private set; } = false;

        public static class CtrV8ElsterEventDictionaries
        {
            public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrMtu155CustomEventCodes;
            public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrEk155CustomEventCodes;
            public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrMx3000CustomEventCodes;

            static CtrV8ElsterEventDictionaries()
            {
                if (CtrMtu155CustomEventCodes == null)
                {
                    Dictionary<int, EgId.EInfoBase> tmpCtrMtu155CustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                    {
                        [0x80] = new EgId.EInfoBase("(DD) Programmazione fallita o mancata chiusura della stessa", EventStartEnd.NonDefinito),
                        [0x81] = new EgId.EInfoBase("(DD) Guasto apparato", EventStartEnd.NonDefinito),
                        [0x82] = new EgId.EInfoBase("(DD) Guasto", EventStartEnd.NonDefinito),
                        [0x83] = new EgId.EInfoBase("(DD) Guasto T", EventStartEnd.NonDefinito),
                        [0x84] = new EgId.EInfoBase("(DD) Apparato da configurare", EventStartEnd.NonDefinito),
                        [0x85] = new EgId.EInfoBase("(DD) Apparato funzionante: stato Normale", EventStartEnd.NonDefinito),
                        [0x86] = new EgId.EInfoBase("(DD) Apparato in configurazione", EventStartEnd.NonDefinito),
                        [0x8D] = new EgId.EInfoBase("EGICON evento 8D", EventStartEnd.NonDefinito),
                        [0x8E] = new EgId.EInfoBase("EGICON evento 8E", EventStartEnd.NonDefinito)
                    };
                    CtrMtu155CustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrMtu155CustomEventCodes);
                }

                if (CtrEk155CustomEventCodes == null)
                {
                    Dictionary<int, EgId.EInfoBase> tmpCtrEk155CustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                    {
                        [0xFD] = new EgId.EInfoBase("EK155 Setup Change: A value was written in setup archive", EventStartEnd.NonDefinito),
                        [0xFE] = new EgId.EInfoBase("EK155 Status Change: A value was written in status archive", EventStartEnd.NonDefinito)
                    };
                    CtrEk155CustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrEk155CustomEventCodes);
                }

                if (CtrMx3000CustomEventCodes == null)
                {
                    Dictionary<int, EgId.EInfoBase> tmpCtrMx3000CustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                    {
                        [0xFD] = new EgId.EInfoBase("MX3000 Setup Change: A value was written in setup archive", EventStartEnd.NonDefinito),
                        [0xFE] = new EgId.EInfoBase("MX3000 Status Change: A value was written in status archive", EventStartEnd.NonDefinito)
                    };
                    CtrMx3000CustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrMx3000CustomEventCodes);
                }
            }
        }

        public class CtrV8ElsterEventManager : CtrV8EventManager
        {
            protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
            {
                ReadOnlyDictionary<int, EgId.EInfoBase> currDict = null;

                switch (CIA)
                {
                    case ek155Cia:
                        currDict = CtrV8ElsterEventDictionaries.CtrEk155CustomEventCodes;
                        break;

                    case mx3000Cia:
                        currDict = CtrV8ElsterEventDictionaries.CtrMx3000CustomEventCodes;
                        break;

                    case mtu155Cia:
                        currDict = CtrV8ElsterEventDictionaries.CtrMtu155CustomEventCodes;
                        break;
                }
                EgId.EInfoBase result;
                if (currDict != null && currDict.TryGetValue(byCode, out result))
                    return result;
                return base.GetCustomEventByCode(byCode);
            }
        }

        public CtrV8ElsterDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8ElsterEventManager();
        }

        #region Estrazione trace

        //Devo "Saltare" eventuali valori messi a 0xFFFFFFFF tenendo conto che se un campione della trace ha valore 
        //0xFFFFFFFF nella MeterTrace avrà valore 0 e validità diversa da OK.
        //Dai log di comunicazione di un MX3000 vedo che durante il periodo estivo il 15mo campione della trace ha sempre
        //valore 0xFFFFFFFF e qualificatore 0x10(non valido).
        //Nel giorni immediatamente seguenti al passaggio al passaggio tra orario estivo ed invernale il campione con 
        //valore 0xFFFFFFFF e qualificatore 0x10(non valido) si sposta, non è più all'ultimo posto, ma va al posto che 
        //dovrebbe occupare il campione immediatamente successivo al cambio di ora. (Vedi trama riportata sotto)
        //Tuttavia sembra che questo campione non debba essere contato come campione giornaliero, ossia: se abbiamo un campione
        //non valido con valore 0xFFFFFFFF non significa che per quel giorno il totalizzatore non c'è, ma significa che bisogna 
        //saltare il campione ed il totalizzatore è dato dal campione successivo.

        /*
        0001
        00
        61
        53
        01
        11610000084746
        120A1D0606
        06
        0000
        001C
        02
        0203
        120A1C  dataRif 2018-10-28
        40000120D8  73944 istantaneo
        2000012068  73832  dataRif: 15-10-2018  16 ottobre ore 6
        2000012068  73832
        2000012068  73832
        2000012068  73832
        2000012068  73832
        2000012068  73832
        2000012068  73832
        2000012068  73832
        2000012086  73862  dataRif: 23-10-2018  24 ottobre ore 6   da mettere nella trace con data rif 2018-10-23
        200001209B  73883  dataRif: 24-10-2018  25 ottobre ore 6
        20000120A9  73897  dataRif: 25-10-2018  26 ottobre ore 6
        20000120B7  73911  dataRif: 26-10-2018  27 ottobre ore 6
        10FFFFFFFF         
        00000120C8  73928  dataRif: 27-10-2018  28 ottobre ore 6
        00000120D8  73944  dataRif: 28-10-2018  29 ottobre ore 6   da mettere nella trace con data rif 2018-10-28
        */

        //Dalla trama si vede che la presenza del campione 0xFFFFFFFF non indica che per il giorno 27-10 il campione 
        //totalizzatore non c'è, indica che il totalizzatore del 27-10 va preso alla riga successiva.

        //Se nella trama incontro un valore  0xFFFFFFFF nella materTrace viene inserito 0;
        protected override bool ExtractTraceToMeterReadings(TraceInfo tInfo, IStrategyResult sr)
        {
            if (!(IsABuggedMeter(sr.MeterInfo.CIA, sr.MeterInfo.VF)))
            {
                return base.ExtractTraceToMeterReadings(tInfo, sr);
            }

            TimeSpan period = DataHelper.GetSamplePeriod(tInfo.PhysicalQuantity);
            double totaldays = period.TotalDays;
            if (totaldays != 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Physical quantity {tInfo.PhysicalQuantity} is not daily");
                return false;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: DataRif: {tInfo.ReferenceDate} tInfo.byObjsInfo: {StringByteHelper.ByteArrayToString(tInfo.byObjsInfo)}");

            //Estraggo le MeterReading senza assegnarli il timestamp
            MeterReading[] traceReadings = new MeterReading[tInfo.numbOfElements];

            byte j = 0;
            for (uint i = 0; i < tInfo.numbOfElements; i++)
            {
                byte qlf = tInfo.byObjsInfo[j++];

                //Per estrarre i valori ed il check su usa l'estrazione della MeterReading.
                //Questo uso è stato introdotto per estrarre la Qbc_max_g, comunque è più generica
                //e dovrebbe andare bene sempre.
                MeterReading mr = ExtractBinaryReading(tInfo.ObjProps, qlf, 3, tInfo.byObjsInfo, ref j);
                mr.Value = mr.Value ?? 0;
                if (!mr.Value.HasValue)
                    mr.Check = ValidityCheck.Null;
                mr.TariffId = CtrQlf.GetFascia(qlf);

                traceReadings[i] = mr;
            }

            //Scorro le MR dall'ultima alla prima per assegnargli il timestamp
            uint ii = 0;
            DateTime dstStart;
            DateTime dstEnd;
            int shift = 0; //Serve per saltare i campioni messi a 0xFFFFFFFF senza saltare un giorno nel timestamp dei campioni
            while (ii < traceReadings.Length)
            {
                DateTime timestamp = tInfo.ReferenceDate.Date.AddDays(-ii + shift + 1).AddHours(ofgc);

                //Se nella trama incontro un valore  0xFFFFFFFF nella materTrace viene inserito 0;
                if (traceReadings[traceReadings.Length - 1 - ii].Check != ValidityCheck.Ok && traceReadings[traceReadings.Length - 1 - ii].Value == 0)
                {
                    dstEnd = CalendarHelper.GetEndOfDaylightSaving(timestamp.Year);
                    //Se il dato invalido è l'ultimo o arriva nel giorno di DST salto il campione.
                    //Visto che comincio ad assegnare le date dal campione più recente andando indietro verso il più vecchio
                    //il capione da saltare è quello immediatamente prima di quello relativo al giorno DST.end quindi devo
                    //sottrarre un giorno. Ho raffinato il meccanismo grazie al metodo di test EstraiDatiAndPostProc_TestMethod
                    if (ii == 0 || timestamp.Date == dstEnd.Date.AddDays(-1))
                    {
                        shift++;
                        ii++;
                        continue;
                    }
                }

                //Se il campione è in corrispondenza del giorno di inizio ora legale devo "saltare" un giorno,  
                //nel senso che il meter non inserisce il campione relativo al giorno di inizio ora legale
                dstStart = CalendarHelper.GetStartOfDaylightSaving(timestamp.Year);
                if (timestamp.Date == dstStart.Date)
                {
                    shift--;
                    timestamp = timestamp.AddDays(-1);
                }
                traceReadings[traceReadings.Length - 1 - ii].Timestamp = timestamp;
                ii++;
            }

            //Scrittura compatta del foreach commentato sopra. Verificare che funzioni altrettanto bene.
            //Si, funziona bene, ma le stampe di debug dell'inserimento potrebbero fare comodo.
            List<MeterReading> toBeAdded = traceReadings.Where(mr =>
                    ((mr.Timestamp != DateTime.MinValue) &&
                    !(sr.Readings.Any(mr2 => (mr2.Timestamp == mr.Timestamp) && (mr2.PhysicalQuantity == mr.PhysicalQuantity))))
                    ).ToList();
            sr.Readings.AddRange(toBeAdded);

            return true;
        }

        #endregion Estrazione trace

        #region Estrazione anagrafica contatore

        protected override bool DatiGetAnagraficaContatore(byte[] ctrPacketData, ref byte ix, IStrategyResult sr)
        {
            bool extracted = base.DatiGetAnagraficaContatore(ctrPacketData, ref ix, sr);
            if (!extracted)
                return false;

            CheckIfMX3000S(sr.InternalInfo.SerialNumber);
            return true;
        }

        /// <summary>
        /// Verifica dal Serial number se il meter è un MX3000S.
        /// Secondo quanto detto in email di METRIX del 12/12/2024 10:04
        /// Le matricole dei convertitori MX-3000 hanno come 3° e 4° cifra il numero 23 e come 5° e 6° cifra il numero 00 (Es. 1523005731 o 1823001198)
        /// Le matricole dei convertitori MX-3000S hanno come 3° e 4° cifra il numero 46 e come 5° e 6° cifra il numero 50 (Es. 2346505731 o 2446501198)
        /// </summary>
        /// <param name="serialNumber">La stringa contenente il Serial number</param>
        private void CheckIfMX3000S(string serialNumber)
        {
            if (string.IsNullOrEmpty(serialNumber))
                return;

            if (serialNumber.Length < 6)
                return;

            //if (serialNumber.Substring(2, 2) == "46" && serialNumber.Substring(4, 2) == "50")
            if (serialNumber.Substring(2, 4) == "4650")
                IsMx3000S = true;

            return;
        }

        #endregion Estrazione anagrafica contatore

        #region Estrazione batteria

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            byte startIndex = ix;

            if ((CtrCostruttoreFinder.GetCostruttore(meterInfo.CIA, meterInfo.CCA) == Costruttore.DeD_IMPFC) &&
                (sr.InternalInfo is TerminaleExtraInfo einfo))
            {
                //Modulo M1
                uint nValLen = 3;
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                if (ValueAndCheck.Check == ValidityCheck.Ok)
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).BatteryMeasurement = ValueAndCheck.Value;
                }

                if (ValueAndCheck.Check == ValidityCheck.Invalid)
                    LoggerManager.Warn($"ID {sr.IDTLT}: BatteryMeasurement: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

                ix = startIndex;
            }

            return base.DatiMeterInfoGetBatterieAutonomiaResidua(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
        }

        #endregion Estrazione batteria


        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            switch (meterInfo.CIA)
            {
                case ek155Cia:
                    InfoAggiuntive2 = $"Evento custom 0x{eventCode:X2} Elster EK155 V8";
                    break;

                case mx3000Cia:
                    InfoAggiuntive2 = $"Evento custom 0x{eventCode:X2} Elster MX3000 V8";
                    break;

                case mtu155Cia:
                    InfoAggiuntive2 = $"Evento custom 0x{eventCode:X2} Elster EK155 V8";
                    break;
            }
        }

        protected override void ExtractRiftelSacGprs(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        {
            //Una prima versione di questa correzione prevedeva che quando il CIA dell'apparato è uguale a "DL155"
            //L'IPPT non era presente. 
            //Tuttavia il controllo del del CIA non è sufficiente a coprire tutti i casi in cui l'IPPT non è gestito.
            //In una email che mi ha mandato Lucio il 24/05/2019 11:19 c'è la risposta di D&D sulla gestione dell'IPPT.
            //Nella email si dice che l'IPPT non è gestito per tutti gli apparati che hanno CCA uguale a "IMPL" e 
            //che montano una versione firmware antecedente alla R0.200 

            //Ho trovato anche una email di D&D del 07/06/2016 16:57 in cui dicevano che gli apparati IMPL che non 
            //gestiscono l'IPPT sono quelli che hanno versione firmware minore della 0x200. Questo significa due cose: 
            //1) La parte del nome della versione firmware che deve esere presa in considerazione per l'ordinamento è solo il numero.
            //2) Il numero è espresso in esadecimale.

            bool ipptPresent = IsIpptPresent(meterInfo.CCA, meterInfo.VF, meterInfo.CIA);

            sacReference.Tipo = Tipo.Gprs;
            if (ipptPresent)
                sacReference.IPPT = DecodeIppt(byObjsInfo[index++]);
            sacReference.IP = DecodeRiftelIPAdd(byObjsInfo, ref index);
            sacReference.Porta = DecodeRiftelPort(byObjsInfo, ref index);
            if (ipptPresent)
                index += 9;
            else
                index += 10;
        }


        protected override bool ReadingTableDEC(byte byChan, byte byStruct, byte[] tableData, TableDecIDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            switch (meterInfo.CIA)
            {
                case mx3000Cia:
                    return ReadingTableDEC_MX3000(tableData, valueDefs, sr);

                default:
                    return base.ReadingTableDEC(byChan, byStruct, tableData, valueDefs, sr);
            }
        }

        private bool ReadingTableDEC_MX3000(byte[] tableData, TableDecIDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            byte ix;
            //byte anno, mese, giorno, ora, minuti;

            //MeterTableDEC meterTabDEC = new MeterTableDEC();

            ix = 0;

            // PDR non utilizzato
            ix += 7;


            //Nel METRIX MX3000 la data è sbagliata. Non credo che si tratti realmente di una data.
            //Per evitare errori e leggere il resto della tabella salto la data.
            //In realtà mi sono accorto che qui non c'è la data, ma un primo byte di cui non ho 
            //capito il significato, seguito dalla Versione Firmware.
            byte unknownByte = tableData[ix++];
            string VF = Encoding.ASCII.GetString(tableData, ix, 4).Replace('\0', ' ').Trim();
            LoggerManager.Debug($"byte sconosciuto e VF al posto della data: {unknownByte} - {VF}");
            ix = (byte)(ix + 4);

            ushort wDiag = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
            ix += 2;

            //Riporto la diagnostica nella MeterInfo
            //sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)wDiag);
            sr.InternalInfo.DiagnosticaRidotta = wDiag; //Si tratta della diagnostica corrente, pertanto la sovrascrivo.

            MeterReading mr;
            foreach (TableDecIDSizeTuple spc in valueDefs)
            {
                //Non ha senso aggiungere delle MeterReading senza data, quindi non le aggiungo,
                //Ma non commento la chiamata al metodo GetReadingOfTableDEC perchè contiene l'estrazione della diagnostica
                //TODO: Vedere se è possibile migliorare le cose e separare la estrazione delle meterReading dalla estrazione
                //dei dati che sono contenuti nella tabella ma che non devono essere salvati come MeterReading
                mr = GetReadingOfTableDEC(tableData, ref ix, spc, sr);
            }
            return true;
        }


        public override byte[] FormatValue(CtrObj id, string value)
        {
            byte[] bytes = null;
            string[] valueParts = value.Split(';');

            CtrObjProps props = CtrObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CtrObjType.RifTelSACValue:
                    RifTelSACKinds kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    switch (kind)
                    {
                        case RifTelSACKinds.GPRS:
                            ushort gprsPort;
                            bool ipptPresent = IsIpptPresent(meterInfo.CCA, meterInfo.VF, meterInfo.CIA);
                            //Una prima versione di questa correzione prevedeva che quando il CIA dell'apparato è uguale a "DL155"
                            //L'IPPT non veniva messo. 
                            //Tuttavia il controllo del del CIA non è sufficiente a coprire tutti i casi in cui l'IPPT non è gestito.
                            //In una email che mi ha mandato Lucio il 24/05/2019 11:19 c'è la risposta di D&D sulla gestione dell'IPPT.
                            //Nella email si dice l'IPPT non è gestito per tutti gli apparati che hanno CCA uguale a "IMPL" e 
                            //che montano una versione firmware antecedente alla R0.200 
                            //(Quelli per cui il bug è stato riscontreato l'ultima volta montano un firmware R0.111) 

                            //Ho trovato anche una email di D&D del 07/06/2016 16:57 in cui dicevano che gli apparati IMPL che non 
                            //gestiscono l'IPPT sono quelli che hanno versione firmware minore della 0x200. Questo significa due cose: 
                            //1) La parte del nome della versione firmware che deve esere presa in considerazione per l'ordinamento è solo il numero.
                            //2) Il numero è espresso in esadecimale.

                            int index = 0;
                            bytes = new byte[1 + 15];
                            bytes[index++] = 0; //qlf
                            bytes[index++] = (byte)4; //Tipo del riferimento: GPRS == 4 in CTRV8
                            if (ipptPresent)
                            {
                                //Elster EK155 vuole l'IPPT = 0x81 per TCP/IP in tealtà sarebbe 1
                                if (meterInfo.CIA == ek155Cia)
                                {
                                    bytes[index++] = 0x81;
                                }
                                else
                                {
                                    bytes[index++] = 0x1;
                                }
                            }

                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, index, 4);
                            index += 4;
                            gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            bytes[index++] = (byte)((gprsPort >> 8) & 0xFF);
                            bytes[index++] = (byte)(gprsPort & 0xFF);
                            break;

                        case RifTelSACKinds.SMS:
                        case RifTelSACKinds.GSM:
                            bytes = new byte[1 + 15];
                            bytes[0] = 0; //qlf
                            bytes[1 + 0] = (byte)2;
                            if (kind == RifTelSACKinds.GSM)
                            {
                                bytes[1 + 0] = (byte)5;
                            }
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, 1 + 1, bytesSms.Length);
                            break;

                        case RifTelSACKinds.DISAB:
                            bytes = new byte[1 + 15];
                            break;
                    }
                    break;

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }

        #region Bug IPPT

        public static bool IsIpptPresent(string CCA, string VF, string CIA)
        {
            //Una prima versione di questa correzione prevedeva che quando il CIA dell'apparato è uguale a "DL155"
            //L'IPPT non veniva messo. 
            //Tuttavia il controllo del del CIA non è sufficiente a coprire tutti i casi in cui l'IPPT non è gestito.
            //In una email che mi ha mandato Lucio il 24/05/2019 11:19 c'è la risposta di D&D sulla gestione dell'IPPT.
            //Nella email si dice che l'IPPT non è gestito per tutti gli apparati che hanno CCA uguale a "IMPL" e 
            //che montano una versione firmware antecedente alla R0.200 
            //(Quelli per cui il bug è stato riscontreato l'ultima volta montano un firmware R0.111)

            //Ho trovato anche una email di D&D del 07/06/2016 16:57 in cui dicevano che gli apparati IMPL che non 
            //gestiscono l'IPPT sono quelli che hanno versione firmware minore della 0x200. Questo significa due cose: 
            //1) La parte del nome della versione firmware che deve esere presa in considerazione per l'ordinamento è solo il numero.
            //2) Il numero è espresso in esadecimale.

            //Durante una telefonata fatta con D&D il giorno 27/06/2019 ci hanno confermato le seguenti cose:
            //1) Il numero della versione firmware è in esadecimale, anche se non useranno mai dei numeri che prevedano le cifre a,b,c,d,e,f.
            //2) I meter con CCA IMPL che hanno versione firmware che comincia per R gestiscono il byte IPPT solo dalla versione R0.200 compresa in poi. 
            //3) I meter che hanno versione firmware che inizia con la lettera F sono più recenti e gestiscono l'IPPT. Non sono dei meter IMPL.
            //4) Ci sono dei dubbi sui meter che hanno versione firmware che comincia per E, ma sembra che anche questi sono recenti e gestiscono l'IPPT. Non sono IMPL.

            //Gli apparati D&D che hanno CCA IMPL hanno anche versione firmware che comincia per R quindi sembrerebbe esservi un doppio controllo.
            //In reltà questo datamanager è usato per molti apparati e limitare il test al fatto che la versione firmware iniziasse per R mi 
            //sembrava poco selettivo. Se aggiungo anche la condizione che gli apparati abbiano CCA IMPL sono sicuro di prendere solo quelli 
            //che hanno firmware fatto da D&D e la cui versione firmware inizia per R. 

            if ((CCA == "IMPL") && (VF.StartsWith("R")))
            {
                ushort meterVF = ushort.MaxValue;
                string[] parts = VF.Split('.');
                if (parts.Length == 2)
                {
                    if ((UInt16.TryParse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out meterVF)) && (meterVF < 0x200))
                    {
                        return false;
                    }
                }
            }

            //Mantengo anche la precedente versione della correzione del bug: i meter con CIA "DL155" non vogliono l'IPPT
            if (CIA == mtu155Cia)
                return false;

            return true;
        }
        #endregion Bug IPPT


        #region Bug 25ma ora

        //Per il bug della mancata richiesta della 25 ma ora si Metrix.
        //deve essere fatto per tutti i CIA MX-3K e per i CIA PICO che hanno VF = 1.01 oppure 1.11
        //In realtà bisogna aggiungere anche picMX e le versione 1.10 dei PICO.
        //14-05-2019: Sembra che la versione firmware 4.06 degli MX3000 non abbia il bug. 
        //Aggiungo un controllo sulla VF anche per gli MX3000, considero solo quelli con firmware 4.03
        public bool IsABuggedMeter(string CIA, string VF)
        {
            //LoggerManager.Info("ID {0}: Meter's CIA:\"{1}\" Meter's VF:\"{2}\"", anagrafica.IDTLT, CIA, VF);

            bool retVal = ((CIA == CtrV8ElsterDataManager.mx3000Cia) && (VF == "4.03") ||
                (CIA == CtrV8ElsterDataManager.picoMxCia) ||
                ((CIA == CtrV8ElsterDataManager.picoCia) && ((VF == "1.01") || (VF == "1.10") || (VF == "1.11"))));

            return retVal;
        }

        protected override void TInfoChangesForFix(TraceInfo tInfo, IStrategyResult sr)
        {
            //Se ricevo una risposta in cui ora start è 25 allora vuol dire che avevo richiesto la 25ma ora del giorno 
            //precedente quindi nella meterTrace devo mettere la data ricevuta della risposta aumentata di un giorno.
            if ((IsABuggedMeter(sr.MeterInfo.CIA, sr.MeterInfo.VF)) && (tInfo.Period == 2) && (tInfo.byDataStartHQ == 0x19))
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: TraceInfo correction for 25th hour. New reference date is {tInfo.ReferenceDate}");
                tInfo.ReferenceDate = tInfo.ReferenceDate.AddDays(1);
            }
        }

        #endregion
    }
}
