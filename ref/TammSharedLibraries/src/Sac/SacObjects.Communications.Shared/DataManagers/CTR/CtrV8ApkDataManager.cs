using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8ApkEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrAPKCustomEventCodes;

        static CtrV8ApkEventDictionaries()
        {
            if (CtrAPKCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrCplCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x81] = new EgId.EInfo("(APK) Perdita", EventStartEnd.NonDefinito, EgId.LeakageDetected),
                    [0x82] = new EgId.EInfo("(APK) Connessione Fallita", EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneDriverDiComunicazione),
                    [0x83] = new EgId.EInfo("(APK) Zero Impulsi", EventStartEnd.NonDefinito, EgId.NoConsumptionDetected),
                    [0x84] = new EgId.EInfo("(APK) Comunicazione Centro Fallita", EventStartEnd.NonDefinito, EgId.FallimentoComunicazioneDriverDiComunicazione),
                    [0x85] = new EgId.EInfo("(APK) Comunicazione Centro Riuscita", EventStartEnd.NonDefinito, EgId.SuccessoComunicazioneDriverDiComunicazione),
                };
                CtrAPKCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrCplCustomEventCodes);
            }
        }
    }

    public class CtrV8ApkEventManager : CtrEventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            EgId.EInfoBase result;

            if (CtrV8ApkEventDictionaries.CtrAPKCustomEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
        }
    }


    public class CtrV8ApkDataManager : CtrV8DataManager
    {
        public Codeves codeves { private get; set; }

        public CtrV8ApkDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8ApkEventManager();
        }

        private bool ExtractEvent(byte[] packEvent, IStrategyResult sr)
        {
            uint index = 1;
            byte eventCode = packEvent[index++];

            if (eventCode == 0xFF)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Invalid event codet 0x{eventCode:X2}. Event can't be extracted");
                return false;
            }

            DeviceEventInfoV1 deviceEventInfo = EventsInfoMapper?.FindInfo(eventCode);
            if (deviceEventInfo != null)
                return ExtractEvent(packEvent, ref index, deviceEventInfo, sr);

            LoggerManager.Warn($"ID {sr.IDTLT}:Can't find DeviceEventInfo for event 0x{eventCode:X2}. Trying with AMR egid");
            EgId.EInfoBase einfo = GetCtrEventInfo(eventCode);
            if (einfo == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} : Missing einfo for event 0x {eventCode:X2}. Event can't be extracted");
                return false;
            }

            return ExtractEvent(packEvent, ref index, einfo, sr);
        }

        private bool ExtractEvent<T>(byte[] packEvent, ref uint index, T eventSource, IStrategyResult sr)
        {
            byte eventCode = packEvent[1];
            if (eventSource == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Missing einfo for event 0x{eventCode:X2}. Event can't be extracted");
                return false;
            }

            //I restanti quattro bytes contengono lo UnixTime dell'evento
            uint unixTime = UintHelper.ByteArrToUInt(packEvent, index, 4);

            DateTime eventTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(unixTime));

            LogSource myEventLogSource = LogSource.standard;
            uint lastKnownEvent = codeves?.GetLastKnown(myEventLogSource) ?? 0;

            //Inserisco l'evento in coda solo se il suo progressivo è superiore al massimo progressivo noto.
            //Potrei anche filtrare in modo da non inserire gli eventi che hanno un progressivo uguale ad
            //uno degli eventi che sono già in sr.Events, ma in questo caso rischierei di perdere alcuni eventi.
            //Tra gli untimi sei eventi ce ne potrebbero essere alcuni che hanno lo stesso timestamp (e quindi
            //lo stesso progressivo)
            if (unixTime > lastKnownEvent)
            {
                MeterEvent meterEv = new MeterEvent
                {
                    //Come progressivo uso lo UnixTime
                    ProgressivoEvento = unixTime,
                    DataEvento = eventTimestampRemote,
                    SourceQueue = (int)(myEventLogSource)
                };

                if (eventSource is EgId.EInfoBase eInfoBase)
                {
                    meterEv.Descrizione = eInfoBase.description;
                    meterEv.HexEvento = eventCode.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.InizioFine = eInfoBase.fase;
                    meterEv.GlobalID = eInfoBase.globalID;
                }
                else if (eventSource is DeviceEventInfoV1 deviceEventInfo)
                {
                    meterEv.Descrizione = deviceEventInfo.RawDescription;
                    meterEv.HexEvento = deviceEventInfo.RawCode;
                    meterEv.InizioFine = EventMapHelper.MapTimingEnums(deviceEventInfo.Timing);
                    meterEv.GlobalID = deviceEventInfo.GetEgId();
                }

                sr.Events.Add(meterEv);
                LoggerManager.Debug($"ID {sr.IDTLT}: {sr.Events.Count} events extracted");
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: event {eventCode} skipped ({lastKnownEvent}>{unixTime})");
            }

            return true;
        }

        public override List<MeterDiag> ProcessDiag(ushort DiagMask)
        {
            return StringBitHelper.BitmappedFlagsToList(DiagMask, ApkDiagMask);
        }

        private static readonly MeterDiag?[] ApkDiagMask = new MeterDiag?[]
        {
            null,
            MeterDiag.Low_battery,
            MeterDiag.Registro_eventi_90,
            MeterDiag.NFC_Corrotta,
            MeterDiag.No_connessione_convertitore,
            MeterDiag.Registro_eventi_pieno,
            MeterDiag.Disallineamento_clock,
            MeterDiag.Allarme_hardware,               //Errore comuncazione sensore
            MeterDiag.Temperatura_fuori_range,
            MeterDiag.Frode_Meccanica,                //frode meccanica
            MeterDiag.Frode_Magnetica,                //frode magnetica
            MeterDiag.Flusso_inverso,                 //allarme riflusso sensore
            MeterDiag.Batteria_Scarica_Sensore,       //batteria scarica sensore
            MeterDiag.Perdita_rilevata,
            null,
            null
        };

        public bool EstraiIdentificationPush(byte[] receivedPacket, IStrategyResult sr)
        {
            DateTime pushTime = DateTime.Now;
            byte ix = 7;

            //I primi 7 bytes contengono il PDR, li metto nella configurazione corrente
            byte[] pdrByteArray = new byte[7];
            Array.Copy(receivedPacket, ix, pdrByteArray, 0, 7);
            ix += 7;
            sr.CurrentDeviceConfiguration.PDR = StringByteHelper.ByteArrayToString(pdrByteArray);

            //Gli altri 35 bytes contengono l'ALL_PA, questo mi serve!
            bool retVal = DatiMeterInfoGetAllPA(2, receivedPacket, ref ix, sr);

            //Numero canali gestiti
            LoggerManager.Debug($"ID {sr.IDTLT} NCG: {receivedPacket[ix]}");
            ix += 1;


            //Ampiezza e tipo buffer eventi
            uint emsize = UintHelper.ByteArrToUInt(receivedPacket, ix, 3);
            LoggerManager.Debug($"ID {sr.IDTLT} EMSIZE: {emsize}");
            ix += 3;

            //Anagrafica contatore
            ix += 20;

            //Numero progressivo ultimo evento metrologico
            uint nem = UintHelper.ByteArrToUInt(receivedPacket, ix, 2);
            LoggerManager.Debug($"ID {sr.IDTLT} NEM: {nem}");
            ix += 2;

            //Diagnostica Formato Ridotto
            uint nea = UintHelper.ByteArrToUInt(receivedPacket, ix, 2);
            LoggerManager.Debug($"ID {sr.IDTLT} Diagnostica Formato Ridotto: {nea}");
            sr.InternalInfo.DiagnosticaRidotta = (ushort)nea;
            //crea lista di meter diag
            ProcessDiag(sr);
            ix += 2;

            //Numero progressivo ultimo evento trigger
            LoggerManager.Debug($"ID {sr.IDTLT} NET: {receivedPacket[ix]}");
            ix += 1;

            //Stato del dispositivo
            sr.CurrentDeviceConfiguration.DeviceStatus = receivedPacket[ix++];
            LoggerManager.Debug($"ID {sr.IDTLT} DeviceStatus: {sr.CurrentDeviceConfiguration.DeviceStatus}");

            //Puk
            LoggerManager.Debug($"ID {sr.IDTLT} puk: {LogHelper.HexFormat(receivedPacket, ix, 8)}");
            ix += 8;

            //RETE
            byte[] idpt = new byte[4];
            Array.Copy(receivedPacket, ix, idpt, 0, 4);
            LoggerManager.Debug($"ID {sr.IDTLT} RSRP-RSRQ-RSSI-SNR: {LogHelper.HexFormat(idpt)}");
            ix += 4;

            LoggerManager.Debug($"ID {sr.IDTLT} RSRP {idpt[0] * -1} dBm (*)");  //L'asterisco indica il campo salvato in IStrategyResult
            LoggerManager.Debug($"ID {sr.IDTLT} RSRQ {idpt[1] * -1} dBm");
            LoggerManager.Debug($"ID {sr.IDTLT} RSSI {idpt[2] * -1} dBm");
            LoggerManager.Debug($"ID {sr.IDTLT} SNR {idpt[3]} dBm");

            int rsrp = idpt[0] * -1;
            sr.MeterInfo.RadioSignal1 = rsrp;

            //Valore corrente del flusso in litri   Tot_Vm
            //Nel documento si dice che il valore è espresso in litri. Divido per mille per ottenere il valore in m3.
            double dFlux = (double)(UintHelper.ByteArrToUInt(receivedPacket, ix, 4)) / 1000;
            LoggerManager.Debug($"ID {sr.IDTLT} Valore di flusso corrente: {LogHelper.HexFormat(receivedPacket, ix, 4)} ossia {dFlux} m3");

            //Aggiungo la Reading col valore istantaneo
            sr.Readings.Add(new MeterReading
            {
                Value = dFlux,
                PhysicalQuantity = OutType.Tot_Vm,
                Timestamp = pushTime,
                Check = ValidityCheck.Ok,
            });
            ix += 4;

            //Valore corrente del reflusso in litri   Tot_Vmr
            //Nel documento si dice che il valore è espresso in litri. Divido per mille per ottenere il valore in m3.
            double dReflux = (double)(UintHelper.ByteArrToUInt(receivedPacket, ix, 4)) / 1000;
            LoggerManager.Debug($"ID {sr.IDTLT} Valore di reflusso corrente: {LogHelper.HexFormat(receivedPacket, ix, 4)} ossia {dReflux} m3");

            //Aggiungo la Reading col valore istantaneo
            sr.Readings.Add(new MeterReading
            {
                Value = dReflux,
                PhysicalQuantity = OutType.Tot_Vmr,
                Timestamp = pushTime,
                Check = ValidityCheck.Ok,
            });
            ix += 4;

            //36 byte di eventi
            for (int i = 0; i < 6; i++)
            {
                byte[] eve = new byte[6];
                Array.Copy(receivedPacket, ix, eve, 0, 6);
                if (!eve.All(b => b == 0))
                    ExtractEvent(eve, sr);
                ix += 6;
            }

            //Dopo aver estratto i sei eventi aggiorno i codeve in anagrafica per fare in modo
            //che, se il meter richiama dopo pochi minuti, i codeve sono aggiornati e non rischio 
            //di inserire nuovamente gli stessi eventi
            if (codeves != null)
                codeves.UpdateAnagrafica(sr.Events);
            return retVal;
        }

        #region Override per workaround su codifica della data nelle Trace_C

        protected override bool EstraiDatiTraceC(CtrPacket receivedPacket, IStrategyResult sr)
        {
            byte day = 1;
            uint nVal;
            TraceInfo tInfo = new TraceInfo();

            CtrTraceCAnsw traceAnswer = new CtrTraceCAnsw(receivedPacket.PacketData);
            tInfo.byObjsInfo = traceAnswer.GetByObjsInfoCopy();

            // ora + 30 se ora estiva
            if (traceAnswer.byDataServH >= 30)
            {
                traceAnswer.byDataServH -= 30;
                tInfo.SummerTime = true;
            }
            // minuto + 60 se shift orario in corso
            if (traceAnswer.byDataServm >= 60)
            {
                traceAnswer.byDataServm -= 60;
            }

            tInfo.ReadingTime = DateTime.Now;

            tInfo.Diag = UintHelper.SwapUshort(traceAnswer.wDiagRG);
            tInfo.Period = traceAnswer.byPeriod;
            tInfo.ObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
            if (traceAnswer.byDataRifG != 0)
            {
                day = traceAnswer.byDataRifG;
            }

            if (CalendarHelper.IsAValidDate(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, day, 0, 0, 0))
            {
                tInfo.ReferenceDate = new DateTime(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, day);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in date and time decoding");
                return false;
            }

            nVal = UintHelper.SwapUint(traceAnswer.dwTotalizz);

            ushort wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Object undefined 0x{wObjId:x4}");
                return false;
            }

            tInfo.ObjProps = objProps;
            tInfo.PhysicalQuantity = objProps.destNameCode;

            //Inserisco la lettura del totalizzatore della TRACE_C nelle reading della IStrategyResult
            //solo quando leggo trace orarie
            if (CheckEstraiTotalizzatoreTraceC(objProps.destNameCode))
            {
                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(traceAnswer.byQlfTot, nVal, 4);

                sr.Readings.Add(new MeterReading()
                {
                    Value = ValueAndCheck.Value,
                    PhysicalQuantity = DataHelper.GetTotForTraceOf(objProps.destNameCode),
                    Check = ValueAndCheck.Check,
                    //Il timestamp del totalizzatore deve essere uguale al timestamp dell'ultimo campione della curva.
                    //L'ultimo campione della curva oraria che ha una certa data di riferimento si chiude alla ofg del giorno 
                    //successivo alla data di riferimento
                    Timestamp = tInfo.ReferenceDate.Date.AddDays(1).AddHours(ofgc),
                    TariffId = CtrQlf.GetFascia(traceAnswer.byQlfTot)
                });
            }

            switch (tInfo.Period)
            {
                case 1: //Trace oraria del giorno indicato
                    //return ExtractTraceCToHourlyMeterTrace(tInfo, sr);
                    tInfo.numbOfElements = 25;
                    return ExtractTraceToMeterTrace(tInfo, sr);

                case 2: //Trace giornaliera dei 15 giorni precedenti il giorno indicato
                    tInfo.numbOfElements = 15;
                    return ExtractTraceToMeterReadings(tInfo, sr);

                //case 3: //Trace mensile dell'anno indicato
                //    nDimArrayVal = 12;
                //    break;
                default:
                    //nDimArrayVal = (int)(byObjsInfo.Length / (nValLen + 1));
                    LoggerManager.Warn($"ID {sr.IDTLT}: Can't extract TraceC for object '{DescrizioneCTR(wObjId)}' Invalid period {tInfo.Period}");
                    return false;
            }
        }

        #endregion Override per workaround su codifica della data nelle Trace_C


        #region Override per comando INBOUND

        //Nella documentazione di APK si dice che il meter accetta solo il P_MESE. 
        //In realtà se si popolassero anche gli altri campi dell'oggetto E.0.1 il meter li 
        //accetterebbe lo stesso, ma visto che l'override è così semplice lo faccio.

        protected override byte[] BuildInboundPacketDataBytes(CallingWindow cw, byte period)
        {
            byte[] bytes = new byte[1 + 5];
            bytes[0] = 0;//qlf

            //Secondo il protocollo CTR il valore P_mese può assumere i seguenti valori:
            // * Tra 1 e 31 ad indicare che il meter deve chiamare nello specifico giorno
            // * 40 + X, con X che va da 0 a 15 ad indicare che il meter deve chiamare ogni X gioni
            //APK invece ha implementato la scrittura dell'oggetto dando una interpretazione diversa al parametro P_mese
            //Nella email di Cesare Bianchi <cesare.bianchi@apkappa.it> del giorno martedì 04/10/2022 10:00
            //Si dice invece che il meter accetta solo valori di P_mese che vanno da 1 a 31, ma il loro significato
            //è diverso in base alla modalità con cui è stato configurato il meter.
            //Le modalità son due, sono richieste dal cliente, sono configurate in fabbrica e non sono modificabili
            //Le due modalità sono "Frequenza" e "Giorno di fatturazione".
            //In modalità "Frequenza" i valori da 1 a 31 indicano ogni quanti giorni chiamare
            //In modalità "Giorno di fatturazione" i valori da 1 a 31 indicano quale giorno chiamare
            //Cesare Bianchi conclude la email dicendo: "In sintesi i dispositivi attualmente supportano solo valori
            //di P_MESE compresi tra 1 - 31 che cambiano significato in base alla configurazione scelta."
            //((bytes[1] = (byte)(40 + period);
            bytes[1] = period;
            return bytes;
        }

        #endregion Override per comando INBOUND


        #region Override per comando APN

        //Per il CTRV8 il parametro TORR del comando APN è presente.
        //Nella classe CTRV8_DataManager si inizializza il torrBytePresent a true,
        //ed il torrByteValue a 5. 
        //In una email di Cesare Bianchi di giovedì 13/10/2022 alle 15:13 si dice che l'APN deve
        //iniziare con un byte valorizzato a 0. 
        //all'inizio pensavo che si trattasse del parametro TORR, e lo avevo valorizzato a 0, ma poi,
        //a seguito di prove ho visto che era proprio il campo APN che doveva iniziare con un byte
        //di valore 0. Faccio l'override del metodo per inserire questo byte in test aall'APN
        protected override Dictionary<int, byte[]> BuildArgumentsArray(string[] values)
        {
            Dictionary<int, byte[]> arguments = new Dictionary<int, byte[]>();

            for (int i = 0; i < values.Length; i++)
            {
                if (!string.IsNullOrEmpty(values[i]))
                {
                    //Il primo argomento è propro l'APN. Inserisco in test un byte a zero.
                    if (i == 0)
                        arguments[i] = EncodeAPN(values[i]);
                    else
                        arguments[i] = Encoding.ASCII.GetBytes(values[i]);
                }
                else
                {
                    break;
                }
            }
            return arguments;
        }

        private byte[] EncodeAPN(string apn)
        {
            byte[] tmp = Encoding.ASCII.GetBytes(apn);
            byte[] retVal = new byte[tmp.Length + 1];
            Array.Copy(tmp, 0, retVal, 1, tmp.Length);
            return retVal;
        }

        #endregion Override per comando APN

        protected override DateTime GetMeterReadingTimestamp(TraceInfo tInfo, uint sampleIndex)
        {
            return tInfo.ReferenceDate.Date.AddDays(sampleIndex - (tInfo.numbOfElements - 1)).AddHours(ofgc);
        }
    }
}
