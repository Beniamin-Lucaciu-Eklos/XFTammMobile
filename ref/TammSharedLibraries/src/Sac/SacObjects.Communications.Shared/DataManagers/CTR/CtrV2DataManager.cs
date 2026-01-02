using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV2DataManager : CtrDataManager
    {
        public CtrV2DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
            GprsDcePacketLength = 117;
            PinLength = 6;
        }

        /// <summary>
        /// Chiamato nel metodo GPRSDceGet per l'estrazione del Torr. 
        /// Si è reso necessario per differenziare il comportamento tra CTRV2 e CTRV8.
        /// Nel CTRV2 il campo TORR non esiste quindi per questo protocollo il metodo non fa niente.
        /// </summary>
        /// <param name="ix"></param>
        protected override void TorrGet(ref byte ix)
        {
        }

        public override OutType GetTraceOutType(CtrPacket receivedPacket, CtrStructs traceType, CtrFunctions function)
        {
            ushort wObjId = 0;
            if (traceType == CtrStructs.TRACE)
            {
                if (function == CtrFunctions.ANSWER)
                {
                    CtrV2TraceAnsw packData = new CtrV2TraceAnsw(receivedPacket.PacketData);
                    wObjId = UintHelper.SwapUshort(packData.wIdObj);
                }
                else if ((function == CtrFunctions.VOLUNTARY) || (function == CtrFunctions.VOLUNT_CNF))
                {
                    CtrV2VolTrace packData = new CtrV2VolTrace(receivedPacket.PacketData);
                    wObjId = UintHelper.SwapUshort(packData.wIdObj);
                }
            }
            else if (traceType == CtrStructs.TRACE_C)
            {
                CtrV2TraceCAnsw packData = new CtrV2TraceCAnsw(receivedPacket.PacketData);
                wObjId = UintHelper.SwapUshort(packData.wIdObj);
            }

            if (wObjId == 0)
                return OutType.None;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"Object undefined 0x{wObjId:x4}");
                return OutType.None;
            }

            return objProps.destNameCode;
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;
            bool rc = false;
            try
            {
                if (ctrPack.ByStruct >= 0x01 && ctrPack.ByStruct <= 0x4F)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} table extraction");
                    rc = EstraiDatiTable(ctrPack, sr);
                }
                else if (ctrPack.ByStruct > 0x4F && ctrPack.ByStruct <= 0x55)
                {
                    switch (ctrPack.ByStruct)
                    {
                        case (byte)CtrStructs.ARRAY:
                            LoggerManager.Debug($"ID {sr.IDTLT} array extraction");
                            rc = EstraiDatiArray(ctrPack, sr);
                            break;
                        case (byte)CtrStructs.ARRAY_EV:
                            LoggerManager.Debug($"ID {sr.IDTLT} array of events extraction");
                            rc = ExtractArrayOfEvents(ctrPack, sr);
                            break;
                        case (byte)CtrStructs.TRACE:
                            if (ctrPack.ByFunct == (byte)CtrFunctions.ANSWER)
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT} trace ({(byte)CtrFunctions.ANSWER:x2}) extraction");
                                rc = EstraiDatiTrace(ctrPack, sr);
                            }
                            else
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT} trace (NOT-{(byte)CtrFunctions.ANSWER:x2}) extraction");
                                rc = EstraiDatiTraceVol(ctrPack, sr);
                            }
                            break;
                        case (byte)CtrStructs.TRACE_C:
                            LoggerManager.Debug($"ID {sr.IDTLT} trace_c extraction");
                            rc = EstraiDatiTraceC(ctrPack, sr);
                            break;
                        case (byte)CtrStructs.REGISTER:
                            LoggerManager.Debug($"ID {sr.IDTLT} register extraction");
                            rc = EstraiDatiRegister(ctrPack, sr);
                            break;
                        default:
                            LoggerManager.Warn($"ID {sr.IDTLT} unmanaged struct {ctrPack.ByStruct:x2}");
                            return false;
                    }
                }
                else if (ctrPack.ByStruct > 0x55 && ctrPack.ByStruct <= 0x7F)
                {
                    //Codici riservati
                }
                else  //Da 0x80 a 0xFF codici Custom
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} custom struct extraction");
                    rc = EstraiDatiCustom(ctrPack, sr);
                }
            }
            catch (Exception e)
            {
                LoggerManager.Error($"ID {sr.IDTLT} exception in extracting data", e);
                rc = false;
            }
            return rc;
        }

        protected virtual bool EstraiDatiCustom(CtrPacket ctrPack, IStrategyResult sr)
        {
            return false;
        }

        private bool EstraiDatiArray(CtrPacket ctrPack, IStrategyResult sr)
        {
            CtrV2ArrayAnsw packData = new CtrV2ArrayAnsw(ctrPack.PacketData);

            ushort idObj = UintHelper.SwapUshort(packData.wIdObj);
            ushort indexA = UintHelper.SwapUshort(packData.wIndexA);
            byte countA = packData.byCountA;
            ushort codaLen = UintHelper.SwapUshort(packData.wCoda);
            byte[] byObjsInfo = packData.GetByObjsInfoCopy();

            sr.InternalInfo.wNumberOfEventsInQueue = codaLen;

            LoggerManager.Debug($"ID {sr.IDTLT} Extracting array of objects: 0x{idObj:x4} ({(CtrObj)idObj}), IndexA: {indexA}, CountA: {countA}, CodaLen: {codaLen}");
            if (idObj == (ushort)CtrObj.Eventi)
            {
                return ExtractEventsArray(byObjsInfo, sr, countA);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} array of objects {idObj:x4} are not supported yet");
                return false;
            }
        }

        #region Estrazione Trace

        protected bool EstraiDatiTrace(CtrPacket receivedPacket, IStrategyResult sr)
        {
            CtrV2TraceAnsw packData = new CtrV2TraceAnsw(receivedPacket.PacketData);
            TraceInfo tInfo = new TraceInfo
            {
                ReadingTime = DateTime.Now,
                byDataStartHQ = packData.byDataStartHQ,
                Period = packData.byPeriod,
                numbOfElements = packData.byNRecords,
                SummerTime = false         //In CTRV2 in una trace che deriva da una answer (non da una voluntary) non è presente l'informazione sul DST  
            };
            ushort wObjId = UintHelper.SwapUshort(packData.wIdObj);

            //Ammetto solo traces quartorarie orarie e giornaliere
            //Ossia period può valere 1,2, o 3
            //Non considero le traces mensili nè le annuali
            if (tInfo.Period == 4 || tInfo.Period == 5)
            {
                string strPeriod = tInfo.Period == 4 ? "Montly" : "Yearly";
                LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: {strPeriod} traces are not managed");
                return false;
            }

            if (tInfo.Period == 0 || tInfo.Period > 5)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: invalid period {tInfo.Period}");
                return false;
            }

            if (CalendarHelper.IsAValidDate(packData.byDataStartA + 2000, packData.byDataStartM, packData.byDataStartG, 0, 0, 0))
            {
                tInfo.ReferenceDate = new DateTime(packData.byDataStartA + 2000, packData.byDataStartM, packData.byDataStartG, 0, 0, 0);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Error in reading trace's reference date");
                return false;
            }

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Object undefined 0x{wObjId:x4}");
                return false;
            }

            tInfo.ObjProps = objProps;
            tInfo.PhysicalQuantity = objProps.destNameCode;
            tInfo.byObjsInfo = packData.byObjsInfo;

            switch (tInfo.Period)
            {
                case 1: //Quartorarie
                case 2: //Orarie
                    return ExtractTraceToMeterTrace(tInfo, sr);
                case 3: //Giornaliere
                    return ExtractTraceToMeterReadings(tInfo, sr);
                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: invalid period {tInfo.Period}");
                    return false;
            }
        }

        private bool EstraiDatiTraceVol(CtrPacket receivedPacket, IStrategyResult sr)
        {
            TraceInfo tInfo = new TraceInfo();

            CtrV2VolTrace traceVoluntary = new CtrV2VolTrace(receivedPacket.PacketData);
            tInfo.Period = traceVoluntary.byPeriod;

            //In CTRV2 i period per le traces che arrivano in una voluntary sono diversi dai period
            //delle traces che arrivano in una answer.
            //Period 1: traces orarie,  Period 2: traces giornaliere  Period 3: traces mensili.
            //Ammetto solo le orarie e le giornaliere.
            if (tInfo.Period == 3)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: Montly traces are not managed");
                return false;
            }

            if ((tInfo.Period == 0) || (tInfo.Period > 3))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: invalid period {tInfo.Period}");
                return false;
            }

            //In CTRV2 nelle traces che arrivano con una voluntary è presente anche la informazione sul DST
            // ora + 30 se ora estiva
            if (traceVoluntary.byDataServH >= 30)
            {
                traceVoluntary.byDataServH -= 30;
                tInfo.SummerTime = true;
            }

            tInfo.ReadingTime = DateTime.Now;

            tInfo.Diag = UintHelper.SwapUshort(traceVoluntary.wDiagR);
            tInfo.ObjId = UintHelper.SwapUshort(traceVoluntary.wIdObj);
            tInfo.byObjsInfo = traceVoluntary.GetByObjsInfoCopy();

            if (CalendarHelper.IsAValidDate(traceVoluntary.byDataRifA + 2000, traceVoluntary.byDataRifM, traceVoluntary.byDataRifG, 0, 0, 0))
            {
                tInfo.ReferenceDate = new DateTime(traceVoluntary.byDataRifA + 2000, traceVoluntary.byDataRifM, traceVoluntary.byDataRifG);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Errore nella lettura della data");
                return false;
            }

            ushort wObjId = UintHelper.SwapUshort(traceVoluntary.wIdObj);
            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Object undefined 0x{wObjId:x4}");
                return false;
            }

            tInfo.ObjProps = objProps;
            tInfo.PhysicalQuantity = objProps.destNameCode;
            tInfo.numbOfElements = 25;

            //Nella trace non ci sono totalizzatori

            TimeSpan period = DataHelper.GetSamplePeriod(tInfo.PhysicalQuantity);
            double totalMinutes = period.TotalMinutes;

            switch (totalMinutes)
            {
                case 60:
                    tInfo.numbOfElements = 25;
                    return ExtractTraceToMeterTrace(tInfo, sr);

                case 1440:
                    return ExtractTraceToMeterReadings(tInfo, sr);

                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} Can't extract Trace for object '{DescrizioneCTR(wObjId)}' Invalid period");
                    return false;
            }
        }

        #endregion Estrazione Trace

        #region Estrazione TraceC

        protected virtual bool EstraiDatiTraceC(CtrPacket receivedPacket, IStrategyResult sr)
        {
            uint nVal;
            TraceInfo tInfo = new TraceInfo();

            CtrV2TraceCAnsw traceAnswer = new CtrV2TraceCAnsw(receivedPacket.PacketData);

            //Prospetto 11.3.4 protocollo versione 2 se day è uguale a zero sono traces mensili e non le gestisco
            if (traceAnswer.byDataRifG == 0)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Can't extract montly TraceQ");
                return false;
            }

            tInfo.byObjsInfo = traceAnswer.byObjsInfo;

            // ora + 30 se ora estiva
            if (traceAnswer.byDataServH >= 30)
            {
                traceAnswer.byDataServH -= 30;
                tInfo.SummerTime = true;
            }

            tInfo.ReadingTime = DateTime.Now;

            //Estrazione diagnostica
            //Nelle traceQ c'è la diagnostica ridotta (corrente): ogni volta che si legge una TraceQ, si sovrascrive la dignostica
            //nelle InternalInfo della StrategyResult.
            tInfo.Diag = UintHelper.SwapUshort(traceAnswer.wDiagR);
            sr.InternalInfo.DiagnosticaRidotta = tInfo.Diag;

            tInfo.ObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);

            if (CalendarHelper.IsAValidDate(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, traceAnswer.byDataRifG, 0, 0, 0))
            {
                tInfo.ReferenceDate = new DateTime(traceAnswer.byDataRifA + 2000, traceAnswer.byDataRifM, traceAnswer.byDataRifG);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} error collecting ReferenceDate");
                return false;
            }

            ushort wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Object undefined 0x{wObjId:x4}");
                return false;
            }

            tInfo.ObjProps = objProps;
            tInfo.PhysicalQuantity = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            tInfo.numbOfElements = (byte)(tInfo.byObjsInfo.Length / (nValLen + 1));

            //Fino alla working 8 NON ci sono le quantità giuste nei totalizzatori di P_h e T_h
            if (CheckEstraiTotalizzatoreTraceC(objProps.destNameCode))
            {
                nVal = UintHelper.SwapUint(traceAnswer.dwTotalizz);

                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(traceAnswer.byQlfTot, nVal, 4);

                sr.Readings.Add(new MeterReading()
                {
                    Value = ValueAndCheck.Value,
                    //Qui attivano solo P_h e Qb_h pertanto i totalizzatori sono Tot_Vb_g e Tot_Vm_g,
                    PhysicalQuantity = DataHelper.GetTotForTraceOf(objProps.destNameCode),
                    Check = ValueAndCheck.Check,
                    //Il timestamp del totalizzatore deve essere uguale al timestamp dell'ultimo campione della curva.
                    //L'ultimo campione della curva oraria che ha una certa data di riferimento si chiude alla ofg del giorno 
                    //successivo alla data di riferimento
                    Timestamp = tInfo.ReferenceDate.Date.AddDays(1).AddHours(ofgc),
                    TariffId = CtrQlf.GetFascia(traceAnswer.byQlfTot)
                });
            }

            TimeSpan period = DataHelper.GetSamplePeriod(tInfo.PhysicalQuantity);
            double totalMinutes = period.TotalMinutes;

            switch (totalMinutes)
            {
                case 60:
                    //return ExtractTraceCToHourlyMeterTrace(tInfo, sr);
                    tInfo.numbOfElements = 25;
                    return ExtractTraceToMeterTrace(tInfo, sr);

                case 1440:
                    return ExtractTraceToMeterReadings(tInfo, sr);

                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} Can't extract TraceQ for object '{DescrizioneCTR(wObjId)}' Invalid period");
                    return false;
            }
        }

        //Fino alla working 8 NON ci sono le quantità giuste nei totalizzatori di P_h e T_h
        protected override bool CheckEstraiTotalizzatoreTraceC(OutType destNameCode)
        {
            return (destNameCode == OutType.Qb_h) || (destNameCode == OutType.Qm_1h);
        }

        #endregion Estrazione TraceC

        #region Estrazione Register

        private bool EstraiDatiRegister(CtrPacket ctrPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;

            CtrV2RegAnsw packDataV2 = new CtrV2RegAnsw(ctrPack.PacketData);

            byNumObj = packDataV2.byNObjs;
            byTypeAtt = packDataV2.byTypeAttr;
            byObjsInfo = packDataV2.byObjsInfo;

            return DatiRegisterGet(ctrPack.ByChan, byNumObj, byTypeAtt, byObjsInfo, sr);
        }


        protected override bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.WakeUpConfiguration == null)
                sr.CurrentDeviceConfiguration.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.CurrentDeviceConfiguration.WakeUpConfiguration;

            strategyWindow.DON = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            strategyWindow.DOFF = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;

            //Salto gli 8 bytes per p_g_feriale
            ix += 8;

            //Salto gli 8 bytes per p_g_festivo
            ix += 8;

            LoggerManager.Debug("ID {0}: dump:\r\n{1}", sr.IDTLT, LogHelper.DumpObject(strategyWindow));
            return true;
        }

        protected override bool DatiConfigurazioneGetVoluntary(CtrObj voluntaryObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            int profile;
            switch (voluntaryObjId)
            {
                case CtrObj.CfgSpontanee0:
                    profile = 0;
                    break;
                case CtrObj.CfgSpontanee1:
                    profile = 1;
                    break;
                case CtrObj.CfgSpontanee2:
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
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VoluntaryConfigurations.Add(voluntaryConfiguration);
                }

                voluntaryConfiguration.ObjectToTransmit = CtrObjVal.ConvertObjectIdToString((CtrObj)nVal);
                ix += 2;

                voluntaryConfiguration.Period = byObjsInfo[ix];
                ix++;

                LoggerManager.Debug("ID {0}: dump:\r\n{1}", sr.IDTLT, LogHelper.DumpObject(voluntaryConfiguration));
            }
            return true;
        }


        /// <summary>
        /// Chiamato dento PINGet per estrarre il DCE.
        /// Si è reso necessario per differenziare il comportamento tra CTRV2 e CTRV8.
        /// Nel CTRV2 il campo è presente ma devo saltarlo
        /// Per saltare il campo Dce incremento l'indice ix.
        /// </summary>
        protected override void PinDceGet(ref byte ix)
        {
            ix++;
        }

        /// <summary>
        /// Metodo di estrazione dell'oggetto E.0.1 Valido per il CTRV2
        /// </summary>
        /// <param name="byTypeAtt"></param>
        /// <param name="byObjsInfo"></param>
        /// <param name="ix"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected override bool InboundDataCPGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;


            //note: funzione predisposta per implementazione su terminale
            ((TerminaleExtraInfo)sr.InternalInfo).inboundData = new InboundData();

            try
            {
                //Leggo il P_Mese
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.mese = byObjsInfo[ix++];

                //Saltp P_Giorno
                ix++;

                //Leggo il delay
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.delay = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
                ix += 3;
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Error in decoding InboundData");
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData = null;
                return false;
            }

            return true;
        }

        #endregion Estrazione Register


        private bool EstraiDatiTable(CtrPacket ctrPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;

            CtrV2TableAnsw packDataV2 = new CtrV2TableAnsw(ctrPack.PacketData);

            byObjsInfo = packDataV2.GetByTableInfoCopy();

            switch (ctrPack.ByStruct)
            {
                case (byte)CtrStructs.IDENTIF:
                    return DatiTableIdentification(byObjsInfo, sr);

                case (byte)CtrStructs.AUTHENT:
                    return DatiTableAuthentication(byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DEC:
                    return DatiTableDEC(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DECF: //non metto DECF1 e DECF2: in CTRV2 non c'erano.
                    return DatiTableDECF(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} Data struct {ctrPack.ByStruct:x2} is not implemented yet");
                    return false;
            }
        }

        protected override bool DatiTableIdentification(byte[] tableData, IStrategyResult sr)
        {
            byte ix = 0;

            //I primi 7 bytes contengono il PDR, li metto nella configurazione corrente
            byte[] pdrByteArray = new byte[7];
            Array.Copy(tableData, ix, pdrByteArray, 0, 7);
            ix += 7;
            sr.CurrentDeviceConfiguration.PDR = StringByteHelper.ByteArrayToString(pdrByteArray);

            //Gli altri 35 bytes contengono l'ALL_PA, questo mi serve!
            DatiMeterInfoGetAllPA(2, tableData, ref ix, sr);

            //Numero canali gestiti
            LoggerManager.Debug($"ID {sr.IDTLT} NCG: {tableData[ix]}");
            ix += 1;


            //Ampiezza del buffer degli eventi
            uint emsize = UintHelper.ByteArrToUInt(tableData, ix, 3);
            LoggerManager.Debug($"ID {sr.IDTLT} Ampiezza buffer eventi: {emsize}");
            ix += 3;
            if (sr.InternalInfo is TerminaleExtraInfo)
                ((TerminaleExtraInfo)sr.InternalInfo).EmSize = emsize;

            //Puk
            LoggerManager.Debug($"ID {sr.IDTLT} Puk: {LogHelper.HexFormat(tableData, ix, 16)}");
            ix += 16;

            //MAC
            LoggerManager.Debug($"ID {sr.IDTLT} MAC: {LogHelper.HexFormat(tableData, ix, 4)}");
            ix += 4;

            //Anagrafica contatore
            DatiGetAnagraficaContatore(tableData, ref ix, sr);

            return true;
        }

        private bool DatiTableAuthentication(byte[] tableData, IStrategyResult sr)
        {
            //Non è necessaria una meter table: non vado ad appesantire la strategyresult: prendo solo i dati che mi interessano
            byte ix = 0;

            //I primi 7 bytes contengono il PDR, non mi servono e li salto
            ix += 7;


            byte[] dataOraLongFormat = new byte[9];
            Array.Copy(tableData, ix, dataOraLongFormat, 0, 9);
            ix += 9;
            byte dataOraIndex = 0;
            DatiClockValueGet(2, dataOraLongFormat, ref dataOraIndex, sr);

            byte[] oraLegale = new byte[5];
            Array.Copy(tableData, ix, oraLegale, 0, 5);
            ix += 5;


            //due bytes per lo shift: non mi interessano
            ix += 2;

            //Quattro bytes per la diagnostica
            //I primi due li skippo: non entrano in uno ushort delle InternalInfo (sono comunque riservati/disponibili, quindi piuttosto inutili)
            //Da specifica, questa è la diagnostica corrente
            ix += 2;
            sr.InternalInfo.DiagnosticaRidotta = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2); //Prendo i due byte meno significativi (corrispondono alla DiagRidotta delle TraceQ), poi incremento l'indice di altri 2
            ix += 2;

            //Ora fine giorno
            ix += 1;

            //Numero di eventi in coda
            sr.InternalInfo.wNumberOfEventsInQueue = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
            ix += 2;

            //Stato del dispositivo
            sr.CurrentDeviceConfiguration.DeviceStatus = tableData[ix++];

            //Numero di canali gestiti
            ix += 1;

            //Ampiezza buffer eventi
            ix += 3;

            //Identificativo programmi tariffari
            ix += 9;

            byte[] idSFTW = new byte[11];
            Array.Copy(tableData, ix, idSFTW, 0, 11);
            //ix += 11; 
            byte idSFTWIndex = 0;
            DatiMeterInfoGetIdentifSW(2, idSFTW, ref idSFTWIndex, sr);

            return true;
        }


        private bool DatiTableDEC(byte byChan, byte byStruct, byte[] tableData, IStrategyResult sr)
        {
            TableDecIDSizeTuple[] valueDefs = new TableDecIDSizeTuple[]
            {
                new TableDecIDSizeTuple(TableDecIDs.TotVm, 4, true),
                new TableDecIDSizeTuple(TableDecIDs.TotVb, 4, true),
                new TableDecIDSizeTuple(TableDecIDs.TotVme, 4, true),
                new TableDecIDSizeTuple(TableDecIDs.Qm, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.Qb, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.SInput, 1, false),
                new TableDecIDSizeTuple(TableDecIDs.SAInput, 1, false),
            };
            return ReadingTableDEC(byChan, byStruct, tableData, valueDefs, sr);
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
                case CtrObjType.WakeUpValue:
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

                //Secondo CTRV2 descritto nella revisione di novembre 2009
                case CtrObjType.RifTelSACValue: //E.3.1
                    RifTelSACKinds kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    int ix = 0;
                    int fieldLen = 20;
                    switch (kind)
                    {
                        case RifTelSACKinds.GPRS:
                            bytes = new byte[1 + fieldLen];
                            bytes[ix++] = 0; //qlf
                            bytes[ix++] = (byte)4;
                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, ix, 4);
                            ix += 4;
                            ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            bytes[ix++] = (byte)((gprsPort >> 8) & 0xFF);
                            bytes[ix++] = (byte)(gprsPort & 0xFF);
                            break;

                        case RifTelSACKinds.SMS:
                        case RifTelSACKinds.GSM:
                            bytes = new byte[1 + fieldLen];
                            bytes[ix++] = 0; //qlf
                            if (kind == RifTelSACKinds.SMS)
                                bytes[ix++] = (byte)2;
                            else
                                bytes[ix++] = (byte)3;
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, ix++, Math.Min(bytesSms.Length, fieldLen)); //Limito la lunghezza del numero di telefono a 14 bytes
                            break;

                        case RifTelSACKinds.DISAB:
                            bytes = new byte[1 + fieldLen];
                            break;
                    }
                    break;

                //Secondo CTRV2
                case CtrObjType.RifTelServerValue: //E.2.1
                    kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    ix = 0;
                    fieldLen = 20;
                    int telNumLength = 14;
                    switch (kind)
                    {
                        case RifTelSACKinds.GPRS:
                            bytes = new byte[1 + fieldLen];
                            bytes[ix++] = 0; //qlf
                            bytes[ix++] = (byte)3; //Tipo del riferimento: SMS/GSM/GPRS in CTRV2
                            //Mi sposto in avanti di 14 bytes per saltare lo spazio riservato al numero di telefono
                            ix += telNumLength;
                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, ix, 4);
                            ix += 4;
                            //qui c'è anche la porta
                            ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            bytes[ix++] = (byte)((gprsPort >> 8) & 0xFF);
                            bytes[ix++] = (byte)(gprsPort & 0xFF);
                            break;
                        case RifTelSACKinds.SMS:
                        case RifTelSACKinds.GSM:
                            ix = 0;
                            bytes = new byte[1 + fieldLen];
                            bytes[ix++] = 0; //qlf
                            if (kind == RifTelSACKinds.GSM)
                                bytes[ix++] = (byte)2; //Tipo del riferimento: GSM in CTRV2
                            else
                                bytes[ix++] = (byte)3; //Tipo del riferimento: SMS/GSM/GPRS in CTRV2
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, ix, Math.Min(bytesSms.Length, telNumLength)); //Limito la lunghezza del numero di telefono a 14 bytes
                            break;
                        case RifTelSACKinds.DISAB:
                            bytes = new byte[1 + fieldLen];
                            break;
                    }
                    break;

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }


        #region formattazione pacchetto modifica PIN DCE

        public override byte[] FormatPinDce(string value)
        {
            if (!CheckPinValue(value))
                return null;

            byte[] bytes = new byte[1 + 1 + PinLength];
            int ix = 0;
            bytes[ix++] = 0;  //qualificatore
            bytes[ix++] = 1;  //DCE

            for (int i = 0; i < Math.Min(PinLength, value.Length); i++)
                bytes[ix++] = Convert.ToByte(value[i]);

            return bytes;
        }

        protected override bool CheckPinValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length != PinLength - 2)
                return false;

            if (value.Any(c => !char.IsDigit(c)))
                return false;

            return true;
        }

        #endregion formattazione pacchetto modifica PIN DCE
    }
}
