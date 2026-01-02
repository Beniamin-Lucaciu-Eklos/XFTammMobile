using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV8_PF_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;
        public static Dictionary<byte, string> DictGuasto;

        static CTRV8_PF_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x80, "(PF) Autosincronismo");
                DictCodiciEventi.Add(0x81, "(PF) Supero portata DIG");
                DictCodiciEventi.Add(0x82, "(PF) Messaggio DIG inviato");
                DictCodiciEventi.Add(0x83, "(PF) Richiesta sospensione attività per sost. Sensori");
                DictCodiciEventi.Add(0x84, "(PF) Sostituzione sensore");
                DictCodiciEventi.Add(0x86, "(PF) calibrazione sensore T");
                DictCodiciEventi.Add(0x87, "(PF) calibrazione sensore P");
                DictCodiciEventi.Add(0x88, "(PF) calibrazione contatore");
                DictCodiciEventi.Add(0x8A, "(PF) Lekeage detected");
                DictCodiciEventi.Add(0x8B, "(PF) Config display");
                DictCodiciEventi.Add(0x8C, "(PF) Sostituzione modulo di comunicazione");
                DictCodiciEventi.Add(0x8D, "(PF) Consumo anomalo");
                DictCodiciEventi.Add(0x8E, "(PF) Stato di Fabbrica");
                DictCodiciEventi.Add(0x8F, "(PF) Ricezione di un software");
            }

            if (DictGuasto == null)
            {
                DictGuasto = new Dictionary<byte, string>();

                DictGuasto.Add(0x80, "Warm restart. Reset del microcontrollore");
                DictGuasto.Add(0x81, "Cold restart. Power On");
                DictGuasto.Add(0x82, "Mancata accensione modem");
                DictGuasto.Add(0x83, "Terminazione automa senza invio dati");
                DictGuasto.Add(0x84, "Rimozione Batteria Comunicatore");
                DictGuasto.Add(0x85, "Guasto sensore di pressione. Assenza di comunicazione con il sensore");
                DictGuasto.Add(0x86, "Guasto sensore di temperatura. Assenza di comunicazione con il sensore");
                DictGuasto.Add(0x90, "Guasto sezione di alimentazione");
                DictGuasto.Add(0x91, "Guasto circuito di sense della batteria");
            }
        }
    }

    public class CTRV8_PF_EventManager : CTRV8_EventManager
    {
        public override string GetEvDesc(byte byCode)
        {
            if (CTRV8_PF_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTRV8_PF_EventDictionaries.DictCodiciEventi[byCode];
            return base.GetEvDesc(byCode); ;
        }


        public override string GetGuasto(byte byCode)
        {
            if (CTRV8_PF_EventDictionaries.DictGuasto.ContainsKey(byCode))
                return CTRV8_PF_EventDictionaries.DictGuasto[byCode];
            //else if ((byCode >= 0x80) && (byCode <= 0xFE))
            //    return "Codice disponibile";
            //else
            //    return "Codice riservato";
            return base.GetGuasto(byCode);
        }
    }

    public class CTRV8_PF_DataManager : CTRV8_DataManager
    {
        public CTRV8_PF_DataManager()
        {
            ctrEventManager = new CTRV8_PF_EventManager();
        }

        //Questo è un workaround per richiedere il dato tot_Vme_g corretto. Il dato TotVmeG che arriva nella trace PH è sbagliato
        //Quindi si fa una richiesta apposita e lo si sostituisce.
        public bool EstraiTotVbG(CtrPacket answPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            ushort wObjId = 0;
            uint nVal, nValLen;
            int nDimArrayVal;
            double? tempVal;

            if (answPack.byStruct == (byte)CTRStruct.TraceC)
            {
                CTRQ_TraceCAnsw traceAnswer = new CTRQ_TraceCAnsw(answPack.packetData);

                //Nella specifica non è ben chiaro sel la data di riferimento della traceC giornaliera sia essere quella relativa al primo dei 15 campioni 
                //trasmessi o all'ultimo. Sembrerebbe che sia la data relativa all'ULTIMO campione trasmesso. 
                //Lo si capisce dal prospetto 11.3.4 dove si dice che l'intervallo trasmesso va da Giorno-14 a Giorno(g). Cio' significa che se io 
                //faccio una query traceC con data riferimento OGGI dovrei ottenere una risposta con data di riferimento OGGI ed i 15 campioni presi
                //negli ultimi 15 giorni COMPRESO OGGI (e questo mi torna poco, vorrebbe dire che per "campione di oggi" si intende quello chiuso 
                //alle 5.59 di stamattina).

                DateTime traceAnswerDataRif;
                if (CalendarHelper.isAValidDate(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, traceAnswer.byDataRifG, 0, 0, 0))
                {
                    traceAnswerDataRif = new DateTime(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, traceAnswer.byDataRifG);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data RIF", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }

                //DateTime shiftedTraceAnswerDataRif = traceAnswerDataRif.AddDays(14);
                //LoggerManager.GetInstance().Write(string.Format("PDR:{0} traceAnswerDataRif = {1}", sr.CODUTE, traceAnswerDataRif.ToString()), LoggerLevel.Warning, LoggerType.TextFile);
                //LoggerManager.GetInstance().Write(string.Format("PDR:{0} shiftedTraceAnswerDataRif = {1}", sr.CODUTE, shiftedTraceAnswerDataRif.ToString()), LoggerLevel.Warning, LoggerType.TextFile);

                byObjsInfo = traceAnswer.getByObjsInfoCopy();
                wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
                CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
                if (objProps == null)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto {1:x4} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }

                nValLen = (uint)objProps.valLength;
                nDimArrayVal = 15;  //Da specifica la trace giornaliera ha 15 valori a partire dal piu' vecchio.


                TMDeviceReadingValidity[] checkArray = new TMDeviceReadingValidity[nDimArrayVal];

                byte[] fascia = new byte[nDimArrayVal];
                double[] Valori = new double[nDimArrayVal];

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}", sr.CODUTE, nDimArrayVal), LoggerLevel.Debug, LoggerTypes.TextFile);

                for (uint i = 0, j = 0; i < nDimArrayVal; i++, j += (nValLen + 1))
                {
                    byte qlf = byObjsInfo[j];
                    nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                    tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                    Valori[i] = tempVal.HasValue ? tempVal.Value : 0;
                    checkArray[i] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                    fascia[i] = CTRBaseProtocol.QLFGetFascia(qlf);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori di TotVbG : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                            sr.CODUTE, i, checkArray[i], fascia[i], Valori[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
                }

                //LoggerManager.GetInstance().Write(string.Format("PDR:{0} shiftedTraceAnswerDataRif = {1}", sr.CODUTE, shiftedTraceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerType.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} traceAnswerDataRif = {1}", sr.CODUTE, traceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
                foreach (MeterTrace mt in sr.Trace)
                {
                    if (mt.Grandezza == OutType.QbH)
                    {
                        //if (mt.DataRif == shiftedTraceAnswerDataRif)
                        if (mt.DataRif == traceAnswerDataRif)
                        {
                            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} sostituisco checkTot = {1}, valoreTot = {2} nella meterTrace PH per il giorno {3}", sr.CODUTE, checkArray[14], Valori[14], shiftedTraceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerType.TextFile);
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} sostituisco checkTot = {1}, valoreTot = {2} nella meterTrace PH per il giorno {3}", sr.CODUTE, checkArray[14], Valori[14], traceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
                            mt.CheckTot = checkArray[14];
                            mt.ValoreTot = Valori[14];
                        }
                    }
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Struttura sbagliata: la struttura 0x{1:x2} non è una TRACE_C", sr.CODUTE, answPack.byStruct),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
            }
            return true;
        }


        //In totalizzatore delle traceC QbH è sbagliato e deve essere sovrascritto, 
        //ma voglio inizializzarlo a 0/Null per proteggermi da errori nel caso in cui la 
        //sovrascrittura non riesca.
        protected override void modifyTotalizer(MeterTrace mt)
        {
            if (mt.Grandezza == OutType.QbH)
            {
                //LoggerManager.GetInstance().Write(string.Format("Metto valoretot == 0 e checktot = null per la metertrace {0} con data rif {1}", mt.Grandezza, mt.DataRif.ToString()), LoggerLevel.Information, LoggerType.TextFile);
                mt.ValoreTot = 0;
                mt.CheckTot = TMDeviceReadingValidity.Null;
            }
        }

        protected override bool DatiMeterInfoGetAll_PA(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.AllPa);
            uint nValLen = (uint)objProps.valLength;
            MeterInfo meterInfo = sr.MeterInfo != null ? sr.MeterInfo : new MeterInfo();
            if ((byTypeAtt & 0x02) != 0)
            {
                //Prima di convertire in ASCII estraggo la VF
                meterInfo.VF = decodeVF(byObjsInfo, (byte)(ix + 12 + 5 + 4));

                asciiOnly(ref byObjsInfo, ix, 12 + 5 + 4 + 6 + 3 + 4);
                meterInfo.CCODE = Encoding.ASCII.GetString(byObjsInfo, ix, 12).Trim();
                ix += 12;
                meterInfo.CIA = Encoding.ASCII.GetString(byObjsInfo, ix, 5).Trim();
                meterInfo.ByteCIA = new byte[5];
                Array.Copy(byObjsInfo, ix, meterInfo.ByteCIA, 0, 5);
                ix += 5;
                //meterInfo.CCA = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                ix += 4;
                //meterInfo.VF = decodeVF(byObjsInfo, ix);
                ix += 6;
                meterInfo.CAP = Encoding.ASCII.GetString(byObjsInfo, ix, 3).Trim();
                ix += 3;
                //meterInfo.VS_PRO = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                ix += 4;
                //meterInfo.SYNCT = byObjsInfo[ix++];
                ix++;
            }
            if ((byTypeAtt & 0x04) != 0)
                ix++;
            if ((byTypeAtt & 0x08) != 0)
                ix += (byte)nValLen;
            sr.MeterInfo = meterInfo;
            this.meterInfo = meterInfo;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(meterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        //Per gestire il fatto che l'HM25 codifica la VF in modo tutto suo.
        //protected string decodeVF(byte[] byObjsInfo, byte ix)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append((byObjsInfo[ix + 2] / 10).ToString());
        //    sb.Append(".");
        //    sb.Append((byObjsInfo[ix + 2] % 10).ToString());
        //    sb.Append(".");
        //    sb.Append(byObjsInfo[ix + 3].ToString());
        //    sb.Append("/");
        //    sb.Append((byObjsInfo[ix + 4] / 10).ToString());
        //    sb.Append(".");
        //    sb.Append((byObjsInfo[ix + 4] % 10).ToString());
        //    sb.Append(".");
        //    sb.Append(byObjsInfo[ix + 5].ToString());
        //    return sb.ToString();
        //}

        protected string decodeVF(byte[] byObjsInfo, byte ix)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(byObjsInfo[ix + 2].ToString());
            sb.Append(".");
            sb.Append(byObjsInfo[ix + 3].ToString());
            sb.Append(".");
            sb.Append(byObjsInfo[ix + 4].ToString());
            sb.Append(".");
            sb.Append(byObjsInfo[ix + 5].ToString());
            return sb.ToString();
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
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge1: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);

            //M2 Modulo conversione
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge2 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge2: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);


            //Modulo datalogger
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
                case CTRObj.CustomA001Object:
                    DiagCorrentePrivataGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.Custom9700Object:
                    DiscoGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.CustomA006Object:
                case CTRObj.CustomA007Object:
                    CCIDGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.ModemStatus:
                    StatoModemGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = true;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Format("Evento custom 0x{0:X2} Fiorentini V8", eventCode);
        }

        public override void ProcessDiag(ushort DiagMask, List<MeterDiag> DiagList)
        {
            base.ProcessDiag(DiagMask, DiagList);

            if ((DiagMask & 0x4000) != 0)
            {
                DiagList.Add(MeterDiag.LowBattery);    //Batteria modulo comunicazione
            }

            if ((DiagMask & 0x8000) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);   //Guasto modem
            }
        }

        public virtual void ProcessDiagPrivata(ushort DiagMask, ushort DiagMaskPrivata, List<MeterDiag> DiagList)
        {
            ProcessDiag(DiagMask, DiagList);

            if ((DiagMaskPrivata & 0x100) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);       //Consumo energetico anomalo
            }

            if ((DiagMaskPrivata & 0x200) != 0)
            {
                DiagList.Add(MeterDiag.PerditaRilevata);       //Gestione leakage
            }

            if ((DiagMaskPrivata & 0x400) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);           //Base_dei_dati_corrotta
            }

            if ((DiagMaskPrivata & 0x800) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);      //Guasto sensore ottico
            }

            if ((DiagMaskPrivata & 0x1000) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);       //Sequenza_encoder_non_coerente
            }

            if ((DiagMaskPrivata & 0x2000) != 0)
            {
                DiagList.Add(MeterDiag.GuastoAlimentazione);
            }
        }

        protected virtual bool DiagCorrentePrivataGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: Attenzione usata per implementare la diagcorrente sul palmare
                ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente = new List<MeterDiag>();
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrentePrivata = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                    ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ProcessDiagPrivata(((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente.Value, ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrentePrivata.Value, ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente);
                    ix += 2;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica della Diagnostica Corrente(formato ridotto)", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    sr = null;//Impossibile convertire il valore Null in 'ushort' perché è un tipo di valore non nullable
                    return false;
                }
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} DiagCorrente (formato ridotto) = {1}", sr.CODUTE, sr.InternalInfo.DiagnosticaRidotta), LoggerLevel.Debug, LoggerTypes.TextFile);

            return true;
        }

        protected virtual bool DiscoGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).disco = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                    ix += 4;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto Costum: Disco", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).disco = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool CCIDGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).CCID = Encoding.ASCII.GetString(byObjsInfo, ix, 20).Replace('\0', ' ').Trim();
                    ix += 20;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto Costum: Disco", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).disco = null;
                    return false;
                }
            }
            return true;
        }
    }
}
