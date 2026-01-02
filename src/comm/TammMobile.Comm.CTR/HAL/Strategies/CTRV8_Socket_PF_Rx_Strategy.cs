using System;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using System.Collections.Generic;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV8_Socket_PF_Rx_Strategy : CTRV8_Socket_Base_Rx_Strategy
    {
        public CTRV8_Socket_PF_Rx_Strategy(CTRV8SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV8_PF_DataManager();
            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
        }

        //Questo metodo serve per richiedere il TotVbG per sostituire il valore sbagliato che arriva con le traces QbH
        protected override void AskForMissingTotalizers(CTRObj grandezza, byte byChannel, byte[] passw, DateTime when, StrategyResult sr)
        {
            //Ho appena chiesto la trace_C della portata devo chiedere anche la trace giornaliera TotVbG (2.1.3)
            if (grandezza == CTRObj.QbH)
            {
                CTRQ_TraceCData reqData = new CTRQ_TraceCData();
                reqData.byPASSW = passw;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.TotVbG);
                reqData.byPeriod = 2;
                reqData.byDataRifA = (byte)(when.Year - 2000);
                reqData.byDataRifM = (byte)when.Month;
                reqData.byDataRifG = (byte)when.Day;

                //CTRV8Q_TraceCPacket pckTC = new CTRV8Q_TraceCPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                CtrPacket pckTC = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_TraceCPacket per CTRObj.TotVbG = {1}  ({2:x2})", sr.CODUTE, CTRObj.TotVbG, (ushort)CTRObj.TotVmeG), LoggerLevel.Information, LoggerTypes.TextFile);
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
                        if (!((CTRV8_PF_DataManager)(BaseDataMan)).EstraiTotVbG(answPack, sr))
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

        protected override bool getFirmwareDownloadData(StrategyCommand command, StrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            bool parsed = true;

            firmwareDownloadData.dataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                return false;
            }

            //Negli HM-25 il cia deve essere in ASCII ma gli spazi vuoti devono restare 0x00 e non 0x20
            for (int i = 0; i < 5; i++)
            {
                firmwareDownloadData.cia[i] = sr.MeterInfo.ByteCIA[i] == 0x20 ? (byte)0x00 : sr.MeterInfo.ByteCIA[i];
            }
            index++;

            //Negli HM-25 la VF deve essere in raw.
            //Suppongo che il campo sia formato così: 10.45.0.0 dove i due bytes (10.45) indicano la versione del firmware metrologico, 
            //mentre gli ultimi due bytes(0.0) indicano la versione del firmware HMcomm.  
            //Se si vuole fare lo scaricamento del firmware HMCOMM basta dare una versione firmware dove i due bytes relativi
            //alla versione firmware del metrologico sono a 0.0 mentre i due bytes meno significativi indicano la versione del 
            //HMCOMM.
            string vfString = valueParts[index++];
            string[] vfParts = vfString.Split('.');
            if (vfParts.Length != 4)
            {
                return false;
            }

            byte[] vf = new byte[6];
            vf[0] = 0;
            vf[1] = 0;
            for (int i = 0; i < 4; i++)
            {
                parsed = parsed && byte.TryParse(vfParts[i], out vf[i + 2]);
            }
            if (!parsed)
            {
                return false;
            }
            Array.Copy(vf, firmwareDownloadData.vf, 6);



            //Verifica che nel comando ci sia anche la identify
            if (valueParts.Length == 5)
            {
                //C'è anche la identify.
                //Se c'è anche la identify deve essere uguale agli ultimi 4 bytes della VF.
                string identifyString = valueParts[index++];
                //LoggerManager.GetInstance().Write(string.Format("PDR:{0} vfString = {1}", anagrafica.CODUTE, vfString), LoggerLevel.Debug, LoggerType.TextFile);
                //LoggerManager.GetInstance().Write(string.Format("PDR:{0} identifyString = {1}", anagrafica.CODUTE, identifyString), LoggerLevel.Debug, LoggerType.TextFile);

                if (vfString != identifyString)
                {
                    return false;
                }
            }
            Array.Copy(firmwareDownloadData.vf, 2, firmwareDownloadData.identify, 0, 4);


            //anno della data di attivazione
            string[] actDateParts = valueParts[index++].Split('/');
            for (int i = 0; i < actDateParts.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} actDateParts[{1}] = {2}", anagrafica.CODUTE, i, actDateParts[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            int year = 0;
            if (!ParseHelper.TryParse(actDateParts[2], out year))
            {
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            byte month = 0;
            if (!ParseHelper.TryParse(actDateParts[1], out month))
            {
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            byte day = 0;
            if (!ParseHelper.TryParse(actDateParts[0], out day))
            {
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;
            return true;
        }

        //Questo metodo toglie le tabelle dalla lista degli oggetti da chiedere secondo quanto specificato nella
        //appendice B al CTRV20 def 5-2013
        protected override void customIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CAP)))
            {
                switch (meterInfo.CAP.ToUpper())
                {
                    case "AB1":
                        //Se la classe è AB1 tolgo la DECF e ci metto la DECF1
                        if (objectListsToQuery.tablesList.Contains(CTRStruct.TableDECF))
                        {
                            objectListsToQuery.Remove(CTRStruct.TableDECF);
                            objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF1);
                        }

                        //Per gli apparati di classe AB1 devo rimuovere le richieste relative ad oggetti di grandezze misurate.
                        objectListsToQuery.Remove(CTRObj.Qm1h);
                        //objectListsToQuery.Remove(CTRObj.TotVmG);
                        //objectListsToQuery.Remove(CTRObj.TotVmeG);     
                        break;

                    case "A2":
                        //Se la classe è A2 tolgo la DECF e ci metto la DECF2
                        if (objectListsToQuery.tablesList.Contains(CTRStruct.TableDECF))
                        {
                            objectListsToQuery.Remove(CTRStruct.TableDECF);
                            objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF2);
                        }

                        //Attenzione!! nella appendice B al CTRV20 def 5-2013 si dice che la tabella DEC è 
                        //mandatoria solo per i misuratori di classe A1 (AA1 ed AB1). Se il misuratore non è di 
                        //classe AA1 o AB1 io non chiedo la tabella. In realtà la specifica non dice che nelle 
                        //classi diverse da A1 (AA1 ed AB1) questa non possa essere implementata.
                        objectListsToQuery.Remove(CTRStruct.TableDEC);
                        break;

                    default:
                        //Se la classe è AA1 (o altre) lascio la DECF
                        break;
                }
            }
        }

        public override bool GetGprsDce(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.GRPSDCE2 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public override bool GetRifTelServer(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.RifTelServer2 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public override bool GetPIN(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.PinDCE2 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public override bool GetCCID(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.CustomA007Object }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }
    }
}
