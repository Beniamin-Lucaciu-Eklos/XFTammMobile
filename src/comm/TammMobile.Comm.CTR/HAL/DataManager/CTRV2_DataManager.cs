using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public class CTRV2_DataManager : CTR_DataManager
    {
        public CTRV2_DataManager()
        {
        }

        public override bool EstraiDati(object dataPack, StrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;
            bool rc = false;

            if (ctrPack.byStruct >= 0x01 && ctrPack.byStruct <= 0x4F)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati tabella", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                rc = EstraiDatiTable(ctrPack, sr);
            }
            else if (ctrPack.byStruct > 0x4F && ctrPack.byStruct <= 0x55)
            {
                switch (ctrPack.byStruct)
                {
                    case (byte)CTRStruct.Array:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati array", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiArray(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.ArrayEV:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati array_ev", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiArrayVoluntaryEvent(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.Trace:
                        if (ctrPack.byFunct == (byte)CTRFunction.Answer)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati trace({1:x2})", sr.CODUTE, (byte)CTRFunction.Answer), LoggerLevel.Debug, LoggerTypes.TextFile);
                            rc = EstraiDatiTrace(ctrPack, sr);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati trace(NON {1:x2})", sr.CODUTE, (byte)CTRFunction.Answer), LoggerLevel.Debug, LoggerTypes.TextFile);
                            rc = EstraiDatiTraceVol(ctrPack, sr);
                        }
                        break;
                    case (byte)CTRStruct.TraceC:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati trace_c", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiTraceC(ctrPack, sr);
                        break;
                    case (byte)CTRStruct.Register:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati register", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        rc = EstraiDatiRegister(ctrPack, sr);
                        break;
                    default:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} struttura {1:x2} non gestita",
                            sr.CODUTE,
                            ctrPack.byStruct),
                            LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                }
            }
            else if (ctrPack.byStruct > 0x55 && ctrPack.byStruct <= 0x7F)
            {
                //Codici riservati
            }
            else  //Da 0x80 a 0xFF codici Custom
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati custom", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                rc = EstraiDatiCustom(ctrPack, sr);
            }
            return rc;
        }

        protected virtual bool EstraiDatiCustom(CtrPacket ctrPack, StrategyResult sr)
        {
            return false;
        }

        private bool EstraiDatiArray(CtrPacket smsPack, StrategyResult sr)
        {
            ushort idObj;
            ushort indexA;
            byte countA;
            ushort codaLen;
            byte[] byObjsInfo;

            CTRQV2_ArrayAnsw packData = new CTRQV2_ArrayAnsw(smsPack.packetData);

            idObj = UintHelper.SwapUshort(packData.wIdObj);
            indexA = UintHelper.SwapUshort(packData.wIndexA);
            countA = packData.byCountA;
            codaLen = UintHelper.SwapUshort(packData.wCoda);
            byObjsInfo = packData.getByObjsInfoCopy();

            sr.InternalInfo.wNumberOfEventsInQueue = codaLen;


            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati array per ID={1:x4}, IndexA={2}, CountA={3}, CodaLen={4}", sr.CODUTE, idObj, indexA, countA, codaLen), LoggerLevel.Debug, LoggerTypes.TextFile);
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

        private bool EstraiDatiArrayVoluntaryEvent(CtrPacket smsPack, StrategyResult sr)
        {
            ushort indexEv;
            byte[] byEvtsInfo;

            CTRQ_ArrayEventAnsw packData = new CTRQ_ArrayEventAnsw(smsPack.packetData);

            indexEv = UintHelper.SwapUshort(packData.wIndexA);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} packData: PDR={1}, IndexA={2}, NEM={3}", sr.CODUTE, LogHelper.HexFormat(packData.getByPDRCopy()), indexEv, UintHelper.SwapUshort(packData.wNEM)), LoggerLevel.Warning, LoggerTypes.TextFile);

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

            CTRV2Q_TraceAnsw packDataV2 = new CTRV2Q_TraceAnsw(smsPack.packetData);

            wObjId = UintHelper.SwapUshort(packDataV2.wIdObj);
            meterTr.Period = packDataV2.byPeriod;
            anno = packDataV2.byDataStartA;
            mese = packDataV2.byDataStartM;
            giorno = packDataV2.byDataStartG;
            ora_quart = packDataV2.byDataStartHQ;
            nElem = packDataV2.byNRecords;
            byObjsInfo = packDataV2.getByObjsInfoCopy();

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
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Period {1} non valido",
                        sr.CODUTE,
                        meterTr.Period),
                        LoggerLevel.Warning, LoggerTypes.TextFile);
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
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto {1:x4} non trovato",
                    sr.CODUTE,
                    wObjId),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            //Per saltare la lettura del Totale
            meterTr.CheckTot = TMDeviceReadingValidity.SkipSavingForBug;

            meterTr.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new TMDeviceReadingValidity[nElem];
            meterTr.Fascia = new byte[nElem];
            meterTr.Valori = new double[nElem];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}",
                sr.CODUTE,
                nElem),
                LoggerLevel.Debug, LoggerTypes.TextFile);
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

            LoggerManager.GetInstance().Write("result:\n" + LogHelper.DumpObject(meterTr), LoggerLevel.Debug, LoggerTypes.TextFile);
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

            //Ma questo e' un errore? Il tipo della struttura in cui convertire i dati e' diverso dal tipo 
            //dell'oggetto creato.
            //CTRV2VolTrace packDataV2 = (CTRV2VolTrace)CTRBaseProtocol.ByteArrayToStruct(smsPack.packetData, typeof(CTRV2Q_TraceAnsw));
            //CTRV2VolTrace packDataV2 = (CTRV2VolTrace)CTRBaseProtocol.ByteArrayToStruct(smsPack.packetData, typeof(CTRV2VolTrace));
            CTRV2VolTrace packDataV2 = new CTRV2VolTrace(smsPack.packetData);

            // ora + 30 se ora estiva
            if (packDataV2.byDataServH >= 30)
            {
                packDataV2.byDataServH -= 30;
                meterTr.OraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (packDataV2.byDataServm >= 60)
            {
                packDataV2.byDataServm -= 60;
                meterTr.ShiftAttivo = true;
            }

            if (CalendarHelper.isAValidDate(packDataV2.byDataServA + 2000, packDataV2.byDataServM, packDataV2.byDataServG,
                                         packDataV2.byDataServH, packDataV2.byDataServm, 0))
            {
                meterTr.DataS = new DateTime(packDataV2.byDataServA + 2000, packDataV2.byDataServM, packDataV2.byDataServG,
                                         packDataV2.byDataServH, packDataV2.byDataServm, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.OFG = packDataV2.byOFG;
            meterTr.Diag = UintHelper.SwapUshort(packDataV2.wDiagR);
            meterTr.NEventi = UintHelper.SwapUshort(packDataV2.wNEM);
            wObjId = UintHelper.SwapUshort(packDataV2.wIdObj);
            meterTr.Period = packDataV2.byPeriod;
            anno = packDataV2.byDataRifA;
            mese = packDataV2.byDataRifM;
            giorno = packDataV2.byDataRifG;
            byObjsInfo = packDataV2.getByObjsInfoCopy();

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
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Period {1} non valido",
                        sr.CODUTE,
                        meterTr.Period),
                        LoggerLevel.Warning, LoggerTypes.TextFile);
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
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto {1:x4} non trovato",
                    sr.CODUTE,
                    wObjId),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new TMDeviceReadingValidity[nElem];
            meterTr.Fascia = new byte[nElem];
            meterTr.Valori = new double[nElem];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}",
                sr.CODUTE,
                nElem),
                LoggerLevel.Debug, LoggerTypes.TextFile);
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

        private bool EstraiDatiTraceC(CtrPacket smsPack, StrategyResult sr)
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

            CTRV2Q_TraceCAnsw packDataV2 = new CTRV2Q_TraceCAnsw(smsPack.packetData);
            // ora + 30 se ora estiva
            if (packDataV2.byDataServH >= 30)
            {
                packDataV2.byDataServH -= 30;
                meterTr.OraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (packDataV2.byDataServm >= 60)
            {
                packDataV2.byDataServm -= 60;
                meterTr.ShiftAttivo = true;
            }

            if (CalendarHelper.isAValidDate(packDataV2.byDataServA + 2000, packDataV2.byDataServM, packDataV2.byDataServG,
                                                         packDataV2.byDataServH, packDataV2.byDataServm, 0))
            {
                meterTr.DataS = new DateTime(packDataV2.byDataServA + 2000, packDataV2.byDataServM, packDataV2.byDataServG,
                                                         packDataV2.byDataServH, packDataV2.byDataServm, 0);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            meterTr.OFG = packDataV2.byOFG;
            meterTr.Diag = UintHelper.SwapUshort(packDataV2.wDiagR);
            meterTr.NEventi = UintHelper.SwapUshort(packDataV2.wNEM);
            meterTr.Period = 0;
            wObjId = UintHelper.SwapUshort(packDataV2.wIdObj);
            if (packDataV2.byDataRifG != 0)
            {
                giorno = packDataV2.byDataRifG;
            }

            if (CalendarHelper.isAValidDate(packDataV2.byDataRifA + 2000, packDataV2.byDataRifM, giorno, 0, 0, 0))
            {
                meterTr.DataRif = new DateTime(packDataV2.byDataRifA + 2000, packDataV2.byDataRifM, giorno);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }
            giorno = packDataV2.byDataRifG;

            //Fino alla working 8 NON ci sono le quantità giuste nei totalizzatori di PH e TH
            if (wObjId == (ushort)CTRObj.QbH || wObjId == (ushort)CTRObj.Qm1h)
            {
                nVal = UintHelper.SwapUint(packDataV2.dwTotalizz);
                tempVal = CTRBaseProtocol.QLFConvertVal(packDataV2.byQlfTot, nVal, 4);
                meterTr.ValoreTot = tempVal.HasValue ? tempVal.Value : 0;
                meterTr.CheckTot = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(packDataV2.byQlfTot) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTr.FasciaTot = CTRBaseProtocol.QLFGetFascia(packDataV2.byQlfTot);
            }
            else
            {
                meterTr.CheckTot = TMDeviceReadingValidity.SkipSavingForBug;
            }

            byObjsInfo = packDataV2.getByObjsInfoCopy();

            CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto {1:x4} non trovato",
                    sr.CODUTE,
                    wObjId),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write("result:\n" + LogHelper.DumpObject(meterTr), LoggerLevel.Debug, LoggerTypes.TextFile);
                return false;
            }

            meterTr.Grandezza = objProps.destNameCode;
            nValLen = (uint)objProps.valLength;
            if (giorno == 0)
            {
                meterTr.Period = 3;
                nDimArrayVal = 12;
            }
            else
            {
                //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                // non si sa distinguere tra dati orari e giornalieri
                // prospetto 11.3.4 protocollo versione 2
                meterTr.Period = 1;
                nDimArrayVal = (int)(byObjsInfo.Length / (nValLen + 1));
            }
            meterTr.Check = new TMDeviceReadingValidity[nDimArrayVal];
            meterTr.Fascia = new byte[nDimArrayVal];
            meterTr.Valori = new double[nDimArrayVal];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}",
                sr.CODUTE,
                nDimArrayVal),
                LoggerLevel.Debug, LoggerTypes.TextFile);

            for (uint i = 0, j = 0; i < nDimArrayVal; i++, j += (nValLen + 1))
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTraceC(meterTr, i, nDimArrayVal);

                byte qlf = byObjsInfo[j];
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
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

            LoggerManager.GetInstance().Write("result:\n" + LogHelper.DumpObject(meterTr), LoggerLevel.Debug, LoggerTypes.TextFile);
            sr.Trace.Add(meterTr);
            return true;
        }

        private bool EstraiDatiRegister(CtrPacket smsPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;

            CTRV2Q_RegAnsw packDataV2 = new CTRV2Q_RegAnsw(smsPack.packetData);

            byNumObj = packDataV2.byNObjs;
            byTypeAtt = packDataV2.byTypeAttr;
            byObjsInfo = packDataV2.getByObjsInfoCopy();

            return DatiRegisterGet(smsPack.byChan, byNumObj, byTypeAtt, byObjsInfo, sr);
        }

        //Spostati in CTRV2_PF_DataManager perchè custom Fiorentini
        //protected override void DatiGetFromBuffer(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: objectId = {1}", sr.CODUTE, DescrizioneCTR((ushort)objectId)), LoggerLevel.Debug, LoggerType.TextFile);
        //    switch (objectId)
        //    {
        //        case CTRObj.TotVmePf:
        //            DatiMeterInfoGet_TotVmePf(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
        //            break;

        //        default:
        //            base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
        //            break;
        //    }
        //}

        //protected void DatiMeterInfoGet_TotVmePf(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: objectId = {1}", sr.CODUTE, DescrizioneCTR((ushort)objectId)), LoggerLevel.Debug, LoggerType.TextFile);
        //    MeterReading meterRd = ExtractBinaryReading(CTRObjsInfo.GetObjProps(objectId), qlf, byTypeAtt, byObjsInfo, ref ix);
        //    DatiGet_TotVmePf(meterRd, sr);
        //}

        //private void DatiGet_TotVmePf(MeterReading meterRd, StrategyResult sr)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //    //Tra tutte le meterTrace cerco quella del PH
        //    foreach (MeterTrace trace in sr.Trace)
        //    {
        //        //Nella MeterRd non ho la datarif, quindi devo trovare un altro modo per rintracciare la trace PH in cui sostituire il totalizzatore. 
        //        //Potrei semplicemente sostituirlo in tutte le trace PH del mese corrente che hanno checkTot == Validita.Null.
        //        //Infatti se la trace non è del mese corrente non faccio nemmeno la query register di cui adesso sto gestendo la risposta, e tale risposta
        //        //va bene per tutte le trace del mese corrente, quindi posso sostituirla a tutte quelle che hanno checkTot == Validita.Null. 
        //        //Alle altre lo ho già sostituito in altro modo

        //        ////Debug
        //        //if (trace.Grandezza == OutType.PH)
        //        //{
        //        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} currTrace.DataRif.Month = {1}, currTrace.DataRif.Day = {2}, currTrace.CheckTot = {3}", 
        //        //        sr.CODUTE, trace.DataRif.Month, trace.DataRif.Day, trace.CheckTot), LoggerLevel.Debug, LoggerType.TextFile);
        //        //}
        //        ////Debug

        //        if ((trace.Grandezza == OutType.PH) &&
        //            (trace.DataRif.Year == DateTime.Today.Year) &&
        //            (trace.DataRif.Month == DateTime.Today.Month) &&
        //            (trace.CheckTot == Validita.SkipSavingForBug))
        //        {
        //            //Ho trovato la trace si cui mettere il valore
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho trovato la trace si cui mettere il valore: Datarif = {1}. Al momento il totalizzatore vale {2}", sr.CODUTE, trace.DataRif.ToString(), trace.ValoreTot),
        //                LoggerLevel.Debug, LoggerType.TextFile);
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sostituisco col valore {1} e check {2}", sr.CODUTE, meterRd.Valore, meterRd.Check),
        //                LoggerLevel.Debug, LoggerType.TextFile);
        //            trace.ValoreTot = (double)meterRd.Valore;
        //            trace.CheckTot = meterRd.Check;
        //        }
        //    }
        //    return;
        //}


        protected override bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.WakeUpConfiguration == null)
                sr.ConfigurazioneCorrente.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.ConfigurazioneCorrente.WakeUpConfiguration;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.WakeUp);
            //uint nValLen = (uint)objProps.valLength;

            strategyWindow.DON = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            strategyWindow.DOFF = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;

            //Salto gli 8 bytes per p_g_feriale
            ix += 8;

            //Salto gli 8 bytes per p_g_festivo
            ix += 8;

            strategyWindow.TimeON = byObjsInfo[8] * 3600 + byObjsInfo[9] * 60;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(strategyWindow)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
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
                    ix += 21;
                    return true;

                case 4:
                    sacReference.Tipo = Tipo.Gprs;
                    ix += 1;
                    byte[] bytesIpAddress = new byte[4];
                    ix += 14;
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    sacReference.IP = new IPAddress(bytesIpAddress).ToString();
                    ix += 4;
                    sacReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
                    ix += 2;
                    break;

                case 3:
                    sacReference.Tipo = Tipo.Gsm;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 20).Replace('\0', ' ').Trim();
                    ix += 20;
                    break;

                case 2:
                    sacReference.Tipo = Tipo.Sms;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 20).Replace('\0', ' ').Trim();
                    ix += 20;
                    break;

                default:
                    ix += 21;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Sac Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    return false;
            }

            sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected override bool DatiConfigurazioneGetVoluntary(CTRObj voluntaryObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            int profile;
            switch (voluntaryObjId)
            {
                case CTRObj.CfgSpontanee0:
                    profile = 0;
                    break;
                case CTRObj.CfgSpontanee1:
                    profile = 1;
                    break;
                case CTRObj.CfgSpontanee2:
                    profile = 2;
                    break;
                default:
                    return false;
            }
            for (int i = 1; i <= 4; i++)
            {
                VoluntaryConfiguration voluntaryConfiguration = new VoluntaryConfiguration();
                voluntaryConfiguration.Profile = profile;
                voluntaryConfiguration.StructureToTransmit = byObjsInfo[ix];
                ix++;

                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                if (nVal != 0)
                {
                    ((CTRConf)sr.ConfigurazioneCorrente).VoluntaryConfigurations.Add(voluntaryConfiguration);
                }

                voluntaryConfiguration.ObjectToTransmit = CTRObjVal.ConvertObjectIdToString((CTRObj)nVal);
                ix += 2; ;

                voluntaryConfiguration.Period = byObjsInfo[ix];
                ix++;

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(voluntaryConfiguration)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return true;
        }

        public override bool EstraiDatiTable(CtrPacket ctrPack, StrategyResult sr)
        {
            byte[] byObjsInfo;

            CTRV2Q_TableAnsw packDataV2 = new CTRV2Q_TableAnsw(ctrPack.packetData);

            byObjsInfo = packDataV2.getByTableInfoCopy();

            switch (ctrPack.byStruct)
            {
                case (byte)CTRStruct.Identif:
                    return DatiTableIdentification(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.Authent:
                    return DatiTableAuthentication(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.TableDEC:
                    return DatiTableDEC(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                case (byte)CTRStruct.TableDECF: //non metto DECF1 e DECF2: in CTRV2 non c'erano.
                    return DatiTableDECF(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);

                default:
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} struttura dati {1:x2} non gestita",
                        sr.CODUTE,
                        ctrPack.byStruct),
                        LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
            }
        }

        private bool DatiTableIdentification(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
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

            return retVal;
        }

        private bool DatiTableAuthentication(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            //Non è necessaria una meter table: non vado ad appesantire la strategyresult: prendo solo i dati che mi interessano
            bool retVal = true;
            byte ix = 0;

            //I primi 7 bytes contengono il PDR, non mi servono e li salto
            ix += 7;

            if (retVal)
            {
                byte[] dataOraLongFormat = new byte[9];
                Array.Copy(tableData, ix, dataOraLongFormat, 0, 9);
                ix += 9;
                byte dataOraIndex = 0;
                retVal = DatiClockValueGet(2, dataOraLongFormat, ref dataOraIndex, sr);
            }

            if (retVal)
            {
                byte[] oraLegale = new byte[5];
                Array.Copy(tableData, ix, oraLegale, 0, 5);
                ix += 5;
            }

            //due bytes per lo shift: non mi interessano
            ix += 2;

            //Quattro bytes per la diagnostica
            ix += 4;

            //Ora fine giorno
            ix += 1;

            //Numero di eventi in coda
            sr.InternalInfo.wNumberOfEventsInQueue = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
            ix += 2;

            //Stato del dispositivo
            sr.ConfigurazioneCorrente.StatoDispositivo = tableData[ix++];

            //Numero di canali gestiti
            ix += 1;

            //Ampiezza buffer eventi
            ix += 3;

            //Identificativo programmi tariffari
            ix += 9;

            //byte[] idSFTW = new byte[12];
            //idSFTW[0] = 0;
            //Array.Copy(tableData, ix, idSFTW, 1, 11);
            //ix += 11;
            //retVal = DatiRegisterGet(0, 1, 3, idSFTW, sr);

            if (retVal)
            {
                byte[] idSFTW = new byte[11];
                Array.Copy(tableData, ix, idSFTW, 0, 11);
                ix += 11;
                byte idSFTWIndex = 0;
                retVal = DatiMeterInfoGetIdentifSW(2, idSFTW, ref idSFTWIndex, sr);
            }

            return retVal;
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
            };

            return DatiTableDEC(byChan, byStruct, tableData, valueDefs, sr);
        }

        //protected override bool DatiTableDECF(byte byChan, byte byStruct, byte[] TableData, StrategyResult sr)
        //{
        //    byte ix;
        //    byte anno, mese, giorno, ora, minuti;
        //    ushort wDiag;
        //    ValType[] codValues;
        //    double? tempVal;

        //    codValues = new ValType[]
        //    {
        //        ValType.TotVb,
        //        ValType.TotVme,
        //        ValType.TotVme_f1,
        //        ValType.TotVme_f2,
        //        ValType.TotVme_f3,
        //        ValType.TotVcor_f1,
        //        ValType.TotVcor_f2,
        //        ValType.TotVcor_f3
        //    };
        //    byte j, qlf;
        //    uint uiVal;
        //    byte idest;

        //    MeterTableDECF meterTabDECF = new MeterTableDECF();
        //    meterTabDECF.Valori = new Val_Attr[8];
        //    meterTabDECF.Valori_pre = new Val_Attr[8];

        //    ix = 0;
        //    meterTabDECF.Channel = byChan;

        //    // PDR non utilizzato
        //    ix += 7;

        //    anno = TableData[ix++];
        //    mese = TableData[ix++];
        //    giorno = TableData[ix++];
        //    ora = TableData[ix++];
        //    minuti = TableData[ix++];
        //    // ora + 30 se ora estiva
        //    if (ora >= 30)
        //    {
        //        ora -= 30;
        //        meterTabDECF.OraEstiva = true;
        //    }
        //    // minuto + 60 se shift orario in corso
        //    if (minuti >= 60)
        //    {
        //        minuti -= 60;
        //        meterTabDECF.ShiftAttivo = true;
        //    }

        //    if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, ora, minuti, 0))
        //    {
        //        meterTabDECF.DataS = new DateTime(anno + 2000, mese, giorno, ora, minuti, 0);
        //    }
        //    else
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
        //        return false;
        //    }

        //    meterTabDECF.Tipo = TipoTable.TableDECF;

        //    wDiag = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        //    ix += 2;

        //    //Riporto la diagnostica nella MeterInfo
        //    sr.MeterInfo.DiagnosticaRidotta = (ushort)((int)sr.MeterInfo.DiagnosticaRidotta | (int)wDiag);

        //    meterTabDECF.NEventi = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        //    ix += 2;
        //    meterTabDECF.PT = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        //    ix += 2;
        //    meterTabDECF.PTpre = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
        //    ix += 2;

        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}",
        //        sr.CODUTE,
        //        codValues.Length), LoggerLevel.Debug, LoggerType.TextFile);
        //    for (j = 0; j < codValues.Length; j++)
        //    {
        //        idest = (byte)codValues[j];
        //        qlf = TableData[ix++];
        //        uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
        //        ix += 4;
        //        meterTabDECF.Valori[idest] = new Val_Attr();

        //        tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
        //        meterTabDECF.Valori[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
        //        meterTabDECF.Valori[idest].Check = !tempVal.HasValue ? Validita.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? Validita.Ok : Validita.Invalido;
        //        meterTabDECF.Valori[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori attuali : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
        //                sr.CODUTE,
        //                idest,
        //                meterTabDECF.Valori[idest].Check,
        //                meterTabDECF.Valori[idest].Fascia,
        //                meterTabDECF.Valori[idest].Valore
        //            ), LoggerLevel.Debug, LoggerType.TextFile);
        //    }

        //    anno = TableData[ix++];
        //    mese = TableData[ix++];
        //    giorno = TableData[ix++];
        //    ora = TableData[ix++];
        //    minuti = TableData[ix++];
        //    // ora + 30 se ora estiva
        //    if (ora >= 30)
        //    {
        //        ora -= 30;
        //        meterTabDECF.OraEstiva_pre = true;
        //    }
        //    // minuto + 60 se shift orario in corso
        //    if (minuti >= 60)
        //    {
        //        minuti -= 60;
        //        meterTabDECF.ShiftAttivo_pre = true;
        //    }

        //    if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, ora, minuti, 0))
        //    {
        //        meterTabDECF.DataS_pre = new DateTime(anno + 2000, mese, giorno, ora, minuti, 0);
        //    }
        //    else
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
        //        return false;
        //    }

        //    // byte del motivo di chiusura del periodo precedente, non e' descritto si salta
        //    ix++;

        //    for (j = 0; j < codValues.Length; j++)
        //    {
        //        idest = (byte)codValues[j];
        //        qlf = TableData[ix++];
        //        uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
        //        ix += 4;
        //        meterTabDECF.Valori_pre[idest] = new Val_Attr();

        //        tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
        //        meterTabDECF.Valori_pre[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
        //        meterTabDECF.Valori_pre[idest].Check = !tempVal.HasValue ? Validita.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? Validita.Ok : Validita.Invalido;
        //        meterTabDECF.Valori_pre[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
        //                sr.CODUTE,
        //                idest,
        //                meterTabDECF.Valori_pre[idest].Check,
        //                meterTabDECF.Valori_pre[idest].Fascia,
        //                meterTabDECF.Valori_pre[idest].Valore
        //        ), LoggerLevel.Debug, LoggerType.TextFile);
        //    }

        //    LoggerManager.GetInstance().Write("DatiTableDECF result:\n" + LogHelper.DumpObject(meterTabDECF), LoggerLevel.Debug, LoggerType.TextFile);
        //    sr.StTable.Add(meterTabDECF);
        //    return true;
        //}



        //CUSTOM per Fiorentini
        protected override bool DatiTableDECF(byte byChan, byte byStruct, byte[] TableData, StrategyResult sr)
        {
            byte ix;
            ushort wDiag;
            ValType[] codValues;
            double? tempVal;

            codValues = new ValType[]
            {
                ValType.TotVb,
                ValType.TotVme,
                ValType.TotVme_f1,
                ValType.TotVme_f2,
                ValType.TotVme_f3,
                //ValType.TotVcor_f1,
                //ValType.TotVcor_f2,
                //ValType.TotVcor_f3
            };
            byte j, qlf;
            uint uiVal;
            byte idest;

            MeterTableDECF meterTabDECF = new MeterTableDECF();
            meterTabDECF.Valori = new Val_Attr[8];
            meterTabDECF.Valori_pre = new Val_Attr[8];

            ix = 0;
            meterTabDECF.Channel = byChan;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!estraiDataShortTabella(TableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }
            meterTabDECF.OraEstiva = oraEstiva;
            meterTabDECF.ShiftAttivo = shift;
            meterTabDECF.DataS = date;

            meterTabDECF.Tipo = TipoTable.TableDECF;

            wDiag = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;

            //Riporto la diagnostica nella MeterInfo
            sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)wDiag);

            meterTabDECF.NEventi = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;
            meterTabDECF.PT = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;
            meterTabDECF.PTpre = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}",
                sr.CODUTE,
                codValues.Length), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (j = 0; j < codValues.Length; j++)
            {
                idest = (byte)codValues[j];
                qlf = TableData[ix++];
                uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
                ix += 4;
                meterTabDECF.Valori[idest] = new Val_Attr();

                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
                meterTabDECF.Valori[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
                meterTabDECF.Valori[idest].Check = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTabDECF.Valori[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori attuali : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        idest,
                        meterTabDECF.Valori[idest].Check,
                        meterTabDECF.Valori[idest].Fascia,
                        meterTabDECF.Valori[idest].Valore
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            // byte del motivo di chiusura del periodo precedente, non e' descritto si salta (Anche qui è prima della data)
            ix++;

            if (!estraiDataShortTabella(TableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }
            meterTabDECF.OraEstiva_pre = oraEstiva;
            meterTabDECF.ShiftAttivo_pre = shift;
            meterTabDECF.DataS_pre = date;


            for (j = 0; j < codValues.Length; j++)
            {
                idest = (byte)codValues[j];
                qlf = TableData[ix++];
                uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
                ix += 4;
                meterTabDECF.Valori_pre[idest] = new Val_Attr();

                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, 4);
                meterTabDECF.Valori_pre[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
                meterTabDECF.Valori_pre[idest].Check = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTabDECF.Valori_pre[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        idest,
                        meterTabDECF.Valori_pre[idest].Check,
                        meterTabDECF.Valori_pre[idest].Fascia,
                        meterTabDECF.Valori_pre[idest].Valore
                ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            LoggerManager.GetInstance().Write("DatiTableDECF result:\n" + LogHelper.DumpObject(meterTabDECF), LoggerLevel.Debug, LoggerTypes.TextFile);
            sr.StTable.Add(meterTabDECF);
            return true;
        }

        public override byte[] FormatValue(CTRObj id, string value)
        {
            LoggerManager.Debug("Inizio metodo");
            byte[] bytes = base.FormatValue(id, value);
            string[] valueParts = value.Split(';');

            CTRObjProps props = CTRObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CTRObjType.WakeUpValue:
                    {
                        bytes = new byte[1 + 40];

                        int i = 0;
                        int j = 1;
                        for (; i < 2; i++)
                        {
                            ushort val = Convert.ToUInt16(valueParts[i], CultureInfo.InvariantCulture);
                            bytes[j++] = (byte)((val >> 8) & 0xFF);
                            bytes[j++] = (byte)(val & 0xFF);
                        }

                        for (; i < 15; i++)
                        {
                            bytes[j++] = Convert.ToByte(valueParts[i], CultureInfo.InvariantCulture);
                        }
                    }
                    break;
            }
            return bytes;
        }

        public override void ProcessDati(StrategyResult sr)
        {
            base.ProcessDati(sr);
            removeExtraEvents(sr);
        }

        private void removeExtraEvents(StrategyResult sr)
        {
            if ((sr.Eventi == null) || (sr.Eventi.Count == 0))
            {
                return;
            }

            uint progMin = (sr.Eventi.Aggregate((a, b) => Math.Min(a.ProgressivoEvento, b.ProgressivoEvento) == a.ProgressivoEvento ? a : b)).ProgressivoEvento;
            uint progMax = (sr.Eventi.Aggregate((a, b) => Math.Max(a.ProgressivoEvento, b.ProgressivoEvento) == a.ProgressivoEvento ? a : b)).ProgressivoEvento;
            //LoggerManager.Debug("progMin = {0}, progMax = {1}");

            uint min = progMax;
            for (uint i = progMin; i <= progMax; i++)
            {
                if (sr.Eventi.Where(me => me.ProgressivoEvento == i).Count() == 0)
                {
                    //non c'è l'evento con progressivo i
                    min = Math.Min(min, i);
                }
            }

            //adesso min dovrebbe contenere il più basso dei progressivi mancanti nella lista eventi 

            List<MeterEvent> eventsToRemove = sr.Eventi.Where(me => me.ProgressivoEvento > min).ToList();

            if (eventsToRemove.Count == 0)
            {
                return;
            }

            foreach (MeterEvent me in eventsToRemove)
            {
                sr.Eventi.Remove(me);
            }
        }

    }
}
