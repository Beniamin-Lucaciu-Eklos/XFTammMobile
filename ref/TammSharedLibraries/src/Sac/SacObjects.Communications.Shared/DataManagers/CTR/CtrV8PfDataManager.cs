using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8PfEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrPfV8CustomEventCodes;

        public static readonly ReadOnlyDictionary<byte, string> DictGuasto;

        static CtrV8PfEventDictionaries()
        {
            if (CtrPfV8CustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrPfV8CustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x80] = new EgId.EInfoBase("(PF) Autosincronismo", EventStartEnd.NonDefinito),
                    [0x81] = new EgId.EInfoBase("(PF) Supero portata DIG", EventStartEnd.NonDefinito),
                    [0x82] = new EgId.EInfoBase("(PF) Messaggio DIG inviato", EventStartEnd.NonDefinito),
                    [0x83] = new EgId.EInfoBase("(PF) Richiesta sospensione attività per sost. sensori", EventStartEnd.NonDefinito),
                    [0x84] = new EgId.EInfoBase("(PF) Sostituzione sensore", EventStartEnd.NonDefinito),
                    [0x86] = new EgId.EInfoBase("(PF) calibrazione sensore T", EventStartEnd.NonDefinito),
                    [0x87] = new EgId.EInfoBase("(PF) calibrazione sensore P", EventStartEnd.NonDefinito),
                    [0x88] = new EgId.EInfoBase("(PF) calibrazione contatore", EventStartEnd.NonDefinito),
                    [0x8A] = new EgId.EInfoBase("(PF) Leakage detected", EventStartEnd.NonDefinito),
                    [0x8B] = new EgId.EInfoBase("(PF) Config display", EventStartEnd.NonDefinito),
                    [0x8C] = new EgId.EInfoBase("(PF) Sostituzione modulo di comunicazione", EventStartEnd.NonDefinito),
                    [0x8D] = new EgId.EInfoBase("(PF) Consumo anomalo", EventStartEnd.NonDefinito),
                    [0x8E] = new EgId.EInfoBase("(PF) Stato di Fabbrica", EventStartEnd.NonDefinito),
                    [0x8F] = new EgId.EInfoBase("(PF) Ricezione di un software", EventStartEnd.NonDefinito)
                };

                CtrPfV8CustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrPfV8CustomEventCodes);
            }

            if (DictGuasto == null)
            {
                Dictionary<byte, string> tmp = new Dictionary<byte, string>()
                {
                    [0x80] = "Warm restart. Reset del microcontrollore",
                    [0x81] = "Cold restart. Power On",
                    [0x82] = "Mancata accensione modem",
                    [0x83] = "Terminazione automa senza invio dati",
                    [0x84] = "Rimozione Batteria Comunicatore",
                    [0x85] = "Guasto sensore di pressione. Assenza di comunicazione con il sensore",
                    [0x86] = "Guasto sensore di temperatura. Assenza di comunicazione con il sensore",
                    [0x90] = "Guasto sezione di alimentazione",
                    [0x91] = "Guasto circuito di sense della batteria"
                };
                DictGuasto = new ReadOnlyDictionary<byte, string>(tmp);
            }
        }
    }

    public class CtrV8PfEventManager : CtrV8EventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV8PfEventDictionaries.CtrPfV8CustomEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
        }


        public override string GetGuasto(byte byCode)
        {
            string result;
            if (CtrV8PfEventDictionaries.DictGuasto.TryGetValue(byCode, out result))
                return result;
            return base.GetGuasto(byCode);
        }
    }

    public class CtrV8PfDataManager : CtrV8DataManager
    {
        public CtrV8PfDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8PfEventManager();
        }

        public override byte[] FormatValue(CtrObj id, string value)
        {
            byte[] bytes = null;
            string[] valueParts = value.Split(';');

            CtrObjProps props = CtrObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (id)
            {
                case CtrObj.CustomA007Object:
                    //Custom A0.0.7 CCID
                    if (value.Length > 20)
                        value = value.Substring(0, 20); //Assicuro che non sia più lungo di 20 caratteri
                    else if (value.Length < 20)
                        value = value.PadRight(20, ' '); //Assicuro che sia lungo 20 caratteri
                    bytes = new byte[21];

                    if (value.All(c => c == '0'))
                        return bytes;

                    byte[] IccidBytes = Encoding.ASCII.GetBytes(value);
                    Array.Copy(IccidBytes, 0, bytes, 1, IccidBytes.Length);
                    break;

                case CtrObj.Custom9700Object:
                    //Custom 97.0.0 Disco
                    if (value.Length > 4)
                        value = value.Substring(0, 4); //Assicuro che non sia più lungo di 4 caratteri
                    else if (value.Length < 4)
                        value = value.PadRight(4, ' '); //Assicuro che sia lungo 4 caratteri

                    bytes = new byte[5];
                    byte[] DiscoBytes = Encoding.ASCII.GetBytes(value);
                    Array.Copy(DiscoBytes, 0, bytes, 1, DiscoBytes.Length);
                    break; 

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }

        //In PF il totalizzatore delle traceC Qb_h è sbagliato e non deve essere estratto.
        //I totalizzatori che non vengono estratti dalla traceC vengono chiesti a parte.
        protected override bool CheckEstraiTotalizzatoreTraceC(OutType destNameCode)
        {
            return DataHelper.GetPeriodFromOutType(destNameCode) == DataHelper.Period.Hour && destNameCode != OutType.Qb_h;
        }

        protected override bool DatiMeterInfoGetAllPA(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.ALL_PA);
            uint nValLen = (uint)objProps.valLength;
            MeterInfo meterInfo = sr.MeterInfo ?? new MeterInfo();

            if ((byTypeAtt & 0x02) == 0)
            {
                ix += (byte)nValLen;
                return false;
            }

            //Prima di convertire in ASCII estraggo la VF
            meterInfo.VF = DecodeVF(byObjsInfo, (byte)(ix + 12 + 5 + 4));

            //Trasformo tutti i caratteri non ASCII dei primi 34 bytes in spazi.
            //Il campo ALL_Pa è lungo 35 bytes ma i primi 34 codificano delle
            //stringhe mentre l'ultimo, il SYNCT è un byte. Perciò chiamo
            //AsciiOnly su 34 bytes
            AsciiOnly(ref byObjsInfo, ix, 34);

            //meterInfo.CCODE = Encoding.ASCII.GetString(byObjsInfo, ix, 12).Trim();
            ix += 12;
            meterInfo.CIA = Encoding.ASCII.GetString(byObjsInfo, ix, 5).Trim();
            ctrEventManager.CIA = meterInfo.CIA;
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

            sr.MeterInfo = meterInfo;
            this.meterInfo = meterInfo;

            LoggerManager.Debug($"ID {sr.IDTLT} dump:\r\n{LogHelper.DumpObject(meterInfo)}");

            return true;
        }

        protected string DecodeVF(byte[] byObjsInfo, byte ix)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(byObjsInfo[ix + 2].ToString());
            sb.Append(".");
            sb.Append(byObjsInfo[ix + 3].ToString());
            sb.Append("/");
            sb.Append(byObjsInfo[ix + 4].ToString());
            sb.Append(".");
            sb.Append(byObjsInfo[ix + 5].ToString());
            return sb.ToString();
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

            // -----------> M1 Modulo misura
            //Metto in sr.MeterInfo.BatteryCharge3 il risultato del modulo misura
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryDataLogger = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            //Salto M2 Modulo conversione
            ix += (byte)nValLen;

            //Salto M3 Modulo datalogger
            ix += (byte)nValLen;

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
                case CtrObj.Custom9700Object:
                    DiscoGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.CustomA001Object:
                    DiagCorrentePrivataGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.CustomA004Object:
                    ModemStatusGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.CustomA006Object:
                    CcidDce1Get(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.CustomA007Object:
                    CcidDce2Get(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        private bool DiscoGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //note: funzione predisposta per implementazione su terminale
            try
            {
                ((TerminaleExtraInfo)sr.InternalInfo).disco = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                ix += 4;
            }
            catch
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella decodifica del oggetto Costum: Disco");
                ((TerminaleExtraInfo)sr.InternalInfo).disco = null;
                return false;
            }

            return true;
        }

        private bool DiagCorrentePrivataGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //note: Attenzione usata per implementare la diagcorrente sul palmare
            ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente = new List<MeterDiag>();
            try
            {
                ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrentePrivata = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;
                ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente.AddRange(ProcessDiagPrivata(((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente, ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrentePrivata));
                ix += 2;
            }
            catch
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella decodifica della Diagnostica Corrente(formato ridotto)");
                sr = null;//Impossibile convertire il valore Null in 'ushort' perché è un tipo di valore non nullable
                return false;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: DiagCorrente (formato ridotto): {sr.InternalInfo.DiagnosticaRidotta}");

            return true;
        }

        private bool ModemStatusGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            ((TerminaleExtraInfo)sr.InternalInfo).fiorentiniModemStatus = new FiorentiniModemStatus();
            ((TerminaleExtraInfo)sr.InternalInfo).fiorentiniModemStatus.modemStatus = (FiorentiniModemInit)byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).fiorentiniModemStatus.callStatus = (FiorentiniModemCall)byObjsInfo[ix++];
            ((TerminaleExtraInfo)sr.InternalInfo).fiorentiniModemStatus.smsStatus = (FiorentiniModemCall)byObjsInfo[ix++];
            return true;
        }

        //Utilizzato anche nel ReceivingService

        private (bool success, Byte[] iccid) CcidDceGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, string ObjIdString, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return (false, null);

            string ccid = string.Empty;

            byte[] buffer = new byte[20];
            try
            {
                Array.Copy(byObjsInfo, ix, buffer, 0, 20);
            }
            catch
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella decodifica del oggetto Custom {ObjIdString}");
            }
            finally
            {
                ix += 20;
            }

            return (true, buffer);
        }

        private bool CcidDce1Get(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            (bool success, byte[] iccid) result = CcidDceGet(byTypeAtt, byObjsInfo, ref ix, "A0.0.6", sr);

            if (!result.success)
                return false;

            if (sr.InternalInfo is TerminaleExtraInfo)
                ((TerminaleExtraInfo)sr.InternalInfo).CCID_DCE1 = Encoding.ASCII.GetString(result.iccid).Trim();

            return result.success;
        }

        private bool CcidDce2Get(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            (bool success, byte[] iccid) result = CcidDceGet(byTypeAtt, byObjsInfo, ref ix, "A0.0.7", sr);

            if (!result.success)
                return false;

            try
            {
                string ccid;
                sr.InternalInfo.SimOnChip = (result.iccid[0] == 0); //A0.0.7 non è valorizzato: Sim on chip
                if (sr.InternalInfo.SimOnChip)
                    ccid = string.Empty;
                else
                    ccid = Encoding.ASCII.GetString(result.iccid).Trim();
                if (sr.InternalInfo is TerminaleExtraInfo teinfo)
                    teinfo.CCID_DCE2 = ccid;
            }
            catch
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella decodifica del oggetto Custom A0.0.7");
            }

            return result.success;
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = true;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = $"Evento custom 0x{eventCode:X2} Fiorentini V8";
        }

        public override List<MeterDiag> ProcessDiag(ushort DiagMask)
        {
            List<MeterDiag> DiagList = base.ProcessDiag(DiagMask);

            if ((DiagMask & 0x4000) != 0)
            {
                DiagList.Add(MeterDiag.Low_battery);    //Batteria modulo comunicazione
            }

            if ((DiagMask & 0x8000) != 0)
            {
                DiagList.Add(MeterDiag.Allarme_hardware);   //Guasto modem
            }
            return DiagList;
        }

        public virtual List<MeterDiag> ProcessDiagPrivata(ushort DiagMask, ushort DiagMaskPrivata)
        {
            List<MeterDiag> DiagList = ProcessDiag(DiagMask);
            DiagList.AddRange(StringBitHelper.BitmappedFlagsToList(DiagMaskPrivata, MeterDiagBits));
            return DiagList;
        }

        static readonly MeterDiag?[] MeterDiagBits = new MeterDiag?[] {
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            MeterDiag.Allarme_hardware,       //Consumo energetico anomalo
            MeterDiag.Perdita_rilevata,       //Gestione leakage
            MeterDiag.Allarme_hardware,       //Base_dei_dati_corrotta
            MeterDiag.Allarme_hardware,       //Guasto sensore ottico
            MeterDiag.Allarme_hardware,       //Sequenza_encoder_non_coerente
            MeterDiag.Guasto_alimentazione
        };
    }
}

