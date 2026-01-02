using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using System.Globalization;
using System.Text;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV8_Socket_IGS_Rx_Strategy : CTRV8_Socket_Base_Rx_Strategy
    {
        private new const int IndicativeNumberOfTraceRequests = 16;

        public CTRV8_Socket_IGS_Rx_Strategy(CTRV8SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV8_IGS_DataManager();
            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }

        //Questo metodo serve per richiedere il TotVmeG per sostituire il valore sbagliato che arriva con le traces PH
        protected override void AskForMissingTotalizers(CTRObj grandezza, byte byChannel, byte[] passw, DateTime when, StrategyResult sr)
        {
            //Ho appena chiesto la trace_C della pressione devo chiedere anche la trace giornaliera TotVmeG (2.3.3)
            if (grandezza == CTRObj.PH)
            {
                CTRQ_TraceCData reqData = new CTRQ_TraceCData();
                reqData.byPASSW = passw;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.TotVmeG);
                reqData.byPeriod = 2;
                reqData.byDataRifA = (byte)(when.Year - 2000);
                reqData.byDataRifM = (byte)when.Month;
                reqData.byDataRifG = (byte)when.Day;

                //CTRV8Q_TraceCPacket pckTC = new CTRV8Q_TraceCPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                CtrPacket pckTC = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_TraceCPacket per CTRObj.TotVmeG = {1}  ({2:x2})", sr.CODUTE, CTRObj.TotVmeG, (ushort)CTRObj.TotVmeG), LoggerLevel.Information, LoggerTypes.TextFile);
                protocol.PackSend(pckTC, true);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_TraceCPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Information, LoggerTypes.TextFile);

                // attende il pacchetto di Answer Trace e lo interpreta
                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.TraceC);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        if (!((CTRV8_IGS_DataManager)(BaseDataMan)).EstraiTotVmeG(answPack, sr))
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati riuscita", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer!", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
        }

        
        protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            if (traceCBIDs.Length == 0)
                return null;

            List<object> writeRegisterDataList = new List<object>();

            int maxNumberOfIDs = 6;
            int messageCountForCfgSpontanee = traceCBIDs.Length > maxNumberOfIDs ? 2 : 1;
            int messageCount = messageCountForCfgSpontanee + 2;

            byte messageNumber = 0;

            CTRQ_WriteRegisterData reqData;
            CTRObj obj;
            ushort id;
            byte[] value;
            int index;

            for (int i = 0; i < messageCountForCfgSpontanee; i++)
            {
                reqData = PrepareWriteRegisterData(messageNumber);
                writeRegisterDataList.Add(reqData);
                messageNumber++;

                obj = (CTRObj)Enum.Parse(typeof(CTRObj), string.Format(CultureInfo.InvariantCulture, "CfgSpontanee{0}", i), true);
                id = (ushort)obj;
                StringBuilder sb = new StringBuilder();
                int from = i * maxNumberOfIDs;
                int to = Math.Min((i + 1) * maxNumberOfIDs, traceCBIDs.Length);
                for (int j = from; j < to; j++)
                {
                    if (sb.Length > 0)
                        sb.Append(";");
                    sb.Append(((ushort)traceCBIDs[j]).ToString("X4", CultureInfo.InvariantCulture));
                }
                value = BaseDataMan.FormatValue(obj, sb.ToString());
                if (value == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                }

                index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int ii = 0; ii < value.Length; ii++)
                {
                    reqData.setWObjectsElementAtIndex(value[ii], index + ii);
                }

                reqData.byNrObj++;
            }

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundDataCommunicationParameters;
            id = (ushort)obj;
            //string val = "0;1;0";
            string val = "disabilita";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundSMSCommunicationParameters;
            id = (ushort)obj;
            val = "0;1;0";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;

            return writeRegisterDataList;
        }

        //E' necessario fare l'override di questo metodo perchè in IGS gli oggetti relativi ai parametri di analisi dei gas
        //sono controllati dal sigillo 09h e non dal 0Ah come dovrebbe essere, anche se a riguardo la specifica non è chiara
        protected override string ChooseSeal(string Key)
        {
            string retString = string.Empty;
            string lowerKey = Key.ToLower();
            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} lowerKey = {1}", anagrafica.CODUTE, lowerKey), LoggerLevel.Debug, LoggerType.TextFile);

            switch (lowerKey)
            {
                case "11.0.0":
                    //Reset coda eventi
                    retString = "01";
                    break;

                case "11.0.2":
                    //Cambiamento di stato
                    retString = "04";
                    break;

                case "11.0.3":
                    //Ripristino condizioni di default
                    retString = "03";
                    break;

                case "11.0.4":
                    //Ripristino condizioni di fabbrica
                    retString = "02";
                    break;

                //In realta' non tutte le password necessitano dello
                //sblocco di questo sigillo
                case "11.0.5":
                    //Ripristino della password di default
                    retString = "0C";
                    break;

         
                case "a.3.6":
                case "a.4.6":
                case "a.5.6":
                case "a.c.0":
                case "a.c.3":
                case "a.c.4":
                case "a.c.8":
                    retString = "09";
                    break;


                //In realtà IGS non gestisce questi oggetti: sotto il sigillo 10 non c'è nessun oggetto.
                case "a.c.1":
                case "a.c.2":
                case "b.2.6":
                    //parametri di analisi dei gas
                    retString = "0A";
                    break;

                //Il sigillo di download del firmware varia al variare della funzione
                //e non dell'oggetto a cui e' applicata.
                //case "":
                //    //Download del nuovo firmware
                //    retString = "0B";
                //    break;

            }
            return retString;
        }

        #region Metodi per il download del firmware

        protected override bool getPADLInfo(ref PADL padl, byte byChannel, byte[] passw, StrategyResult sr, Action<CtrPacket, bool,
            CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool retVal = true;

            retVal = base.getPADLInfo(ref padl, byChannel, passw, sr, sendPacket, receivePacket);
            if (retVal == true)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sovrascrivo i valori del padl letto dal misuratore", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                if (!String.IsNullOrEmpty(anagrafica.VF))
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho trovato la versione firmware {1}.", anagrafica.CODUTE, anagrafica.VF), LoggerLevel.Debug, LoggerTypes.TextFile);
                    //Workaround per gestire un bug nei FAST: Esprimono il PADL su un solo byte anzichè su due come vorrebbe la specifica.
                    if (isAFastMeter(anagrafica.VF))
                    {
                        padl.trama = 0;
                        padl.segm = (ushort)(padl.segm >> 8);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di segmenti ricevuti: {1}", anagrafica.CODUTE, padl.segm), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else
                    {
                        if (String.Compare(anagrafica.VF, "20000O") > 0)
                        {
                            padl.trama = 0;
                        }
                        else
                        {
                            padl.trama = 1;
                        }
                    }
                }
            }
            return retVal;
        }

        protected bool isAFastMeter(string VF)
        {
            if (VF.Substring(0, 3) == "100")
            {
                return true;
            }

            return false;
        }

        #endregion
    }
}
