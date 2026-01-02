using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Net;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV8_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;
        public static Dictionary<byte, string> DictParametroDiSicurezza;
        public static Dictionary<byte, string> DictModulo;

        static CTRV8_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x45, "Riservato");
                DictCodiciEventi.Add(0x48, "Programmazione fallita");
                DictCodiciEventi.Add(0x49, "Cut-off di portata");
                DictCodiciEventi.Add(0x4A, "Cut-off di pressione");
                DictCodiciEventi.Add(0x4B, "Arresto del calcolo volumi alla condizioni termodinamiche di riferimento");
                DictCodiciEventi.Add(0x4C, "Modifica di un parametro di sicurezza");
                DictCodiciEventi.Add(0x4D, "Sostituzione batteria");
            }

            if (DictParametroDiSicurezza == null)
            {
                DictParametroDiSicurezza = new Dictionary<byte, string>();

                DictParametroDiSicurezza.Add(0x00, "Codice riservato");
                DictParametroDiSicurezza.Add(0x01, "Ricevuto un comando S (secret) per la modifica delle chiavi");
                DictParametroDiSicurezza.Add(0x02, "Modificata la chiave di cifratura di esercizio del profilo");
                DictParametroDiSicurezza.Add(0x03, "Modificata la chiave di cifratura temporanea");
                DictParametroDiSicurezza.Add(0x04, "Modificata la chiave di cifratura di fabbrica");
                DictParametroDiSicurezza.Add(0x05, "Modificata la password");
                DictParametroDiSicurezza.Add(0x06, "Codice riservato");
                DictParametroDiSicurezza.Add(0x07, "Codice riservato");
                DictParametroDiSicurezza.Add(0xFF, "Codice riservato");
            }

            if (DictModulo == null)
            {
                DictModulo = new Dictionary<byte, string>();

                DictModulo.Add(0x00, "Modulo Non definito");
                DictModulo.Add(0x01, "M1: modulo misura");
                DictModulo.Add(0x02, "M2: modulo conversione (EVCD)");
                DictModulo.Add(0x03, "M3: modulo registrazione dei dati");
                DictModulo.Add(0x04, "M4: modulo comunicazione");
            }
        }
    }

    public class CTRV8_EventManager : CTR_EventManager
    {
        public override string GetEvDesc(byte byCode)
        {
            if (CTRV8_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTRV8_EventDictionaries.DictCodiciEventi[byCode];
            return base.GetEvDesc(byCode);
        }


        public override string GetParametroDiSicurezza(byte byCode)
        {
            if (CTRV8_EventDictionaries.DictParametroDiSicurezza.ContainsKey(byCode))
                return CTRV8_EventDictionaries.DictParametroDiSicurezza[byCode];
            return base.GetParametroDiSicurezza(byCode);
        }

        public override string GetModulo(byte byModulo)
        {
            if (CTRV8_EventDictionaries.DictModulo.ContainsKey(byModulo))
                return CTRV8_EventDictionaries.DictModulo[byModulo];
            return base.GetModulo(byModulo);
        }
    }

    public class CTRV8_DataManager : CTR_DataManager
    {

        public CTRV8_DataManager()
        {
            ctrEventManager = new CTRV8_EventManager();
        }

        public override bool EstraiDati(object dataPack, StrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;
            bool rc = false;

            if (ctrPack.byStruct >= 0x01 && ctrPack.byStruct <= 0x4F)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati tabella", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                rc = EstraiDatiTable(ctrPack, sr);
            }
            else
            {
                switch (ctrPack.byStruct)
                {
                    case (byte)CTRStruct.Array:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati array", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiArray(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.ArrayEV:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati array_ev", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiArrayVoluntaryEvent(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.Trace:
                        if (ctrPack.byFunct == (byte)CTRFunction.AnswerV8)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} EstraiDati: estrazione dati trace({1:x2})", sr.CODUTE, (byte)CTRFunction.AnswerV8), LoggerLevel.Debug, LoggerTypes.TextFile);
                            rc = EstraiDatiTrace(ctrPack, sr);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} EstraiDati: estrazione dati trace(NON {1:x2})", sr.CODUTE, (byte)CTRFunction.AnswerV8), LoggerLevel.Debug, LoggerTypes.TextFile);
                            rc = EstraiDatiTraceVol(ctrPack, sr);
                        }
                        break;
                    case (byte)CTRStruct.TraceC:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati trace_c", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiTraceC(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.Register:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati register", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiRegister(ctrPack, sr);
                        break;
                    default:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Struttura {1:x2} non gestita", sr.CODUTE, ctrPack.byStruct), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                }
            }
            return rc;
        }

        private bool EstraiDatiArray(CtrPacket smsPack, StrategyResult sr)
        {
            ushort idObj;
            ushort indexA;
            byte countA;
            ushort codaLen;
            byte[] byObjsInfo;

            CTRQ_ArrayAnsw packData = new CTRQ_ArrayAnsw(smsPack.packetData);

            //ArrayAnswer = packData;
            idObj = UintHelper.SwapUshort(packData.wIdObj);
            indexA = UintHelper.SwapUshort(packData.wIndexA);
            countA = packData.byCountA;
            codaLen = UintHelper.SwapUshort(packData.wCoda);
            byObjsInfo = packData.getByObjsInfoCopy();

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati array per ID={1:x4}, IndexA={2}, CountA={3}, CodaLen={4}", sr.CODUTE, idObj, indexA, countA, codaLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            if (idObj == (ushort)CTRObj.Eventi)
            {
                return DatiArrayEventiGet(byObjsInfo, countA, sr);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} ID non supportato per array", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }
        }

        protected virtual bool EstraiDatiArrayVoluntaryEvent(CtrPacket smsPack, StrategyResult sr)
        {
            ushort indexEv;
            byte[] byEvtsInfo;

            CTRQ_ArrayEventAnsw packData = new CTRQ_ArrayEventAnsw(smsPack.packetData);

            indexEv = UintHelper.SwapUshort(packData.wIndexA);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} packData: {1}, IndexA={2}, NEM={3}", sr.CODUTE, LogHelper.HexFormat(packData.getByPDRCopy()), indexEv, UintHelper.SwapUshort(packData.wNEM)), LoggerLevel.Debug, LoggerTypes.TextFile);

            byEvtsInfo = packData.getByEvtsInfoCopy();

            DatiArrayVoluntaryEventGet(byEvtsInfo, sr);
            return true;
        }

        private bool EstraiDatiTrace(CtrPacket smsPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId = 0;
            byte anno, mese, giorno, ora_quart;
            byte nElem;
            double? tempVal;

            meterTr.Channel = smsPack.byChan;
            meterTr.DataS = DateTime.Now;
            meterTr.OraEstiva = false;
            meterTr.ShiftAttivo = false;

            CTRQ_TraceAnsw packData = new CTRQ_TraceAnsw(smsPack.packetData);

            wObjId = UintHelper.SwapUshort(packData.wIdObj);
            meterTr.Period = packData.byPeriod;
            anno = packData.byDataStartA;
            mese = packData.byDataStartM;
            giorno = packData.byDataStartG;
            ora_quart = packData.byDataStartHQ;
            nElem = packData.byNRecords;
            byObjsInfo = packData.getByObjsInfoCopy();

            switch (meterTr.Period)
            {
                case 1:
                    break;

                case 2:
                    break;

                case 3:
                    break;

                case 4:
                    giorno = 1;
                    break;

                case 5:
                    giorno = 1;
                    mese = 1;
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Period {1} non valido", sr.CODUTE, meterTr.Period), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;

            }

            if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, 0, 0, 0))
            {
                meterTr.DataRif = new DateTime(anno + 2000, mese, giorno, 0, 0, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto {1:x4} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            //Per saltare la lettura del Totale
            //ATTENZIONE(Lucio): Secondo me è un copia e incolla del V2... qui dovrebbe essere valido il campione, perchè è V8
            meterTr.CheckTot = TMDeviceReadingValidity.SkipSavingForBug;

            meterTr.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new TMDeviceReadingValidity[nElem];
            meterTr.Fascia = new byte[nElem];
            meterTr.Valori = new double[nElem];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Numero di valori: {1}", sr.CODUTE, nElem), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (uint i = 0, j = 0; i < nElem; i++, j += (nValLen + 1))
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTrace(meterTr, i, nElem);

                byte qlf = byObjsInfo[j];

                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                meterTr.Valori[i + daylightSavingFixer] = tempVal.HasValue ? tempVal.Value : 0;
                meterTr.Check[i + daylightSavingFixer] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTr.Fascia[i + daylightSavingFixer] = CTRBaseProtocol.QLFGetFascia(qlf);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        i + daylightSavingFixer,
                        meterTr.Check[i + daylightSavingFixer],
                        meterTr.Fascia[i + daylightSavingFixer],
                        meterTr.Valori[i + daylightSavingFixer]
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} result:{1}\n", sr.CODUTE, LogHelper.DumpObject(meterTr)), LoggerLevel.Debug, LoggerTypes.TextFile);
            sr.Trace.Add(meterTr);
            return true;
        }

        private bool EstraiDatiTraceVol(CtrPacket smsPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId = 0;
            byte anno, mese, giorno; //, ora_quart;
            byte nElem;
            double? tempVal;

            meterTr.Channel = smsPack.byChan;
            meterTr.DataS = DateTime.MinValue;
            meterTr.OraEstiva = false;
            meterTr.ShiftAttivo = false;

            CTRVolTrace packData = new CTRVolTrace(smsPack.packetData);

            // ora + 30 se ora estiva
            if (packData.byDataServH >= 30)
            {
                packData.byDataServH -= 30;
                meterTr.OraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (packData.byDataServm >= 60)
            {
                packData.byDataServm -= 60;
                meterTr.ShiftAttivo = true;
            }

            if (CalendarHelper.isAValidDate(packData.byDataServA + 2000, packData.byDataServM, packData.byDataServG,
                                         packData.byDataServH, packData.byDataServm, 0))
            {
                meterTr.DataS = new DateTime(packData.byDataServA + 2000, packData.byDataServM, packData.byDataServG,
                                         packData.byDataServH, packData.byDataServm, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.OFG = packData.byOFG;
            meterTr.Diag = UintHelper.SwapUshort(packData.wDiagR);
            meterTr.NEventi = UintHelper.SwapUshort(packData.wNEM);
            wObjId = UintHelper.SwapUshort(packData.wIdObj);
            meterTr.Period = packData.byPeriod;
            anno = packData.byDataRifA;
            mese = packData.byDataRifM;
            giorno = packData.byDataRifG;
            byObjsInfo = packData.getByObjsInfoCopy();

            switch (meterTr.Period)
            {
                case 1:
                    nElem = 25;
                    break;

                case 2:
                    nElem = 25;
                    break;

                case 3:
                    nElem = 12;
                    giorno = 1;
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Period {1} non valido", sr.CODUTE, meterTr.Period), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;

            }

            if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, 0, 0, 0))
            {
                meterTr.DataRif = new DateTime(anno + 2000, mese, giorno, 0, 0, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto {1:x4} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new TMDeviceReadingValidity[nElem];
            meterTr.Fascia = new byte[nElem];
            meterTr.Valori = new double[nElem];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Numero di valori: {1}", sr.CODUTE, nElem), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (uint i = 0, j = 0; i < nElem; i++, j += (nValLen + 1))
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTrace(meterTr, i, nElem);

                byte qlf = byObjsInfo[j];

                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                meterTr.Valori[i + daylightSavingFixer] = tempVal.HasValue ? tempVal.Value : 0;
                meterTr.Check[i + daylightSavingFixer] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTr.Fascia[i + daylightSavingFixer] = CTRBaseProtocol.QLFGetFascia(qlf);

            }

            sr.Trace.Add(meterTr);
            return true;
        }

        protected virtual bool EstraiDatiTraceC(CtrPacket smsPack, StrategyResult sr)
        {
            byte giorno = 1;
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId = 0;
            int nDimArrayVal;
            uint nVal, nValLen;
            double? tempVal;

            meterTr.Channel = smsPack.byChan;
            meterTr.OraEstiva = false;
            meterTr.ShiftAttivo = false;

            CTRQ_TraceCAnsw traceAnswer = new CTRQ_TraceCAnsw(smsPack.packetData);

            // ora + 30 se ora estiva
            if (traceAnswer.byDataServH >= 30)
            {
                traceAnswer.byDataServH -= 30;
                meterTr.OraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (traceAnswer.byDataServm >= 60)
            {
                traceAnswer.byDataServm -= 60;
                meterTr.ShiftAttivo = true;
            }

            if (CalendarHelper.isAValidDate(traceAnswer.byDataServA + 2000, traceAnswer.byDataServM, traceAnswer.byDataServG,
                                         traceAnswer.byDataServH, traceAnswer.byDataServm, 0))
            {
                meterTr.DataS = new DateTime(traceAnswer.byDataServA + 2000, traceAnswer.byDataServM, traceAnswer.byDataServG,
                                         traceAnswer.byDataServH, traceAnswer.byDataServm, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.OFG = traceAnswer.byOFG;
            meterTr.Diag = UintHelper.SwapUshort(traceAnswer.wDiagRG);
            meterTr.NEventi = UintHelper.SwapUshort(traceAnswer.wNEM);
            meterTr.Period = traceAnswer.byPeriod;
            wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
            if (traceAnswer.byDataRifG != 0)
            {
                giorno = traceAnswer.byDataRifG;
            }

            if (CalendarHelper.isAValidDate(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, giorno, 0, 0, 0))
            {
                meterTr.DataRif = new DateTime(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, giorno);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }
            giorno = traceAnswer.byDataRifG;
            nVal = UintHelper.SwapUint(traceAnswer.dwTotalizz);
            tempVal = CTRBaseProtocol.QLFConvertVal(traceAnswer.byQlfTot, nVal, 4);
            meterTr.ValoreTot = tempVal.HasValue ? tempVal.Value : 0;
            meterTr.CheckTot = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(traceAnswer.byQlfTot) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
            meterTr.FasciaTot = CTRBaseProtocol.QLFGetFascia(traceAnswer.byQlfTot);

            byObjsInfo = traceAnswer.getByObjsInfoCopy();

            CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} =ggetto {1:x4} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write("Result:\n" + LogHelper.DumpObject(meterTr), LoggerLevel.Debug, LoggerTypes.TextFile);
                return false;
            }

            meterTr.Grandezza = objProps.destNameCode;
            nValLen = (uint)objProps.valLength;
            int timeLength = EvaluateTimeLength(objProps);
            //Modifiche per estrarre le trace su vari periodi, il campo Period è il byte Dati[17]
            //meterTr.Period = traceAnswer.byPeriod; //C'è già
            switch (meterTr.Period)
            {
                case 1: //Trace oraria del giorno indicato
                    nDimArrayVal = 24;
                    break;
                case 2: //Trace giornaliera dei 15 giorni precedenti il giorno indicato
                    nDimArrayVal = 15;
                    break;
                case 3: //Trace mensile dell'anno indicato
                    nDimArrayVal = 12;
                    break;
                default:
                    //Vecchio codice precedente la modifica
                    //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                    // non si sa distinguere tra dati orari e giornalieri
                    // prospetto 11.3.4 protocollo versione 2 <-- ma qui usiamo la 8!
                    meterTr.Period = 1;
                    nDimArrayVal = (int)(byObjsInfo.Length / (nValLen + timeLength + 1));    //Perché questo conto? se è Periodo = 1, cioé giornaliera, dovrebbero essere 25!
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} TraceC dell'oggetto '{1}' IPOTIZZATA su periodo giornaliero con {2} elementi", sr.CODUTE, DescrizioneCTR(wObjId), nDimArrayVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;
            }
            //Fine modifiche
            meterTr.Check = new TMDeviceReadingValidity[nDimArrayVal];
            meterTr.Fascia = new byte[nDimArrayVal];
            meterTr.Valori = new double[nDimArrayVal];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Numero di valori: {1}", sr.CODUTE, nDimArrayVal), LoggerLevel.Debug, LoggerTypes.TextFile);

            uint i;
            byte j = 0;
            for (i = 0; i < nDimArrayVal; i++)
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTraceC(meterTr, i, nDimArrayVal);

                byte qlf = byObjsInfo[j++];

                //La seguente sostituzione si è resa necessaria per leggere i valori di QbcMaxG 
                //è comunque più generica e dovrebbe funzionare sempre
                /*
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                 */
                MeterReading mr = ExtractBinaryReading(objProps, qlf, 3, byObjsInfo, ref j);
                tempVal = mr.Valore;

                meterTr.Valori[i + daylightSavingFixer] = tempVal.HasValue ? tempVal.Value : 0;
                meterTr.Check[i + daylightSavingFixer] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTr.Fascia[i + daylightSavingFixer] = CTRBaseProtocol.QLFGetFascia(qlf);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        i + daylightSavingFixer,
                        meterTr.Check[i + daylightSavingFixer],
                        meterTr.Fascia[i + daylightSavingFixer],
                        meterTr.Valori[i + daylightSavingFixer]
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Result:{1}\n", sr.CODUTE, LogHelper.DumpObject(meterTr)), LoggerLevel.Debug, LoggerTypes.TextFile);
            modifyTotalizer(meterTr);
            sr.Trace.Add(meterTr);
            return true;
        }

        //Questo metodo qui non serve. Serve soltanto in IGS per fare in modo che se la 
        //MeterTrace è relativa al PH venga memorizzata con valoretot = 0 e checktot = null.
        //In IGS il totalizzatore delle traceC PH è sbagliato e deve essere sovrascritto, 
        //ma voglio inizializzarlo a 0/Null per proteggermi da errori nel caso in cui la 
        //sovrascrittura non riesca.
        protected virtual void modifyTotalizer(MeterTrace mt)
        {
            return;
        }

        private bool EstraiDatiRegister(CtrPacket smsPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;

            CTRQ_RegAnsw packDataV8 = new CTRQ_RegAnsw(smsPack.packetData);

            byNumObj = packDataV8.byNObjs;
            byTypeAtt = packDataV8.byTypeAttr;
            byObjsInfo = packDataV8.getByObjsInfoCopy();

            return DatiRegisterGet(smsPack.byChan, byNumObj, byTypeAtt, byObjsInfo, sr);
        }

        public override bool EstraiDatiTable(CtrPacket ctrPack, StrategyResult sr)
        {
            byte[] byObjsInfo;

            CTRQ_TableAnsw packData = new CTRQ_TableAnsw(ctrPack.packetData);

            byObjsInfo = packData.getByTableInfoCopy();

            switch (ctrPack.byStruct)
            {
                case (byte)CTRStruct.Identif:
                    return DatiTableIdentification(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.TableDE0:
                    return DatiTableDE0(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.TableDEC:
                    return DatiTableDEC(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.TableDECF:
                case (byte)CTRStruct.TableDECF1:
                case (byte)CTRStruct.TableDECF2:
                    return DatiTableDECF(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                default:
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Struttura dati {1:x2} non gestita", sr.CODUTE, ctrPack.byStruct), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
            }
        }

        protected virtual bool DatiTableIdentification(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            //Non è necessaria una meter table: non vado ad appesantire la strategyresult: prendo solo i dati che mi interessano
            bool retVal = false;
            byte ix = 0;

            //I primi 7 bytes contengono il PDR, non mi servono e li salto
            ix += 7;

            //Gli altri 35 bytes contengono l'AllPa, questo mi serve!
            byte[] all_pa = new byte[35];
            Array.Copy(tableData, ix, all_pa, 0, 35);
            ix += 35;
            byte allPaIndex = 0;
            retVal = DatiMeterInfoGetAll_PA(2, all_pa, ref allPaIndex, sr);

            //Numero canali gestiti
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} NCG={1}", sr.CODUTE, tableData[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 1;

            //Ampiezza e tipo buffer eventi
            uint ncg = UintHelper.ByteArrToUInt(tableData, ix, 3);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} NCG={1}", sr.CODUTE, ncg), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 3;

            //Anagrafica contatore
            ix += 20;

            //Numero progressivo ultimo evento metrologico
            uint nem = UintHelper.ByteArrToUInt(tableData, ix, 2);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} NEM={1}", sr.CODUTE, nem), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 2;

            //Numero progressivo ultimo evento allarme
            uint nea = UintHelper.ByteArrToUInt(tableData, ix, 2);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} NEA={1}", sr.CODUTE, nea), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 2;

            //Numero progressivo ultimo evento trigger
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} NET={1}", sr.CODUTE, tableData[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 1;

            //Stato del dispositivo
            sr.ConfigurazioneCorrente.StatoDispositivo = tableData[ix++];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} StatoDispositivo={1}", sr.CODUTE, sr.ConfigurazioneCorrente.StatoDispositivo), LoggerLevel.Debug, LoggerTypes.TextFile);

            //Puk
            byte[] puk = new byte[8];
            Array.Copy(tableData, ix, puk, 0, 8);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} puk {1}", sr.CODUTE, LogHelper.HexFormat(puk)), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 8;

            //ID-PT
            byte[] idpt = new byte[9];
            Array.Copy(tableData, ix, idpt, 0, 9);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} idpt {1}", sr.CODUTE, LogHelper.HexFormat(idpt)), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += 9;

            if (retVal)
            {
                byte[] idSFTW = new byte[11];
                Array.Copy(tableData, ix, idSFTW, 0, 11);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} idSFTW {1}", sr.CODUTE, LogHelper.HexFormat(idSFTW)), LoggerLevel.Debug, LoggerTypes.TextFile);
                ix += 11;
                byte idSFTWIndex = 0;
                retVal = DatiMeterInfoGetIdentifSW(2, idSFTW, ref idSFTWIndex, sr);
            }

            return retVal;
        }

        private bool DatiTableDE0(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            TableDe0IDSizeTuple[] valueDefs = new TableDe0IDSizeTuple[]
            {
                new TableDe0IDSizeTuple(TableDe0ID.Shift, 2, false),
                new TableDe0IDSizeTuple(TableDe0ID.DIAGN, 4, false),
                new TableDe0IDSizeTuple(TableDe0ID.NEM, 2, false),
                new TableDe0IDSizeTuple(TableDe0ID.SD, 1, false),
                new TableDe0IDSizeTuple(TableDe0ID.S_stat, 2, false)
            };

            return DatiTableDE0(byChan, byStruct, tableData, valueDefs, sr);
        }

        private bool DatiTableDEC(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            TableDecIDSizeTuple[] valueDefs = new TableDecIDSizeTuple[]
            {
                new TableDecIDSizeTuple(TableDecID.TotVm, 4, true),
                new TableDecIDSizeTuple(TableDecID.TotVb, 4, true),
                new TableDecIDSizeTuple(TableDecID.TotVme, 4, true),
                new TableDecIDSizeTuple(TableDecID.Qm, 3, true),
                new TableDecIDSizeTuple(TableDecID.Qb, 3, true),
                new TableDecIDSizeTuple(TableDecID.SInput, 1, false),
                new TableDecIDSizeTuple(TableDecID.SAInput, 1, false),
                new TableDecIDSizeTuple(TableDecID.P, 3, true),
                new TableDecIDSizeTuple(TableDecID.T, 3, true),
                new TableDecIDSizeTuple(TableDecID.C, 3, true),
                new TableDecIDSizeTuple(TableDecID.Z, 3, true),
                new TableDecIDSizeTuple(TableDecID.Shift, 2, false),
                new TableDecIDSizeTuple(TableDecID.NEM, 2, false),
                new TableDecIDSizeTuple(TableDecID.SD, 1, false),
                new TableDecIDSizeTuple(TableDecID.S_stat, 2, false),
                new TableDecIDSizeTuple(TableDecID.GSM_1, 1, false)
            };

            return DatiTableDEC(byChan, byStruct, tableData, valueDefs, sr);
        }

        ////protected override bool DatiTableDECF(byte byChan, byte byStruct, byte[] TableData, StrategyResult sr)
        ////{
        ////    byte ix;
        ////    ushort wDiag;
        ////    ValType[] codValues;
        ////    double? tempVal;

        ////    codValues = new ValType[]
        ////    {
        ////        ValType.TotVb,
        ////        ValType.TotVme,
        ////        ValType.TotVme_f1,
        ////        ValType.TotVme_f2,
        ////        ValType.TotVme_f3,
        ////        ValType.TotVcor_f1,
        ////        ValType.TotVcor_f2,
        ////        ValType.TotVcor_f3
        ////    };
        ////    byte j, qlf;
        ////    uint uiVal;
        ////    byte idest;

        ////    MeterTableDECF meterTabDECF = new MeterTableDECF();
        ////    meterTabDECF.Valori = new Val_Attr[8];
        ////    meterTabDECF.Valori_pre = new Val_Attr[8];

        ////    ix = 0;
        ////    meterTabDECF.Channel = byChan;

        ////    // PDR non utilizzato
        ////    ix += 7;

        ////    bool oraEstiva;
        ////    bool shift;
        ////    DateTime date;
        ////    if (!estraiDataShortTabella(TableData, ref ix, out oraEstiva, out shift, out date))
        ////    {
        ////        return false;
        ////    }
        ////    meterTabDECF.OraEstiva = oraEstiva;
        ////    meterTabDECF.ShiftAttivo = shift;
        ////    meterTabDECF.DataS = date;

        ////    meterTabDECF.Tipo = TipoTable.TableDECF;

        ////    wDiag = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        ////    ix += 2;

        ////    //Riporto la diagnostica nella MeterInfo
        ////    sr.MeterInfo.DiagnosticaRidotta = (ushort)((int)sr.MeterInfo.DiagnosticaRidotta | (int)wDiag);

        ////    meterTabDECF.NEventi = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        ////    ix += 2;
        ////    meterTabDECF.PT = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        ////    ix += 2;
        ////    meterTabDECF.PTpre = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        ////    ix += 2;

        ////    LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}", sr.CODUTE, codValues.Length), LoggerLevel.Debug, LoggerType.TextFile);
        ////    for (j = 0; j < codValues.Length; j++)
        ////    {
        ////        idest = (byte)codValues[j];
        ////        qlf = TableData[ix++];
        ////        uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
        ////        ix += 4;
        ////        meterTabDECF.Valori[idest] = new Val_Attr();
        ////        tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
        ////        meterTabDECF.Valori[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
        ////        meterTabDECF.Valori[idest].Check = !tempVal.HasValue ? Validita.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? Validita.Ok : Validita.Invalido;
        ////        meterTabDECF.Valori[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);

        ////        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori attuali : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
        ////                sr.CODUTE,
        ////                idest,
        ////                meterTabDECF.Valori[idest].Check,
        ////                meterTabDECF.Valori[idest].Fascia,
        ////                meterTabDECF.Valori[idest].Valore
        ////            ), LoggerLevel.Debug, LoggerType.TextFile);
        ////    }

        ////    //A questo punto non so se il byte "motivo" sia prima o dopo la data.
        ////    //Estraggo la data come se fosse dopo. Se la data non è valida, provo a saltare un byte ed estrarre di nuovo la data.
        ////    //Se anche in questo caso ottengo una data non valida esco.
        ////    //Questa modifica si è resa necessaria per gli Elster MTU155 e gli EK155, inizialmente avevo fatto la modifica in un metodo
        ////    //del CTRV8_Elster_Datamanager ed avevo fatto in modo che entrasse in gioco solo per MTU155 ed EK155 e per discriminare 
        ////    //l' apparato avevo usato il CIA. Funzionava, ma se la tabella fosse arrivata via SMS non avrei potuto distinguere perchè
        ////    //non avevo il CIA. Spostando qui la modifica faccio sempre il controllo e funziona indipendentemente dal CIA.

        ////    byte index = ix;
        ////    if (!estraiDataShortTabella(TableData, ref index, out oraEstiva, out shift, out date))
        ////    {
        ////        LoggerManager.GetInstance().Write("Data non corretta: verifico se il byte di motivazione viene prima", LoggerLevel.Debug, LoggerType.TextFile);
        ////        index = (byte)(ix + 1);
        ////        if (!estraiDataShortTabella(TableData, ref index, out oraEstiva, out shift, out date))
        ////        {
        ////            LoggerManager.GetInstance().Write("Errore nella lettura della data", LoggerLevel.Error, LoggerType.TextFile);
        ////            return false;
        ////        }
        ////        LoggerManager.GetInstance().Write("Data corretta: il byte di motivazione viene prima", LoggerLevel.Debug, LoggerType.TextFile);
        ////    }
        ////    meterTabDECF.OraEstiva_pre = oraEstiva;
        ////    meterTabDECF.ShiftAttivo_pre = shift;
        ////    meterTabDECF.DataS_pre = date;

        ////    ix = (byte)(ix + 6);


        ////    // DiagnRS: Diagnostica Storica Ridotta alla fine del periodo
        ////    ix += 2;

        ////    for (j = 0; j < codValues.Length; j++)
        ////    {
        ////        idest = (byte)codValues[j];
        ////        qlf = TableData[ix++];
        ////        uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
        ////        ix += 4;
        ////        meterTabDECF.Valori_pre[idest] = new Val_Attr();

        ////        tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
        ////        meterTabDECF.Valori_pre[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
        ////        meterTabDECF.Valori_pre[idest].Check = !tempVal.HasValue ? Validita.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? Validita.Ok : Validita.Invalido;
        ////        meterTabDECF.Valori_pre[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);

        ////        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
        ////                sr.CODUTE,
        ////                idest,
        ////                meterTabDECF.Valori_pre[idest].Check,
        ////                meterTabDECF.Valori_pre[idest].Fascia,
        ////                meterTabDECF.Valori_pre[idest].Valore
        ////            ), LoggerLevel.Debug, LoggerType.TextFile);
        ////    }

        ////    LoggerManager.GetInstance().Write("result:\n" + LogHelper.DumpObject(meterTabDECF), LoggerLevel.Debug, LoggerType.TextFile);
        ////    sr.StTable.Add(meterTabDECF);
        ////    return true;
        ////}

        protected override void DiagnRSTabellaDECF(ref byte index)
        {
            // DiagnRS: Diagnostica Storica Ridotta alla fine del periodo
            index += 2;
        }

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieAutonomiaResidua);
            //uint nValLen = (uint)objProps.valLength;

            //Non uso le funzioni generiche perchè i valori sono diversi nelle varie versioni
            uint nValLen = 3;
            uint nVal;
            // -----------> M1 Modulo misura
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge1 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge1 qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            // -----------> M2 Modulo conversione
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge2 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge2: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            // -----------> M3 Modulo datalogger
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge3 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge3: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            // -----------> M4 Modulo comunicazioni
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge4 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge4: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} - dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.MeterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected override void DatiGetFromBuffer(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            switch (objectId)
            {
                case CTRObj.SostituzioneBatterie:               //Oggetto aggiunto nella ver. 8
                    DatiSostituzioneBatterieValueGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        //Estrazione CTRObj.SostituzioneBatterie 11.0.A (F_SOSBAT)
        protected void DatiSostituzioneBatterieValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)    //val
            {
                //Verifica presenze strutture di ricezione
                //if (sr.InternalInfo == null)    <-- Già inizializzata nel costruttore della StrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                //Estrazone array di bytes da trama ricevuta e
                //Decodifica dati da array ad apposita struttura
                if (sr.InternalInfo.InfoSostituzioneBatteria == null)
                    sr.InternalInfo.InfoSostituzioneBatteria = new InfoSostituzioneBatterie[4];
                byte byTmp;
                for (int i = 0; i < 4; ++i)
                {
                    byTmp = byObjsInfo[ix++];
                    sr.InternalInfo.InfoSostituzioneBatteria[i] = new InfoSostituzioneBatterie((uint)(byTmp & 0x0F), (uint)((byTmp >> 4) & 0x0F));
                }

                //LOG
                string gruppoBatterie = string.Empty;
                for (int i = 0; i < 4; ++i)
                    gruppoBatterie += string.Format("{0}: {1} batterie di tipo {2}, ",
                                                    ((ModuloBatterie)i).ToString(),
                                                    sr.InternalInfo.InfoSostituzioneBatteria[i].uNumero,
                                                    sr.InternalInfo.InfoSostituzioneBatteria[i].uTipo);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Batterie modulo {1}", sr.CODUTE, gruppoBatterie), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            if ((byTypeAtt & 0x04) != 0)    //access
            {
                ix++;
            }

            if ((byTypeAtt & 0x08) != 0)    //def
            {
                ix += 4;
            }
        }

        public override bool DatiArrayEventiGet(byte[] byEvtsInfo, byte countA, StrategyResult sr)
        {
            for (ushort i = 0; i < countA; ++i)
            {
                CTRV8_ArrayEventAnswElement packEvent = new CTRV8_ArrayEventAnswElement();
                byte dimElem = (byte)packEvent.sizeOf();
                byte[] eventData = new byte[dimElem];
                Array.Copy(byEvtsInfo, i * dimElem, eventData, 0, dimElem);

                packEvent.byteArrayToStruct(eventData);

                if (packEvent.byCodice != 0xFF)
                {
                    MeterEvent meterEv = new MeterEvent();
                    meterEv.Descrizione = "?";
                    // ora + 30 se ora estiva
                    if (packEvent.byDataEvH >= 30)
                    {
                        packEvent.byDataEvH -= 30;
                    }
                    // minuto + 60 se shift orario in corso
                    if (packEvent.byDataEvm >= 60)
                    {
                        packEvent.byDataEvm -= 60;
                    }

                    if (CalendarHelper.isAValidDate(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                          packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0))
                    {
                        meterEv.DataEvento = new DateTime(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                          packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0);
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                    }

                    meterEv.ProgressivoEvento = UintHelper.SwapUshort(packEvent.wProgressivo);
                    byte type = packEvent.byType;
                    switch (type & 0x03)
                    {
                        case 0:
                            meterEv.InizioFine = EventStartEnd.NonDefinito;
                            break;

                        case 1:
                            meterEv.InizioFine = EventStartEnd.Inizio;
                            break;

                        case 2:
                            meterEv.InizioFine = EventStartEnd.Fine;
                            break;

                        default:
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} EstraiDatiArrayEv(): evento (1), InizioFine = 3 non valido", sr.CODUTE, meterEv.ProgressivoEvento), LoggerLevel.Warning, LoggerTypes.TextFile);
                            continue;
                    }
                    meterEv.IdLinea = (byte)((type & 0xFC) >> 2);


                    //uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
                    //uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
                    //meterEv.HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    //meterEv.Descrizione = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    //meterEv.InfoAggiuntive1 = dwVal1.ToString("X4", CultureInfo.InvariantCulture);
                    //meterEv.InfoAggiuntive2 = dwVal3.ToString("X4", CultureInfo.InvariantCulture);

                    ////////////////
                    uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
                    uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
                    meterEv.HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);

                    meterEv.Descrizione = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);

                    String InfoAdd1TotQlf = packEvent.byTotalizerQualifier.ToString("X2", CultureInfo.InvariantCulture);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} InfoAdd1TotQlf=*{1}*", sr.CODUTE, InfoAdd1TotQlf), LoggerLevel.Debug, LoggerTypes.TextFile);

                    String InfoAdd1AddField1 = dwVal1.ToString("X8", CultureInfo.InvariantCulture);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} InfoAdd1AddField1=*{1}*", sr.CODUTE, InfoAdd1AddField1), LoggerLevel.Debug, LoggerTypes.TextFile);

                    meterEv.InfoAggiuntive1 = InfoAdd1TotQlf + InfoAdd1AddField1;
                    meterEv.InfoAggiuntive2 = dwVal3.ToString("X8", CultureInfo.InvariantCulture);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} meterEv.InfoAggiuntive1=*{1}*", sr.CODUTE, meterEv.InfoAggiuntive1), LoggerLevel.Debug, LoggerTypes.TextFile);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} meterEv.InfoAggiuntive2=*{1}*", sr.CODUTE, meterEv.InfoAggiuntive2), LoggerLevel.Debug, LoggerTypes.TextFile);

                    meterEv.SourceQueue = (int)LogSource.Standard; // Gabriele: nel CTR suppongo che sia sempre la coda 0

                    ///////////////////

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} DatiArrayEventiGet MeterEvent dump:{1}\r\n", sr.CODUTE, LogHelper.DumpObject(meterEv)), LoggerLevel.Debug, LoggerTypes.TextFile);
                    sr.Eventi.Add(meterEv);
                }
            }
            return true;
        }


        protected override bool DatiArrayVoluntaryEventGet(byte[] byEvtsInfo, StrategyResult sr)
        {
            ushort i;

            for (i = 0; i < 6; i++)
            {
                CTRV8_ArrayEventAnswElement packEvent = new CTRV8_ArrayEventAnswElement();
                byte dimElem = (byte)packEvent.sizeOf();
                byte[] eventData = new byte[dimElem];
                Array.Copy(byEvtsInfo, i * dimElem, eventData, 0, dimElem);

                packEvent.byteArrayToStruct(eventData);

                if (packEvent.byCodice != 0xFF)
                {
                    MeterEvent meterEv = new MeterEvent();
                    meterEv.Descrizione = "?";
                    // ora + 30 se ora estiva
                    if (packEvent.byDataEvH >= 30)
                    {
                        packEvent.byDataEvH -= 30;
                    }
                    // minuto + 60 se shift orario in corso
                    if (packEvent.byDataEvm >= 60)
                    {
                        packEvent.byDataEvm -= 60;
                    }

                    if (packEvent.byDataEvM == 0)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Mese dell'evento è 0; data invalida, evento skippato", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        continue;
                    }
                    else
                    {
                        //estraggo l'operatore dal mese dell'evento.
                        byte mask = 0x10;
                        byte operatore = (byte)(((byte)(packEvent.byDataEvM & mask)) >> 4);
                        mask = 0x80;
                        operatore = (byte)(operatore | (byte)(((byte)(packEvent.byDataEvM & mask)) >> 7));
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} operatore = {1}", sr.CODUTE, operatore), LoggerLevel.Debug, LoggerType.TextFile);
                        mask = 0x6F;
                        packEvent.byDataEvM = (byte)(packEvent.byDataEvM & mask);
                        meterEv.OperatoreEvento = operatore;
                    }
                    if (packEvent.byDataEvG == 0)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Giorno dell'evento è 0; data invalida, evento skippato", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        continue;
                    }
                    else
                    {
                        //estraggo il profilo dal giorno dell'evento.
                        byte mask = 0x20;
                        byte profilo = (byte)(((byte)(packEvent.byDataEvG & mask)) >> 5);
                        mask = 0x80;
                        profilo = (byte)(profilo | (byte)(((byte)(packEvent.byDataEvG & mask)) >> 7));
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} profilo = {1}", sr.CODUTE, profilo), LoggerLevel.Debug, LoggerTypes.TextFile);
                        mask = 0x5F;
                        packEvent.byDataEvG = (byte)(packEvent.byDataEvG & mask);
                        meterEv.ProfiloEvento = profilo;
                    }

                    if (CalendarHelper.isAValidDate(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                      packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0))
                    {
                        meterEv.DataEvento = new DateTime(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                      packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0);
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                    }

                    meterEv.ProgressivoEvento = UintHelper.SwapUshort(packEvent.wProgressivo);
                    byte type = packEvent.byType;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} byte type = {1}", sr.CODUTE, type), LoggerLevel.Debug, LoggerTypes.TextFile);
                    switch (type & (byte)0x03)
                    {
                        case 0:
                            meterEv.InizioFine = EventStartEnd.NonDefinito;
                            break;

                        case 1:
                            meterEv.InizioFine = EventStartEnd.Inizio;
                            break;

                        case 2:
                            meterEv.InizioFine = EventStartEnd.Fine;
                            break;

                        default:
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} evento {1}, InizioFine = 3 non valido", sr.CODUTE, meterEv.ProgressivoEvento), LoggerLevel.Warning, LoggerTypes.TextFile);
                            meterEv.InizioFine = EventStartEnd.Errore;
                            break;
                    }
                    meterEv.IdLinea = (byte)((type & 0xFC) >> 2);

                    uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
                    uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} dwVal3=*{1}*", sr.CODUTE, dwVal3), LoggerLevel.Debug, LoggerTypes.TextFile);
                    meterEv.HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.Descrizione = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);

                    String InfoAdd1TotQlf = packEvent.byTotalizerQualifier.ToString("X2", CultureInfo.InvariantCulture);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} InfoAdd1TotQlf=*{1}*", sr.CODUTE, InfoAdd1TotQlf), LoggerLevel.Debug, LoggerTypes.TextFile);

                    String InfoAdd1AddField1 = dwVal1.ToString("X8", CultureInfo.InvariantCulture);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} InfoAdd1AddField1=*{1}*", sr.CODUTE, InfoAdd1AddField1), LoggerLevel.Debug, LoggerTypes.TextFile);

                    meterEv.InfoAggiuntive1 = InfoAdd1TotQlf + InfoAdd1AddField1;
                    meterEv.InfoAggiuntive2 = dwVal3.ToString("X8", CultureInfo.InvariantCulture);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} meterEv.InfoAggiuntive1=*{1}*", sr.CODUTE, meterEv.InfoAggiuntive1), LoggerLevel.Debug, LoggerTypes.TextFile);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} meterEv.InfoAggiuntive2=*{1}*", sr.CODUTE, meterEv.InfoAggiuntive2), LoggerLevel.Debug, LoggerTypes.TextFile);

                    meterEv.SourceQueue = (int)LogSource.Standard; // Gabriele: nel CTR suppongo che sia sempre la coda 0

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(meterEv)), LoggerLevel.Debug, LoggerTypes.TextFile);
                    sr.Eventi.Add(meterEv);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} dopo la add sr.Eventi.count = {1}", sr.CODUTE, sr.Eventi.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            return true;
        }

        public override void CTR_ProcessaDatiEvento(MeterEvent meterEv)
        {
            byte byCode = 0;
            string strVal1;
            string strVal3;
            uint dwVal1 = 0;
            uint dwVal3 = 0;
            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);

            ushort us;
            //Perché fa il parse su Descrizione anziché su HexEvento?
            ParseHelper.TryParse(meterEv.Descrizione, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out us);
            byCode = (byte)us;

            //gestione descrizione
            string Descrizione = string.Empty;
            DescrizioneGet(byCode, out Descrizione);
            meterEv.Descrizione = Descrizione;
            //gestione descrizione

            strVal1 = meterEv.InfoAggiuntive1;
            strVal3 = meterEv.InfoAggiuntive2;

            //suppongo che qui mi arrivi una stringa di 10 caratteri: 2 per il primo byte (FF) e 8 per il l'ushort (FFFFFFFF)
            if (strVal1.Length == 10)
            {
                string totQualifierString = strVal1.Substring(0, 2);
                string infoAdd1 = strVal1.Substring(2, 8);

                ushort usTotQualifier;
                ParseHelper.TryParse(totQualifierString, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out usTotQualifier);
                byte byTotQualifier = (byte)usTotQualifier;
                ParseHelper.TryParse(infoAdd1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal1);
                ParseHelper.TryParse(strVal3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal3);

                LoggerManager.GetInstance().Write(string.Format("meterEv.ProgressivoEvento={0}", meterEv.ProgressivoEvento), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("strVal1={0}", strVal1), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("strVal3={0}", strVal3), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("byTotQualifier={0}", byTotQualifier), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("dwVal1={0}, dwVal3={1}", dwVal1, dwVal3), LoggerLevel.Debug, LoggerTypes.TextFile);

                //gestione info aggiuntive
                string InfoAggiuntive1 = string.Empty;
                string InfoAggiuntive2 = string.Empty;
                InfoAggiuntiveGet(byCode, byTotQualifier, dwVal1, dwVal3, out InfoAggiuntive1, out InfoAggiuntive2);
                meterEv.InfoAggiuntive1 = InfoAggiuntive1;
                meterEv.InfoAggiuntive2 = InfoAggiuntive2;
                //gestione info aggiuntive
            }
            else
            {
                LoggerManager.GetInstance().Write("stringa InfoAggiuntive1 di lunghezza errata", LoggerLevel.Warning, LoggerTypes.TextFile);
            }

            return;
        }

        //gestione info aggiuntive
        public override void InfoAggiuntiveStandardGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            //Nel CTRV2 il campo Add_Field 1 è di 4 bytes. nel CTRV8 è di 5 bytes ma l'unico caso in cui si usano tutti i 5 bytes è l'evento 0x34.
            //In tal caso però nella specifica si dice che il byte più significativo vale 0. Quindi non lo uso.
            byte qlf;
            uint nVal;
            bool Check;
            byte Fascia;
            double? Valore;

            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            LoggerManager.GetInstance().Write(string.Format("addField1 = {0}   addField3 = {1}", addField1, addField3), LoggerLevel.Debug, LoggerTypes.TextFile);
            switch (eventCode)
            {
                case 0x34:
                    //Struttura | 0 | Obj.id1 | Obj.id0 | qlf | attributo |
                    ushort wObjId = (ushort)((addField1 & 0xFFFF0000) >> 16);
                    InfoAggiuntive1 = "Oggetto " + DescrizioneCTR(wObjId) + ", attributo modificato: ";
                    byte attb = (byte)(addField1 & 0xFF);
                    if (attb == 0)
                        InfoAggiuntive1 += ".acces";
                    else if (attb == 1)
                        InfoAggiuntive1 += ".val";
                    else
                        InfoAggiuntive1 += string.Format(".val [{0}]", attb);

                    InfoAggiuntive2 = "Valore precedente" + ((addField3 == 0xFFFFFFFF) ? " non significativo" : ": " + addField3.ToString());
                    break;

                case 0x37:
                    if (addField3 != 0)
                    {
                        byte byModulo = (byte)((addField3 & 0xFF000000) >> 24);
                        uint tresBat = (uint)(addField3 & 0x00FFFFFF);
                        InfoAggiuntive2 = "Modulo: " + ctrEventManager.GetModulo(byModulo) + " TresBat.val:  " + tresBat;
                    }
                    break;

                case 0x3B:
                    if (addField3 == 0)
                        InfoAggiuntive2 = "Ripristino delle condizioni di fabbrica";
                    else if (addField3 == 1)
                        InfoAggiuntive2 = "Ripristino dei valori di default";
                    else
                        InfoAggiuntive2 = "Codice non valido";
                    break;

                case 0x45:
                    InfoAggiuntive1 = string.Empty;
                    break;

                case 0x49:
                    qlf = (byte)((addField3 & 0xFF000000) >> 24);
                    nVal = (uint)(addField3 & 0x00FFFFFF);
                    Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0;
                    Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                    Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 3);
                    InfoAggiuntive2 = string.Format("Qb.qlf: {0}   Qb.val: {1} ", qlf, Valore);
                    break;

                case 0x4A:
                    qlf = (byte)((addField3 & 0xFF000000) >> 24);
                    nVal = (uint)(addField3 & 0x00FFFFFF);
                    Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0;
                    Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                    Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 3);
                    InfoAggiuntive2 = string.Format("P.qlf: {0}   P.val: {1} ", qlf, Valore);
                    break;

                case 0x4B:
                    qlf = totVbQlf;
                    nVal = (uint)(addField3 & 0x00FFFFFF);
                    Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0;
                    Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                    Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 3);
                    InfoAggiuntive2 = string.Format("TotVm.qlf: {0}   TotVm.val: {1} ", qlf, Valore);
                    break;

                case 0x4C:
                    byte byPsCode = (byte)((addField3 & 0xFF000000) >> 24);
                    ushort usKAdd = (ushort)((addField3 & 0x00FFFFFF));

                    InfoAggiuntive2 = ctrEventManager.GetParametroDiSicurezza(byPsCode);

                    if (byPsCode == 0x02)
                    {
                        InfoAggiuntive2 = InfoAggiuntive2 + " " + usKAdd;
                    }
                    else if (byPsCode == 0x05)
                    {
                        InfoAggiuntive2 = InfoAggiuntive2 + " del profilo " + usKAdd;
                    }
                    break;

                case 0x4D:
                    byte[] byBatt = new byte[4];
                    byBatt[0] = (byte)((addField3 & 0xFF000000) >> 24);
                    byBatt[1] = (byte)((addField3 & 0x00FF0000) >> 16);
                    byBatt[2] = (byte)((addField3 & 0x0000FF00) >> 8);
                    byBatt[3] = (byte)((addField3 & 0x000000FF));

                    //Qui potrei usae il dizionario dei moduli, ma verrebbe una descrizione troppo lunga
                    //InfoAggiuntive2 = string.Empty;
                    for (int i = 0; i < 4; i++)
                    {
                        InfoAggiuntive2 = InfoAggiuntive2 + "M" + i + "_batt = " + byBatt[i];
                    }
                    break;
                default:
                    //La classe base gestisce i casi standard e i Custom (0x80 - 0xFE)
                    base.InfoAggiuntiveStandardGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
                    break;
            }
        }

        public override void InfoAggiuntive1Get(byte totVbQlf, uint addField1, out string InfoAggiuntive1)
        {
            byte qlf = totVbQlf;
            uint nVal = (uint)(addField1 & 0x00FFFFFF);
            bool Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0;
            byte Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
            double? Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 3);
            InfoAggiuntive1 = string.Format("TotVb.qlf: {0}  TotVb.val: {1}", qlf, Valore);
        }

        public bool ExtractPADLValue(byte[] packetData, PADL padl, StrategyResult sr)
        {
            CTRQ_RegAnsw answerPack = new CTRQ_RegAnsw(packetData);

            if (answerPack.byNObjs == 1)
            {
                if (answerPack.byTypeAttr == ((byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf))
                {
                    uint index = 0;
                    byte[] byObjsInfoCopy = answerPack.getByObjsInfoCopy();
                    ushort wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfoCopy, index, 2);
                    index = index + 2;
                    LoggerManager.Debug("PDR:{0} wObjId = 0x{1}", sr.CODUTE, wObjId.ToString("X2", CultureInfo.InvariantCulture));
                    if (wObjId == (ushort)CTRObj.PADL)
                    {
                        byte qlf = byObjsInfoCopy[index++];
                        LoggerManager.Debug("PDR:{0} qlf = {1}", sr.CODUTE, qlf.ToString("X2", CultureInfo.InvariantCulture));
                        if (qlf != 0xFF)
                        {
                            padl.status = byObjsInfoCopy[index++];
                            LoggerManager.Debug("PDR:{0} padl.status = {1}", sr.CODUTE, padl.status);

                            for (int i = 0; i < 4; i++)
                            {
                                padl.ident[i] = byObjsInfoCopy[index++];
                                LoggerManager.Debug("PDR:{0} padl.ident[{1}] = {2}", sr.CODUTE, i, padl.ident[i]);
                            }

                            padl.trama = byObjsInfoCopy[index++];
                            LoggerManager.Debug("PDR:{0} padl.trama = {1}", sr.CODUTE, padl.trama);

                            padl.gruppo = byObjsInfoCopy[index++];
                            LoggerManager.Debug("PDR:{0} padl.gruppo = {1}", sr.CODUTE, padl.gruppo);

                            padl.to_pck = byObjsInfoCopy[index++];
                            LoggerManager.Debug("PDR:{0} padl.to_pck = {1}", sr.CODUTE, padl.to_pck);

                            padl.to_ack = byObjsInfoCopy[index++];
                            LoggerManager.Debug("PDR:{0} padl.to_ack = {1}", sr.CODUTE, padl.to_ack);

                            padl.segm = (ushort)UintHelper.ByteArrToUInt(byObjsInfoCopy, index, 2);
                            index = index + 2;
                            LoggerManager.Debug("PDR:{0} padl.segm = {1}", sr.CODUTE, padl.segm);

                            padl.dump();
                        }
                        else
                        {
                            //Il qualificatore e' 0xFF;
                            LoggerManager.Warn("PDR:{0} Il qualificatore e' 0xFF", sr.CODUTE, sr.CODUTE);
                            return false;
                        }
                    }
                    else
                    {
                        //ObjectId errato.
                        LoggerManager.Warn("PDR:{0} L'ObjectId non e' quello giusto (9.5.0)", sr.CODUTE);
                        return false;
                    }
                }
                else
                {
                    //Mi viene restituito qualcosa di diverso da qualificatore e valore.
                    LoggerManager.Warn("PDR:{0} Il type quello giusto (0x03: qualificatore + valore)", sr.CODUTE);
                    return false;
                }
            }
            else
            {
                //Mi viene restituito piu' di un oggetto. qualcosa non va
                LoggerManager.Warn("PDR:{0} Arriva un numero di oggetti diverso da 1", sr.CODUTE);
                return false;
            }
            return true;
        }

        public bool groupAckExamin(CtrPacket answPack, ref dwldGroupAckResult ackResult)
        {
            ackResult.wLastSegmReceived = 0;
            bool retVal = false;

            CTRQ_AckDwldPkt ackPack = new CTRQ_AckDwldPkt(answPack.packetData);

            LoggerManager.Debug("*XX* ackPack.ackCode = {0}", ackPack.ackCode);
            LoggerManager.Debug("*XX* ackPack.functCode = {0}", ackPack.functCode);

            for (int i = 0; i < 4; i++)
            {
                LoggerManager.Debug("*XX* ackPack.byIdentify[{0}] = {1}", i, ackPack.getByIdentifyElementAtIndex(i));
            }

            LoggerManager.Debug("*XX* ackPack.byGruppoS = {0}", ackPack.byGruppoS);
            LoggerManager.Debug("*XX* ackPack.byGruppoR = {0}", ackPack.byGruppoR);

            //PROVVISORIO: In attesa che IGS corregga l'errore di scrittura degli identificativi dei segmenti correttamente ricevuti: controllo 8
            //posizioni anche se ho mandato meno di 8 segmenti. Quando l'errore verra' corretto dovro' controllare byGruppoS posizioni
            //for (int i = 0; i < ackPack.byGruppoS; i++)
            for (int i = 0; i < 8; i++)
            {
                LoggerManager.Debug("Segmento {0} ricevuto correttamente.", UintHelper.SwapUshort(ackPack.getWSegmentiElementAtIndex(i)));
                ackResult.wSegments[i] = UintHelper.SwapUshort(ackPack.getWSegmentiElementAtIndex(i));
                if (UintHelper.SwapUshort(ackPack.getWSegmentiElementAtIndex(i)) > ackResult.wLastSegmReceived)
                {
                    ackResult.wLastSegmReceived = UintHelper.SwapUshort(ackPack.getWSegmentiElementAtIndex(i));
                }
            }

            LoggerManager.Debug("Ultimo segmento ricevuto correttamente: {0}", ackResult.wLastSegmReceived);


            if ((ackPack.ackCode == 0x30) &&
               (ackPack.functCode == 0x24))
            {
                //aggiungere un controllo sulla identify
                ackResult.byGruppoR = ackPack.byGruppoR;
                retVal = true;
            }
            return retVal;
        }

        protected virtual string IPPTbyteToString(byte ippt)
        {
            string strIPPT = string.Empty;
            if ((ippt >= 0x00) && (ippt <= 0x07))
            {
                //restituisco il protocollo (Se aumentano usare il dizionario)
                switch (ippt)
                {
                    case 0x00:
                        strIPPT = "Non definito";
                        break;

                    case 0x01:
                        strIPPT = "TCP";
                        break;

                    case 0x02:
                        strIPPT = "UDP";
                        break;

                    case 0x03:
                        strIPPT = "FTP";
                        break;

                    case 0x04:
                        strIPPT = "SMTP";
                        break;

                    case 0x05:
                        strIPPT = "HTTP";
                        break;

                    case 0x06:
                        strIPPT = "Riservato";
                        break;

                    case 0x07:
                        strIPPT = "POP3";
                        break;
                }
            }
            else if ((ippt >= 0x08) && (ippt <= 0x1F))
            {
                strIPPT = "Riservato";
            }
            else if ((ippt >= 0x20) && (ippt <= 0x7F))
            {
                strIPPT = "Disponibile";
            }
            else if ((ippt >= 0x80) && (ippt <= 0xFF))
            {
                strIPPT = "Riservato";
            }
            return strIPPT;
        }

        protected override bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.SacReferences == null)
                sr.ConfigurazioneCorrente.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

            switch (byObjsInfo[ix])
            {
                case 0: //empty object
                    ix += 15;
                    return true;

                case 4:
                    sacReference.Tipo = Tipo.Gprs;
                    ix++;
                    sacReference.IPPT = IPPTbyteToString(byObjsInfo[ix++]);
                    byte[] bytesIpAddress = new byte[4];
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    sacReference.IP = new IPAddress(bytesIpAddress).ToString();
                    ix += 4;
                    sacReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
                    ix += 9;
                    break;

                case 2:
                    sacReference.Tipo = Tipo.Sms;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    break;

                case 5:
                    sacReference.Tipo = Tipo.Gsm;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Sac Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    ix += 15;
                    return false;
            }

            sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} - dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected override bool DatiConfigurazioneGetServerReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.ServerReferences == null)
                sr.ConfigurazioneCorrente.ServerReferences = new ServerReferenceGroup();

            ServerReferenceGroupEntry serverReference = new ServerReferenceGroupEntry();

            byte[] bytesIpAddress = new byte[4];
            string ipAdd = string.Empty;
            byte IPPT = 0;
            //bool ipFisso = false;

            serverReference.Tipo = (ServRefType)byObjsInfo[ix];
            //switch (byObjsInfo[ix])
            switch (serverReference.Tipo)
            {
                case ServRefType.Nessuno: //empty object
                    ix += 22;
                    return true;

                case ServRefType.PSTN:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo PSTN: numtel = {1}", sr.CODUTE, serverReference.NumTel), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case ServRefType.GsmSms:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo GSM ed SMS: numtel = {1}", sr.CODUTE, serverReference.NumTel), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case ServRefType.SmsGsmGprs:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    IPPT = byObjsInfo[ix++];
                    if ((IPPT & 0x80) > 0)
                    {
                        IPPT = (byte)(IPPT - (byte)0x80);
                    }
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    ipAdd = new IPAddress(bytesIpAddress).ToString();
                    serverReference.IP = ipAdd;
                    ix += 4;
                    ix += 2;
                    break;

                case ServRefType.ADSL:
                    break;

                case ServRefType.ISDN:
                    break;

                case ServRefType.Ethernet:
                    break;

                case ServRefType.RouterWireless:
                    break;

                case ServRefType.RouterPLC:
                    break;

                case ServRefType.Dedicata:
                    break;

                case ServRefType.GprsTcpip:
                    break;

                case ServRefType.GsmDati:
                    break;

                case ServRefType.SMS:
                    break;

                case ServRefType.GprsTcpIPV6:
                    break;

                case ServRefType.SmsGsmGprsIPV6:
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Server Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    ix += 15;
                    return false;

            }

            sr.ConfigurazioneCorrente.ServerReferences.Entries.Add(serverReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(serverReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected override bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.WakeUpConfiguration == null)
                sr.ConfigurazioneCorrente.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.ConfigurazioneCorrente.WakeUpConfiguration;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.WakeUp);
            //uint nValLen = (uint)objProps.valLength;

            strategyWindow.DON = (int)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
            ix += 2;
            strategyWindow.DOFF = (int)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
            ix += 2;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} DutyCycleON = {1}", sr.CODUTE, strategyWindow.DON), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} DutyCycleOFF = {1}", sr.CODUTE, strategyWindow.DOFF), LoggerLevel.Debug, LoggerTypes.TextFile);

            byte[] bytesPeriod = new byte[4];
            Array.Copy(byObjsInfo, ix, bytesPeriod, 0, bytesPeriod.Length);
            StringBuilder sbPeriod = new StringBuilder();

            //for (byte i = 0; i < 32; i++)
            for (byte i = 0; i < 31; i++)
            {
                int x = (i % 8);
                bool b = (bytesPeriod[i / 8] & (1 << x)) != 0;
                sbPeriod.Append(b ? "1" : "0");
            }

            strategyWindow.ODAY = sbPeriod.ToString();
            ix += 4;

            //Gestione del modo
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} modo = {1}", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (int i = 0; i < 4; i++)
            {
                if ((byObjsInfo[ix] & (1 << (i + 4))) == (1 << (i + 4)))
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} DCE_{1} abilitato", sr.CODUTE, i + 1), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} DCE_{1} non abilitato", sr.CODUTE, i + 1), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }

            if ((byObjsInfo[ix] & 0x04) == 0x04)
            {
                //WUIP-OUT (GPRS)
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Modo GPRS abilitato", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            if ((byObjsInfo[ix] & 0x08) == 0x08)
            {
                //SMS o GSM
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Modo SMS abilitato", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            ix++;


            //Gestione degli orari di inizio e fine finestra per i giorni feriali e festivi
            strategyWindow.TimeON = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            strategyWindow.TimeOFF = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            //Qui considerare anche il bit 7 che indica se il sabato e' festivo o feriale
            if ((byObjsInfo[ix] & 0x80) == 0x80)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sabato festivo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                byObjsInfo[ix] = (byte)(byObjsInfo[ix] - (byte)0x80);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sabato feriale", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            strategyWindow.HTimeON = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            strategyWindow.HTimeOFF = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(strategyWindow)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        public override byte[] FormatValue(CTRObj id, string value)
        {
            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            byte[] bytes = base.FormatValue(id, value);
            string[] valueParts = value.Split(';');

            CTRObjProps props = CTRObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CTRObjType.Voluntary:
                    int sizeOfSlot = 4;
                    int maxNumOfSlots = 6;

                    int numOfSlots = Math.Min(valueParts.Length, maxNumOfSlots);
                    int numberOfBytes = 1 + maxNumOfSlots * sizeOfSlot;
                    bytes = new byte[numberOfBytes];
                    int ix = 0;
                    for (int slot = 0; slot < numOfSlots; ++slot)
                    {
                        string singleID = valueParts[slot];
                        byte[] bytesOfArgumentId = CTRObjVal.ConvertObjectIdToBytes(CTRObjVal.ParseObjectId(singleID));

                        bytes[1 + ix] = 0x53;
                        bytes[2 + ix] = bytesOfArgumentId[0];
                        bytes[3 + ix] = bytesOfArgumentId[1];
                        bytes[4 + ix] = 1;

                        ix += sizeOfSlot;
                    }
                    break;

                //Secondo CTRV8 descritto nella revisione 8-6 del 3-2011
                case CTRObjType.RifTelSACValue:
                    RifTelSACKind kind = (RifTelSACKind)Enum.Parse(typeof(RifTelSACKind), valueParts[0], false);
                    switch (kind)
                    {
                        case RifTelSACKind.GPRS:
                            bytes = new byte[1 + 15];
                            bytes[0] = 0; //qlf
                            bytes[1 + 0] = (byte)4; //Tipo del riferimento: GPRS == 4 in CTRV8
                            bytes[1 + 1] = 1; //IPPT (IP Protocol): 1 = TCP
                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, 1 + 2, 4);
                            ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            bytes[1 + 6] = (byte)((gprsPort >> 8) & 0xFF);
                            bytes[1 + 7] = (byte)(gprsPort & 0xFF);
                            break;

                        case RifTelSACKind.SMS:
                        case RifTelSACKind.GSM:
                            bytes = new byte[1 + 15];
                            bytes[0] = 0; //qlf
                            bytes[1 + 0] = (byte)2;
                            if (kind == RifTelSACKind.GSM)
                            {
                                bytes[1 + 0] = (byte)5;
                            }
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, 1 + 1, bytesSms.Length);
                            break;

                        case RifTelSACKind.DISAB:
                            bytes = new byte[1 + 15];
                            break;
                    }
                    break;

                case CTRObjType.WakeUpValue:
                    bytes = new byte[1 + 17];
                    bytes[0] = 0; //qlf

                    //duty cycle ON
                    ushort dutyOn = Convert.ToUInt16(valueParts[0], CultureInfo.InvariantCulture);
                    bytes[1] = (byte)((dutyOn >> 8) & 0xFF);
                    bytes[2] = (byte)(dutyOn & 0xFF);

                    //duty cycle OFF
                    ushort dutyOff = Convert.ToUInt16(valueParts[1], CultureInfo.InvariantCulture);
                    bytes[3] = (byte)((dutyOff >> 8) & 0xFF);
                    bytes[4] = (byte)(dutyOff & 0xFF);

                    for (int i = 0; i < 4; i++)
                    {
                        bytes[5 + i] = Convert.ToByte(valueParts[2].Substring(i * 8, 8), 2);
                    }

                    bytes[9] = Convert.ToByte(valueParts[3], 2);


                    int vpIndex = 4;
                    byte ora_hd_s = 0;

                    //Sabato feriale o festivo.
                    if (valueParts[vpIndex++] == "SH")
                    {
                        //Sabato festivo
                        ora_hd_s = (byte)128;
                    }
                    //ora INIZIO giorno feriale, minuti INIZIO giorno feriale
                    bytes[10] = Convert.ToByte(valueParts[vpIndex++]);
                    bytes[11] = Convert.ToByte(valueParts[vpIndex++]);

                    //ora FINE giorno feriale, minuti FINE giorno feriale
                    bytes[12] = Convert.ToByte(valueParts[vpIndex++]);
                    bytes[13] = Convert.ToByte(valueParts[vpIndex++]);

                    //ora INIZIO giorno festivo, minuti INIZIO giorno festivo
                    bytes[14] = (byte)(ora_hd_s + Convert.ToByte(valueParts[vpIndex++]));
                    bytes[15] = Convert.ToByte(valueParts[vpIndex++]);

                    //ora FINE giorno festivo, minuti FINE giorno festivo
                    bytes[16] = Convert.ToByte(valueParts[vpIndex++]);
                    bytes[17] = Convert.ToByte(valueParts[vpIndex++]);
                    break;

                case CTRObjType.Key_Mabagement:
                    //non devo mettere il primo byte a 0 nelle execute
                    //1) Qui sarebbe necessario un controllo sulla sunghezza della chiave che deve essere una stringa di 32 caratteri.
                    //2) Per il momento modifico solo la KeyC_0
                    bytes = new byte[80];
                    for (int i = 0; i < 16; i++)
                    {
                        bytes[i] = (byte)int.Parse(value.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    }
                    for (int i = 16; i < 80; i++)
                    {
                        bytes[i] = (byte)0xFF;
                    }
                    break;

                case CTRObjType.Bin1Bin1Bin1Bin1x:  //8 valori decimali su 4 bit (0..15) 
                    {                               //numero e tipo batterie per i 4 moduli. Ad es. 1;1;2;2;15;15;3;3
                        bytes = new byte[4];
                        for (int i = 0; i < 4; i++)
                            bytes[i] = (byte)((byte.Parse(valueParts[i * 2]) << 4) | byte.Parse(valueParts[i * 2 + 1]));
                    }
                    break;


                //In realtà questa gestione va bene solo per l'oggetto inbound E.0.1
                case CTRObjType.TimeMdsWithoutQlf:
                    bytes = formatInboundCommand(value);
                    break;

                //Comando Valvola. Descritto in appendice B al CTRV20 def 5-2013
                case CTRObjType.ValveCommand:
                    bytes = formatValveCommand(valueParts);
                    break;

                case CTRObjType.GrpsDCE:
                    bytes = formatAPNCommand(valueParts);
                    break;
            }
            return bytes;
        }

        #region formattazione pacchetti per comando modifica finestra inbound

        //protected virtual byte[] formatInboundCommand(string value)
        //{
        //    byte[] bytes = null;
        //    if (value == "disabilita")
        //    {
        //        bytes = new byte[1 + 5];
        //        bytes[0] = 0; //qlf
        //        bytes[1] = 0; //Mese 
        //        bytes[2] = 0; //intervallo 
        //        bytes[3] = 0; //intervallo
        //        bytes[4] = 1; //Ciclico
        //        bytes[5] = 3; //numero di retry
        //    }
        //    else
        //    {
        //        string[] valueParts = value.Split(';');
        //        //tipo;durata;O_start;M_start;S_start;O_end;M_end;S_end
        //        bool parsed = false;

        //        bytes = new byte[1 + 5];
        //        bytes[0] = 0;//qlf

        //        //Faccio la richiesta tutti i giorni
        //        bytes[1] = 41;

        //        string fixedRandom = valueParts[0].ToLower();
        //        if (fixedRandom == "r")
        //        {
        //            bytes[2] = 0xFF;
        //            bytes[3] = 0xFF;
        //        }
        //        else if (fixedRandom == "f")
        //        {
        //            double dHourStart = 0;
        //            double dMinutesStart = 0;
        //            double dSecondsStart = 0;
        //            DateTime ofg = DateTime.Today.AddHours(TimeZoneHelper.OFG_STANDARD_GAS.Hours);
        //            LoggerManager.GetInstance().Write(string.Format("ofg = {0}", ofg), LoggerLevel.Debug, LoggerType.TextFile);

        //            parsed = double.TryParse(valueParts[2], out dHourStart);
        //            parsed = parsed && double.TryParse(valueParts[3], out dMinutesStart);
        //            parsed = parsed && double.TryParse(valueParts[4], out dSecondsStart);

        //            if (parsed)
        //            {
        //                DateTime timeStart = DateTime.Today.AddHours(dHourStart);
        //                timeStart = timeStart.AddMinutes(dMinutesStart);
        //                timeStart = timeStart.AddSeconds(dSecondsStart);
        //                LoggerManager.GetInstance().Write(string.Format("timeStart = {0}", timeStart), LoggerLevel.Debug, LoggerType.TextFile);

        //                TimeSpan interval = timeStart.Subtract(ofg);
        //                if (interval.TotalMilliseconds < 0)
        //                {
        //                    interval = interval.Add(new TimeSpan(24, 0, 0));
        //                }
        //                LoggerManager.GetInstance().Write(string.Format("interval.TotalSeconds = {0}", interval.TotalSeconds), LoggerLevel.Debug, LoggerType.TextFile);

        //                if ((interval.TotalSeconds >= 0) && (interval.TotalSeconds <= 86400))
        //                {
        //                    ushort usInterval = (ushort)interval.TotalSeconds;
        //                    bytes[2] = (byte)((usInterval >> 8) & 0xFF);
        //                    bytes[3] = (byte)(usInterval & 0xFF);
        //                }
        //                else
        //                {
        //                    LoggerManager.GetInstance().Write(string.Format("Intervallo superiore alle 24 ore = {0}", value), LoggerLevel.Debug, LoggerType.TextFile);
        //                    bytes[2] = 0xFF;
        //                    bytes[3] = 0xFF;
        //                }

        //                //metodo 1 byte: metto CICLICO da codice
        //                bytes[4] = 1;

        //                //numero retry 1 byte //metto 3 da codice
        //                bytes[5] = 3;
        //            }
        //            else
        //            {
        //                LoggerManager.GetInstance().Write(string.Format("Stringa malformata = {0}", value), LoggerLevel.Debug, LoggerType.TextFile);
        //                bytes = null;
        //            }
        //        }
        //        else
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("Stringa malformata = {0}", value), LoggerLevel.Debug, LoggerType.TextFile);
        //            bytes = null;
        //        }
        //    }
        //    return bytes;
        //}


        protected virtual byte[] formatInboundCommand(string value)
        {
            CallingWindow[] cwArray = CommonCommandsDecoder.extractCallingWindowArray(value);
            return buildInboundPacketData(cwArray);
        }

        protected byte[] buildInboundPacketData(CallingWindow[] cwArray)
        {
            byte[] bytes = null;
            //Nel CTR posso dare una sola finestra di chiamata, quindi dovrei scartare tutti i comandi che hanno più di una finestra.
            //In realtà accetto anche comandi che abbiano più di una finestra di chiamata (2 o 3), il significato di questi comandi 
            //non sarà quello di impostare più finestre, ma sarà quello di leggere l'intervallo tra le due finestre ed impostarlo come 
            //periodicità della finestra all'interno del mese.
            if ((cwArray == null) || (cwArray.Length == 0))
            {
                LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                return bytes;
            }

            if (cwArray.Length == 1)
            {
                bytes = buildEveryDayInboundPacketData(cwArray[0]);
            }
            else
            {
                bytes = buildPeriodicInboundPacketData(cwArray);
            }

            return bytes;
        }

        protected byte[] buildEveryDayInboundPacketData(CallingWindow cw)
        {
            //In questo caso anno, mese, giorno e giorno della settimana devono avere tutti la wildcard. 
            if ((cw.anno_start != 0xFFFF) || (cw.mese_start != 0xFF) || (cw.giorno_start != 0xFF) || (cw.giornoSettimana_start != 0xFF))
            {
                LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                return null;
            }
            return buildInboundPacketDataBytes(cw, 1);
        }

        protected byte[] buildPeriodicInboundPacketData(CallingWindow[] cwArray)
        {
            //byte[] bytes = null;
            int i = 0;

            //In questo caso anno e mese devono avere la wildcard. 
            for (i = 0; i < cwArray.Length; i++)
            {
                if ((cwArray[i].anno_start != 0xFFFF) || (cwArray[i].mese_start != 0xFF))
                {
                    LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                    return null;
                }
            }

            //Do' per scontato che le finestre siano in ordine.
            int period = cwArray[1].giorno_start - cwArray[0].giorno_start;
            if (period < 0)
            {
                LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                return null;
            }

            int newPeriod;
            for (i = 2; i < cwArray.Length; i++)
            {
                newPeriod = cwArray[i].giorno_start - cwArray[i - 1].giorno_start;
                if (newPeriod != period)
                {
                    LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                    return null;
                }
            }

            return buildInboundPacketDataBytes(cwArray[0], (byte)period);
        }

        protected byte[] buildInboundPacketDataBytes(CallingWindow cw, byte period)
        {
            byte[] bytes = new byte[1 + 5];
            bytes[0] = 0;//qlf

            //Faccio la richiesta tutti i giorni
            bytes[1] = (byte)(0x40 + period);

            if (cw.tipo == 'R' || cw.tipo == 'r')
            {
                bytes[2] = 0xFF;
                bytes[3] = 0xFF;
            }
            else if (cw.tipo == 'F' || cw.tipo == 'f')
            {
                DateTime ofg = DateTime.Today.AddHours(TimeZoneHelper.OFG_STANDARD_GAS.Hours);
                LoggerManager.GetInstance().Write(string.Format("ofg = {0}", ofg), LoggerLevel.Debug, LoggerTypes.TextFile);

                DateTime timeStart = DateTime.Today.AddHours(cw.ora_start);
                timeStart = timeStart.AddMinutes(cw.minuti_start);
                timeStart = timeStart.AddSeconds(cw.secondi_start);
                LoggerManager.GetInstance().Write(string.Format("timeStart = {0}", timeStart), LoggerLevel.Debug, LoggerTypes.TextFile);

                TimeSpan interval = timeStart.Subtract(ofg);
                if (interval.TotalMilliseconds < 0)
                {
                    interval = interval.Add(new TimeSpan(24, 0, 0));
                }
                LoggerManager.GetInstance().Write(string.Format("interval.TotalSeconds = {0}", interval.TotalSeconds), LoggerLevel.Debug, LoggerTypes.TextFile);

                if ((interval.TotalSeconds >= 0) && (interval.TotalSeconds <= 86400))
                {
                    ushort usInterval = (ushort)interval.TotalSeconds;
                    bytes[2] = (byte)((usInterval >> 8) & 0xFF);
                    bytes[3] = (byte)(usInterval & 0xFF);
                }
                else
                {
                    //LoggerManager.GetInstance().Write(string.Format("Interval too long: more than 24 hours"), LoggerLevel.Debug, LoggerType.TextFile);
                    //bytes[2] = 0xFF;
                    //bytes[3] = 0xFF;

                    LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                    return null;
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("Wrong command format"), LoggerLevel.Error, LoggerTypes.TextFile);
                return null;
            }

            //metodo 1 byte: metto CICLICO da codice
            bytes[4] = 1;

            //numero retry 1 byte //metto 3 da codice
            bytes[5] = 3;

            return bytes;
        }

        #endregion

        #region formattazione pacchetti per comando controllo valvola

        protected virtual byte[] formatValveCommand(string[] valueParts)
        {
            byte[] bytes = null;
            if (isWellFormattedValveCommand(valueParts))
            {
                switch (valueParts[0].ToUpper())
                {
                    case "NC":
                        //Comando non definito
                        bytes = formatNCValveCommand();
                        break;

                    case "CC":
                        //Comando di chiusura
                        bytes = formatCCValveCommand(valueParts);
                        break;

                    case "AR":
                        //Abilirazione alla riapertura
                        bytes = formatARARPValveCommand(valueParts);
                        break;

                    case "CAP":
                        //Chiusura ed abilitazione alla riapertura con password
                        bytes = formatCAPValveCommand(valueParts);
                        break;

                    case "ARP":
                        //Abilittazione alla riapertura previa l'introduzione di password
                        bytes = formatARARPValveCommand(valueParts);
                        break;

                    case "AN":
                        //Annullamento comando precedente
                        bytes = formatANValveCommand();
                        break;

                    default:
                        LoggerManager.GetInstance().Write(string.Format("Tipo di comando valvola non valido: {0}", valueParts[0]), LoggerLevel.Warning, LoggerTypes.TextFile);
                        bytes = null;
                        break;
                }
            }

            return bytes;
        }

        protected virtual bool isWellFormattedValveCommand(string[] valueParts)
        {
            //return ((valueParts.Length == 6)&&
            //         ((valueParts[0].Length == 2)||(valueParts[0].Length == 3))&&
            //         (valueParts[1].Length == 2)&&
            //         (valueParts[2].Length == 12)&&
            //         (valueParts[3].Length == 12)&&
            //         ((valueParts[4].ToLower() == "false")||(valueParts[4].ToLower() == "true"))&&
            //         ((valueParts[5].Length > 0)&&(valueParts[5].Length <= 6)));

            if (valueParts.Length != 6)
            {
                LoggerManager.GetInstance().Write(string.Format("Numero di campi non valido: {0} invece di 6", valueParts.Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if (!((valueParts[0].Length == 2) || (valueParts[0].Length == 3)))
            {
                LoggerManager.GetInstance().Write(string.Format("Lunghezza del primo campo non valida: {0} invece di 2 o 3", valueParts[0].Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if (valueParts[1].Length != 2)
            {
                LoggerManager.GetInstance().Write(string.Format("Lunghezza del secondo campo non valida: {0} invece di 2", valueParts[1].Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if (valueParts[2].Length != 12)
            {
                LoggerManager.GetInstance().Write(string.Format("Lunghezza del terzo campo non valida: {0} invece di 12", valueParts[2].Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if (valueParts[3].Length != 12)
            {
                LoggerManager.GetInstance().Write(string.Format("Lunghezza del quarto campo non valida: {0} invece di 12", valueParts[3].Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if ((valueParts[4].ToLower() != "false") && (valueParts[4].ToLower() != "true"))
            {
                LoggerManager.GetInstance().Write(string.Format("Parametro \"switch\" non valido: {0}. Deve essere \"true\" o \"false\" ", valueParts[4].ToLower()), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            if (!((valueParts[5].Length > 0) && (valueParts[5].Length <= 6)))
            {
                LoggerManager.GetInstance().Write(string.Format("Lunghezza del sesto campo non valida: {0} invece deve avere da 1 a 6 cifre", valueParts[5].Length), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            return true;
        }

        protected virtual byte[] getValveCmdPwd(string strPwd)
        {
            List<byte> bytesList = new List<byte>();
            uint uintPwd;
            string processString = strPwd.ToUpper();

            int fIndex = processString.IndexOf('F');
            if (fIndex > -1)
            {
                //prendo la stringa fino alla f esclusa
                processString = processString.Substring(0, fIndex);
            }

            if (UInt32.TryParse(processString, out uintPwd))
            {
                //è un numero.
                string currChar = string.Empty;
                byte currByte = 0;
                byte byteInList = 0;
                //scorro la stringa da destra verso sinistra: prendo le cifre meno significative del numero che rappresenta
                for (int i = 0; i < processString.Length; i++)
                {
                    //prendo un carattere alla volta. di sicuro c'è una cifra da 0 a 9.
                    //currChar = processString.Substring(processString.Length - 1 - i, 1);
                    currChar = processString.Substring(i, 1);

                    byte.TryParse(currChar, out currByte);

                    if (i % 2 == 0)
                    {
                        byteInList = (byte)(currByte << 4);
                    }
                    else
                    {
                        byteInList = (byte)(byteInList | currByte);
                        bytesList.Add(byteInList);
                    }
                }
                if (processString.Length % 2 != 0)
                {
                    bytesList.Add(byteInList);
                }
            }
            return bytesList.ToArray();
        }

        protected void readMotivoParameter(string strParameter, ref byte[] bytes, ref int index)
        {
            switch (strParameter.ToUpper())
            {
                case "ND":
                    //non definito
                    bytes[index++] = 0x00;
                    break;

                case "MO":
                    //morosità
                    bytes[index++] = 0x01;
                    break;

                case "CU":
                    //cambio utenza
                    bytes[index++] = 0x02;
                    break;

                case "GF": //per errore nella email a gabriele ho messo GU
                    //gestione fornitura
                    bytes[index++] = 0x03;
                    break;

                case "SI":
                    //sicurezza
                    bytes[index++] = 0x04;
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format("Motivo non valido: {0}", strParameter), LoggerLevel.Warning, LoggerTypes.TextFile);
                    bytes = null;
                    break;
            }
        }

        protected void ignoreMotivoParameter(ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                bytes[index++] = 0x00;
            }
        }

        //protected void readDataParameter(string strParameter, ref byte[] bytes, ref int index)
        //{
        //    if (bytes != null)
        //    {
        //        if (strParameter == "000000000000")
        //        {
        //            bytes[index++] = 0;
        //            bytes[index++] = 0;
        //            bytes[index++] = 0;
        //            bytes[index++] = 0;
        //            bytes[index++] = 0;
        //        }
        //        else
        //        {
        //            try
        //            {
        //                DateTime date = DateTime.ParseExact(strParameter, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
        //                bytes[index++] = (byte)(date.Year - 2000);
        //                bytes[index++] = (byte)date.Month;
        //                bytes[index++] = (byte)date.Day;
        //                bytes[index++] = (byte)date.Hour;
        //                bytes[index++] = (byte)date.Minute;
        //            }
        //            catch (Exception e)
        //            {
        //                LoggerManager.GetInstance().Write(string.Format("Eccezione: {0}", e.ToString()), LoggerLevel.Debug, LoggerType.TextFile);
        //                LoggerManager.GetInstance().Write(string.Format("Data non valida: {0}", strParameter), LoggerLevel.Debug, LoggerType.TextFile);
        //                bytes = null;
        //            }
        //        }
        //    }
        //}

        protected void readDataParameter(string strParameter, ref byte[] bytes, ref int index)
        {
            if (bytes == null)
            {
                return;
            }

            if (strParameter.Length != 12)
            {
                LoggerManager.GetInstance().Write(string.Format("Parametro data di lunghezza errata: {0}", strParameter), LoggerLevel.Warning, LoggerTypes.TextFile);
                return;
            }

            if (strParameter == "000000000000")
            {
                bytes[index++] = 0;
                bytes[index++] = 0;
                bytes[index++] = 0;
                bytes[index++] = 0;
                bytes[index++] = 0;
            }
            else
            {
                ushort year = ushort.Parse(strParameter.Substring(0, 4));
                byte month = byte.Parse(strParameter.Substring(4, 2));
                byte day = byte.Parse(strParameter.Substring(6, 2));
                byte hour = byte.Parse(strParameter.Substring(8, 2));
                byte minutes = byte.Parse(strParameter.Substring(10, 2));

                bytes[index++] = (byte)(year - 2000);
                bytes[index++] = month;
                bytes[index++] = day;
                bytes[index++] = hour;
                bytes[index++] = minutes;

                if (!((month == 0) && (day == 0)))
                {
                    //Faccio il controllo: in questo caso deve essere una data corretta.
                    try
                    {
                        DateTime date = DateTime.ParseExact(strParameter, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
                    }
                    catch (Exception e)
                    {
                        LoggerManager.GetInstance().Write(string.Format("Eccezione: {0}", e.ToString()), LoggerLevel.Warning, LoggerTypes.TextFile);
                        LoggerManager.GetInstance().Write(string.Format("Data non valida: {0}", strParameter), LoggerLevel.Warning, LoggerTypes.TextFile);
                        bytes = null;
                    }
                }
            }
        }

        protected virtual void ignoreDataParameter(ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    bytes[index++] = 0x00;
                }
            }
        }

        protected void readSwitchParameter(string strParameter, ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                bool switchValue = false;
                try
                {
                    switchValue = Boolean.Parse(strParameter);
                    bytes[index++] = switchValue ? (byte)1 : (byte)0;
                }
                catch (Exception e)
                {
                    LoggerManager.GetInstance().Write(string.Format("Eccezione: {0}", e.ToString()), LoggerLevel.Warning, LoggerTypes.TextFile);
                    LoggerManager.GetInstance().Write(string.Format("Switch non valido: {0}", strParameter), LoggerLevel.Warning, LoggerTypes.TextFile);
                    bytes = null;
                }
            }
        }

        protected void ignoreSwitchParameter(ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                bytes[index++] = 0;
            }
        }

        protected virtual void readPasswordParameter(string strParameter, ref byte[] bytes, ref int index)
        {
            byte[] pwd = getValveCmdPwd(strParameter);
            for (int i = 0; i < pwd.Length; i++)
            {
                bytes[index++] = pwd[i];
            }
        }

        protected virtual void ignorePasswordParameter(ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    bytes[index++] = 0x00;
                }
            }
        }


        protected virtual byte[] formatNCValveCommand()
        {
            byte[] bytes = new byte[16];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = 0x00;
            }
            return bytes;
        }


        protected virtual byte[] formatCCValveCommand(string[] valueParts)
        {
            //prima vedo se rispetto tutti i prerequisiti:
            byte[] bytes = null;
            if ((isWellFormattedValveCommand(valueParts)) && (valueParts[0].ToUpper() == "CC"))
            {
                bytes = new byte[16];
                int index = 0;
                bytes[index++] = 0xAA;   //comando di chiusura: 0xAA

                //motivo
                readMotivoParameter(valueParts[1], ref bytes, ref index);

                //Data di inizio
                readDataParameter(valueParts[2], ref bytes, ref index);


                //Data fine: per questo comando non è significativa: la ignoro.
                ignoreDataParameter(ref bytes, ref index);


                //switch
                readSwitchParameter(valueParts[4], ref bytes, ref index);


                //Password: per questo comando non è significativa: la ignoro.
                ignorePasswordParameter(ref bytes, ref index);

            }
            return bytes;
        }



        protected virtual byte[] formatARARPValveCommand(string[] valueParts)
        {
            //prima vedo se rispetto tutti i prerequisiti:
            byte[] bytes = null;
            if (isWellFormattedValveCommand(valueParts))
            {
                int index = 0;
                if (valueParts[0].ToUpper() == "AR")
                {
                    bytes = new byte[16];
                    bytes[index++] = 0x55;   //comando di abilitazione alla riapertura: 0x55
                }

                if (valueParts[0].ToUpper() == "ARP")
                {
                    bytes = new byte[16];
                    bytes[index++] = 0xEE;   //comando di abilitazione alla riapertura previa password: 0xEE
                }


                //motivo: l'unico motivo valido per questo comando è il non definito: ignoro quanto scritto nel file
                ignoreMotivoParameter(ref bytes, ref index);


                //Data di inizio
                readDataParameter(valueParts[2], ref bytes, ref index);


                //Data fine
                readDataParameter(valueParts[3], ref bytes, ref index);


                //switch: non ha significato per questo comando: lo ignoro
                ignoreSwitchParameter(ref bytes, ref index);


                //Password: per questo comando non è significativa: la ignoro.
                if (valueParts[0].ToUpper() == "AR")
                {
                    ignorePasswordParameter(ref bytes, ref index);
                }
                else if (valueParts[0].ToUpper() == "ARP")
                {
                    //qui devo leggere la password
                    readPasswordParameter(valueParts[5], ref bytes, ref index);
                }
                else
                {
                    bytes = null;
                }
            }
            return bytes;
        }


        protected virtual byte[] formatCAPValveCommand(string[] valueParts)
        {
            //prima vedo se rispetto tutti i prerequisiti:
            byte[] bytes = null;
            if ((isWellFormattedValveCommand(valueParts)) && (valueParts[0].ToUpper() == "CAP"))
            {
                bytes = new byte[16];
                int index = 0;
                bytes[index++] = 0xDD;   //comando di chiusura e riabilitazione alla apertura con password: 0xDD

                //motivo: l'unico motivo valido per questo comando è il non definito: ignoro quanto scritto nel file
                ignoreMotivoParameter(ref bytes, ref index);


                //Data di inizio
                readDataParameter(valueParts[2], ref bytes, ref index);


                //Data fine
                readDataParameter(valueParts[3], ref bytes, ref index);


                //switch
                readSwitchParameter(valueParts[4], ref bytes, ref index);


                //qui devo leggere la password
                readPasswordParameter(valueParts[5], ref bytes, ref index);
            }
            return bytes;
        }


        protected virtual byte[] formatANValveCommand()
        {
            byte[] bytes = new byte[16];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = 0x00;
            }
            bytes[1] = 0xFF;
            return bytes;
        }


        #endregion


        #region formattazione per comando di modifica APN

        //protected virtual byte[] formatAPNCommand(string[] valueParts)
        //{
        //    int destIndex = 0;
        //    byte[] apn = Encoding.ASCII.GetBytes(valueParts[0]);
        //    byte[] login = Encoding.ASCII.GetBytes(valueParts[1]);
        //    byte[] password = Encoding.ASCII.GetBytes(valueParts[2]);
        //    ushort gprsPort = Convert.ToUInt16(valueParts[3], CultureInfo.InvariantCulture);

        //    byte[] bytes = new byte[apn.Length + login.Length + password.Length + 3 + 2];
        //    Array.Copy(apn, 0, bytes, destIndex, apn.Length);
        //    destIndex += (apn.Length + 1);
        //    Array.Copy(login, 0, bytes, destIndex, login.Length);
        //    destIndex += (login.Length + 1);
        //    Array.Copy(password, 0, bytes, destIndex, password.Length);
        //    destIndex += (password.Length + 1);

        //    bytes[destIndex++] = (byte)((gprsPort >> 8) & 0xFF);
        //    bytes[destIndex] = (byte)(gprsPort & 0xFF);
        //    return bytes;
        //}

        //protected virtual byte[] formatAPNCommand(string[] valueParts)
        //{
        //    int numbOfStrings = valueParts.Length;
        //    if (numbOfStrings == 0)
        //        return null;

        //    int i = 0;
        //    int totLen = 0;
        //    int destIndex = 0;
        //    ushort gprsPort;
        //    byte[][] arguments = new byte[numbOfStrings][];

        //    for (i = 0; i < numbOfStrings; i++)
        //    {
        //        if (i == 3)
        //        {
        //            arguments[i] = new byte[2];
        //            gprsPort = Convert.ToUInt16(valueParts[i], CultureInfo.InvariantCulture);
        //            arguments[i][0] = (byte)((gprsPort >> 8) & 0xFF);
        //            arguments[i][1] = (byte)(gprsPort & 0xFF);
        //        }
        //        else
        //        {
        //            arguments[i] = Encoding.ASCII.GetBytes(valueParts[i]);
        //        }
        //        totLen = totLen + arguments[i].Length + 1;
        //    }

        //    //Non dimenticare un byte per il qualificatore.
        //    //Aggiungo un byte in testa per il torr. Per adesso me lo invento e lo metto a 5
        //    byte[] bytes = new byte[totLen + 2];
        //    bytes[destIndex++] = 0; //qlf
        //    bytes[destIndex++] = 5; //torr


        //    for (i = 0; i < numbOfStrings; i++)
        //    {
        //        Array.Copy(arguments[i], 0, bytes, destIndex, arguments[i].Length);
        //        destIndex += (arguments[i].Length + 1);
        //    }

        //    return bytes;
        //}

        protected virtual byte[] formatAPNCommand(string[] valueParts)
        {
            int numbOfStrings = valueParts.Length;
            if (numbOfStrings == 0)
                return null;

            int i = 0;
            int totLen = 0;
            int destIndex = 0;
            byte[][] arguments = new byte[numbOfStrings][];

            for (i = 0; i < numbOfStrings; i++)
            {
                if (!string.IsNullOrEmpty(valueParts[i]))
                {
                    arguments[i] = Encoding.ASCII.GetBytes(valueParts[i]);
                    totLen = totLen + arguments[i].Length + 1;
                }
                else
                {
                    break;
                }
            }

            //Non dimenticare un byte per il qualificatore.
            //Aggiungo un byte in testa per il torr. Per adesso me lo invento e lo metto a 5
            byte[] bytes = new byte[totLen + 2];
            bytes[destIndex++] = 0; //qlf
            bytes[destIndex++] = 5; //torr


            for (i = 0; i < numbOfStrings; i++)
            {
                if (arguments[i] != null)
                {
                    Array.Copy(arguments[i], 0, bytes, destIndex, arguments[i].Length);
                    destIndex += (arguments[i].Length + 1);
                }
                else
                {
                    break;
                }
            }

            return bytes;
        }

        #endregion

        protected override bool GPRSDceGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                ((TerminaleExtraInfo)sr.InternalInfo).gprsDce = new GprsDce();

                try
                {
                    byte search = 0;
                    byte begin = ix;
                    ix++; //Salto il primo byte che non fa parte dell'APN
                    int indexEndAPN = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.Apn = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndAPN - ix).Trim();
                    ix = (byte)(indexEndAPN + 1);

                    int indexEndUser = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.User = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndUser - ix).Trim();
                    ix = (byte)(indexEndUser + 1);

                    int indexEndPass = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.Password = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndPass - ix).Trim();
                    //ix = (byte)(indexEndPass + 1);
                    ix = (byte)(begin + 111);
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto GPRSDCE", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce = null;
                    return false;
                }
            }
            return true;
        }
    }
}