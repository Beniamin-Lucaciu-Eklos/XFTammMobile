using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV8_IGS_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;
        public static Dictionary<byte, string> DictProfilo;
        public static Dictionary<byte, string> DictBoot;

        static CTRV8_IGS_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x80, "(IGS) DL155 Restart");
                DictCodiciEventi.Add(0x81, "(IGS) Rilevato nuovo correttore");
                DictCodiciEventi.Add(0x82, "(IGS) Errore di comunicazione con correttore");
            }

            if (DictProfilo == null)
            {
                DictProfilo = new Dictionary<byte, string>();

                DictProfilo.Add(0x00, "Amministratore");
                DictProfilo.Add(0x01, "Profilo 1");
                DictProfilo.Add(0x02, "Profilo 2");
                DictProfilo.Add(0x03, "Profilo 3");
                DictProfilo.Add(0x04, "Profilo 4");
                DictProfilo.Add(0x05, "Locale");
            }

            if (DictBoot == null)
            {
                DictBoot = new Dictionary<byte, string>();

                DictBoot.Add(0x00, "Codice riservato");
                DictBoot.Add(0x01, "Anomalia hardware");
                DictBoot.Add(0x02, "Intervento W.D. interno");
                DictBoot.Add(0x03, "Reflash firmware da locale");
                DictBoot.Add(0x05, "Generico");
                DictBoot.Add(0x06, "Power ON");
                DictBoot.Add(0x07, "Intervento W.D. esterno");
            }
        }
    }

    public class CTRV8_IGS_EventManager : CTRV8_EventManager
    {
        public override string GetEvDesc(byte byCode)
        {
            if (CTRV8_IGS_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTRV8_IGS_EventDictionaries.DictCodiciEventi[byCode];
            return base.GetEvDesc(byCode);
        }

        public override string GetProfilo(byte byProfilo)
        {
            if (CTRV8_IGS_EventDictionaries.DictProfilo.ContainsKey(byProfilo))
                return CTRV8_IGS_EventDictionaries.DictProfilo[byProfilo];
            return base.GetProfilo(byProfilo);
        }

        public virtual string GetBoot(byte byBoot)
        {
            if (CTRV8_IGS_EventDictionaries.DictBoot.ContainsKey(byBoot))
                return CTRV8_IGS_EventDictionaries.DictBoot[byBoot];
            return string.Empty;
        }
    }

    public class CTRV8_IGS_DataManager : CTRV8_DataManager
    {
        public CTRV8_IGS_DataManager()
        {
            ctrEventManager = new CTRV8_IGS_EventManager();
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;

            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            switch (eventCode)
            {
                case 0x80:
                    byte subCode1 = (byte)((addField3 & 0x00000F00) >> 8);
                    if ((subCode1 >= 0x00) && (subCode1 <= 0x07))
                    {
                        if (subCode1 == 0x00)
                        {
                            //InfoAggiuntive1 = string.Empty;
                        }
                        else if (subCode1 == 0x03)
                        {
                            byte[] fwVersion = new byte[6];
                            char[] fwVersionCharArray = new char[6];

                            //Metto totVbQlf nel byte 5 dell'array.
                            fwVersion[0] = totVbQlf;

                            //Metto addField1 nell'array nelle posizioni 1-2-3-4
                            for (int i = 0; i <= 3; i++)
                            {
                                fwVersion[i + 1] = (byte)((addField1 & (0xFF000000 >> (8 * i))) >> (8 * (3 - i)));
                            }

                            //Metto nell'array in posizione 5  il byte + significatico di addField1
                            fwVersion[5] = (byte)((addField3 & 0xFF000000) >> 24);

                            //Converto l'array di bytes in un array di caratteri
                            for (int i = 0; i <= 5; i++)
                            {
                                fwVersionCharArray[i] = Convert.ToChar(fwVersion[i]);
                            }

                            InfoAggiuntive1 = new string(fwVersionCharArray);
                            InfoAggiuntive2 = "Reflash firmware da locale";
                        }
                        else if (subCode1 == 0x04)
                        {
                            byte subCode0_NH = (byte)((addField3 & 0x000000F0) >> 4);
                            byte subCode0_NL = (byte)(addField3 & 0x0000000F);
                            string profiloString;
                            string operatoreString;

                            if ((subCode0_NL >= 0) && (subCode0_NL <= 5))
                            {
                                profiloString = ctrEventManager.GetProfilo(subCode0_NL);
                            }
                            else
                            {
                                profiloString = "Codice riservato";
                            }

                            if ((subCode0_NH >= 0) && (subCode0_NH <= 9))
                            {
                                operatoreString = " operatore " + subCode0_NH;
                            }
                            else if (subCode0_NH == 0xF)
                            {
                                operatoreString = " operatore non definito";
                            }
                            else
                            {
                                operatoreString = " operatore non valido";
                            }

                            InfoAggiuntive2 = "Reset da operatore: " + operatoreString + ",   profilo: " + profiloString;
                        }
                        InfoAggiuntive2 = ctrEventManager.GetBoot(subCode1);
                    }
                    else if ((subCode1 >= 0x08) && (subCode1 <= 0x0F))
                    {
                        InfoAggiuntive2 = "Codice riservato";
                    }
                    else
                    {
                        //non credo che sia possibile entrare qui
                        InfoAggiuntive2 = "Valore non valido";
                    }
                    break;

                case 0x81:
                    InfoAggiuntive2 = "Matricola del correttore: " + addField3;
                    break;

                case 0x82:
                    InfoAggiuntive2 = " ";
                    break;
            }
        }

        //protected override double getValoreCampoGsm(double valoreGrezzo, string VF)
        //{
        //    return valoreGrezzo * 2 - 113;
        //}

        //Questo è un workaround per richiedere il dato tot_Vme_g corretto anche su IGS. Il dato TotVmeG che arriva nella trace PH è sbagliato
        //Quindi si fa una richiesta apposita e lo si sostituisce.
        public bool EstraiTotVmeG(CtrPacket answPack, StrategyResult sr)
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
                //Ad ogni modo nei misuratori IGS DL155 non si segue questa regola e la data di riferimento della RISPOSTA ad una query traceC è la data
                //relativa al primo campione: a quello più vecchio. In IGS la data di riferimento della risposta alla query traceC è diversa dalla data
                //di riferimento della richiesta, e questo mi sembra un comportamento scorretto.
                //Più chiaramente: in IGS se io faccio una query traceC con data riferimento OGGI ottengo una risposta con data di riferimento OGGI-14, ed i 15 
                //campioni presi che vanno da OGGI-14 ad OGGI compreso. (Ho fatto le prove).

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

                DateTime shiftedTraceAnswerDataRif = traceAnswerDataRif.AddDays(14);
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

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori di TotVmeG : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                            sr.CODUTE, i, checkArray[i], fascia[i], Valori[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
                }

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} shiftedTraceAnswerDataRif = {1}", sr.CODUTE, shiftedTraceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
                foreach (MeterTrace mt in sr.Trace)
                {
                    if (mt.Grandezza == OutType.PH)
                    {
                        if (mt.DataRif == shiftedTraceAnswerDataRif)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} sostituisco checkTot = {1}, valoreTot = {2} nella meterTrace PH per il giorno {3}", sr.CODUTE, checkArray[14], Valori[14], shiftedTraceAnswerDataRif.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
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

        //In IGS il totalizzatore delle traceC PH è sbagliato e deve essere sovrascritto, 
        //ma voglio inizializzarlo a 0/Null per proteggermi da errori nel caso in cui la 
        //sovrascrittura non riesca.
        protected override void modifyTotalizer(MeterTrace mt)
        {
            if (mt.Grandezza == OutType.PH)
            {
                //LoggerManager.GetInstance().Write(string.Format("Metto valoretot == 0 e checktot = null per la metertrace {0} con data rif {1}", mt.Grandezza, mt.DataRif.ToString()), LoggerLevel.Information, LoggerType.TextFile);
                mt.ValoreTot = 0;
                mt.CheckTot = TMDeviceReadingValidity.Null;
            }
        }
    }
}
