using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV3DataManager : CtrDataManager
    {
        public CtrV3DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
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
                LoggerManager.Warn($"Object undefined 0x{wObjId:X4}");
                return OutType.None;
            }

            return objProps.destNameCode;
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;
            bool rc = false;

            if (ctrPack.ByStruct >= 0x01 && ctrPack.ByStruct <= 0x4F)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati tabella");
                rc = EstraiDatiTable(ctrPack, sr);
            }
            else
            {
                switch (ctrPack.ByStruct)
                {
                    case (byte)CtrStructs.ARRAY:
                        LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati array");
                        rc = EstraiDatiArray(ctrPack, sr);
                        break;
                    case (byte)CtrStructs.ARRAY_EV:
                        LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati array_ev");
                        rc = EstraiDatiArrayVoluntaryEvent(ctrPack, sr);
                        break;
                    case (byte)CtrStructs.TRACE:
                        if (ctrPack.ByFunct == (byte)CtrFunctions.ANSWER)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT}:EstraiDati: estrazione dati trace({(byte)CtrFunctions.ANSWER:X2})");
                            rc = EstraiDatiTrace(ctrPack, sr);
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati trace(NON {(byte)CtrFunctions.ANSWER:X2})");
                            rc = EstraiDatiTraceVol(ctrPack, sr);
                        }
                        break;
                    case (byte)CtrStructs.TRACE_C:
                        LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati trace_c");
                        rc = EstraiDatiTraceC(ctrPack, sr);
                        break;
                    case (byte)CtrStructs.REGISTER:
                        LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDati: estrazione dati register");
                        rc = EstraiDatiRegister(ctrPack, sr);
                        break;
                    default:
                        LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDati(): struttura {ctrPack.ByStruct:X2} non gestita");
                        return false;
                }
            }
            return rc;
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
            //if (sr.InternalInfo is TerminaleExtraInfo)
            //    ((TerminaleExtraInfo)sr.InternalInfo).EmSize = emsize;


            //Anagrafica contatore
            DatiGetAnagraficaContatore(tableData, ref ix, sr);

            //Numero progressivo ultimo evento metrologico
            uint nem = UintHelper.ByteArrToUInt(tableData, ix, 2);
            LoggerManager.Debug($"ID {sr.IDTLT} NEM: {nem}");
            ix += 2;
            //if (sr.InternalInfo is TerminaleExtraInfo terminalInfo)
            //    terminalInfo.NEM = nem;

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

            return true;
        }

        private bool EstraiDatiArray(CtrPacket receivedPacket, IStrategyResult sr)
        {
            CtrArrayAnsw packData = new CtrArrayAnsw(receivedPacket.PacketData);

            ushort idObj = UintHelper.SwapUshort(packData.wIdObj);
            ushort indexA = UintHelper.SwapUshort(packData.wIndexA);
            byte countA = packData.byCountA;
            ushort codaLen = UintHelper.SwapUshort(packData.wCoda);
            byte[] byObjsInfo = packData.GetByObjsInfoCopy();

            LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDatiArray: estrazione dati array per ID: {idObj:x4}, IndexA: {indexA}, CountA: {countA}, CodaLen: {codaLen}");

            if (idObj == (ushort)CtrObj.Eventi)
            {
                return ExtractEventsArray(byObjsInfo, sr, countA);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiArray: ID non supportato per array");
                return false;
            }
        }

        private bool EstraiDatiArrayVoluntaryEvent(CtrPacket receivedPacket, IStrategyResult sr)
        {
            CtrArrayEventAnsw packData = new CtrArrayEventAnsw(receivedPacket.PacketData);

            ushort indexA = UintHelper.SwapUshort(packData.wIndexA);
            LoggerManager.Debug($"ID {sr.IDTLT}: packData: ID {LogHelper.HexFormat(packData.byPDR)}, IndexA:{indexA}, NEM:{UintHelper.SwapUshort(packData.wNEM)}");

            byte[] byEvtsInfo = packData.GetByEvtsInfoCopy();

            ExtractEventsArray(byEvtsInfo, sr);
            return true;
        }

        private bool EstraiDatiTrace(CtrPacket smsPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId;
            byte anno, mese, giorno;
            byte nElem;

            meterTr.TraceReadingTime = DateTime.Now;
            meterTr.SummerTime = false;

            CtrTraceAnsw packData = new CtrTraceAnsw(smsPack.PacketData);

            wObjId = UintHelper.SwapUshort(packData.wIdObj);
            meterTr.Period = packData.byPeriod;
            anno = packData.byDataStartA;
            mese = packData.byDataStartM;
            giorno = packData.byDataStartG;
            nElem = packData.byNRecords;
            byObjsInfo = packData.byObjsInfo;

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
                    LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTrace(): Period {meterTr.Period} non valido");
                    return false;
            }
            if (CalendarHelper.IsAValidDate(anno + 2000, mese, giorno, 0, 0, 0))
            {
                meterTr.ReferenceDate = new DateTime(anno + 2000, mese, giorno, 0, 0, 0);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella lettura della data");
                return false;
            }

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTrace(): oggetto {wObjId:X4} non trovato");
                return false;
            }

            meterTr.PhysicalQuantity = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new ValidityCheck[nElem];
            meterTr.TariffId = new byte[nElem];
            meterTr.Values = new double[nElem];

            (double Value, ValidityCheck Check) ValueAndCheck;
            for (uint i = 0, j = 0; i < nElem; i++, j += (nValLen + 1))
            {
                byte qlf = byObjsInfo[j];
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);

                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);

                meterTr.Values[i] = ValueAndCheck.Value;
                meterTr.Check[i] = ValueAndCheck.Check;
                meterTr.TariffId[i] = CtrQlf.GetFascia(qlf);
            }

            sr.Trace.Add(meterTr);
            return true;
        }


        private bool EstraiDatiTraceVol(CtrPacket smsPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId = 0;
            byte anno, mese, giorno;
            byte nElem;

            meterTr.TraceReadingTime = DateTime.Now;
            meterTr.SummerTime = false;

            CtrVolTrace packData = new CtrVolTrace(smsPack.PacketData);

            // ora + 30 se ora estiva
            if (packData.byDataServH >= 30)
            {
                packData.byDataServH -= 30;
                meterTr.SummerTime = true;
            }

            meterTr.Diag = UintHelper.SwapUshort(packData.wDiagR);
            wObjId = UintHelper.SwapUshort(packData.wIdObj);
            meterTr.Period = packData.byPeriod;
            anno = packData.byDataRifA;
            mese = packData.byDataRifM;
            giorno = packData.byDataRifG;

            byObjsInfo = packData.GetByObjsInfoCopy();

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
                    LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTraceVol(): Period {meterTr.Period} non valido");
                    return false;

            }

            if (CalendarHelper.IsAValidDate(anno + 2000, mese, giorno, 0, 0, 0))
            {
                meterTr.ReferenceDate = new DateTime(anno + 2000, mese, giorno, 0, 0, 0);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella lettura della data");
                return false;
            }

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTraceVol(): oggetto {wObjId:X4} non trovato");
                return false;
            }

            meterTr.PhysicalQuantity = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterTr.Check = new ValidityCheck[nElem];
            meterTr.TariffId = new byte[nElem];
            meterTr.Values = new double[nElem];

            (double Value, ValidityCheck Check) ValueAndCheck;
            for (uint i = 0, j = 0; i < nElem; i++, j += (nValLen + 1))
            {
                byte qlf = byObjsInfo[j];
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                meterTr.Values[i] = ValueAndCheck.Value;
                meterTr.Check[i] = ValueAndCheck.Check;
                meterTr.TariffId[i] = CtrQlf.GetFascia(qlf);
            }

            sr.Trace.Add(meterTr);
            return true;
        }


        private bool EstraiDatiTraceC(CtrPacket smsPack, IStrategyResult sr)
        {
            byte giorno = 1;
            byte[] byObjsInfo;
            MeterTrace meterTr = new MeterTrace();
            ushort wObjId = 0;
            int nDimArrayVal;
            uint nVal, nValLen;

            meterTr.SummerTime = false;

            CtrTraceCAnsw packData = new CtrTraceCAnsw(smsPack.PacketData);

            // ora + 30 se ora estiva
            if (packData.byDataServH >= 30)
            {
                packData.byDataServH -= 30;
                meterTr.SummerTime = true;
            }

            meterTr.TraceReadingTime = DateTime.Now;
            meterTr.Diag = UintHelper.SwapUshort(packData.wDiagRG);
            meterTr.Period = packData.byPeriod;
            wObjId = UintHelper.SwapUshort(packData.wIdObj);
            if (packData.byDataRifG != 0)
            {
                giorno = packData.byDataRifG;
            }

            if (CalendarHelper.IsAValidDate(packData.byDataRifA + 2000, packData.byDataRifM, giorno, 0, 0, 0))
            {
                meterTr.ReferenceDate = new DateTime(packData.byDataRifA + 2000, packData.byDataRifM, giorno);
                meterTr.ReferenceDate = meterTr.ReferenceDate.AddDays(-1); //ATTENZIONE: workaround per aggirare un bug del firmware di CPL
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella lettura della data");
                return false;
            }


            giorno = packData.byDataRifG;

            (double Value, ValidityCheck Check) ValueAndCheck;
            //Fino alla working 8 NON ci sono le quantità giuste nei totalizzatori di P_h e T_h
            if (wObjId == (ushort)CtrObj.Qb_h || wObjId == (ushort)CtrObj.Qm_1h)
            {

                nVal = UintHelper.SwapUint(packData.dwTotalizz);
                ValueAndCheck = CtrQlf.GetValueAndCheck(packData.byQlfTot, nVal, 4);

                //inserico la lettura del totalizzatore (Tot_Vm_g/Tot_Vb_g) della TRACE_C nelle reading della strategyresult.
                sr.Readings.Add(new MeterReading()
                {
                    Value = ValueAndCheck.Value,
                    PhysicalQuantity = wObjId == (ushort)CtrObj.Qb_h ? OutType.Tot_Vb_g : OutType.Tot_Vm_g,
                    Check = ValueAndCheck.Check,
                    //Il timestamp del totalizzatore deve essere uguale al timestamp dell'ultimo campione della curva.
                    //L'ultimo campione della curva oraria che ha una certa data di riferimento si chiude alla ofg del giorno 
                    //successivo alla data di riferimento
                    Timestamp = meterTr.ReferenceDate.Date.AddDays(1).AddHours(ofgc),
                    TariffId = CtrQlf.GetFascia(packData.byQlfTot)
                });
            }

            byObjsInfo = packData.GetByObjsInfoCopy();

            CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
            if (objProps == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTraceC(): oggetto {wObjId:X4} non trovato");
                LoggerManager.Debug($"ID {sr.IDTLT}: EstraiDatiTraceC result:\n{LogHelper.DumpObject(meterTr)}");
                return false;
            }

            meterTr.PhysicalQuantity = objProps.destNameCode;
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
            meterTr.Check = new ValidityCheck[nDimArrayVal];
            meterTr.TariffId = new byte[nDimArrayVal];
            meterTr.Values = new double[nDimArrayVal];
            LoggerManager.Debug($"ID {sr.IDTLT}: numero di valori: {nDimArrayVal}");

            for (uint i = 0, j = 0; i < nDimArrayVal; i++, j += (nValLen + 1))
            {
                byte qlf = byObjsInfo[j];
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                meterTr.Values[i] = ValueAndCheck.Value;
                meterTr.Check[i] = ValueAndCheck.Check;
                meterTr.TariffId[i] = CtrQlf.GetFascia(qlf);

                LoggerManager.Debug($"ID {sr.IDTLT}: Campione {i}: Check: {meterTr.Check[i]} Fascia: {meterTr.TariffId[i]} Valore: {meterTr.Values[i]}");
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: result:\n{LogHelper.DumpObject(meterTr)}");
            sr.Trace.Add(meterTr);
            return true;
        }

        private bool EstraiDatiRegister(CtrPacket smsPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;

            CtrRegAnsw packData = new CtrRegAnsw(smsPack.PacketData);

            byNumObj = packData.byNObjs;
            byTypeAtt = packData.byTypeAttr;
            byObjsInfo = packData.GetByObjsInfoCopy();

            return DatiRegisterGet(smsPack.ByChan, byNumObj, byTypeAtt, byObjsInfo, sr);
        }

        private bool EstraiDatiTable(CtrPacket ctrPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;

            CtrTableAnsw packData = new CtrTableAnsw(ctrPack.PacketData);

            byObjsInfo = packData.GetByTableInfoCopy();


            switch (ctrPack.ByStruct)
            {
                case (byte)CtrStructs.TABLE_DEC:
                    return DatiTableDEC(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                case (byte)CtrStructs.TABLE_DECF: //non metto DECF1 e DECF2: in CTRV3 non c'erano.
                    return DatiTableDECF(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);

                default:
                    LoggerManager.Warn($"ID {sr.IDTLT}: EstraiDatiTable(): struttura dati {ctrPack.ByStruct:X2} non gestita");
                    return false;
            }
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
                new TableDecIDSizeTuple(TableDecIDs.Shift, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.NEM, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.SD, 1, false),
                new TableDecIDSizeTuple(TableDecIDs.S_stat, 2, false),
                new TableDecIDSizeTuple(TableDecIDs.GSM_1, 1, false)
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
                case CtrObjType.Voluntary:
                    int sizeOfSlot = 6;
                    int maxNumOfSlots = 4;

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
                        bytes[5 + ix] = 0;
                        bytes[6 + ix] = 0;

                        ix += sizeOfSlot;
                    }
                    break;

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

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }

        public override byte[] FormatPinDce(string value)
        {
            throw new NotImplementedException();
        }

        protected override bool CheckPinValue(string value)
        {
            throw new NotImplementedException();
        }
    }
}
