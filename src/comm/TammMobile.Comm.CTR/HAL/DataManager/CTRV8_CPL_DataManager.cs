using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Net;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV8_CPL_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;

        static CTRV8_CPL_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x80, "(UNI) Programmazione fallita o mancata chiusura della stessa");
                DictCodiciEventi.Add(0x81, "(UNI) Guasto apparato");
                DictCodiciEventi.Add(0x82, "(UNI) Guasto");
                DictCodiciEventi.Add(0x83, "(UNI) Guasto T");
                DictCodiciEventi.Add(0x84, "(UNI) Apparato da configurare");
                DictCodiciEventi.Add(0x85, "(UNI) Apparato funzionante : stato Normale");
                DictCodiciEventi.Add(0x86, "(UNI) Apparato in configurazione");
                DictCodiciEventi.Add(0x8D, "CPL evento 8D");
                DictCodiciEventi.Add(0x8E, "CPL evento 8E");
            }
        }
    }

    public class CTRV8_CPL_EventManager : CTRV8_EventManager
    {
        public override string GetEvDesc(byte byCode)
        {
            if (CTRV8_CPL_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTRV8_CPL_EventDictionaries.DictCodiciEventi[byCode];
            return base.GetEvDesc(byCode);
        }
    }

    public class CTRV8_CPL_DataManager : CTRV8_DataManager
    {
        private string CCODE = string.Empty;
        private string CIA = string.Empty;
        public string CPL_CIA { get { return CIA; } }
        private string CCA = string.Empty;
        private string VF = string.Empty;
        private string CAP = string.Empty;
        private string VS_PRO = string.Empty;
        private byte SYNCT = 0;

        public CTRV8_CPL_DataManager()
        {
            ctrEventManager = new CTRV8_CPL_EventManager();
        }

        protected override void DatiGetFromBuffer(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            switch (objectId)
            {
                case CTRObj.DiagCorrente:
                    ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                    break;

                case CTRObj.Custom81A0Object:
                    ((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object = byObjsInfo[ix++];
                    break;

                default:
                    sr.InternalInfo = new TerminaleExtraInfo();
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }


        protected override bool DatiMeterInfoGetBatterieOreUtilizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            //Nell'ecor4 per immagazzinare il tempo residuo di vita delle batterie si usa l'oggetto giusto BatterieAutonomiaResidua, quindi 
            //se il misuratore è un ecor4 non faccio niente ed esco. Per come ho scritto il codice che fa le richieste, quando arriva la risposta 
            //alla query del tempo di vita delle batterie ho già valorizzato il CCODE, quindi posso usarlo per riconoscere il tipo di apparato.
            if (sr.MeterInfo.CIA == "ECOR4")
            {
                LoggerManager.GetInstance().Write(string.Format("PDR {0} - Lettura ore utilizzo batteria. Oggetto non supportato su ECOR4: ", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }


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
            double? percentVal;
            uint totOreBatt2 = 52560; //6 anni
            uint totOreBatt4 = 43800; //5 anni

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            percentVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            if (percentVal != null)
            {
                sr.MeterInfo.BatteryCharge2 = Math.Floor((double)(percentVal / 100 * totOreBatt2));
            }
            LoggerManager.GetInstance().Write(string.Format("PDR {0} - BatteryCharge2: qlf={1} nVal={2} nValLen={3}, percentVal = {4}", sr.CODUTE, qlf, nVal, nValLen, percentVal), LoggerLevel.Debug, LoggerTypes.TextFile);


            //Salto la M2
            ix += (byte)nValLen;


            //Salto la M3
            ix += (byte)nValLen;

            LoggerManager.GetInstance().Write(string.Format("PDR {0} - CCODE = *{1}*", sr.CODUTE, CCODE), LoggerLevel.Debug, LoggerTypes.TextFile);
            if (CCODE != "ecor3")
            {
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                percentVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                if (percentVal != null)
                {
                    sr.MeterInfo.BatteryCharge4 = Math.Floor((double)(percentVal / 100 * totOreBatt4));
                }
                LoggerManager.GetInstance().Write(string.Format("PDR {0} - BatteryCharge4: qlf={1} nVal={2} nValLen={3} percentVal = {4}", sr.CODUTE, qlf, nVal, nValLen, percentVal), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            else
            {
                ix += (byte)nValLen;
            }
            LoggerManager.GetInstance().Write(string.Format("PDR {0} - dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.MeterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        /*
        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            //Nell'ecor4 per immagazzinare il tempo residuo di vita delle batterie si usa l'oggetto giusto BatterieAutonomiaResidua, negli altri CPL no
            //quindi questo metodo deve agire solo se il misuratore è un ecor4.
            //Per come ho scritto il codice che fa le richieste, quando arriva la risposta alla query del tempo di vita delle batterie ho già 
            //valorizzato il CCODE, quindi posso usarlo per riconoscere il tipo di apparato.
            if ((byTypeAtt & 0x02) == 0)
                return false;

            uint nValLen = 3;
            uint nVal;

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge2 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);

            LoggerManager.GetInstance().Write(string.Format("PDR {0} - dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.MeterInfo)), LoggerLevel.Debug, LoggerType.TextFile);
            return true;
        }
        */

        //Workaround per bug CPL su tabella DEC: quando è vuota risponde con FF FF
        protected override bool DatiTableDEC(byte byChan, byte byStruct, byte[] tableData, TableDecIDSizeTuple[] valueDefs, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool retval = true;
            if (!isTableEmpty(tableData))
            {
                retval = base.DatiTableDEC(byChan, byStruct, tableData, valueDefs, sr);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} BUG CPL: tabella DEC non presente. Salto la lettura", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return retval;
        }

        //Workaround per bug CPL su tabella DE0: quando è vuota risponde con FF FF
        protected override bool DatiTableDE0(byte byChan, byte byStruct, byte[] tableData, TableDe0IDSizeTuple[] valueDefs, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool retval = true;
            if (!isTableEmpty(tableData))
            {
                retval = base.DatiTableDE0(byChan, byStruct, tableData, valueDefs, sr);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} BUG CPL: tabella DE0 non presente. Salto la lettura", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return retval;
        }

        //Workaround per bug CPL su tabella DECF: quando è vuota risponde con FF FF
        protected override bool DatiTableDECF(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool retval = true;
            if (!isTableEmpty(tableData))
            {
                retval = base.DatiTableDECF(byChan, byStruct, tableData, sr);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} BUG CPL: tabella DECF non presente. Salto la lettura", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return retval;
        }

        //Workaround per bug CPL sulle tabelle: quando è vuota risponde con FF FF
        private bool isTableEmpty(byte[] tableData)
        {
            bool retval = false;
            int sum = 0;
            for (int i = 2; i < tableData.Length; i++)
            {
                sum = sum + tableData[i];
            }

            if ((tableData[0] == 0xff) && (tableData[1] == 0xff) && (sum == 0))
            {
                //la tabella è vuota
                retval = true;
            }

            return retval;
        }

        protected override bool DatiMeterInfoGetAll_PA(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            byte myIx = ix;
            if ((byTypeAtt & 0x02) != 0)
            {
                CCODE = Encoding.ASCII.GetString(byObjsInfo, myIx, 12).Replace('\0', ' ').Trim();
                myIx += 12;
                CIA = Encoding.ASCII.GetString(byObjsInfo, myIx, 5).Replace('\0', ' ').Trim();
                myIx += 5;
                CCA = Encoding.ASCII.GetString(byObjsInfo, myIx, 4).Replace('\0', ' ').Trim();
                myIx += 4;
                VF = Encoding.ASCII.GetString(byObjsInfo, myIx, 6).Replace('\0', ' ').Trim();
                myIx += 6;
                CAP = Encoding.ASCII.GetString(byObjsInfo, myIx, 3).Replace('\0', ' ').Trim();
                myIx += 3;
                VS_PRO = Encoding.ASCII.GetString(byObjsInfo, myIx, 4).Replace('\0', ' ').Trim();
                myIx += 4;
                SYNCT = byObjsInfo[myIx++];
            }

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} CPL: ho prelevato il CCODE = {1}, CIA = {2}, CCA = {3}, VF = {4}, CAP = {5}, VS_PRO = {6}", sr.CODUTE, CCODE, CIA, CCA, VF, CAP, VS_PRO), LoggerLevel.Debug, LoggerTypes.TextFile);
            return base.DatiMeterInfoGetAll_PA(byTypeAtt, byObjsInfo, ref ix, sr);
        }

        //protected override double getValoreCampoGsm(double valoreGrezzo, string VF)
        //{
        //    if (VF == "R0.106")
        //    {
        //        return valoreGrezzo * 2 - 113;
        //    }
        //    else
        //    {
        //        return valoreGrezzo;
        //    }
        //}


        public override byte[] FormatValue(CTRObj id, string value)
        {
            LoggerManager.GetInstance().Write(string.Format("Inizio metodo CCODE = {0}, VF = {1}", CCODE, VF), LoggerLevel.Debug, LoggerTypes.TextFile);
            byte[] bytes = base.FormatValue(id, value);
            string[] valueParts = value.Split(';');

            CTRObjProps props = CTRObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                //Questa customizzazione va a SOVRASCRIVERE il valori impostati nel metodo base. Ecco perchè funziona anche se non ci sono i casi 
                //SMS e GSM
                case CTRObjType.RifTelSACValue:
                    RifTelSACKind kind = (RifTelSACKind)Enum.Parse(typeof(RifTelSACKind), valueParts[0], false);
                    switch (kind)
                    {
                        case RifTelSACKind.GPRS:
                            if ((CCODE == "ecor3") && (VF == "4.02") /*&& (id == CTRObj.RifTelSAC4)*/)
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
                            break;
                    }
                    break;
            }
            return bytes;
        }

        protected override bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.SacReferences == null)
                sr.ConfigurazioneCorrente.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

            switch (byObjsInfo[ix])
            {
                case 0: //empty object
                    ix += 15;
                    return true;

                case 3:
                case 4:
                    sacReference.Tipo = Tipo.Gprs;
                    ix++;
                    sacReference.IPPT = IPPTbyteToString(byObjsInfo[ix++]);
                    byte[] bytesIpAddress = new byte[4];
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    sacReference.IP = new IPAddress(bytesIpAddress).ToString();
                    ix += 4;
                    sacReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
                    ix += 9;
                    break;

                case 2:
                    sacReference.Tipo = Tipo.Sms;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    break;

                case 5:
                    sacReference.Tipo = Tipo.Gsm;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Sac Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    ix += 15;
                    return false;
            }

            sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} - dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        //private string[] possibleF4CiaValues = new string[] { "F4", "SF4", "EF4" };
        //public override void ProcessDati(StrategyResult sr)
        //{
        //    //Solo per i domestici CPL-F4
        //    if ((sr.MeterInfo.CAP == "AA2") && possibleF4CiaValues.Contains(sr.MeterInfo.CIA))
        //    {
        //        MeterTraceToMeterReadings(sr);
        //    }
        //    base.ProcessDati(sr);
        //}
    }
}
