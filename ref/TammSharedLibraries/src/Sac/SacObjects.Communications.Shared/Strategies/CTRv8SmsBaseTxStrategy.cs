using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SmsBaseTxStrategy : CtrBaseStrategy
    {
        public CtrV8SmsBaseTxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            ctrCommandManager = new CtrV8CommandManager(protocol, anagrafica, commands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);
            //Non inizializzo i puntatori a funzione perchè la strategia SMS non li usa,
            //il CTRV8CommandManager viene inizializzato con i comandi vuoti di default
        }

        #region Ask for Traces

        public override void AskForTrace(bool useTraceC, CtrObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Execute result: {executeResult} stop method execution");
                return;
            }

            sr.Bookmark = BookMarks.Traces;
            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            string traceType = useTraceC ? "TraceC" : "Trace";
            CtrStructs traceStruct = useTraceC ? CtrStructs.TRACE_C : CtrStructs.TRACE;

            if (categoryIDs.Length > 0)
            {
                DateTime when = GetEarlierDayToBeRequested();
                if (when < anagrafica.DTI.Date)
                    when = anagrafica.DTI.Date.AddDays(-1);

                bool firstQuery = true;
                while (numberOfTraceRequested <= IndicativeNumberOfTraceRequests)
                {
                    if (executeResult == MeterCommunicationResult.OK_OK)
                    {
                        string stringaLog = string.Empty; //Serve solo per il log
                        ComputeNewTraceQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);

                        if (!executeQuery)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Stop sending requests");
                            break;
                        }

                        LoggerManager.Debug("ID {0} Start " + traceType + " " + stringaLog, sr.IDTLT, byPeriod, when);

                        for (int index = 0; index < categoryIDs.Length; index++)
                        {
                            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)categoryIDs[index]);

                            if (objProps == null)
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT} Undefined properties for object 0x{(ushort)categoryIDs[index]:X2}, CtrObj:{categoryIDs[index]}");
                                continue;
                            }

                            if (IsMeasurePresent(categoryIDs[index], when))
                                continue;

                            numberOfTraceRequested++;

                            DateTime limite = TableTraceDateLimit(when);
                            GeneralPacket reqData = FillCtrTraceGenPkt(useTraceC, categoryIDs[index], passw, byPeriod, limite);
                            CtrPacket pckT = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);

                            LoggerManager.Debug($"ID {sr.IDTLT} Asking {traceType} for CLA:{anagrafica.CLA} SLA:{anagrafica.CODSLA} ID:{(ushort)(categoryIDs[index]):X2}, CtrObj:{categoryIDs[index]}");
                            ctrBaseProtocol.PackSend(pckT, false);
                        }

                        if (when == DateTime.Today)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} All requests sent for today");
                            break;
                        }
                        LoggerManager.Debug("ID {0} End " + traceType + " " + stringaLog, sr.IDTLT, byPeriod, when);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} No object to be requested");
            }
        }

        #endregion Ask for Traces

        #region Fill CTR Packets

        protected override GeneralPacket FillCtrTraceCDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrTraceCData reqData = new CtrTraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPeriod = byPeriod;
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = byPeriod == 3 ? (byte)0 : (byte)when.Day;
            return reqData;
        }

        protected override GeneralPacket FillCtrTraceDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrTraceData reqData = new CtrTraceData();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPASSW = passw;
            reqData.byPeriod = byPeriod;

            switch (byPeriod)
            {
                case (byte)TracePeriod.period15min:
                case (byte)TracePeriod.period1h:
                    //ogni quarto d'ora del giorno a partire dal quarto d'ora specificato
                    //ogni ora del giorno a partire dall'ora specificata
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    reqData.byDataStartHQ = 0xFF; //tutti
                    reqData.byCountQ = 0;  //Non viene considerato
                    break;

                case (byte)TracePeriod.period1g:
                    //ogni giorno del mese a partire dal giorno specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = 0xFF; //Tutti
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.period1m:
                    //ogni mese dell'anno a partire dal mese specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = 0xFF; //Tutti
                    reqData.byDataStartG = 0;
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.period1y:
                    //una volta all'anno a partire dal mese specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = 0;
                    reqData.byDataStartG = 0;
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0; //tutti
                    break;
            }

            return reqData;
        }

        #endregion Fill CTR Packets


        protected virtual DateTime TableTraceDateLimit(DateTime when)
        {
            return when;
        }

        public override void AskForTable(byte byChannel, byte[] passw, CtrStructs tableStructure, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //qui uso CtrTableData di 128 bytes perchè dentro il CtrV8SmsProtocol.packSend chiamo la CtrV8SmsProtocol.packMessage che usa 
                //il CtrSmsPacket che ha un packetData di 128 bytes.
                CtrTableData reqTableData = new CtrTableData();
                reqTableData.byPASSW = passw;

                CtrPacket pckQTable = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqTableData);
                pckQTable.ByStruct = (byte)tableStructure;
                ctrBaseProtocol.PackSend(pckQTable, false);
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected virtual List<CtrBaseWriteRegisterData> GetWriteRegisterDataListFromCommands(List<StrategyCommand> commands)
        {
            List<CtrBaseWriteRegisterData> writeRegisterDataList = new List<CtrBaseWriteRegisterData>();
            byte messageNumber = 0;
            CtrBaseWriteRegisterData reqData = ctrBaseProtocol.PrepareWriteRegisterData(messageNumber++);
            writeRegisterDataList.Add(reqData);
            int index = 0;

            foreach (StrategyCommand sc in commands)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Comando da processare Ticket: {sc.Ticket} Key: {sc.Key} Value: {sc.Value} CommandName: {sc.Command}");

                CtrObj objId = CtrObjVal.ParseObjectId(sc.Key);
                ushort id = (ushort)objId;
                byte[] value = mDataManager.FormatValue(objId, sc.Value);
                if (value == null)
                {
                    throw new ArgumentException($"Unsupported value type for object 0x{objId:X4}");
                }

                int length = value.Length + 2 + 1; //2=length of id; 1=legth of qlf
                if (index + length > reqData.GetWObjectsLength())
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}:Creazione nuovo RegisterData: Message number: {messageNumber}");
                    reqData.byPSES |= 0x80;
                    reqData = ctrBaseProtocol.PrepareWriteRegisterData(messageNumber++);
                    writeRegisterDataList.Add(reqData);
                    index = 0;
                }

                reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int i = 0; i < value.Length; i++)
                {
                    reqData.SetWObjectsElementAtIndex(value[i], index + i);
                }

                index += value.Length;
                reqData.byNrObj++;
            }

            return writeRegisterDataList;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            bool bResultFilled = false;
            try
            {

                //Recupero la password di profilo 0
                string strPwd = CtrKeyHelper.GetPassword(anagrafica, 0);
                if (string.IsNullOrEmpty(strPwd))
                {
                    //Password non presenti in anagrafica
                    LoggerManager.Warn($"ID {sr.IDTLT} password non trovata");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                byte[] passw = StringByteHelper.StringToByteArray(strPwd);

                AskForDataByCategoryAndSla(channel, passw, sr, ref bResultFilled);
                bool dummyBool = true;
                SendCommands(channel, passw, sr, ref dummyBool);
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex.StackTrace);
                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
            }

            sr.CommunicationResult = executeResult;
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: sr.CommunicationResult: {sr.CommunicationResult}");

            if ((!bResultFilled) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Nessun risultato acquisito");
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            return sr;
        }

        protected override List<byte[]> BuildBackupQueriesForCategoryRegister(CtrObj[] categoryIDs, byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            for (int slot = 0; slot < categoryIDs.Length; slot += MaxNumberOfIDsInAQuery)
            {
                CtrRegisterData reqData = new CtrRegisterData();
                reqData.byPASSW = passw;
                reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
                reqData.byNObjs = (byte)Math.Min(MaxNumberOfIDsInAQuery, categoryIDs.Length - slot);
                for (int index = slot; index < slot + reqData.byNObjs; index++)
                {
                    reqData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)categoryIDs[index]), index - slot);
                }

                CtrPacket pckQR = ctrBaseProtocol.CreateCtrPacket(0, 0, byChannel, reqData);
                queryDumps.Add(((CtrV8SmsProtocol)ctrBaseProtocol).PackMessage(pckQR, false));
            }
            return queryDumps;
        }

        protected override List<byte[]> BuildBackupQueriesForTableTrace(CtrObj[] traceBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistryEnhanced srAnagrafica, DateTime when)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            for (int index = 0; index < traceBIDs.Length; index++)
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)traceBIDs[index]);

                if (objProps == null)
                {
                    LoggerManager.Warn($"ID {srAnagrafica.IDTLT}: Proprietà non definite per l'oggetto 0x{(ushort)traceBIDs[index]:X2}");
                    continue;
                }

                if (IsMeasurePresent(traceBIDs[index], when))
                    continue;

                CtrTraceData reqData = new CtrTraceData();
                reqData.wIdObj = UintHelper.SwapUshort((ushort)traceBIDs[index]);
                reqData.byPASSW = passw;
                reqData.byPeriod = byPeriod;
                reqData.byDataStartA = (byte)(when.Year - 2000);
                reqData.byDataStartM = (byte)when.Month;
                reqData.byDataStartG = (byte)when.Day;
                reqData.byDataStartHQ = 0x01;       //Start from hour 1
                reqData.byCountQ = 0x19;            //Ask for 25 samples

                CtrPacket pckT = ctrBaseProtocol.CreateCtrPacket(0, 0, byChannel, reqData);
                queryDumps.Add(((CtrV8SmsProtocol)ctrBaseProtocol).PackMessage(pckT, false));
            }
            return queryDumps;
        }

        protected override List<byte[]> BuildBackupQueriesForTableTraceC(CtrObj[] traceCBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistryEnhanced srAnagrafica, DateTime when)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            for (int index = 0; index < traceCBIDs.Length; index++)
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)traceCBIDs[index]);

                if (objProps == null)
                {
                    LoggerManager.Warn($"ID {srAnagrafica.IDTLT}: Proprietà non definite per l'oggetto 0x{(ushort)traceCBIDs[index]:X2}");
                    continue;
                }

                if (IsMeasurePresent(traceCBIDs[index], when))
                    continue;

                CtrTraceCData reqData = new CtrTraceCData();
                reqData.byPASSW = passw;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)traceCBIDs[index]);
                reqData.byPeriod = byPeriod;
                DateTime DataRif = BuildDataRifPerBackupQueriesForTableTraceC(when);
                reqData.byDataRifA = (byte)(DataRif.Year - 2000);
                reqData.byDataRifM = (byte)DataRif.Month;
                reqData.byDataRifG = (byte)DataRif.Day;

                CtrPacket pckTC = ctrBaseProtocol.CreateCtrPacket(0, 0, byChannel, reqData);
                queryDumps.Add(((CtrV8SmsProtocol)ctrBaseProtocol).PackMessage(pckTC, false));
            }
            return queryDumps;
        }

        protected virtual DateTime BuildDataRifPerBackupQueriesForTableTraceC(DateTime when)
        {
            return when + TimeSpan.FromDays(1);
        }

        //Per default non fa nulla (usare in caso di cicli, attese, etc.)
        public override void Terminate()
        {
        }
    }
}
