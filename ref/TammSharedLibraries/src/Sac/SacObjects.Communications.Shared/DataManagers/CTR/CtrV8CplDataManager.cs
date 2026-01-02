using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8CplEventDictionaries
    {
        public static readonly ReadOnlyDictionary<int, EgId.EInfoBase> CtrCplCustomEventCodesEcor4;
        public static readonly ReadOnlyDictionary<byte, string> DictGuasto;

        static CtrV8CplEventDictionaries()
        {
            if (CtrCplCustomEventCodesEcor4 == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrCplCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x82] = new EgId.EInfo("(CPL) Attivazione sigillo", EventStartEnd.NonDefinito, EgId.AttivazioneSigillo),
                    [0x83] = new EgId.EInfo("(CPL) Reset software", EventStartEnd.NonDefinito, EgId.ResetApparato),
                    [0x84] = new EgId.EInfo("(CPL) Modifica dell'attributo .acces", EventStartEnd.NonDefinito, EgId.ModificaAttributoAccess),
                    [0x85] = new EgId.EInfoBase("(CPL) Riservato", EventStartEnd.NonDefinito),
                    [0x86] = new EgId.EInfoBase("(CPL) Riservato", EventStartEnd.NonDefinito),
                };

                CtrCplCustomEventCodesEcor4 = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrCplCustomEventCodes);
            }

            if (DictGuasto == null)
            {
                Dictionary<byte, string> tmpDictGuasto = new Dictionary<byte, string>()
                {
                    [0x80] = "(UNI) Programmazione fallita o mancata chiusura della stessa",
                    [0x81] = "(UNI) Guasto apparato",
                    [0x82] = "(UNI) Guasto",
                    [0x83] = "(UNI) Guasto T",
                    [0x84] = "(UNI) Apparato da configurare",
                    [0x85] = "(UNI) Apparato funzionante : stato Normale",
                    [0x86] = "(UNI) Apparato in configurazione",
                    [0x8D] = "CPL evento 8D",
                    [0x8E] = "CPL evento 8E"
                };

                DictGuasto = new ReadOnlyDictionary<byte, string>(tmpDictGuasto);
            }
        }
    }

    public class CtrV8CplEventManager : CtrV8EventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            //Nella mia email di lunedì 17 ottobre 2022 12:26 avevo chiesto ad alcune persone di CPL/MITERITALIA/SAGEMCOM
            //quali fossero gli eventi custom per gli apparati aventi CIA uguale a "ECOR4" e CCA uguale a "CPL" o "MIT".
            //Alex Ceccon ha risposto giovedì 20/10/2022 12:29 dandomi gli eventi custom per "il prodottto da me mensionato"
            //Pertanto gli eventi custom che ci hanno dato valgono solo per apparati che hanno CIA uguale a "ECOR4" e CCA
            //uguale a "CPL" o "MIT".
            //Tuttavia ho visto, ancher nel CtrCostruttoreFinder, che tutti gli apparati aventi CIA uguale a "ECOR4" hanno
            //anche il CCA pari a "CPL" o "MIT", quindi il controllo sul CCA non è necessario ed è sufficiente fare il
            //controllo sul CIA.
            EgId.EInfoBase result;
            if ((CIA == "ECOR4") && (CtrV8CplEventDictionaries.CtrCplCustomEventCodesEcor4.TryGetValue(byCode, out result)))
                return result;
            return base.GetCustomEventByCode(byCode);
        }

        public override string GetGuasto(byte byCode)
        {
            string result;
            if (CtrV8CplEventDictionaries.DictGuasto.TryGetValue(byCode, out result))
                return result;
            return base.GetGuasto(byCode);
        }
    }

    public class CtrV8CplDataManager : CtrV8DataManager
    {
        public CtrV8CplDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8CplEventManager();
        }

        public bool IsEcor3Family(string ccode)
        {
            return ccode.StartsWith("ecor3");
        }

        public bool IsEcor3FamilyVF403()
        {
            return IsEcor3FamilyVF402(CCODE);
        }

        private bool IsEcor3FamilyVF402(string ccode)
        {
            if (meterInfo == null)
                LoggerManager.Debug($"Missing meterInfo in CPL DataManager. Can't access to VF");
            return ccode.StartsWith("ecor3") && (meterInfo?.VF == "4.02");
        }

        protected override void DatiGetFromBuffer(CtrObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            switch (objectId)
            {
                case CtrObj.DiagCorrente:
                    //Qui devo mettere la diagnostica corrente anche nella CplExtraInfo. Prima di farlo però chiamo la estrazione standard che mi mette
                    //la diagnostica corrente dentro sr.InternalInfo.DiagnosticaRidotta
                    DiagCorrenteGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    //Ricopio la diagnosticaRidotta su diagnosticaCorrente, ma visto che durante l'estrazione di DiagnosticaRidotta non ho
                    //messo il valore in OR col vecchio valore, ma ho sovrascritto, di fatto il campo diagnosticaCorrente non serve
                    //più e potrei toglierlo ed usare DiagnosticaRidotta.
                    ((CPLExtraInfo)sr.InternalInfo).diagnosticaCorrente = sr.InternalInfo.DiagnosticaRidotta;
                    break;

                case CtrObj.Custom81A0Object:
                    ((CPLExtraInfo)sr.InternalInfo).valueOf81A0Object = byObjsInfo[ix++];
                    break;

                case CtrObj.Trace_A_h:
                    //Potrei mettere l'estrazione della Trace_A_h nel CtrV8DataManager.
                    //La metto qui solo perchè il dato estratto viene messo nella CplExtraInfo.
                    //Se un giorno dovesse servire questo dato anche per altri meter potrei spostarlo  
                    //nella classe base e mettere il valore estratto in una ExtraInfo comune a tutti i CTR.
                    int len = CtrObjsInfo.GetObjProps(CtrObj.Trace_A_h).valLength;
                    ((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_h = new byte[len];
                    Array.Copy(byObjsInfo, ix, ((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_h, 0, len);
                    ix += 32;
                    break;

                case CtrObj.Trace_A_g:
                    //Potrei mettere l'estrazione della Trace_A_g nel CtrV8DataManager.
                    //La metto qui solo perchè il dato estratto viene messo nella CplExtraInfo.
                    //Se un giorno dovesse servire questo dato anche per altri meter potrei spostarlo  
                    //nella classe base e mettere il valore estratto in una ExtraInfo comune a tutti i CTR.
                    len = CtrObjsInfo.GetObjProps(CtrObj.Trace_A_g).valLength;
                    ((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_g = new byte[len];
                    Array.Copy(byObjsInfo, ix, ((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_g, 0, len);
                    ix += 32;
                    break;

                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }


        protected override bool DatiMeterInfoGetBatterieOreUtilizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            //A differenza di quanto accade nel metodo DatiMeterInfoGetBatterieAutonomiaResidua, il controllo sul CIA dell'apparato che ha 
            //inviato il pacchetto non genera nessun problema. Ma Quando mi arriva un pacchetto devo processarlo indipendentemente dal mittente
            //perciò, in analogia a quanto fatto nel metodo DatiMeterInfoGetBatterieAutonomiaResidua rimuovo il controllo sul CIA dell'apparato.
            //if (sr.MeterInfo?.CIA == "ECOR4")
            //{
            //    LoggerManager.Warn("ID {0} - Lettura ore utilizzo batteria. Oggetto non supportato su ECOR4: ", sr.IDTLT));
            //    return false;
            //}


            //IN CPL (non ecor4) devo considerare M1 ed M4
            //M1 è riferito alla carica residua della batteria convertitore, 
            //M4 è riferito alla carica residua della batteria modem.

            if ((byTypeAtt & 0x02) == 0)
                return false;

            //Meglio non usare le funzioni generiche perchè i valori cambiano da versione a versione
            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieOreUtilizzo);
            //uint nValLen = (uint)objProps.valLength;
            uint nValLen = 3;
            uint nVal;
            uint totOreBatt2 = 52560; //6 anni
            uint totOreBatt4 = 43800; //5 anni

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryDataLogger = Math.Floor((double)(ValueAndCheck.Value / 100 * totOreBatt2));
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger ore utilizzo: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            //Salto la M2
            ix += (byte)nValLen;


            //Salto la M3
            ix += (byte)nValLen;

            LoggerManager.Debug($"ID {sr.IDTLT} - CCODE = *{CCODE}*");
            if (!IsEcor3Family(CCODE))
            {
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                if (ValueAndCheck.Check == ValidityCheck.Ok)
                {
                    sr.MeterInfo.BatteryModem = Math.Floor((double)(ValueAndCheck.Value / 100 * totOreBatt4));
                }
                if (ValueAndCheck.Check == ValidityCheck.Invalid)
                    LoggerManager.Warn($"ID {sr.IDTLT}: BatteryModem ore utilizzo: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");
            }
            else
            {
                ix += (byte)nValLen;
            }
            LoggerManager.Debug($"ID {sr.IDTLT} - dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");
            return true;
        }

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            //Nella stategia CtrV8SocketCplRxStrategy si fa una distinzione sulla richiesta del tempo di vita della batteria: 
            //in caso di misuratori ECOR4 si chiede l'oggetto CTRObj.BatterieAutonomiaResidua (0xF50) in tutti gli altri casi
            //si chiede l'oggetto CTRObj.BatterieOreUtilizzo (0xF51). Per questo motivo avevo aggiunto il controllo seguente: 
            //per avere una verifica che si chiedesse il giusto oggetto al giusto tipo misuratore.
            //Tuttavia questo datamanager è usato anche nel caso dei METERITALIA_F4 e per questi misuratori viene usata la strategia
            //CTRV8_Socket_CPLG4_Rx_Strategy ed in questa strategia si chiede sempre l'oggetto CTRObj.BatterieAutonomiaResidua (0xF50).
            //Perciò qui devo accettare anche il fatto che la risposta contenente l'oggetto CTRObj.BatterieAutonomiaResidua (0xF50) mi 
            //arrivi anche da misuratori con CIA diverso da ECOR4. Per questo motivo tolgo il controllo seguente che generava il log.     

            //if ((sr.MeterInfo?.CIA != "ECOR4") && (sr.MeterInfo?.CIA != "F4"))
            //{
            //    LoggerManager.Warn("ID {0} - Lettura ore batteria residua. Oggetto non supportato su ECOR3: ", sr.IDTLT);
            //    return false;
            //}

            if ((byTypeAtt & 0x02) == 0)
                return false;

            uint nValLen = 3;
            uint nVal;

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;

            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryDataLogger = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            LoggerManager.Debug($"ID {sr.IDTLT} - dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");

            //Nel pacchetto ci sono 12 bytes che contengono il valori di 4 batterie. Anche se ne etraggo 2 sole devo 
            //aggiornare ix altrimenti, se nella trama ci sono altri oggetti, ho un disallineamento ed un errore di lettura.
            ix += (byte)nValLen;
            ix += (byte)nValLen;
            ix += (byte)nValLen;
            return true;
        }


        #region Customizzazione estrazione Riftel per Ecor3

        protected override bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            if (IsEcor3FamilyVF402(CCODE))
                return DatiConfiGetSacReferenceEcor3VF402(byTypeAtt, byObjsInfo, ref index, sr);
            else
                return base.DatiConfigurazioneGetSacReference(byTypeAtt, byObjsInfo, ref index, sr);

        }

        //Nei Cpl Ecor3 il caso GPRS è gestito in modo non standard. Il tipo 4 non esiste ed al suo posto usano il tipo 3
        protected virtual bool DatiConfiGetSacReferenceEcor3VF402(byte byTypeAtt, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.SacReferences == null)
                sr.CurrentDeviceConfiguration.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();
            byte rollbackIndex = index;
            switch (byObjsInfo[index++])
            {
                case 4:
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tipo Sac Reference {byObjsInfo[index - 1]} non gestito nei CPL Ecor3");
                    index += RiftelSacNumFieldLength;
                    return false;

                //Attenzione!! il modo 3 è il modo custom per i Cpl Ecor3 con versione 4.02
                //Il modo 2 potrebbe contenere anche un numero di telefono.
                //Nel meter che ho c'è un Riftel con modo 2 ed un indirizzo IP dentro. 
                case 2:
                    byte startIndex = index;
                    string numTel = DecodeRiftelTelNum(byObjsInfo, ref index, RiftelSacNumFieldLength);
                    if (SimDataHelper.IsAValidTelNumber(numTel) || SimDataHelper.isAValidTelNumberNoPlus(numTel))
                    {
                        sacReference.Tipo = Tipo.Sms;
                        sacReference.NumTel = numTel;
                    }
                    else
                    {
                        index = startIndex; //rollback
                        ExtractRiftelSacGprs(byObjsInfo, ref index, sacReference);
                    }
                    sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(sacReference);
                    LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(sacReference)}");
                    return true;
                case 3:
                    ExtractRiftelSacGprs(byObjsInfo, ref index, sacReference);
                    sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(sacReference);
                    LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(sacReference)}");
                    return true;
                default:
                    index = rollbackIndex;
                    return base.DatiConfigurazioneGetSacReference(byTypeAtt, byObjsInfo, ref index, sr);
            }
        }


        protected override string DecodeIppt(byte ippt)
        {
            if (IsEcor3FamilyVF402(CCODE) && (ippt == 0x81))
                return DecodeIpptEcor3VF402(ippt);
            else
                return base.DecodeIppt(ippt);
        }

        protected virtual string DecodeIpptEcor3VF402(byte ippt)
        {
            if (ippt == 0x81)
                return "0x81 Custom per Ecor3";
            else
                return $"Invalid Ippt value {ippt} for Ecor3";
        }

        #endregion Customizzazione estrazione Riftel per Ecor3


        //Workaround per bug CPL su tabella DEC: quando è vuota risponde con FF FF
        protected override bool ReadingTableDEC(byte byChan, byte byStruct, byte[] tableData, TableDecIDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            bool retval = true;
            if (!IsTableEmpty(tableData))
            {
                retval = base.ReadingTableDEC(byChan, byStruct, tableData, valueDefs, sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: BUG CPL: tabella DEC non presente. Salto la lettura");
            }
            return retval;
        }


        //Workaround per bug CPL su tabella DE0: quando è vuota risponde con FF FF
        protected override bool ReadingTableDE0(byte byChan, byte byStruct, byte[] tableData, TableDe0IDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            bool retval = true;
            if (!IsTableEmpty(tableData))
            {
                retval = base.ReadingTableDE0(byChan, byStruct, tableData, valueDefs, sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: BUG CPL: tabella DE0 non presente. Salto la lettura");
            }
            return retval;
        }

        //Workaround per bug CPL su tabella DECF: quando è vuota risponde con FF FF
        protected override bool DatiTableDECF(byte byChan, byte byStruct, byte[] tableData, IStrategyResult sr)
        {
            bool retval = true;
            if (!IsTableEmpty(tableData))
            {
                retval = base.DatiTableDECF(byChan, byStruct, tableData, sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: BUG CPL: tabella DECF non presente. Salto la lettura");
            }
            return retval;
        }

        //Workaround per bug CPL sulle tabelle: quando è vuota risponde con FF FF
        private bool IsTableEmpty(byte[] tableData)
        {
            bool retval = false;
            int sum = 0;
            for (int i = 2; i < tableData.Length; i++)
            {
                sum += tableData[i];
            }

            if ((tableData[0] == 0xff) && (tableData[1] == 0xff) && (sum == 0))
            {
                //la tabella è vuota
                retval = true;
            }

            return retval;
        }

        public override byte[] FormatValue(CtrObj id, string value)
        {
            if (meterInfo == null)
                LoggerManager.Debug($"Missing meterInfo in CPL DataManager. Can't access to VF");
            LoggerManager.Debug($"CCODE: {CCODE}, VF: {meterInfo?.VF}");
            byte[] bytes = null;
            string[] valueParts = value.Split(';');

            CtrObjProps props = CtrObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CtrObjType.RifTelSACValue:
                    RifTelSACKinds kind = (RifTelSACKinds)Enum.Parse(typeof(RifTelSACKinds), valueParts[0], false);
                    //Così includo tutti gli ecor3: "ecor3", "ecor3 top" ed "ecor3 evo" 
                    if ((kind == RifTelSACKinds.GPRS) && IsEcor3FamilyVF402(CCODE))
                    {
                        bytes = new byte[1 + 15];
                        bytes[0] = 0; //qlf
                        bytes[1 + 0] = (byte)3; //Tipo del riferimento: 3: custom per ecor3
                        bytes[1 + 1] = 0x81; //IPPT 0x81 custom per ecor3
                        Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, 1 + 2, 4);
                        ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                        bytes[1 + 6] = (byte)((gprsPort >> 8) & 0xFF);
                        bytes[1 + 7] = (byte)(gprsPort & 0xFF);
                    }
                    else
                    {
                        bytes = base.FormatValue(id, value);
                    }
                    break;

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = true;
            InfoAggiuntive1 = string.Empty;
            if (meterInfo == null)
                LoggerManager.Debug($"Missing meterInfo in CPL DataManager. Can't write event's additional info");
            InfoAggiuntive2 = meterInfo?.CIA == "ECOR4" ? $"Evento custom 0x{eventCode:X2} CPL ECOR4" : string.Empty;
        }
    }
}
