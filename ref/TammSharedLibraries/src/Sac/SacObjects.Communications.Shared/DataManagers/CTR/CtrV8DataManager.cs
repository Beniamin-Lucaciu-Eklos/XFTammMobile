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
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8EventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrEventCodes;
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrValveCommandEventCodes;

        public static ReadOnlyDictionary<byte, string> DictParametroDiSicurezza;
        public static ReadOnlyDictionary<byte, string> DictModulo;

        static CtrV8EventDictionaries()
        {
            if (CtrEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x45] = new EgId.EInfo("Riservato", EventStartEnd.NonDefinito, EgId.Riservato),
                    [0x49] = new EgId.EInfo("Cut-off di portata", EventStartEnd.NonDefinito, EgId.CutOffPortata),
                    [0x4A] = new EgId.EInfo("Cut-off di pressione", EventStartEnd.NonDefinito, EgId.CutOffPressione),
                    [0x4B] = new EgId.EInfo("Arresto del calcolo volumi alla condizioni termodinamiche di riferimento", EventStartEnd.NonDefinito, EgId.StopCalcoloVolumiAlleCondizDiRif),
                    [0x4C] = new EgId.EInfo("Modifica di un parametro di sicurezza", EventStartEnd.NonDefinito, EgId.ModificaDiUnParametroDiSicurezza),
                    [0x4D] = new EgId.EInfo("Sostituzione batteria", EventStartEnd.NonDefinito, EgId.CambioBatteria),
                };

                CtrEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrEventCodes);
            }

            if (CtrValveCommandEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrValveCommandEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x60] = new EgId.EInfo("Ricevuto comando valvola", EventStartEnd.NonDefinito, EgId.RicevutoComandoValvola),
                    [0x61] = new EgId.EInfo("Attuato comando valvola", EventStartEnd.NonDefinito, EgId.AttuatoComandoValvola),
                    [0x62] = new EgId.EInfo("Diagnostica valvola", EventStartEnd.NonDefinito, EgId.DiagnosticaValvola),
                    [0x63] = new EgId.EInfo("Bloccato codice di apertura", EventStartEnd.NonDefinito, EgId.BloccatoCodiceDiAperturaValvola),
                };

                CtrValveCommandEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrValveCommandEventCodes);
            }

            if (DictParametroDiSicurezza == null)
            {
                Dictionary<byte, string> tmpDictParametroDiSicurezza = new Dictionary<byte, string>()
                {
                    [0x00] = "Codice riservato",
                    [0x01] = "Ricevuto un comando S (secret) per la modifica delle chiavi",
                    [0x02] = "Modificata la chiave di cifratura di esercizio del profilo",
                    [0x03] = "Modificata la chiave di cifratura temporanea",
                    [0x04] = "Modificata la chiave di cifratura di fabbrica",
                    [0x05] = "Modificata la password",
                    [0x06] = "Codice riservato",
                    [0x07] = "Codice riservato",
                    [0xFF] = "Codice riservato"
                };

                DictParametroDiSicurezza = new ReadOnlyDictionary<byte, string>(tmpDictParametroDiSicurezza);
            }

            if (DictModulo == null)
            {
                Dictionary<byte, string> tmpDictModulo = new Dictionary<byte, string>()
                {
                    [0x00] = "Modulo Non definito",
                    [0x01] = "M1: modulo misura",
                    [0x02] = "M2: modulo conversione (EVCD)",
                    [0x03] = "M3: modulo registrazione dei dati",
                    [0x04] = "M4: modulo comunicazione"
                };

                DictModulo = new ReadOnlyDictionary<byte, string>(tmpDictModulo);
            }
        }
    }

    public class CtrV8EventManager : CtrEventManager
    {
        #region Eventi: suddivisione in gruppi
        public override bool IsStandardEvent(byte byCode)
        {
            return (byCode >= 0x30) && (byCode <= 0x4D);
        }

        public override bool IsReservedAbove(byte byCode)
        {
            return (byCode >= 0x4E) && (byCode <= 0x7F);
        }

        #endregion Eventi: suddivisione in gruppi

        #region Eventi: estrazione dei codici

        protected override EgId.EInfoBase GetStandardEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV8EventDictionaries.CtrEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetStandardEventByCode(byCode);
        }

        protected override EgId.EInfoBase GetReservedAboveEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV8EventDictionaries.CtrValveCommandEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetReservedAboveEventByCode(byCode);
        }
        #endregion Eventi: estrazione dei codici


        public override string GetParametroDiSicurezza(byte byCode)
        {
            if (CtrV8EventDictionaries.DictParametroDiSicurezza.TryGetValue(byCode, out string result))
                return result;
            return base.GetParametroDiSicurezza(byCode);
        }

        public override string GetModulo(byte byModulo)
        {
            string result;
            if (CtrV8EventDictionaries.DictModulo.TryGetValue(byModulo, out result))
                return result;
            return base.GetModulo(byModulo);
        }
    }

    public class CtrV8DataManager : CtrDataManager
    {
        public CtrV8DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
            apnLength = 113;
            //Per il CTRV8 il parametro TORR del comando APN è presente, quindi
            //indico che il parametro è presente e ne inizializzo il valore a 5.
            //Prima il valore 5 era scritto a codice, adesso parametrizzo per 
            //poterlo cambiare nelle classi derivate. All'epoca avevo scelto
            //arbitrariamente il valore 5, ma visto che fino ad ora è andato
            //sempre bene lo lascio.
            torrBytePresent = true;
            torrByteValue = 5;
            ctrEventLen = 18;
            RiftelServertelNumFieldLength = 21;
            RiftelSacNumFieldLength = 14;
            SerialNumberLength = 13; //Valido per il V8
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8EventManager();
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
                else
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
                        //Nel CTRV8 la Trace non arriva mai come voluntary. Almeno nella documentazione non c'è.
                        case (byte)CtrStructs.TRACE:
                            LoggerManager.Debug($"ID {sr.IDTLT} trace extraction");
                            rc = EstraiDatiTrace(ctrPack, sr);
                            break;
                        //Nel CTRV8 la TraceC può arrivare anche come voluntary, ma la documentazione dice che
                        //i pacchetti sono identici.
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
            }
            catch (Exception e)
            {
                LoggerManager.Error($"ID {sr.IDTLT} exception in extracting data: {e}");
                rc = false;
            }
            return rc;
        }

        private bool EstraiDatiArray(CtrPacket receivedPacket, IStrategyResult sr)
        {
            CtrArrayAnsw packData = new CtrArrayAnsw(receivedPacket.PacketData);

            ushort idObj = UintHelper.SwapUshort(packData.wIdObj);
            ushort indexA = UintHelper.SwapUshort(packData.wIndexA);
            byte countA = packData.byCountA;
            ushort codaLen = UintHelper.SwapUshort(packData.wCoda);
            byte[] byObjsInfo = packData.GetByObjsInfoCopy();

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

        public override OutType GetTraceOutType(CtrPacket receivedPacket, CtrStructs traceType, CtrFunctions function)
        {
            ushort wObjId = 0;
            if (traceType == CtrStructs.TRACE)
            {
                CtrTraceAnsw packData = new CtrTraceAnsw(receivedPacket.PacketData);
                wObjId = UintHelper.SwapUshort(packData.wIdObj);
            }
            else if (traceType == CtrStructs.TRACE_C)
            {
                CtrTraceCAnsw packData = new CtrTraceCAnsw(receivedPacket.PacketData);
                wObjId = UintHelper.SwapUshort(packData.wIdObj);
            }
            else
                return OutType.None;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"Object undefined 0x{wObjId:x4}");
                return OutType.None;
            }

            return objProps.destNameCode;
        }

        protected virtual bool EstraiDatiTrace(CtrPacket receivedPacket, IStrategyResult sr)
        {
            ushort wObjId;
            byte year, month, day;
            TraceInfo tInfo = new TraceInfo
            {
                ReadingTime = DateTime.Now
            };

            CtrTraceAnsw packData = new CtrTraceAnsw(receivedPacket.PacketData);

            year = packData.byDataStartA;
            month = packData.byDataStartM;
            day = packData.byDataStartG;
            tInfo.byDataStartHQ = packData.byDataStartHQ;
            tInfo.Period = packData.byPeriod;
            tInfo.numbOfElements = packData.byNRecords;
            //In CTRV8 nella trace non è presente l'informazione su DST.
            tInfo.SummerTime = false;
            tInfo.byObjsInfo = packData.byObjsInfo;

            wObjId = UintHelper.SwapUshort(packData.wIdObj);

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

            if (CalendarHelper.IsAValidDate(year + 2000, month, day, 0, 0, 0))
            {
                tInfo.ReferenceDate = new DateTime(year + 2000, month, day, 0, 0, 0);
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

            switch (tInfo.Period)
            {
                case 1: //Quartorarie
                case 2: //Orarie
                    TInfoChangesForFix(tInfo, sr);
                    return ExtractTraceToMeterTrace(tInfo, sr);
                case 3: //Giornaliere
                    return ExtractTraceToMeterReadings(tInfo, sr);
                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} Can't extract trace: invalid period {tInfo.Period}");
                    return false;
            }
        }

        //Questo metodo qui non fa niente. E' usato nel CPL_Elster DataManager per il bug della 25ma ora
        protected virtual void TInfoChangesForFix(TraceInfo tInfo, IStrategyResult sr)
        {
        }

        #endregion Estrazione Trace

        #region Estrazione TraceC

        protected virtual bool EstraiDatiTraceC(CtrPacket receivedPacket, IStrategyResult sr)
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

            tInfo.ReadingTime = DateTime.Now;

            //Ogni TraceC contiene una DiagnosticaRidottaStorica relativa al giorno indicato nella Data Di Riferimento 
            //della TraceC stessa. Si sovrascrive la diagnostica ad ogni TraceC ricevuta.
            tInfo.Diag = UintHelper.SwapUshort(traceAnswer.wDiagRG);
            sr.InternalInfo.DiagnosticaRidotta = tInfo.Diag;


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
                LoggerManager.Warn($"ID {sr.IDTLT} Errore nella lettura della data");
                return false;
            }

            nVal = UintHelper.SwapUint(traceAnswer.dwTotalizz);

            ushort wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Object undefined 0x{wObjId:x4}");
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
                    LoggerManager.Warn($"ID {sr.IDTLT} Can't extract TraceC for object '{DescrizioneCTR(wObjId)}' Invalid period {tInfo.Period}");
                    return false;
            }
        }

        #endregion Estrazione TraceC

        #region Estrazione Register
        private bool EstraiDatiRegister(CtrPacket ctrPacket, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;

            CtrRegAnsw packDataV8 = new CtrRegAnsw(ctrPacket.PacketData);

            byNumObj = packDataV8.byNObjs;
            byTypeAtt = packDataV8.byTypeAttr;
            byObjsInfo = packDataV8.GetByObjsInfoCopy();

            return DatiRegisterGet(ctrPacket.ByChan, byNumObj, byTypeAtt, byObjsInfo, sr);
        }

        #region Estrazione dati richiesti solo da TammMobile

        protected override void MatricolaContatoreGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            byte[] val = new byte[13];
            Array.Copy(byObjsInfo, ix, val, 0, 13);
            ((TerminaleExtraInfo)sr.InternalInfo).anagraficaContatore.MatricolaCont = StringByteHelper.ByteArrayToString(val);
            ix += 13;
        }

        protected bool PgvGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.Tipo = (byObjsInfo[ix++] << 8) | byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.GiorniNc = byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.TentFr = byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.PercBatt = (short)byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.TpsBatt = (short)byObjsInfo[ix++];
            ix += 8;
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.T = (short)((byObjsInfo[ix++] << 8) | byObjsInfo[ix++]);
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.Ql = (short)((byObjsInfo[ix++] << 8) | byObjsInfo[ix++]);
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.Tent = byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).Pgv.TentPssw = byObjsInfo[ix++];
            return true;
        }

        #endregion Estrazione dati richiesti solo da TammMobile

        #endregion Estrazione Register

        #region Estrazione Table

        private bool EstraiDatiTable(CtrPacket ctrPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;

            CtrTableAnsw packData = new CtrTableAnsw(ctrPack.PacketData);

            byObjsInfo = packData.GetByTableInfoCopy();

            switch (ctrPack.ByStruct)
            {
                case (byte)CtrStructs.IDENTIF:
                    return DatiTableIdentification(byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DE0:
                    return DatiTableDE0(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DEC:
                    return DatiTableDEC(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DECF:
                case (byte)CtrStructs.TABLE_DECF1:
                case (byte)CtrStructs.TABLE_DECF2:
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


            //Anagrafica contatore
            DatiGetAnagraficaContatore(tableData, ref ix, sr);

            //Numero progressivo ultimo evento metrologico
            uint nem = UintHelper.ByteArrToUInt(tableData, ix, 2);
            LoggerManager.Debug($"ID {sr.IDTLT} NEM: {nem}");
            ix += 2;
            if (sr.InternalInfo is TerminaleExtraInfo terminalInfo)
                terminalInfo.NEM = nem;

            //Numero progressivo ultimo evento allarme
            uint nea = UintHelper.ByteArrToUInt(tableData, ix, 2);
            LoggerManager.Debug($"ID {sr.IDTLT} NEA: {nea}");
            ix += 2;

            //Numero progressivo ultimo evento trigger
            LoggerManager.Debug($"ID {sr.IDTLT} NET: {tableData[ix]}");
            ix += 1;

            //Stato del dispositivo
            sr.CurrentDeviceConfiguration.DeviceStatus = tableData[ix++];
            LoggerManager.Debug($"ID {sr.IDTLT} DeviceStatus: {sr.CurrentDeviceConfiguration.DeviceStatus}");

            //Puk
            LoggerManager.Debug($"ID {sr.IDTLT} puk: {LogHelper.HexFormat(tableData, ix, 8)}");
            ix += 8;

            //ID-PT
            LoggerManager.Debug($"ID {sr.IDTLT} idpt: {LogHelper.HexFormat(tableData, ix, 9)}");
            ix += 9;

            LoggerManager.Debug($"ID {sr.IDTLT} idSFTW: {LogHelper.HexFormat(tableData, ix, 11)}");
            DatiMeterInfoGetIdentifSW(2, tableData, ref ix, sr);

            return true;
        }


        private bool DatiTableDE0(byte byChan, byte byStruct, byte[] tableData, IStrategyResult sr)
        {
            TableDe0IDSizeTuple[] valueDefs = new TableDe0IDSizeTuple[]
            {
                new TableDe0IDSizeTuple(TableDe0IDs.Shift, 2, false),
                new TableDe0IDSizeTuple(TableDe0IDs.DIAGN, 4, false),
                new TableDe0IDSizeTuple(TableDe0IDs.NEM, 2, false),
                new TableDe0IDSizeTuple(TableDe0IDs.SD, 1, false),
                new TableDe0IDSizeTuple(TableDe0IDs.S_stat, 2, false)
            };
            return ReadingTableDE0(byChan, byStruct, tableData, valueDefs, sr);
            //return DatiTableDE0(byChan, byStruct, tableData, valueDefs, sr);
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
                new TableDecIDSizeTuple(TableDecIDs.P, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.T, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.C, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.Z, 3, true),
                new TableDecIDSizeTuple(TableDecIDs.Shift, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.NEM, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.SD, 1, false),
                new TableDecIDSizeTuple(TableDecIDs.S_stat, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.GSM_1, 1, false)
            };

            return ReadingTableDEC(byChan, byStruct, tableData, valueDefs, sr);
            //return DatiTableDEC(byChan, byStruct, tableData, valueDefs, sr);
        }

        protected override void DiagnRSTabellaDECF(ref byte index)
        {
            // DiagnRS: Diagnostica Storica Ridotta alla fine del periodo
            index += 2;
        }

        #endregion Estrazione Table


        protected override bool DatiConfigurazioneGetIndirizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.Indirizzo);
            //uint nValLen = (uint)objProps.valLength;
            //In CTRV2 la lunghezza dell'indirizzo è di 4 bytes. In CTRV8 è di 2.
            return DatiConfGetSacIndirizzo(2, qlf, byObjsInfo, ref ix, sr);
        }

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieAutonomiaResidua);
            //uint nValLen = (uint)objProps.valLength;

            //Non uso le funzioni generiche perchè i valori sono diversi nelle varie versioni
            uint nValLen = 3;
            uint nVal;
            // -----------> M1 Modulo misura (perchè è saltato?)
            ix += (byte)nValLen;

            // -----------> M2 Modulo conversione
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryCorrector = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryCorrector: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            // -----------> M3 Modulo datalogger
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;

            ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryDataLogger = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");


            // -----------> M4 Modulo comunicazioni
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;

            ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryModem = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryModem: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");
            return true;
        }

        protected override void DatiGetFromBuffer(CtrObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            switch (objectId)
            {
                case CtrObj.SostituzioneBatterie:               //Oggetto aggiunto nella ver. 8
                    DatiSostituzioneBatterieValueGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.StatoComunicazione:
                    StatoComunicazioneGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.PGV:
                    PgvGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        //Estrazione CTRObj.SostituzioneBatterie 11.0.A (F_SOSBAT)
        protected void DatiSostituzioneBatterieValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)    //val
            {
                //Verifica presenze strutture di ricezione
                //if (sr.InternalInfo == null)    <-- Già inizializzata nel costruttore della IStrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                //Estrazone array di bytes da trama ricevuta e
                //Decodifica dati da array ad apposita struttura
                string[] rows = new string[4];
                for (int i = 0; i < 4; ++i)
                {
                    byte byTmp = byObjsInfo[ix++];
                    int Qty = byTmp & 0x0F;
                    int Typ = (byTmp >> 4) & 0x0F;
                    rows[i] = $"{(ModuloBatterie)i} con {Qty} batterie di tipo {Typ}";
                }

                //LOG
                LoggerManager.Debug($"ID {sr.IDTLT} - Dati sostituzione batterie: modulo {string.Join(", ", rows)}");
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

        private void StatoComunicazioneGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)    //val
                return;


            byte year = byObjsInfo[ix++];
            byte month = byObjsInfo[ix++];
            byte day = byObjsInfo[ix++];
            byte hour = byObjsInfo[ix++];
            byte minute = byObjsInfo[ix++];
            byte second = byObjsInfo[ix++];

            ((TerminaleExtraInfo)sr.InternalInfo).statoComunicazione.tStart = new DateTime(year, month, day, hour, minute, second);

            year = byObjsInfo[ix++];
            month = byObjsInfo[ix++];
            day = byObjsInfo[ix++];
            hour = byObjsInfo[ix++];
            minute = byObjsInfo[ix++];
            second = byObjsInfo[ix++];

            ((TerminaleExtraInfo)sr.InternalInfo).statoComunicazione.tEnd = new DateTime(year, month, day, hour, minute, second);

            bool running = false;
            if (byObjsInfo[ix++] != 0)
                running = true;

            ((TerminaleExtraInfo)sr.InternalInfo).statoComunicazione.running = running;

            byte esito = byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).statoComunicazione.esitoComunicazione = (EsitoComunicazione)esito;
        }

        protected override void PopulateEventOperator(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
            //estraggo l'operatore dal mese dell'evento.
            byte mask = 0xF0;
            byte operatore = (byte)(((byte)(packEvent.byDataEvM & mask)) >> 4);
            //Dalla specifica leggo: 
            //"I bit 4-7 indicano l’operatore che ha generato l’evento con la seguente convenzione:
            //0 = operatore non definito (per gli eventi non generati da operatore); 1 = operatore 0; Ah = operatore 9"
            //Per questo diminuisco di 1 il valore dell'operatore. 
            //Nel caso di eventi non generati da nessun operatore si ottiene il valore 255.
            operatore--;
            //mask = 0x0F;
            //packEvent.byDataEvM = (byte)(packEvent.byDataEvM & mask);
            packEvent.byDataEvM = (byte)(packEvent.byDataEvM & ~mask);
            meterEv.OperatoreEvento = operatore;
        }

        protected override void PopulateEventProfile(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
            //estraggo il profilo dal giorno dell'evento.
            byte mask = 0xE0;
            byte profilo = (byte)(((byte)(packEvent.byDataEvG & mask)) >> 5);
            //Dalla specifica leggo:
            //"I bit 5-7 indicano il profilo che ha generato l’evento con la seguente convenzione:
            //0 = profilo non definito (per gli eventi non generati da operatore); 1 = profilo 0; 5 = profilo 4"
            //Per questo diminuisco di 1 il valore del profilo. 
            //Nel caso di eventi non generati da nessun operatore, e quindi nessun profilo, si ha il valore 255.
            profilo--;
            //mask = 0x1F;
            //packEvent.byDataEvG = (byte)(packEvent.byDataEvG & mask);
            packEvent.byDataEvG = (byte)(packEvent.byDataEvG & ~mask);
            meterEv.ProfiloEvento = profilo;
        }

        protected override void PopulateEventAdditionalInfo(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
            uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
            uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
            String InfoAdd1TotQlf = packEvent.GetTotalizerQualifier().ToString("X2", CultureInfo.InvariantCulture);
            String InfoAdd1AddField1 = dwVal1.ToString("X8", CultureInfo.InvariantCulture);
            meterEv.InfoAggiuntive1 = InfoAdd1TotQlf + InfoAdd1AddField1;
            meterEv.InfoAggiuntive2 = dwVal3.ToString("X8", CultureInfo.InvariantCulture);
        }

        public override void CtrProcessaDatiEvento(MeterEvent meterEv)
        {
            byte byCode;
            string strVal1;
            string strVal3;
            uint dwVal1;
            uint dwVal3;

            //Perché fa il parse su Descrizione anziché su HexEvento?
            ushort.TryParse(meterEv.HexEvento, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort us);
            byCode = (byte)us;

            strVal1 = meterEv.InfoAggiuntive1;
            strVal3 = meterEv.InfoAggiuntive2;

            //suppongo che qui mi arrivi una stringa di 10 caratteri: 2 per il primo byte (FF) e 8 per il l'ushort (FFFFFFFF)
            if (strVal1.Length == 10)
            {
                string totQualifierString = strVal1.Substring(0, 2);
                string infoAdd1 = strVal1.Substring(2, 8);

                ushort.TryParse(totQualifierString, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usTotQualifier);
                byte byTotQualifier = (byte)usTotQualifier;
                uint.TryParse(infoAdd1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal1);
                uint.TryParse(strVal3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal3);

                LoggerManager.Debug($"meterEv.ProgressivoEvento: {meterEv.ProgressivoEvento}");
                LoggerManager.Debug($"strVal1: {strVal1}");
                LoggerManager.Debug($"strVal3: {strVal3}");
                LoggerManager.Debug($"byTotQualifier: {byTotQualifier}");
                LoggerManager.Debug($"dwVal1: {dwVal1}, dwVal3: {dwVal3}");

                //gestione info aggiuntive
                string InfoAggiuntive1, InfoAggiuntive2;
                InfoAggiuntiveGet(byCode, byTotQualifier, dwVal1, dwVal3, out InfoAggiuntive1, out InfoAggiuntive2);
                meterEv.InfoAggiuntive1 = InfoAggiuntive1;
                meterEv.InfoAggiuntive2 = InfoAggiuntive2;
                //gestione info aggiuntive
            }
            else
            {
                LoggerManager.Warn("stringa InfoAggiuntive1 di lunghezza errata");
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

            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            LoggerManager.Debug($"addField1: {addField1}   addField3: {addField3}");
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
                        uint tresBat = (addField3 & 0x00FFFFFF);
                        InfoAggiuntive2 = $"Modulo: {ctrEventManager.GetModulo(byModulo)} TresBat.val: {tresBat}";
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
                    nVal = (addField3 & 0x00FFFFFF);
                    (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, 3);
                    InfoAggiuntive2 = $"Qb.qlf: {qlf}   Qb.val: {ValueAndCheck.Value} ";
                    break;
                case 0x4A:
                    qlf = (byte)((addField3 & 0xFF000000) >> 24);
                    nVal = (addField3 & 0x00FFFFFF);
                    ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, 3);
                    InfoAggiuntive2 = $"P.qlf: {qlf}   P.val: {ValueAndCheck.Value} ";
                    break;
                case 0x4B:
                    qlf = totVbQlf;
                    nVal = (addField3 & 0x00FFFFFF);
                    ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, 3);
                    InfoAggiuntive2 = $"Tot_Vm.qlf: {qlf}   Tot_Vm.val: {ValueAndCheck.Value} ";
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
                        InfoAggiuntive2 = InfoAggiuntive2 + "M" + i + "_batt: " + byBatt[i] + " ";
                    }
                    break;
                default:
                    //La classe base gestisce i casi standard e i Custom (0x80 - 0xFE)
                    base.InfoAggiuntiveStandardGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
                    break;
            }
        }

        protected override void InfoAggiuntiveReservedAboveGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            //Gli unici eventi riservati che devono essere gestiti sono gli eventi 0x60 ... 0x63 dei comandi relativi alla valvola.
            //Per l'evento 0x60 si devono compilare le info1 e le info2, per gli eventi 0x61, 0x62, 0x63 si devono compilare solo le info2 perchè
            //le info1 sono costituite dal totalizzatore e vengono compilate dopo nel metodo InfoAggiuntive1Get

            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;
            byte[] bytes;
            string reason;
            switch (eventCode)
            {
                case 0x60:
                    //0; 0; val(COM)(1); val(motivo)(1);
                    bytes = BitConverter.GetBytes(addField3);
                    byte cmdCode = bytes[1];
                    byte cmdReason = bytes[0];
                    string command = getValveCommandCode(cmdCode);
                    reason = GetValveCommandReason(cmdReason);
                    InfoAggiuntive2 = $"Command: \"{command}\" Reason: \"{reason}\"";
                    bytes = BitConverter.GetBytes(addField1);
                    InfoAggiuntive1 = $"DataStart: Y:{(totVbQlf /*+ 2000*/)} M:{bytes[3]} D:{bytes[2]} H:{bytes[1]} m:{bytes[0]}";
                    break;
                case 0x61:
                    bytes = BitConverter.GetBytes(addField3);
                    string action = GetValveAction(bytes[3]);
                    reason = string.Empty;
                    if (bytes[3] == 0x14) //LSB vale solo nel caso di chiusura (Action = 20)
                        reason = GetValveActionReasonLSB(bytes[1]) + "-";
                    reason = reason + GetValveActionReasonMSB(bytes[2]);
                    string status = GetValveActionStatus(bytes[0]);
                    InfoAggiuntive2 = $"Action: \"{action}\" Reason: \"{reason}\", Status: \"{status}\"";
                    break;
                case 0x62:
                    string type = ((byte)(addField3 & 0xFF000000)).ToString();
                    string add = (addField3 & 0x00FFFFFF).ToString();
                    InfoAggiuntive2 = $"Type: \"{type}\" Add: \"{add}\"";
                    break;
                case 0x63:
                    byte attempts = (byte)((addField3 & 0xFF000000) >> 24);
                    uint uiPwd = addField3 & 0x00FFFFFF;
                    bytes = BitConverter.GetBytes(UintHelper.SwapUint(uiPwd));
                    byte[] byPwd = new byte[3];
                    Array.Copy(bytes, 1, byPwd, 0, byPwd.Length);
                    string pwd = Bcd2Str(byPwd);
                    if (pwd.IndexOf("F") != -1)
                        pwd = pwd.Substring(0, pwd.IndexOf("F"));
                    InfoAggiuntive2 = $"Attempts: '{attempts}' Pwd: '{pwd}'";
                    break;
            }
        }

        #region Parametri delle info aggiuntive degli eventi di valvola

        protected virtual string getValveCommandCode(byte commandCode)
        {
            string retVal = "Invalid command";
            if ((commandCode >= 0x01) && (commandCode <= 0x0F))
            {
                retVal = "Available for future use";
            }
            else
            {
                switch (commandCode)
                {
                    case 0x00:
                        retVal = "No command";
                        break;

                    case 0xAA:
                        retVal = "Closure";
                        break;

                    case 0x55:
                        retVal = "Enable to reopen";
                        break;

                    case 0xDD:
                        retVal = "Close and enable to reopen with password";
                        break;

                    case 0xEE:
                        retVal = "Enable to reopen with password";
                        break;

                    case 0xFF:
                        retVal = "Delete previous command";
                        break;
                }
            }
            retVal = ($"{retVal} (0x{commandCode:X2})");
            return retVal;
        }

        protected virtual string GetValveCommandReason(byte reasonCode)
        {
            string retVal = "Invalid reason";
            if ((reasonCode >= 0x80) && (reasonCode <= 0xFE))
            {
                retVal = "Available for custom use";
            }
            else if (((reasonCode >= 0x05) && (reasonCode <= 0x7F)) || (reasonCode == 0xFF))
            {
                retVal = "Reserved for future use";
            }
            else
            {
                switch (reasonCode)
                {
                    case 0x00:
                        retVal = "Undefined";
                        break;

                    case 0x01:
                        retVal = "Payment delay";
                        break;

                    case 0x02:
                        retVal = "Account holder change";
                        break;

                    case 0x03:
                        retVal = "Supply stop or restart";
                        break;

                    case 0x04:
                        retVal = "Safety";
                        break;
                }
            }
            //00 non definito
            //01 = morosità
            //02 = cambio utenza
            //03 = gestione fornitura(cessazione / ripristino)
            //04 = sicurezza
            //05 – 7Fh, FFh = riservati
            //80h - Feh = disponibili

            retVal = ($"{retVal} (0x{reasonCode:X2})");

            return retVal;
        }

        protected virtual string GetValveAction(byte actionCode)
        {
            string retVal = "Invalid action";
            if (actionCode == 0x00)
            {
                retVal = "Valve open";
            }
            else if (actionCode == 0x14)
            {
                retVal = "Valve closed";
            }
            else if (actionCode == 0x28)
            {
                retVal = "Valve enabled to reopen";
            }
            else if ((actionCode >= 0x80) && (actionCode <= 0xFE))
            {
                retVal = "Available for custom use";
            }
            else if (((actionCode >= 0x01) && (actionCode <= 0x7F)) || (actionCode == 0xFF))
            {
                retVal = "Reserved for future use";
            }

            //0 = valvola aperta
            //20 = valvola chiusa
            //40 = valvola abilitata alla riapertura
            //01 – 7Fh, FFh = riservati
            //80h - Feh = disponibili

            retVal = ($"{retVal} (0x{actionCode:X2})");

            return retVal;
        }

        protected virtual string GetValveActionReasonMSB(byte reasonCode)
        {
            string retVal = "Invalid action";
            if ((reasonCode >= 0x80) && (reasonCode <= 0xFE))
            {
                retVal = "Available for custom use";
            }
            else if (((reasonCode >= 0x03) && (reasonCode <= 0x7F)) || (reasonCode == 0xFF))
            {
                retVal = "Reserved for future use";
            }
            else
            {
                switch (reasonCode)
                {
                    case 0x00:
                        retVal = "Undefined";
                        break;

                    case 0x01:
                        retVal = "Client request";
                        break;

                    case 0x02:
                        retVal = "Automatic valve closure";
                        break;
                }
            }

            //00 = non definito
            //01 = per richiesta del Client
            //02 = chiusura automatica valvola
            //03 – 7Fh, FFh = riservati
            //80h - Feh = disponibili


            retVal = ($"{retVal} (0x{reasonCode:X2})");

            return retVal;
        }

        protected virtual string GetValveActionReasonLSB(byte reasonCode)
        {
            string retVal = "Invalid action";
            if ((reasonCode >= 0x80) && (reasonCode <= 0xFE))
            {
                retVal = "Available for custom use";
            }
            else if (((reasonCode >= 0x0C) && (reasonCode <= 0x7F)) || (reasonCode == 0xFF))
            {
                retVal = "Reserved for future use";
            }
            else
            {
                switch (reasonCode)
                {
                    case 0x00:
                        retVal = "Undefined";
                        break;

                    case 0x01:
                        retVal = "Payment delay";
                        break;

                    case 0x02:
                        retVal = "Account holder change";
                        break;

                    case 0x03:
                        retVal = "Supply stop or restart";
                        break;

                    case 0x04:
                        retVal = "Safety";
                        break;

                    case 0x05:
                        retVal = "Prepayment";
                        break;

                    case 0x06:
                        retVal = "Long time without communication";
                        break;

                    case 0x07:
                        retVal = "Fraud attempt";
                        break;

                    case 0x08:
                        retVal = "Reached critical point";
                        break;

                    case 0x09:
                        retVal = "Unauthorized battery change";
                        break;

                    case 0x0A:
                        retVal = "Long time without power";
                        break;

                    case 0x0B:
                        retVal = "Metering failure";
                        break;
                }

                //00 non definito 
                //01 = morosità
                //02 = cambio utenza
                //03 = gestione fornitura(cessazione / ripristino)
                //04 = sicurezza
                //05 = prepagamento
                //06 = assenza prolungata di comunicazione
                //07 = tentativo di frode
                //08 = raggiunto punto critico
                //09 = sostituzione batteria non autorizzata
                //0A = assenza prolungata alimentazione
                //0B = guasto del sistema di misura
                //0C – 7Fh, FFh = riservati
                //80h - Feh = disponibili
            }

            retVal = ($"{retVal} (0x{reasonCode:X2})");

            return retVal;
        }

        protected virtual string GetValveActionStatus(byte reasonCode)
        {
            //Stat_V
            //Temporaneamente uso il codice
            return reasonCode.ToString();
        }

        private string Bcd2Str(byte[] bytes)
        {
            byte b;
            StringBuilder temp = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
            {
                b = (byte)((bytes[i] & 0xf0) >> 4);
                temp.Append(string.Format("{0:X1}", b));
                b = (byte)(bytes[i] & 0x0f);
                temp.Append(string.Format("{0:X1}", b));
            }
            return temp.ToString().Substring(0, 1).Equals("0") ? temp.ToString().Substring(1) : temp.ToString();
        }

        #endregion Parametri delle info aggiuntive degli eventi di valvola

        public override void InfoAggiuntive1Get(byte totVbQlf, uint addField1, out string InfoAggiuntive1)
        {
            byte qlf = totVbQlf;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, addField1, 4);
            InfoAggiuntive1 = $"Tot_Vb.qlf: {qlf}  Tot_Vb.val: {ValueAndCheck.Value}";
        }

        public bool ExtractPADLValue(byte[] packetData, PADL padl, IStrategyResult sr)
        {
            CtrRegAnsw answerPack = new CtrRegAnsw(packetData);

            if (answerPack.byNObjs == 1)
            {
                if (answerPack.byTypeAttr == ((byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF))
                {
                    uint index = 0;
                    byte[] byObjsInfoCopy = answerPack.GetByObjsInfoCopy();
                    ushort wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfoCopy, index, 2);
                    index += 2;
                    LoggerManager.Debug($"ID {sr.IDTLT} wObjId: 0x{wObjId.ToString("X2", CultureInfo.InvariantCulture)}");
                    if (wObjId == (ushort)CtrObj.PADL)
                    {
                        byte qlf = byObjsInfoCopy[index++];
                        LoggerManager.Debug($"ID {sr.IDTLT} qlf: {qlf.ToString("X2", CultureInfo.InvariantCulture)}");
                        if (qlf != 0xFF)
                        {
                            padl.status = byObjsInfoCopy[index++];
                            for (int i = 0; i < 4; i++)
                                padl.ident[i] = byObjsInfoCopy[index++];
                            padl.trama = byObjsInfoCopy[index++];
                            padl.gruppo = byObjsInfoCopy[index++];
                            padl.to_pck = byObjsInfoCopy[index++];
                            padl.to_ack = byObjsInfoCopy[index++];
                            padl.segm = (ushort)UintHelper.ByteArrToUInt(byObjsInfoCopy, index, 2);
                            LoggerManager.Debug($"ID {sr.IDTLT} padl dump: {padl}");
                        }
                        else
                        {
                            //Il qualificatore e' 0xFF;
                            LoggerManager.Warn($"ID {sr.IDTLT} Il qualificatore e' 0xFF");
                            return false;
                        }
                    }
                    else
                    {
                        //ObjectId errato.
                        LoggerManager.Warn($"ID {sr.IDTLT} L'ObjectId non e' quello giusto (9.5.0)");
                        return false;
                    }
                }
                else
                {
                    //Mi viene restituito qualcosa di diverso da qualificatore e valore.
                    LoggerManager.Warn($"ID {sr.IDTLT} Il type quello giusto (0x03: qualificatore + valore)");
                    return false;
                }
            }
            else
            {
                //Mi viene restituito piu' di un oggetto. qualcosa non va
                LoggerManager.Warn($"ID {sr.IDTLT} Arriva un numero di oggetti diverso da 1");
                return false;
            }
            return true;
        }

        public DwldGroupAckResult GroupAckExamin(CtrPacket answPack)
        {
            bool retVal = false;

            CtrAckDwldPkt ackPack = new CtrAckDwldPkt(answPack.PacketData);

            LoggerManager.Debug($"*XX* ackPack.ackCode: {ackPack.ackCode}");
            LoggerManager.Debug($"*XX* ackPack.functCode: {ackPack.functCode}");

            for (int i = 0; i < 4; i++)
            {
                LoggerManager.Debug($"*XX* ackPack.byIdentify[{i}] = {ackPack.GetByIdentifyElementAtIndex(i)}");
            }

            LoggerManager.Debug($"*XX* ackPack.byGruppoS: {ackPack.byGruppoS}");
            LoggerManager.Debug($"*XX* ackPack.byGruppoR: {ackPack.byGruppoR}");

            DwldGroupAckResult ackResult = new DwldGroupAckResult
            {
                wLastSegmReceived = 0
            };
            //PROVVISORIO: In attesa che IGS corregga l'errore di scrittura degli identificativi dei segmenti correttamente ricevuti: controllo 8
            //posizioni anche se ho mandato meno di 8 segmenti. Quando l'errore verra' corretto dovro' controllare byGruppoS posizioni
            //for (int i = 0; i < ackPack.byGruppoS; i++)
            for (int i = 0; i < 8; i++)
            {
                LoggerManager.Debug($"Segmento {UintHelper.SwapUshort(ackPack.GetWSegmentiElementAtIndex(i))} ricevuto correttamente.");
                ackResult.wSegments[i] = UintHelper.SwapUshort(ackPack.GetWSegmentiElementAtIndex(i));
                if (UintHelper.SwapUshort(ackPack.GetWSegmentiElementAtIndex(i)) > ackResult.wLastSegmReceived)
                {
                    ackResult.wLastSegmReceived = UintHelper.SwapUshort(ackPack.GetWSegmentiElementAtIndex(i));
                }
            }

            LoggerManager.Debug($"Ultimo segmento ricevuto correttamente: {ackResult.wLastSegmReceived}");


            if ((ackPack.ackCode == 0x30) && (ackPack.functCode == 0x24))
            {
                //aggiungere un controllo sulla identify
                ackResult.byGruppoR = ackPack.byGruppoR;
                retVal = true;
            }
            return retVal ? ackResult : null;
        }

        //Attenzione, a prima vista questo metodo è uguale a quello base, e verrebbe voglia di rimuoverlo
        //lasciando soltanto il metodo base.
        //In realtà non lo è: cambiano i numeri associati ai tipi SacReference.
        //Si potrebbe anche parametrizzare il numero, ma questo creerebbe una grossa confusione al momento
        //del confronto con la documentazione.
        protected override bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.SacReferences == null)
                sr.CurrentDeviceConfiguration.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

            switch (byObjsInfo[index++])
            {
                case 0: //empty object
                    index += RiftelSacNumFieldLength;
                    return true;
                case 4:
                    ExtractRiftelSacGprs(byObjsInfo, ref index, sacReference);
                    break;
                case 2:
                    sacReference.Tipo = Tipo.Sms;
                    sacReference.NumTel = DecodeRiftelTelNum(byObjsInfo, ref index, RiftelSacNumFieldLength);
                    break;
                case 5:
                    sacReference.Tipo = Tipo.Gsm;
                    sacReference.NumTel = DecodeRiftelTelNum(byObjsInfo, ref index, RiftelSacNumFieldLength);
                    break;
                default:
                    LoggerManager.Debug($"ID {sr.IDTLT} Tipo Sac Reference {byObjsInfo[index - 1]} non gestito");
                    index += RiftelSacNumFieldLength;
                    return false;
            }

            sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(sacReference);
            LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(sacReference)}");
            return true;
        }

        protected virtual string DecodeIppt(byte ippt)
        {
            if (ippt >= 0x08 && ippt <= 0x1F)
                return "Reserved";

            if (ippt >= 0x20 && ippt <= 0x7F)
                return "Available";

            if (ippt >= 0x80 && ippt <= 0xFF)
                return "Reserved";

            switch (ippt)
            {
                case 0x0:
                    return "Undefined";
                case 0x01:
                    return "TCP";
                case 0x02:
                    return "UDP";
                case 0x03:
                    return "FTP";
                case 0x04:
                    return "SMTP";
                case 0x05:
                    return "HTTP";
                case 0x06:
                    return "Reserved";
                case 0x07:
                    return "POP3";
            }
            return "Unknown";
        }

        protected override void ExtractRiftelSacGprs(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        {
            sacReference.Tipo = Tipo.Gprs;
            sacReference.IPPT = DecodeIppt(byObjsInfo[index++]);
            sacReference.IP = DecodeRiftelIPAdd(byObjsInfo, ref index);
            sacReference.Porta = DecodeRiftelPort(byObjsInfo, ref index);
            index += 9;
        }

        protected override string DecodeRiftelServer_SMS_GSM_GPRS(byte[] byObjsInfo, ref byte index)
        {
            //Estraggo il numero di telefono lungo 14 bytes
            string sTelNum = DecodeRiftelTelNum(byObjsInfo, ref index, 16);

            string strIppt = DecodeIppt(byObjsInfo[index++]);

            //Estraggo l'indirizzo IP di 4 bytes
            string strIpAdd = DecodeRiftelIPAdd(byObjsInfo, ref index);

            //Compongo la stringa totale da inserire nella IStrategyResult
            //string totalString = sTelNum + ";" + strIppt + ";" + strIpAdd;

            string[] toBeJoined = new string[] { sTelNum, strIppt, strIpAdd };
            string totalString = JoinTotalString(";", toBeJoined);

            return totalString;
        }

        protected override bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.WakeUpConfiguration == null)
                sr.CurrentDeviceConfiguration.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.CurrentDeviceConfiguration.WakeUpConfiguration;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.WakeUp);
            //uint nValLen = (uint)objProps.valLength;

            strategyWindow.DON = (int)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
            ix += 2;
            strategyWindow.DOFF = (int)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
            ix += 2;

            LoggerManager.Debug($"ID {sr.IDTLT} DutyCycleON: {strategyWindow.DON}");
            LoggerManager.Debug($"ID {sr.IDTLT} DutyCycleOFF: {strategyWindow.DOFF}");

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
            LoggerManager.Debug($"ID {sr.IDTLT} modo: {byObjsInfo[ix]}");

            for (int i = 0; i < 4; i++)
            {
                if ((byObjsInfo[ix] & (1 << (i + 4))) == (1 << (i + 4)))
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} DCE_{i + 1} abilitato");
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} DCE_{i + 1} non abilitato");
                }
            }

            if ((byObjsInfo[ix] & 0x04) == 0x04)
            {
                //WUIP-OUT (GPRS)
                LoggerManager.Debug($"ID {sr.IDTLT} Modo GPRS abilitato");
            }

            if ((byObjsInfo[ix] & 0x08) == 0x08)
            {
                //SMS o GSM
                LoggerManager.Debug($"ID {sr.IDTLT} Modo SMS abilitato");
            }
            ix++;


            //Gestione degli orari di inizio e fine finestra per i giorni feriali e festivi
            strategyWindow.TimeON = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            strategyWindow.TimeOFF = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            //Qui considerare anche il bit 7 che indica se il sabato e' festivo o feriale
            if ((byObjsInfo[ix] & 0x80) == 0x80)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Sabato festivo");
                byObjsInfo[ix] = (byte)(byObjsInfo[ix] - (byte)0x80);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Sabato feriale");
            }
            strategyWindow.HTimeON = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            strategyWindow.HTimeOFF = byObjsInfo[ix++] * 3600 + byObjsInfo[ix++] * 60; //numero di secondi dopo la mezzanotte

            LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(strategyWindow)}");
            return true;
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
                case CtrObjType.Voluntary:
                    int sizeOfSlot = 4;
                    int maxNumOfSlots = 6;

                    int numOfSlots = Math.Min(valueParts.Length, maxNumOfSlots);
                    int numberOfBytes = 1 + maxNumOfSlots * sizeOfSlot;
                    bytes = new byte[numberOfBytes];
                    int ix = 0;
                    for (int slot = 0; slot < numOfSlots; ++slot)
                    {
                        string singleID = valueParts[slot];
                        byte[] bytesOfArgumentId = CtrObjVal.ConvertObjectIdToBytes(CtrObjVal.ParseObjectId(singleID));

                        bytes[1 + ix] = 0x53;
                        bytes[2 + ix] = bytesOfArgumentId[0];
                        bytes[3 + ix] = bytesOfArgumentId[1];
                        bytes[4 + ix] = 1;

                        ix += sizeOfSlot;
                    }
                    break;

                //Secondo CTRV8 descritto nella revisione 8-6 del 3-2011
                case CtrObjType.RifTelSACValue: //E.3.1
                    RifTelSACKinds kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    ix = 0;
                    int telNumLength = 14;
                    switch (kind)
                    {
                        case RifTelSACKinds.GPRS:
                            bytes = new byte[1 + telNumLength];
                            bytes[ix++] = 0; //qlf
                            bytes[ix++] = (byte)4; //Tipo del riferimento: GPRS == 4 in CTRV8
                            bytes[ix++] = 1; //IPPT (IP Protocol): 1 = TCP
                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, ix, 4);
                            ix += 4;
                            ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            bytes[ix++] = (byte)((gprsPort >> 8) & 0xFF);
                            bytes[ix++] = (byte)(gprsPort & 0xFF);
                            break;
                        case RifTelSACKinds.SMS:
                        case RifTelSACKinds.GSM:
                            bytes = new byte[1 + telNumLength];
                            bytes[ix++] = 0; //qlf
                            if (kind == RifTelSACKinds.SMS)
                                bytes[ix++] = (byte)2;
                            else
                                bytes[ix++] = (byte)5;
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, ix++, Math.Min(bytesSms.Length, telNumLength)); //Limito la lunghezza del numero di telefono a 14 bytes
                            break;
                        case RifTelSACKinds.DISAB:
                            bytes = new byte[1 + telNumLength];
                            break;
                    }
                    break;

                //Secondo CTRV8
                case CtrObjType.RifTelServerValue:  //E.2.1
                    kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    telNumLength = 16;
                    int fiedLen = 21;
                    switch (kind)
                    {
                        case RifTelSACKinds.GPRS:
                            ix = 0;
                            bytes = new byte[1 + fiedLen];
                            bytes[ix++] = 0; //qlf
                            bytes[ix++] = (byte)3; //Tipo del riferimento: SMS/GSM/GPRS in CTRV8
                            //Mi sposto in avanti di 16 bytes per saltare lo spazio riservato al numero di telefono.
                            ix += telNumLength;
                            bytes[ix++] = (byte)1; //IPPT
                            Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, ix, 4);
                            ix += 4;
                            //La porta non c'è.
                            //ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                            //bytes[ix++] = (byte)((gprsPort >> 8) & 0xFF);
                            //bytes[ix++] = (byte)(gprsPort & 0xFF);
                            break;
                        case RifTelSACKinds.SMS:
                        case RifTelSACKinds.GSM:
                            ix = 0;
                            bytes = new byte[1 + fiedLen];
                            bytes[ix++] = 0; //qlf
                            bytes[ix++] = (byte)2; //Tipo del riferimento: GSM e SMS in CTRV8
                            byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                            Array.Copy(bytesSms, 0, bytes, ix, Math.Min(bytesSms.Length, telNumLength)); //Limito la lunghezza del numero di telefono a 16 bytes
                            break;
                        case RifTelSACKinds.DISAB:
                            bytes = new byte[1 + fiedLen];
                            break;
                    }
                    break;

                case CtrObjType.WakeUpValue:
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

                case CtrObjType.KEY_MANAGEMENT:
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

                case CtrObjType.Bin1Bin1Bin1Bin1x:  //8 valori decimali su 4 bit (0..15) 
                    {                               //numero e tipo batterie per i 4 moduli. Ad es. 1;1;2;2;15;15;3;3
                        bytes = new byte[4];
                        for (int i = 0; i < 4; i++)
                            bytes[i] = (byte)((byte.Parse(valueParts[i * 2]) << 4) | byte.Parse(valueParts[i * 2 + 1]));
                    }
                    break;

                //Comando Valvola. Descritto in appendice B al CTRV20 def 5-2013
                case CtrObjType.ValveCommand:
                    bytes = FormatValveCommand(valueParts);
                    break;

                //Comando PGV. Descritto in appendice B al CTRV20 def 5-2013
                //Implementato solo per il mobile
                case CtrObjType.Pgv:
                    bytes = FormatPgvCommand(value);
                    break;

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }


        #region Formattazione pacchetti per comando modifica finestra inbound

        /// <summary>
        /// Costruisce il pacchetto da inviare per la modifica della finestra inbound
        /// </summary>
        /// <param name="cw">La Calling window di partenza</param>
        /// <param name="period">Indica ogni quanti giorni il meter deve fare la chiamata</param>
        /// <returns></returns>
        protected override byte[] BuildInboundPacketDataBytes(CallingWindow cw, byte period)
        {
            byte[] bytes = new byte[6];
            bytes[0] = 0;//qlf

            //Faccio la richiesta tutti i giorni
            bytes[1] = (byte)(40 + period);

            switch (cw.type)
            {
                //Disabilito la chiamata
                case 'D':
                case 'd':
                    //Per disabilitare la chiamata metto P_mese a 0
                    bytes[1] = 0x00;
                    bytes[2] = 0x00;
                    bytes[3] = 0x00;
                    break;

                case 'R':
                case 'r':
                    bytes[2] = 0xFF;
                    bytes[3] = 0xFF;
                    break;

                case 'F':
                case 'f':
                    if (!CompleteImboundPacketWithInterval(cw, bytes))
                        return null;
                    break;

                default:
                    LoggerManager.Error("Wrong command format: only \'F\', \'R\' or \'D\' are admitted values");
                    return null;
            }

            //metodo 1 byte: metto CICLICO da codice
            bytes[4] = 1;

            //numero retry 1 byte //metto 3 da codice
            bytes[5] = 3;

            return bytes;
        }

        protected override bool CompleteImboundPacketWithInterval(CallingWindow cw, byte[] bytes)
        {
            DateTime ofg = DateTime.Today.Add(BaseTime.OFG);
            LoggerManager.Debug($"ofg: {ofg}");

            DateTime timeStart = DateTime.Today.AddHours(cw.start_hour)
                                              .AddMinutes(cw.start_minute)
                                              .AddSeconds(cw.start_second);
            LoggerManager.Debug($"timeStart: {timeStart}");

            TimeSpan interval = timeStart.Subtract(ofg);
            if (interval.TotalMilliseconds < 0)
            {
                interval = interval.Add(new TimeSpan(24, 0, 0));
            }
            LoggerManager.Debug($"interval.TotalSeconds: {interval.TotalSeconds}");

            if ((interval.TotalSeconds >= 0) && (interval.TotalSeconds <= 86400))
            {
                ushort usInterval = (ushort)interval.TotalSeconds;
                bytes[2] = (byte)((usInterval >> 8) & 0xFF);
                bytes[3] = (byte)(usInterval & 0xFF);
                return true;
            }
            else
            {
                LoggerManager.Error("Wrong command format");
                return false;
            }
        }

        #endregion Formattazione pacchetti per comando modifica finestra inbound


        #region Formattazione pacchetti per comando controllo valvola

        protected virtual byte[] FormatValveCommand(string[] valueParts)
        {
            if (!HasValveCmdCorrectNumberOfArgs(valueParts))
                return null;

            byte[] bytes = null;
            switch (valueParts[0].ToUpper())
            {
                case "NC":
                    //Comando non definito
                    bytes = FormatNCValveCommand(valueParts);
                    break;
                case "CC":
                    //Comando di chiusura
                    bytes = FormatCCValveCommand(valueParts);
                    break;
                case "AR":
                    //Abilitazione alla riapertura
                    bytes = FormatARValveCommand(valueParts);
                    break;
                case "CAP":
                    //Chiusura ed abilitazione alla riapertura con password
                    bytes = FormatCAPValveCommand(valueParts);
                    break;
                case "ARP":
                    //Abilittazione alla riapertura previa l'introduzione di password
                    bytes = FormatARPValveCommand(valueParts);
                    break;
                case "AN":
                    //Annullamento comando precedente
                    bytes = FormatANValveCommand(valueParts);
                    break;
                default:
                    LoggerManager.Warn($"Invalid valve command type: {valueParts[0]}");
                    bytes = null;
                    break;
            }

            return bytes;
        }

        protected bool HasValveCmdCorrectNumberOfArgs(string[] valueParts)
        {
            //I comandi con 7 argomenti e con data coincidente con oggi sono già stati rimossi a monte.
            //Se arriva qui un comando che ha 7 argomenti e delle date che non contengono "oggi" deve essere eseguito
            //Se arriva qui un comando con 7 argomenti ed il 7mo argomento è malformato il comando deve essere rifiutato
            if (valueParts.Length == 7)
            {
                try
                {
                    //Devo verificare tutte le date che compongono il settimo parametro
                    //1) Se nella estrazione si va in eccezione il parametro è mal formattato e 
                    //   devo restituire false perchè il comando è mal formattato.
                    //2) Se tra le date che compongono il settimo parametro NON c'è la data di oggi
                    //   il comando può essere processato e devo continuare la verifica degli altri
                    //   parametri
                    //3) Il caso in cui il settimo parametro sia ben formattato, e tra le date che
                    //   compongono il settimo parametro c'è la data di oggi, non si può presentare
                    //   perchè questa categoria di comandi è filtrata a monte nella strategia.
                    //   Nel caso in cui si presenti restituisco false ed il comando va in KO.
                    //Guardando l'"if" sottostante vedo che in un caso non devo fare niente, e l'altro
                    //caso non si può presentare.
                    //Sembrerebbe quasi di poterlo togliere, ma lo lascio perchè in caso di eccezione
                    //nella UnpackDate devo uscire con false perchè il comando deve andare in KO.
                    string[] ss = valueParts[6].Split(',');
                    if (ss.Any(t => SACUtils.UnpackDate(t) == DateTime.Today))
                    {
                        //Questo caso in realtà non si può presentare.
                        //Restituisco false per essere sicuro di non eseguire il comando
                        return false;
                    }
                }
                catch (Exception)
                {
                    //Se ho un comando di valcola con il settimo argomento, ed il settimo argomento 
                    //non è ben formattato il comando non viene filtrato dalla IgnoreCondition della
                    //strategia, altrimenti rimmarrebbe eternamente nella cartella di Inbox.
                    //Il comando deve essere gestito e, dal momento che non è ben formattato deve
                    //andare in Ko.
                    LoggerManager.Warn($"Seventh arguments '{valueParts[6]}' is incorrect");
                    return false;
                }
            }
            else if (valueParts.Length != 6)
            {
                LoggerManager.Warn($"Invalid number of fields {valueParts.Length}");
                return false;
            }
            return true;
        }

        private const int MAX_PWD_LEN = 6;
        protected virtual byte[] GetValveCmdPwd(string strPwd)
        {
            uint uintPwd;
            string processString = strPwd.ToUpper();
            byte[] bytes = new byte[0];

            //Prendo la stringa fino alla F esclusa.
            //In realtà nel comando non ci saranno mai delle F perchè il comando segue regole più generali di quelle del CTR
            int fIndex = processString.IndexOf('F');
            if (fIndex > -1)
            {
                //prendo la stringa fino alla f esclusa
                processString = processString.Substring(0, fIndex);
            }

            //Limito la lunghezza della stringa a 6 caratteri.
            if (processString.Length > MAX_PWD_LEN)
            {
                processString = processString.Substring(0, MAX_PWD_LEN);
            }

            if (UInt32.TryParse(processString, out uintPwd))
            {
                //è un numero.
                string currChar;
                byte currByte;

                //Preparo l'array di bytes che contiene le cifre derivanti dalla stringa
                int digitsLen = processString.Length < MAX_PWD_LEN ? processString.Length + 1 : processString.Length;
                byte[] digits = new byte[digitsLen];

                //Scorro la stringa da destra verso sinistra, trasformo ogni carattere in un byte e lo metto in un array.
                //Di sicuro ogni carattere contiene una cifra da 0 a 9.
                for (int i = 0; i < processString.Length; i++)
                {
                    currChar = processString.Substring(i, 1);
                    byte.TryParse(currChar, out currByte);
                    digits[i] = currByte;
                }

                //Se la stringa era più corta di 6 caratteri aggiungo il byte 0xFF in fondo.
                if (processString.Length < MAX_PWD_LEN)
                {
                    digits[processString.Length] = 0x0F;
                }

                //Adesso posso trasformare l'array di bytes in un altro array di bytes in cui 
                //ogni byte del primo array viene convertito in un nibble del secondo array.
                int bytesLen = digitsLen % 2 == 0 ? digitsLen / 2 : (digitsLen / 2) + 1;
                bytes = new byte[bytesLen];
                for (int i = 0; i < digitsLen; i++)
                {
                    if (i % 2 == 0)
                    {
                        bytes[i / 2] = (byte)(digits[i] << 4);
                    }
                    else
                    {
                        bytes[i / 2] = (byte)(bytes[i / 2] | digits[i]);
                    }
                }
            }
            return bytes;
        }

        protected bool ReadMotivoParameter(string strParameter, ref byte[] bytes, ref int index)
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

                case "GF": //per errore nella email a Gabriele ho messo GU
                    //gestione fornitura
                    bytes[index++] = 0x03;
                    break;

                case "SI":
                    //sicurezza
                    bytes[index++] = 0x04;
                    break;

                default:
                    LoggerManager.Warn($"Invalid closure reason: {strParameter}");
                    bytes = null;
                    return false;
            }
            return true;
        }

        protected void IgnoreMotivoParameter(byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                bytes[index++] = 0x00;
            }
        }


        protected bool ReadDataParameter(string strParameter, ref byte[] bytes, ref int index, bool startDate)
        {
            if (bytes == null)
                return false;

            if (strParameter.Length != 12)
            {
                LoggerManager.Warn($"Invalid parameter length: {strParameter}");
                bytes = null;
                return false;
            }

            ushort year;
            byte month;
            byte day;
            byte hour;
            byte minutes;
            DateTime date;
            DateTime dtNow = DateTime.Now;

            //Non credo che si presenti il caso, ma si potrebbe mettere una data di end indeterminata, 
            //ossia abilitare alla riapertura del momento della ricezione del comando in poi.
            //Nel comando la data potrebbe essere "999999999999" in tal caso devo inviare all'apparato una data di end indeterminata,
            //Ma la data di end indeterminata si ottiene mettendo month e day uguali a 0.
            if (!startDate && strParameter.StartsWith("9999"))
            {
                year = (ushort)dtNow.Year;
                month = day = 0;
                hour = (byte)dtNow.Hour;
                minutes = (byte)dtNow.Minute;
            }
            else
            {
                try
                {
                    year = ushort.Parse(strParameter.Substring(0, 4));
                    month = byte.Parse(strParameter.Substring(4, 2));
                    day = byte.Parse(strParameter.Substring(6, 2));
                    hour = byte.Parse(strParameter.Substring(8, 2));
                    minutes = byte.Parse(strParameter.Substring(10, 2));
                    date = new DateTime(year, month, day, hour, minutes, 0);
                }
                catch
                {
                    LoggerManager.Error($"Invalid date: {strParameter}");
                    bytes = null;
                    return false;
                }

                //Se inviassi un comando in cui la data di start è nel passato il comando verrebbe rifiutato.
                //Tuttavia i comandi con data start nel passato possono arrivare: significa che la abilitazione deve essere immediata.
                //Ma nel CTR un comando di valvola con attuazione immediata si ottiene mettendo una data di start con month e day uguali a 0.
                //Perciò faccio il controllo. Se data start è nel passato metto month e day uguali a 0 per ottenere l'attuazione immediata.
                if (startDate && date < dtNow)
                {
                    month = day = 0;
                }
            }

            bytes[index++] = (byte)(year - 2000);
            bytes[index++] = month;
            bytes[index++] = day;
            bytes[index++] = hour;
            bytes[index++] = minutes;

            return true;
        }

        protected virtual void IgnoreDataParameter(ref byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    bytes[index++] = 0x00;
                }
            }
        }

        protected bool ReadSwitchParameter(string strParameter, ref byte[] bytes, ref int index)
        {
            if (bytes == null)
                return false;

            bool switchValue = false;
            try
            {
                switchValue = Boolean.Parse(strParameter);
                bytes[index++] = switchValue ? (byte)1 : (byte)0;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Exception: {e}");
                LoggerManager.Error($"Invalid switch: {strParameter}");
                bytes = null;
                return false;
            }

            return true;
        }

        protected void IgnoreSwitchParameter(byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                bytes[index++] = 0;
            }
        }

        protected virtual bool ReadPasswordParameter(string strParameter, byte[] bytes, ref int index)
        {
            if (bytes == null)
                return false;

            try
            {
                byte[] pwd = GetValveCmdPwd(strParameter);
                Array.Copy(pwd, 0, bytes, index, pwd.Length);
                index += pwd.Length;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Exception in extracting password: {e}");
                return false;
            }

            return true;
        }

        protected void IgnorePasswordParameter(byte[] bytes, ref int index)
        {
            if (bytes != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    bytes[index++] = 0x00;
                }
            }
        }


        protected byte[] FormatNCValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "NC")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for valve command cancellation");
                return null;
            }

            return new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        }


        protected byte[] FormatCCValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "CC")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for closure valve command");
                return null;
            }

            byte[] bytes = new byte[16];
            int index = 0;
            bytes[index++] = 0xAA;   //comando di chiusura: 0xAA

            //motivo
            if (!ReadMotivoParameter(valueParts[1], ref bytes, ref index))
                return null;

            //Data di inizio
            if (!ReadDataParameter(valueParts[2], ref bytes, ref index, true))
                return null;

            //Data fine: per questo comando non è significativa: la ignoro.
            IgnoreDataParameter(ref bytes, ref index);

            //switch
            if (!ReadSwitchParameter(valueParts[4], ref bytes, ref index))
                return null;

            //Password: per questo comando non è significativa: la ignoro.
            IgnorePasswordParameter(bytes, ref index);

            return bytes;
        }

        protected virtual byte[] FormatARValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "AR")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for open valve command");
                return null;
            }

            byte[] bytes = new byte[16];
            int index = 0;
            bytes[index++] = 0x55;   //comando di abilitazione alla riapertura: 0x55

            //motivo: l'unico motivo valido per questo comando è il non definito: ignoro quanto scritto nel file
            IgnoreMotivoParameter(bytes, ref index);

            //Data di inizio
            if (!ReadDataParameter(valueParts[2], ref bytes, ref index, true))
                return null;

            //Data fine
            if (!ReadDataParameter(valueParts[3], ref bytes, ref index, false))
                return null;

            //switch: non ha significato per questo comando: lo ignoro
            IgnoreSwitchParameter(bytes, ref index);

            //Password: per questo comando non è significativa: la ignoro.
            IgnorePasswordParameter(bytes, ref index);

            return bytes;
        }

        protected virtual byte[] FormatARPValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "ARP")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for open valve command");
                return null;
            }

            byte[] bytes = new byte[16];
            int index = 0;
            bytes[index++] = 0xEE;   //comando di abilitazione alla riapertura previa password: 0xEE

            //motivo: l'unico motivo valido per questo comando è il non definito: ignoro quanto scritto nel file
            IgnoreMotivoParameter(bytes, ref index);

            //Data di inizio
            if (!ReadDataParameter(valueParts[2], ref bytes, ref index, true))
                return null;

            //Data fine
            if (!ReadDataParameter(valueParts[3], ref bytes, ref index, false))
                return null;

            //switch: non ha significato per questo comando: lo ignoro
            IgnoreSwitchParameter(bytes, ref index);

            //qui devo leggere la password
            if (!ReadPasswordParameter(valueParts[5], bytes, ref index))
                return null;

            return bytes;
        }

        protected virtual byte[] FormatCAPValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "CAP")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for closure valve command");
                return null;
            }

            byte[] bytes = new byte[16];
            int index = 0;
            bytes[index++] = 0xDD;   //comando di chiusura e riabilitazione alla apertura con password: 0xDD

            //motivo: l'unico motivo valido per questo comando è il non definito: ignoro quanto scritto nel file
            IgnoreMotivoParameter(bytes, ref index);

            //Data di inizio
            if (!ReadDataParameter(valueParts[2], ref bytes, ref index, true))
                return null;

            //Data fine
            if (!ReadDataParameter(valueParts[3], ref bytes, ref index, false))
                return null;

            //switch
            if (!ReadSwitchParameter(valueParts[4], ref bytes, ref index))
                return null;

            //qui devo leggere la password
            if (!ReadPasswordParameter(valueParts[5], bytes, ref index))
                return null;

            return bytes;
        }

        protected byte[] FormatANValveCommand(string[] valueParts)
        {
            if (valueParts[0].ToUpper() != "AN")
            {
                //Qui metto la stringa di log, negli altri casi non serve perchè è emessa nei metodi che leggono i campi
                LoggerManager.Error($"Invalid value {valueParts[0].ToUpper()} for valve command cancellation");
                return null;
            }

            return new byte[16] { 0, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        }

        #endregion Formattazione pacchetti per comando controllo valvola

        #region Formattazione pacchetto modifica PIN DCE

        public override byte[] FormatPinDce(string value)
        {
            if (!CheckPinValue(value))
                return null;

            byte[] bytes = new byte[1 + PinLength];
            int ix = 0;
            bytes[ix++] = 0;  //Qualificatore

            for (int i = 0; i < PinLength; i++)
                bytes[ix++] = Convert.ToByte(value[i]);

            return bytes;
        }

        protected override bool CheckPinValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length != PinLength)
                return false;

            if (value.Any(c => !char.IsDigit(c)))
                return false;

            return true;
        }

        #endregion Formattazione pacchetto modifica PIN DCE


        #region Formattazione pacchetto mer scrittura PGV

        public virtual byte[] FormatPgvCommand(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                LoggerManager.Error("Invalid PGV command value");
                return null;
            }

            string[] valueParts = value.Split(';');
            if (valueParts.Length != 9)
            {
                LoggerManager.Error($"Invalid PGV command value: {value}");
                return null;
            }

            byte[] bytes = new byte[1 + 10]; //qlf + 20 bytes per i parametri PGV
            bytes[0] = 0; //qlf

            int ix = 1;
            if ((!ushort.TryParse(valueParts[0], out ushort tipo)) || (tipo < 1) || (tipo > 15))
                return null;
            byte[] tipoBa = BitConverter.GetBytes(UintHelper.SwapUshort(tipo));
            Array.Copy(tipoBa, 0, bytes, ix, 2);
            ix += 2;


            if (!byte.TryParse(valueParts[1], out byte maxDays))
                return null;
            bytes[ix++] = maxDays; //Giorni non comunicazione: 0..255


            if (!byte.TryParse(valueParts[2], out byte maxFraudAttempts))
                return null;
            bytes[ix++] = maxFraudAttempts; //Giorni non comunicazione: 0..255


            if ((!byte.TryParse(valueParts[3], out byte percBatt)) || (percBatt > 100))
                return null;
            bytes[ix++] = percBatt; //Tipo PGV: 1..15


            if ((!byte.TryParse(valueParts[4], out byte tpsBatt)) || (percBatt < 2) || (percBatt > 10))
                return null;
            bytes[ix++] = percBatt; //Tipo PGV: 1..15


            ix += 8; //Salto 8 bytes riservati


            if ((!ushort.TryParse(valueParts[5], out ushort t)) || (t < 10) || (t > 1800))
                return null;
            byte[] tBa = BitConverter.GetBytes(UintHelper.SwapUshort(t));
            Array.Copy(tBa, 0, bytes, ix, 2);
            ix += 2;


            if (!ushort.TryParse(valueParts[6], out ushort ql))
                return null;
            byte[] qlBa = BitConverter.GetBytes(UintHelper.SwapUshort(ql));
            Array.Copy(qlBa, 0, bytes, ix, 2);
            ix += 2;


            if (!byte.TryParse(valueParts[7], out byte tEnt))
                return null;
            bytes[ix++] = tEnt;


            if (!byte.TryParse(valueParts[8], out byte tEntPass))
                return null;
            bytes[ix++] = tEntPass;

            return bytes;
        }

        #endregion Formattazione pacchetto mer scrittura PGV

    }
}
