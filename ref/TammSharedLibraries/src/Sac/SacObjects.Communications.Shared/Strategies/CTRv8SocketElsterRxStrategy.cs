using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketElsterRxStrategy : CtrV8SocketBaseRxStrategy
    {
        protected override MeterInfo meterInfo
        {
            set
            {
                base.meterInfo = value;
                if (ctrV8CommandManager != null)
                    ((CtrV8ElsterCommandManager)ctrV8CommandManager).meterInfo = value;
            }
        }

        public CtrV8SocketElsterRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8ElsterDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            ctrV8CommandManager = new CtrV8ElsterCommandManager(protocol, anagrafica, commands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);

            //Del CTRCommandManager
            ctrV8CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CTRV8CommandManager
            ctrV8CommandManager.customPreprocessCommands = CustomPreprocessCommands;
            ctrV8CommandManager.ChooseSeal = ChooseSeal;
            ctrV8CommandManager.SendFirmware = SendFirmware;
            ctrV8CommandManager.sendFirmwareDownloadReset = SendFirmwareDownloadReset;
            ctrV8CommandManager.SendWriteExecutePacket = SendWriteExecutePacket;
        }

        public override ClockValue SyncNow()
        {
            ClockValue result = new ClockValue();
            DateTime now = DateTime.Now;
            DateTime deviceNow = ((CtrDataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(now);
            result.When = deviceNow;

            //BaseUtcOffset non considera DST quindi questa è la differenza rispetto ad UTC dovuta alla sola posizione geografica ed è fissa.
            int baseOffset = ((CtrDataManager)BaseDataMan).BaseTime.Device.BaseUtcOffset.Hours;

            //GetUtcOffset considera DST quindi questa è la differenza rispetto ad UTC Comprensiva della correzione dovuta a DST.
            int totalOffset = ((CtrDataManager)BaseDataMan).BaseTime.Device.GetUtcOffset(deviceNow).Hours;

            //Negli Elster MTU155 il campo GMT deve essere comprensivo dell'ora legale.
            //Negli Elster EK155 e nei metrix MX3000 il campo GMT NON deve essere comprensivo dell'ora legale.
            //Non so cosa si aspettano quelli con CIA "picMX" e quelli con CIA "PICO", ma prima erano insieme agli MTU155 e quindi anche adesso li tratto allo stesso modo.
            if ((meterInfo.CIA == CtrV8ElsterDataManager.mtu155Cia) || (meterInfo.CIA == CtrV8ElsterDataManager.picoMxCia) || (meterInfo.CIA == CtrV8ElsterDataManager.picoCia))
            {
                result.Gmt = (sbyte)totalOffset;
            }
            else
            {
                result.Gmt = (sbyte)baseOffset;
            }

            result.IsLegal = baseOffset != totalOffset;
            return result;
        }


        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();

            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {pdr}: Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.StatoDispositivo);
            }

            ctrObjectList.Add(CtrObj.StatoSigilli);
            ctrObjectList.Add(CtrObj.WakeUp);

            //Nel caso di EK155 ed MX3000 non si può modificare il primo riferimento del client perchè è riservato.
            if ((meterInfo.CIA == CtrV8ElsterDataManager.ek155Cia) || (meterInfo.CIA == CtrV8ElsterDataManager.mx3000Cia))
            {
                ctrObjectList.Add(CtrObj.RifTelSAC2);
                ctrObjectList.Add(CtrObj.RifTelSAC3);
            }
            else
            {
                ctrObjectList.Add(CtrObj.RifTelSAC1);
                ctrObjectList.Add(CtrObj.RifTelSAC2);
            }
            ctrObjectList.Add(CtrObj.CfgSpontanee0);
            ctrObjectList.Add(CtrObj.CfgSpontanee1);
            ctrObjectList.Add(CtrObj.CfgSpontanee2);

            //Composizione del gas
            ctrObjectList.Add(CtrObj.Z_i);
            ctrObjectList.Add(CtrObj.RELDENSITY);
            ctrObjectList.Add(CtrObj.AIRDENSITY);
            ctrObjectList.Add(CtrObj.GASDENSITY);
            ctrObjectList.Add(CtrObj.H2C);
            ctrObjectList.Add(CtrObj.COC);
            ctrObjectList.Add(CtrObj.CH4C);
            ctrObjectList.Add(CtrObj.N2C);
            ctrObjectList.Add(CtrObj.CO2C);
            ctrObjectList.Add(CtrObj.Zb_i);
            ctrObjectList.Add(CtrObj.PCS_i_V8);
            //Composizione del gas

            //Riferimenti del server
            ctrObjectList.Add(CtrObj.RifTelServer1);
            //ctrObjectList.Add(CTRObj.RifTelServer2);
            //ctrObjectList.Add(CTRObj.RifTelServer3);
            //ctrObjectList.Add(CTRObj.RifTelServer4);
            //Riferimenti del server

            //Parametri. Gli oggetti contenuti in ConfigParametersGroup. In ConfigParametersGroup ci sono anche molti oggetti commentati.
            //Se fosse necessario fare delle richiesta anche per qualcuno di essi dovrei inserirli qui.
            ctrObjectList.Add(CtrObj.Imp_Vm);
            ctrObjectList.Add(CtrObj.Imp_Vbs);
            ctrObjectList.Add(CtrObj.Pb);
            ctrObjectList.Add(CtrObj.Pris);
            ctrObjectList.Add(CtrObj.Tb);
            ctrObjectList.Add(CtrObj.Tris);

            return ctrObjectList;
        }

        //Questa modifica vuole risolvere il problema segnalato sui misuratori D&D IMPFC ed IMPLE
        //In alcuni D&D, anche se l'orario è praticamente coincidente con quello del SAC, è presente il flag di 
        //disallinemento clock che fa invalidare i dati.
        //Per risolvere il problema: 
        //solo per i D&D che hanno CIA IMPLE o IMPFC
        //solo se durante la adjust clock non è stata fatta la sincronizzazione perchè la differenza di orario era troppo bassa
        //solo se nella diagnostica corrente c'è l'allarme di disallineamento clock
        //si invia un comando di sincronizzazione dell'orologio.

        //12-06-2018. In realtà la modifica non era sufficiente a risolvere il problema.
        //Dopo una certa insistenza da parte nostra D&D ha detto che il problema poteva essere risolto se inviavamo un comando 
        //di aggiornamento clock ogni 10 giorni.
        //Pertanto adottiamo la seguente politica di aggiornamento clock: 
        //1) Si chiama il metodo Adjustclock base.
        //2) Se il misuratore è un IMPLE o un IMPFC e se nel metodo Adjustclock non è stato inviato il comando di aggiornamento
        //   perchè la differenza di orario era troppo bassa si verifica che sia scaduto il periodo PUPP
        //3) Se è scaduto il periodo PUPP si invia il comando di set clock.
        //4) Se in nessuna delle precedenti fasi si è inviato il comando di set clock allorqa si prova a leggere la diagnostica.
        //5) Se la diagnostica presenta il flag di disallineamento clock si invia il comando di set clock.
        protected override void AdjustClock(byte byChannel, byte[] passw, IStrategyResult sr)
        {
            //Chiamo la AdjustClock base
            base.AdjustClock(byChannel, passw, sr);
            //Se dopo la AdjustClock non ho inviato il comando di sincronizzazione perchè la differenza di orario era al di sotto del limite consentito 
            //e l'apparato ha CIA pari a IMPLE o IMPFC
            if (((meterInfo.CIA == CtrV8ElsterDataManager.immpleCia) || (meterInfo.CIA == CtrV8ElsterDataManager.immpfcCia)) &&
                (!syncroClockSent) &&
                (clockInLimits == ClockInLimits.BelowLower))
            {
                //Verifico che sia il giorno in cui scade il PUPP
                PeriodicUpdate periods = GetAskDataPeriods();
                LoggerManager.Debug($"periods: {periods}");
                if (periods.HasFlag(PeriodicUpdate.Parameters))
                {
                    //Se è il giorno in cui scade il PUPP (o se è già scaduto) faccio la set clock
                    SetClock(passw, SyncNow());
                }

                //Se a questo punto il clock non è ancora stato settato allora significa che nella Adjust clock l'orologio non era stato aggiornato
                //ed ancora non è scaduto il PUPP.
                //In tal caso chiedo la diagnostica per vedere se per caso ho il flag di disallineamento clock alzato.
                if (!syncroClockSent)
                {
                    //Richiedo la diagnostica corrente.
                    bool bResultFilled = false;
                    AskForRegister(new CtrObj[] { CtrObj.DiagCorrente }, 0, passw, sr, ref bResultFilled, false);

                    //Se nella diagnostica corrente c'è il bit di disallineamento clock allora invio il comando di sincro clock
                    if ((sr.InternalInfo.DiagnosticaRidotta & 0x40) != 0)
                    {
                        SetClock(passw, SyncNow());
                    }
                }
            }
        }


        #region Bug della 25 ma ora

        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            //LoggerManager.Info("ID {0}: objectListsToQuery == null? {1}, meterInfo == null? {2}, string.IsNullOrEmpty(meterInfo.CIA)? {3}, string.IsNullOrEmpty(meterInfo.VF)? {4}",
            //    anagrafica.IDTLT, 
            //    (objectListsToQuery == null).ToString(), 
            //    (meterInfo == null).ToString(), 
            //    meterInfo != null ? string.IsNullOrEmpty(meterInfo.CIA).ToString() : "meterInfo == null",
            //    meterInfo != null ? string.IsNullOrEmpty(meterInfo.VF).ToString() : "meterInfo == null");

            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CIA)) && (!string.IsNullOrEmpty(meterInfo.VF)))
            {
                //LoggerManager.Info("ID {0}: meterInfo.CIA:\"{1}\" meterInfo.VF:\"{2}\"", anagrafica.IDTLT, meterInfo.CIA, meterInfo.VF);

                if (((CtrV8ElsterDataManager)BaseDataMan).IsABuggedMeter(meterInfo.CIA, meterInfo.VF))
                {
                    //LoggerManager.Info("ID {0}:objectListsToQuery.traceCHList.Contains(CTRObj.P_h)? {1}, objectListsToQuery.traceCHList.Contains(CTRObj.T_h))? {2}, objectListsToQuery.traceCHList.Contains(CTRObj.Qb_h)? {3}, objectListsToQuery.traceCHList.Contains(CTRObj.Qm_1h)? {4}", 
                    //    anagrafica.IDTLT, objectListsToQuery.traceCHList.Contains(CTRObj.P_h), objectListsToQuery.traceCHList.Contains(CTRObj.T_h), objectListsToQuery.traceCHList.Contains(CTRObj.Qb_h), objectListsToQuery.traceCHList.Contains(CTRObj.Qm_1h));

                    if (objectListsToQuery.traceCHList.Contains(CtrObj.P_h))
                    {
                        objectListsToQuery.Remove(CtrObj.P_h);
                        objectListsToQuery.AddCtrObjToTraceHList(CtrObj.P_h);
                    }
                    if (objectListsToQuery.traceCHList.Contains(CtrObj.T_h))
                    {
                        objectListsToQuery.Remove(CtrObj.T_h);
                        objectListsToQuery.AddCtrObjToTraceHList(CtrObj.T_h);
                    }
                    if (objectListsToQuery.traceCHList.Contains(CtrObj.Qb_h))
                    {
                        objectListsToQuery.Remove(CtrObj.Qb_h);
                        objectListsToQuery.AddCtrObjToTraceHList(CtrObj.Qb_h);
                    }
                    if (objectListsToQuery.traceCHList.Contains(CtrObj.Qm_1h))
                    {
                        objectListsToQuery.Remove(CtrObj.Qm_1h);
                        objectListsToQuery.AddCtrObjToTraceHList(CtrObj.Qm_1h);
                    }
                }
            }
        }

        protected override GeneralPacket FillCtrTraceDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            //LoggerManager.Info("ID {0}: start metod meterInfo.CIA:\"{1}\" meterInfo.VF:\"{2}\"", anagrafica.IDTLT, meterInfo.CIA, meterInfo.VF);
            if ((((CtrV8ElsterDataManager)BaseDataMan).IsABuggedMeter(meterInfo.CIA, meterInfo.VF)) && (byPeriod == (byte)TracePeriod.period1h))
            {
                CtrTraceData reqData = new CtrTraceData();

                reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
                reqData.byPASSW = passw;
                reqData.byPeriod = byPeriod;

                //when è alla mezzanotte. Aggiungo 4 ore per essere sicuro diessere dopo il cambio d'ora.
                if ((when.AddHours(4)).IsDaylightSavingTime())
                {
                    //Nel passaggio da ora solare ad ora legale, si è messo l'orologio di un'ora avanti, nel misuratore c'è un campione in meno ed il misuratore non
                    //Corregge il buco, perciò nel periodo estivo le richieste di trace vanno shiftate di un'ora indietro: ossia, anzichè chiedere dalla prima ora del 
                    //giorno di riferimento devo chiedere dalla 25ma ora del giorno precedente
                    when = when.AddDays(-1);
                    reqData.byDataStartHQ = 0x19; //Chiedo dalla 25ma ora del giorno precedente.
                    reqData.byCountQ = 0x19;      //Chiedo 25 campioni
                }
                else
                {
                    //Nel passaggio da ora legale ad ora solare
                    //Non altero la data di riferimento
                    reqData.byDataStartHQ = 0x01; //Chiedo dalla prima ora chiedo il giorno corrente.
                    reqData.byCountQ = 0x18;      //Chiedo 24 campioni
                }

                reqData.byDataStartA = (byte)(when.Year - 2000);
                reqData.byDataStartM = (byte)when.Month;
                reqData.byDataStartG = (byte)when.Day;

                return reqData;
            }

            return base.FillCtrTraceDataPkt(ctrObj, passw, byPeriod, when);
        }


        //Faccio l'override del metodo per fare in modo che per gli apparati affetti dal bug della 25ma ora le traceC di oggetti giornalieri
        //vengano chieste con intervalli di 14 giorni e non di 15 come vorrebbe la specifica. 
        //Questo perchè ho visto che durante il periodo di ora solare (invernale) questi apparati restituiscono delle traceC giornalieri
        //contenenti 15 campioni, mentre nel periodo di ora estiva (legale) restituiscono 14 campioni. 
        //Per semplicità faccio la richiesta in maniera conservativa sempre ogni 14 giorni.
        protected override void ComputeNewTraceCQueryData(byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery, IStrategyResult sr)
        {
            if ((((CtrV8ElsterDataManager)BaseDataMan).IsABuggedMeter(meterInfo.CIA, meterInfo.VF)) && (byPeriod == (byte)TraceCPeriod.period1g))
            {
                dayIntervalForDailyTraces = 14;
            }
            base.ComputeNewTraceCQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);
        }

        protected override void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            if (!((CtrV8ElsterDataManager)BaseDataMan).IsABuggedMeter(meterInfo.CIA, meterInfo.VF))
            {
                return;
            }

            PerformAskForMissingTotalizers(grandezza, byChannel, passw, when, sr);
        }

        #endregion

        #region Metodi per il download del firmware

        protected override bool GetPadlInfo(ref PADL padl, byte byChannel, byte[] passw, IStrategyResult sr)
        {
            switch (meterInfo.CIA)
            {
                case CtrV8ElsterDataManager.mtu155Cia:
                    return GetPadlInfoMTU155(ref padl, byChannel, passw, sr);

                default:
                    return base.GetPadlInfo(ref padl, byChannel, passw, sr);
            }
        }

        private bool GetPadlInfoMTU155(ref PADL padl, byte byChannel, byte[] passw, IStrategyResult sr)
        {
            bool retVal = true;

            retVal = base.GetPadlInfo(ref padl, byChannel, passw, sr);
            if (retVal)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Sovrascrivo i valori del padl letto dal misuratore");
                padl.trama = 0;  //imposto la trama lunga
                padl.gruppo = 1; //1 segmenti per gruppo
                padl.to_pck = 20;
                padl.to_ack = 30;
            }
            return retVal;
        }


        //Work around per Elster: fino alla versione R0.101 compresa il Gruppo_S deve essere a 25
        protected override void FillDataForDownloadInitialization(ref CtrDownloadDataTC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            switch (meterInfo.CIA)
            {
                case CtrV8ElsterDataManager.mtu155Cia:
                    FillDataForDownloadInitializationMTU155(ref data, fileSize, numberOfSegments, firmwareDownloadData);
                    break;

                default:
                    base.FillDataForDownloadInitialization(ref data, fileSize, numberOfSegments, firmwareDownloadData);
                    break;
            }
        }

        //Work around per Elster: fino alla versione R0.101 compresa il Gruppo_S deve essere a 25
        private void FillDataForDownloadInitializationMTU155(ref CtrDownloadDataTC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            base.FillDataForDownloadInitialization(ref data, fileSize, numberOfSegments, firmwareDownloadData);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} anagrafica.VF: {anagrafica.VF}");
            if ((!String.IsNullOrEmpty(anagrafica.VF)) && (String.Compare(anagrafica.VF, "R0.101") <= 0))
            {
                //La VF è lessicograficamente minore o uguale a R0.101.
                LoggerManager.Debug($"ID {anagrafica.IDTLT} La versione firmware {anagrafica.VF} è minore di R0.101. Metto Gruppo_S = 25");
                data.byGruppoS = 25;
            }
        }

        protected override bool SendGroupByTL(List<SegmItem> group, CtrDownloadDataTL downloadData_TL, ushort segment, byte channel, PADL padl)
        {
            switch (meterInfo.CIA)
            {
                case CtrV8ElsterDataManager.mtu155Cia:
                    return SendGroupByTLMTU155(group, downloadData_TL, segment, channel, padl);

                default:
                    return base.SendGroupByTL(group, downloadData_TL, segment, channel, padl);
            }
        }

        private bool SendGroupByTLMTU155(List<SegmItem> group, CtrDownloadDataTL downloadData_TL, ushort segment, byte channel, PADL padl)
        {
            bool sent = false;

            const byte maxNumAttempts = 3;
            byte numAttempts = 0;
            byte progressivo = 1;
            //Questo serve per fare in modo che nella ritrasmissione GruppoC abbia effettivamente il valore
            //del numero di segmenti contenuti nel gruppo (prima ci mettevo sempre progressivo che vale 8)
            byte gruppoC = 1;

            byte segmentsInGroup = (byte)group.Count;

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                while ((!sent) && (numAttempts < maxNumAttempts))
                {
                    gruppoC = 1;
                    foreach (SegmItem segmentItem in group)
                    {
                        LoggerManager.Debug("ID {0}: *XX* group.IndexOf(segmentArray) = {1}   segmentItem.correctlyReceived = {2}, segmentItem.orderNumber = {3}",
                            anagrafica.IDTLT, group.IndexOf(segmentItem), segmentItem.correctlyReceived, segmentItem.orderNumber);

                        if ((numAttempts == 0) || ((numAttempts > 0) && (!segmentItem.correctlyReceived)))
                        {
                            downloadData_TL.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
                            downloadData_TL.byGruppoS = segmentsInGroup;

                            if ((!String.IsNullOrEmpty(anagrafica.VF)) && (String.Compare(anagrafica.VF, "R0.101") <= 0))
                            {
                                //La VF è lessicograficamente minore o uguale a R0.101.
                                LoggerManager.Debug($"ID {anagrafica.IDTLT}: La versione firmware {1} è minore di R0.101. Metto Gruppo_S = 25");
                                downloadData_TL.byGruppoS = 25;
                            }
                            downloadData_TL.byGruppoC = gruppoC;

                            downloadData_TL.wSegmento = UintHelper.SwapUshort((ushort)(segment + progressivo - group.Count));
                            downloadData_TL.SetByCodiceArray(segmentItem.segmData);

                            Thread.Sleep(50 * padl.to_pck);

                            //invio il segmento
                            CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 128, channel, downloadData_TL);

                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Preparato messaggio per segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} progressivo: {progressivo}/1");
                            ((CtrV8SocketProtocol)ctrBaseProtocol).PackSendTramaLunga(pckD, false);
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} inviato");

                            gruppoC++;
                        }
                        progressivo++;
                    }
                    Thread.Sleep(50 * padl.to_pck);

                    progressivo = 1;

                    //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                    CtrPacket answPack;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Attesa risposta di fine gruppo");
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, padl.to_ack * 1000 + AnswerTimeout);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dopo la ReceiveUnpack: nRx: {nRx}");
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto valido di fine gruppo");
                            //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                            DwldGroupAckResult AckResult = ((CtrV8DataManager)BaseDataMan).GroupAckExamin(answPack);
                            if (AckResult != null)
                            {
                                //PROVVISORIO: In attesa che IGS corregga l'errore: Per errore IGS mette GroupS == GroupR anche quando non tutti i segmenti
                                //del gruppo sono stati correttamente ricevuti. Percio' non posso usare tale controllo per verificare la corretta ricezione 
                                //del gruppo, e sono costretto in ogni caso ad andare a vedere, segmento per segmento quale e' stato ricevuto correttamente 
                                //e quale no.
                                //if (ackResult.byGruppoR == group.Count)
                                //{
                                //    //ha ricevuto correttamente tutti i segmenti del gruppo
                                //    LoggerManager.Debug("ID {0}: Ricevuto correttamente tutti i segmenti del gruppo", anagrafica.IDTLT);
                                //    sent = true;
                                //}
                                //else
                                //{
                                bool groupReceived = true;
                                foreach (SegmItem segmentItem in group)
                                {
                                    //segmentItem.correctlyReceived = ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                    segmentItem.correctlyReceived = segmentItem.correctlyReceived || AckResult.IsSegmCorrectlyReceived(segmentItem.orderNumber);
                                    groupReceived = groupReceived && segmentItem.correctlyReceived;
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentItem.orderNumber: {segmentItem.orderNumber}, segmentItem.correctlyReceived: {segmentItem.correctlyReceived}");

                                    if (AckResult.IsSegmCorrectlyReceived(segmentItem.orderNumber))
                                    {
                                        segmentsInGroup--;
                                    }
                                }
                                LoggerManager.Debug($"ID {anagrafica.IDTLT}: groupReceived: {groupReceived}");
                                LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentsInGroup: {segmentsInGroup}");
                                sent = groupReceived;

                                ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)AckResult.wLastSegmReceived;
                                LoggerManager.Debug("ID {0}: Percentuale di avanzamento: {1:0.0}%",
                                    anagrafica.IDTLT,
                                    ((float)ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                                    (float)ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);
                                //}
                            }
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                    }
                    else
                    {
                        //qui non devo mettere ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                        //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                    if (!sent)
                    {
                        numAttempts++;

                        if (numAttempts == maxNumAttempts)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Download del gruppo fallito. Interrompo il download.");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Alcuni segmenti non ricevuti. Tento un nuovo invio.");
                        }
                    }
                }
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non avvio il download del gruppo.");
            }

            return sent;
        }

        #endregion

        protected override void UpdateEventMapper(IStrategyResult sr)
        {
            if ((sr?.MeterInfo?.CIA == CtrV8ElsterDataManager.ek155Cia) ||
                (sr?.MeterInfo?.CIA == CtrV8ElsterDataManager.mx3000Cia) ||
                (sr?.MeterInfo?.CIA == CtrV8ElsterDataManager.mtu155Cia))
            {
                DeviceEventsInfoMapper tmpEventsMapper = DeviceEventsMapper.GetCtrMapperByCia(sr.MeterInfo.CIA);
                if (tmpEventsMapper != null)
                {
                    BaseDataMan.EventsInfoMapper = tmpEventsMapper;
                    LoggerManager.Info($"ID {sr.IDTLT}: EventMapper updated to {BaseDataMan.EventsInfoMapper.GetType()}");
                }
            }
        }
    }

    public class CtrV8ElsterCommandManager : CtrV8CommandManager
    {
        public MeterInfo meterInfo;

        public CtrV8ElsterCommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
        }

        protected override List<CtrV8Command> GetCommandsDataListFromCommands(List<StrategyCommand> commands, ref StatoComando esito)
        {
            if (((meterInfo.CIA == CtrV8ElsterDataManager.ek155Cia) || (meterInfo.CIA == CtrV8ElsterDataManager.mx3000Cia))
                && !(((CtrV8ElsterDataManager)ctrDataManager).IsMx3000S))
            {
                for (int i = 0; i < commands.Count; i++)
                {
                    //Nel caso di EK155 ed MX3000 non si può modificare il primo riferimento del client perchè è riservato.
                    if (commands[i].Key.ToUpper() == "E.3.1")
                    {
                        commands[i].Key = "E.3.2";
                    }
                    else if (commands[i].Key.ToUpper() == "E.3.2")
                    {
                        commands[i].Key = "E.3.3";
                    }
                }
            }

            return base.GetCommandsDataListFromCommands(commands, ref esito);
        }

        protected override bool GetFirmwareDownloadData(StrategyCommand command, FirmwareDownloadData firmwareDownloadData, IStrategyResult sr)
        {
            switch (meterInfo.CIA)
            {
                case CtrV8ElsterDataManager.mtu155Cia:
                    return GetFirmwareDownloadDataMTU155(command, firmwareDownloadData);

                default:
                    return base.GetFirmwareDownloadData(command, firmwareDownloadData, sr);
            }
        }

        private bool GetFirmwareDownloadDataMTU155(StrategyCommand command, FirmwareDownloadData firmwareDownloadData)
        {
            firmwareDownloadData.DataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            firmwareDownloadData.mcr.DataExe = ctrDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

            bool identifyPresent = false;
            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                return false;
            }

            char[] ciaCharArray = valueParts[index++].ToCharArray();
            if (ciaCharArray.Length > 5)
            {
                return false;
            }
            for (int i = 0; i < 5; i++)
            {
                firmwareDownloadData.cia[i] = i < ciaCharArray.Length ? Convert.ToByte(ciaCharArray[i]) : Convert.ToByte(' ');
            }

            //Questa parte è differente rispetto a quella della classe base
            int.TryParse(valueParts[index++], out int intVf);
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: intVf: {intVf}");

            for (int i = 0; i < 4; i++)
            {
                firmwareDownloadData.vf[5 - i] = (byte)((intVf >> (8 * i)) & 0xFF);
            }

            for (int i = 0; i < 6; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: firmwareDownloadData.vf[{i}]: {firmwareDownloadData.vf[i]}");
            }

            //Verifica che nel comando ci sia anche la identify
            if (valueParts.Length == 5)
            {
                //Identify
                bool identifyParsed = GetIdentify(valueParts[index++], firmwareDownloadData);
                if (!identifyParsed)
                    return false;
            }

            //anno della data di attivazione
            string[] actDateParts = valueParts[index].Split('/');
            for (int i = 0; i < actDateParts.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: actDateParts[{i}]: {actDateParts[i]}");
            }
            if (!int.TryParse(actDateParts[2], out int year))
            {
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            if (!byte.TryParse(actDateParts[1], out byte month))
            {
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            if (!byte.TryParse(actDateParts[0], out byte day))
            {
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;

            if ((!String.IsNullOrEmpty(anagrafica.VF)) && (String.Compare(anagrafica.VF, "R0.101") <= 0))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}:La versione firmware {anagrafica.VF} è minore di R0.101. Verifico la data di attivazione");
                if (firmwareDownloadData.activationDate[2] > 28)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Il giorno di attivazione è oltre il 28, sposto la data di attivazione al 3 del mese successivo");
                    firmwareDownloadData.activationDate[2] = 1;

                    if (firmwareDownloadData.activationDate[1] == 12)
                    {
                        firmwareDownloadData.activationDate[1] = 1;
                    }
                    else
                    {
                        firmwareDownloadData.activationDate[1] = (byte)(firmwareDownloadData.activationDate[1] + 1);
                    }
                }
            }

            if (!identifyPresent)
            {
                byte[] ticketByteArray = command.Ticket.ToByteArray();
                for (int i = 0; i < 4; i++)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Identify assente o non valida: uso il ticket: ticketByteArray[ticketByteArray.Length - 4 + {i}] = {ticketByteArray[ticketByteArray.Length - 4 + i]}");
                    firmwareDownloadData.identify[i] = ticketByteArray[ticketByteArray.Length - 4 + i];
                }
            }
            return true;
        }
    }
}
