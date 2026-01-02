using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Net;
using System.Xml;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTR_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;
        public static Dictionary<byte, string> DictST;
        public static Dictionary<byte, string> DictError;
        public static Dictionary<byte, string> DictGuasto;
        public static Dictionary<byte, string> DictSigillo;
        public static Dictionary<byte, string> DictTentativoDiFrode;
        public static Dictionary<byte, string> DictProfilo;
        public static Dictionary<byte, string> DictParametroDiSicurezza;
        public static Dictionary<byte, string> DictGiornoSettimana;

        static CTR_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x30, "Generico");
                DictCodiciEventi.Add(0x31, "Fuori limite (rispetto all soglie impostate)");
                DictCodiciEventi.Add(0x32, "Fuori range metrologico");
                DictCodiciEventi.Add(0x33, "Programmazione");           //TODO: Distinguere inizio da fine (stesso codice, ma diversi parametri aggiuntivi)
                DictCodiciEventi.Add(0x34, "Modifica di un parametro rilevante");
                DictCodiciEventi.Add(0x35, "Guasto generico");
                DictCodiciEventi.Add(0x36, "Alim primaria OFF");
                DictCodiciEventi.Add(0x37, "Battery low");
                DictCodiciEventi.Add(0x38, "Modifica data e ora");
                DictCodiciEventi.Add(0x3A, "Errore nel calcolo");
                DictCodiciEventi.Add(0x3B, "Memorie resettate");
                DictCodiciEventi.Add(0x3C, "Sigillo disattivato");
                DictCodiciEventi.Add(0x3D, "Impostazione data e ora errata (superiore alle 2 ore)");
                DictCodiciEventi.Add(0x3E, "Cancellazione del registro eventi");
                DictCodiciEventi.Add(0x3F, "Programmazione ora legale");
                DictCodiciEventi.Add(0x40, "Buffer eventi pieno");
                DictCodiciEventi.Add(0x41, "Configurazione programma tariffario");
                DictCodiciEventi.Add(0x42, "Entrata in vigore di nuovo programma");
                DictCodiciEventi.Add(0x43, "Download di una nuova versione del firmware");
                DictCodiciEventi.Add(0x44, "Entrata in vigore di un nuovo software");
                DictCodiciEventi.Add(0x45, "Chiusura periodo per switch");
                DictCodiciEventi.Add(0x46, "Tentativo di frode");
                DictCodiciEventi.Add(0x47, "Cambio di stato");
            }

            if (DictST == null)
            {
                DictST = new Dictionary<byte, string>();

                DictST.Add(0, "non definito");
                DictST.Add(1, "SAC");
                DictST.Add(2, "Terminale");
            }

            if (DictError == null)
            {
                DictError = new Dictionary<byte, string>();

                DictError.Add(0x30, "Generico");
                DictError.Add(0x31, "Elevata frequenza impulsi in ingresso");
                DictError.Add(0x32, "Emettitore impulsi non collegato");
            }

            if (DictGuasto == null)
            {
                DictGuasto = new Dictionary<byte, string>();

                DictGuasto.Add(0x30, "Generico");
                DictGuasto.Add(0x31, "Modulo di comunicazione");
                DictGuasto.Add(0x32, "Memoria");
                DictGuasto.Add(0x33, "Modulo primario di misura (contatore)");
                DictGuasto.Add(0x34, "Batterie");
                DictGuasto.Add(0x35, "Stampante");
                DictGuasto.Add(0x36, "Modulo Convertitore");
            }

            if (DictSigillo == null)
            {
                DictSigillo = new Dictionary<byte, string>();

                DictSigillo.Add(0x00, "nessuno");
                DictSigillo.Add(0x01, "Sigillo per il reset del registo eventi");
                DictSigillo.Add(0x02, "Sigillo per il base ripristino delle condizioni di fabbrica");
                DictSigillo.Add(0x03, "Sigillo per il ripristino password dei valori di default");
                DictSigillo.Add(0x04, "Sigillo per il cambiamento di stato");
                DictSigillo.Add(0x09, "Sigillo tele config. Parametri. Correzione");
                DictSigillo.Add(0x0A, "Sigillo tele config. Parametri. Analisi");
                DictSigillo.Add(0x0B, "Sigillo per il downloading del programma");
                DictSigillo.Add(0x0C, "Sigillo per il ripristino delle password di default");
            }

            if (DictTentativoDiFrode == null)
            {
                DictTentativoDiFrode = new Dictionary<byte, string>();

                DictTentativoDiFrode.Add(0x00, "generico");
                DictTentativoDiFrode.Add(0x01, "rimozione alimentazione");
                DictTentativoDiFrode.Add(0x02, "disconnessione di uno o più moduli fisici");
                DictTentativoDiFrode.Add(0x03, "rilevazione di campi interferenti");
                DictTentativoDiFrode.Add(0x04, "accesso alle parti elettroniche di misura e/o calcolo e/o registrazione");
            }

            if (DictProfilo == null)
            {
                DictProfilo = new Dictionary<byte, string>();

                DictProfilo.Add(0x00, "amministratore");
                DictProfilo.Add(0x01, "1");
                DictProfilo.Add(0x02, "2");
                DictProfilo.Add(0x03, "3");
                DictProfilo.Add(0x04, "4");
                DictProfilo.Add(0x05, "locale");
            }

            if (DictParametroDiSicurezza == null)
            {
                DictParametroDiSicurezza = new Dictionary<byte, string>();

                DictParametroDiSicurezza.Add(0x00, "riservato");
                DictParametroDiSicurezza.Add(0x01, "Ricevuto un comando S (secret) per la modifica delle chiavi");
                DictParametroDiSicurezza.Add(0x02, "Modificata la chiave di cifratura di esercizio del profilo");
                DictParametroDiSicurezza.Add(0x03, "Modificata la chiave di cifratura temporanea");
                DictParametroDiSicurezza.Add(0x04, "Modificata la chiave di cifratura di fabbrica");
                DictParametroDiSicurezza.Add(0x05, "Modificata la password");
            }

            if (DictGiornoSettimana == null)
            {
                DictGiornoSettimana = new Dictionary<byte, string>();

                DictGiornoSettimana.Add(0x01, "Lunedi");
                DictGiornoSettimana.Add(0x02, "Martedi");
                DictGiornoSettimana.Add(0x03, "Mercoledi");
                DictGiornoSettimana.Add(0x04, "Giovedi");
                DictGiornoSettimana.Add(0x05, "Venerdi");
                DictGiornoSettimana.Add(0x06, "Sabato");
                DictGiornoSettimana.Add(0x07, "Domenica");
            }
        }
    }

    public class CTR_EventManager
    {
        public virtual string GetEvDesc(byte byCode)
        {
            if (CTR_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTR_EventDictionaries.DictCodiciEventi[byCode];
            return byCode.ToString("X2");
        }

        //Aggiunto per quei devices in cui l'evento dipenre dal CIA:
        //CTRV8_Elster_EventManager, CTRV8_Tecnosystem_EventManager. 
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetEvDesc(byte byCode, string CIA)
        {
            return GetEvDesc(byCode);
        }

        public virtual string GetST(byte byCode)
        {
            if (CTR_EventDictionaries.DictST.ContainsKey(byCode))
                return CTR_EventDictionaries.DictST[byCode];
            return "(non valido)";
        }

        public virtual string GetError(byte byCode)
        {
            if (CTR_EventDictionaries.DictError.ContainsKey(byCode))
                return CTR_EventDictionaries.DictError[byCode];
            if (byCode >= 0x80 && byCode <= 0xFE)
                return "Disponibile ai costruttori";
            return "Riservato";
        }

        public virtual string GetGuasto(byte byCode)
        {
            if (CTR_EventDictionaries.DictGuasto.ContainsKey(byCode))
                return CTR_EventDictionaries.DictGuasto[byCode];
            else if ((byCode >= 0x80) && (byCode <= 0xFE))
                return "Codice disponibile";
            else
                return "Codice riservato";
            //return string.Empty;
        }

        public virtual string GetSigillo(byte byNumeroSigillo)
        {
            if (CTR_EventDictionaries.DictSigillo.ContainsKey(byNumeroSigillo))
                return CTR_EventDictionaries.DictSigillo[byNumeroSigillo];
            else if (byNumeroSigillo == 0x0D || byNumeroSigillo == 0x0E || byNumeroSigillo == 0x0F)
                return "disponibile";
            else
                return "riservato";
            //return string.Empty;
        }

        public virtual string GetTentativoDiFrode(byte byCode)
        {
            if (CTR_EventDictionaries.DictTentativoDiFrode.ContainsKey(byCode))
                return CTR_EventDictionaries.DictTentativoDiFrode[byCode];
            else if (byCode <= 127)
                return "Codice riservato";
            else
                return "Codice disponibile";
        }

        public virtual string GetProfilo(byte byProfilo)
        {
            if (CTR_EventDictionaries.DictProfilo.ContainsKey(byProfilo))
                return CTR_EventDictionaries.DictProfilo[byProfilo];
            return "riservato";
            //return string.Empty;
        }

        public virtual string GetParametroDiSicurezza(byte byCode)
        {
            if (CTR_EventDictionaries.DictParametroDiSicurezza.ContainsKey(byCode))
                return CTR_EventDictionaries.DictParametroDiSicurezza[byCode];
            return string.Empty;
        }

        public virtual string GetGiornoSettimana(byte byCode)
        {
            if (CTR_EventDictionaries.DictGiornoSettimana.ContainsKey(byCode))
                return CTR_EventDictionaries.DictGiornoSettimana[byCode];
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetModulo(byte byModulo)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_Tecnosystem_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetErroreModem(uint byCode, string CIA)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_IGS_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetBoot(uint byCode)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return string.Empty;
        }
    }

    public enum TableDecID
    {
        TotVm,
        TotVb,
        TotVme,
        Qm,
        Qb,
        SInput,
        SAInput,
        P,
        T,
        C,
        Z,
        Shift,
        NEM,
        SD,
        S_stat,
        GSM_1,
        DIAGN,
    };

    public class TableDecIDSizeTuple
    {
        public TableDecID Position { get; private set; }
        public byte Size { get; private set; }
        public bool WithQualifier { get; private set; }

        public TableDecIDSizeTuple(TableDecID p, byte s, bool wq)
        {
            Position = p;
            Size = s;
            WithQualifier = wq;
        }
    }

    public enum TableDe0ID
    {
        Shift,
        DIAGN,
        NEM,
        SD,
        S_stat,
    };

    public class TableDe0IDSizeTuple
    {
        public TableDe0ID Position { get; private set; }
        public byte Size { get; private set; }
        public bool WithQualifier { get; private set; }

        public TableDe0IDSizeTuple(TableDe0ID p, byte s, bool wq)
        {
            Position = p;
            Size = s;
            WithQualifier = wq;
        }
    }

    public class PADL
    {
        public byte status;
        public byte[] ident; // 4 bytes identificativo del software
        public byte trama; // possibilita' di supportare trama lunga (0)
        public byte gruppo; //numero max di segmenti trasmissibili in un gruppo
        public byte to_pck; //ritardo minimo tra i segmenti di gruppo (in multipli di 50 ms)
        public byte to_ack; //ritardo max prima dell'ack (in secondi)
        public ushort segm; // ultimo segmento ricevuto correttamente

        public PADL()
        {
            ident = new byte[4];
        }

        public void dump()
        {
            LoggerManager.GetInstance().Write(string.Format("padl.status: {0}", Enum.GetName(typeof(PadlStatus), this.status)), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.ident: {0}", LogHelper.HexFormat(this.ident)), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.trama: {0}", trama), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.gruppo: {0}", gruppo), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.to_pck: {0}", to_pck), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.to_ack: {0}", to_ack), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("padl.segm: {0}", segm), LoggerLevel.Debug, LoggerTypes.TextFile);
        }
    }

    public enum PadlStatus
    {
        NotDownloading = 0,
        Downloading = 1,
        Checking = 2,
        CheckOk = 3,
        CheckNoOk = 4,
    }

    public abstract class CTR_DataManager : BaseDataManager
    {
        public CTR_DataManager()
        {
            ctrEventManager = new CTR_EventManager();
        }

        protected MeterInfo meterInfo;
        protected CTR_EventManager ctrEventManager;

        protected int EvaluateTimeLength(CTRObjProps objProps)
        {
            switch (objProps.valType)
            {
                case CTRObjType.SingleVal:
                    return 0;

                case CTRObjType.ByteCoupleWithQlf:
                case CTRObjType.SingleValHM:
                    return 2;

                case CTRObjType.SingleValDHM:
                    return 3;

                case CTRObjType.SingleValMDMD:
                case CTRObjType.SingleValMDHM:
                    return 4;
                case CTRObjType.TimeMdsWithoutQlf:
                    return 5;

                default:
                    return 0;
            }
        }

        // ----------------------------------- Estrazione dati -------------------------------------
        private void AssignFieldOfTableDE0(byte[] tableData, ref byte ix, TableDe0IDSizeTuple spc, MeterTableDE0 meterTabDE0)
        {
            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
            ix += spc.Size;

            LoggerManager.GetInstance().Write(string.Format("Estrazione dei valori attuali : Dest={0} Valore={1}",
                    spc.Position,
                    uiVal
                ), LoggerLevel.Debug, LoggerTypes.TextFile);
            switch (spc.Position)
            {
                case TableDe0ID.Shift:
                    meterTabDE0.Shift = (ushort)uiVal;
                    break;

                case TableDe0ID.DIAGN:
                    meterTabDE0.Diagnostica = uiVal;
                    break;

                case TableDe0ID.NEM:
                    meterTabDE0.NEM = (ushort)uiVal;
                    break;

                case TableDe0ID.SD:
                    meterTabDE0.StatoDispositivo = (byte)uiVal;
                    break;

                case TableDe0ID.S_stat:
                    meterTabDE0.StatoSigilli = (ushort)uiVal;
                    break;
            }
        }

        protected virtual bool DatiTableDE0(byte byChan, byte byStruct, byte[] tableData, TableDe0IDSizeTuple[] valueDefs, StrategyResult sr)
        {
            byte ix;

            MeterTableDE0 meterTabDE0 = new MeterTableDE0();

            ix = 0;
            meterTabDE0.Channel = byChan;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!estraiDataLongTabella(tableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }
            meterTabDE0.OraEstiva = oraEstiva;
            meterTabDE0.ShiftAttivo = shift;
            meterTabDE0.DataS = date;


            meterTabDE0.Tipo = TipoTable.TableDE0;

            foreach (TableDe0IDSizeTuple spc in valueDefs)
            {
                AssignFieldOfTableDE0(tableData, ref ix, spc, meterTabDE0);
            }

            LoggerManager.GetInstance().Write("DatiTableDE0 result:\n" + LogHelper.DumpObject(meterTabDE0), LoggerLevel.Debug, LoggerTypes.TextFile);
            sr.StTable.Add(meterTabDE0);
            return true;
        }

        protected virtual void AssignFieldOfTableDEC(byte[] tableData, ref byte ix, TableDecIDSizeTuple spc, MeterTableDEC meterTabDEC, StrategyResult sr)
        {
            byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
            ix += spc.Size;

            double? tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, spc.Size);
            double valore = spc.WithQualifier ? tempVal.HasValue ? tempVal.Value : 0 : uiVal;
            TMDeviceReadingValidity Validita = !tempVal.HasValue ? TMDeviceReadingValidity.Null : spc.WithQualifier ? (CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido) : TMDeviceReadingValidity.Ok;
            LoggerManager.GetInstance().Write(string.Format("Estrazione dei valori attuali: Dest={0} Check={1} Valore={2}",
                    spc.Position,
                    Validita,
                    valore
                ), LoggerLevel.Debug, LoggerTypes.TextFile);
            switch (spc.Position)
            {
                case TableDecID.TotVm:
                    meterTabDEC.TotalizzatoreVolumiLordiCheck = Validita;
                    meterTabDEC.TotalizzatoreVolumiLordi = valore;
                    break;

                case TableDecID.TotVb:
                    meterTabDEC.TotalizzatoreVolumiCorrettiCheck = Validita;
                    meterTabDEC.TotalizzatoreVolumiCorretti = valore;
                    break;

                case TableDecID.TotVme:
                    meterTabDEC.TotalizzatoreVolumiLordiInAllarmeCheck = Validita;
                    meterTabDEC.TotalizzatoreVolumiLordiInAllarme = valore;
                    break;

                case TableDecID.Qm:
                    meterTabDEC.PortataIstantaneaLordaCheck = Validita;
                    meterTabDEC.PortataIstantaneaLorda = valore;
                    break;

                case TableDecID.Qb:
                    meterTabDEC.PortataIstantaneaCorrettaCheck = Validita;
                    meterTabDEC.PortataIstantaneaCorretta = valore;
                    break;

                case TableDecID.SInput:
                    meterTabDEC.StatoIngressiDigitali = (byte)uiVal;
                    break;

                case TableDecID.SAInput:
                    meterTabDEC.StatoAllarmeIngressiDigitali = (byte)uiVal;
                    break;

                case TableDecID.P:
                    meterTabDEC.PressioneAssolutaDiMisuraCheck = Validita;
                    meterTabDEC.PressioneAssolutaDiMisura = valore;
                    break;

                case TableDecID.T:
                    meterTabDEC.TemperaturaAssolutaDiMisuraCheck = Validita;
                    meterTabDEC.TemperaturaAssolutaDiMisura = valore;
                    break;

                case TableDecID.C:
                    meterTabDEC.FattoreDiConversioneCheck = Validita;
                    meterTabDEC.FattoreDiConversione = valore;
                    break;

                case TableDecID.Z:
                    meterTabDEC.CoefficienteDiCompressibilitaCheck = Validita;
                    meterTabDEC.CoefficienteDiCompressibilita = valore;
                    break;

                case TableDecID.Shift:
                    meterTabDEC.Shift = (ushort)uiVal;
                    break;

                case TableDecID.NEM:
                    meterTabDEC.NEM = (ushort)uiVal;
                    break;

                case TableDecID.SD:
                    meterTabDEC.StatoDispositivo = (byte)uiVal;
                    break;

                case TableDecID.S_stat:
                    meterTabDEC.StatoSigilli = (ushort)uiVal;
                    break;

                case TableDecID.GSM_1:
                    sr.MeterInfo.GSMSignal = getValoreCampoGsm(valore, sr.MeterInfo.VF);
                    break;
            }
        }

        protected virtual bool DatiTableDEC(byte byChan, byte byStruct, byte[] tableData, TableDecIDSizeTuple[] valueDefs, StrategyResult sr)
        {
            byte ix;

            MeterTableDEC meterTabDEC = new MeterTableDEC();

            ix = 0;
            meterTabDEC.Channel = byChan;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!estraiDataShortTabella(tableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }
            meterTabDEC.OraEstiva = oraEstiva;
            meterTabDEC.ShiftAttivo = shift;
            meterTabDEC.DataS = date;

            meterTabDEC.Tipo = TipoTable.TableDEC;

            ushort wDiag = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
            ix += 2;

            //Riporto la diagnostica nella MeterInfo
            sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)wDiag);

            foreach (TableDecIDSizeTuple spc in valueDefs)
            {
                AssignFieldOfTableDEC(tableData, ref ix, spc, meterTabDEC, sr);
            }

            //LoggerManager.GetInstance().Write("DatiTableDEC result:\n" + LogHelper.DumpObject(meterTabDEC), LoggerLevel.Debug, LoggerType.TextFile);
            sr.StTable.Add(meterTabDEC);
            return true;
        }

        protected virtual bool DatiTableDECF(byte byChan, byte byStruct, byte[] TableData, StrategyResult sr)
        {
            byte ix;
            ushort wDiag;
            ValType[] codValues = new ValType[1]; //lo inizializzo solo perchè lo esige il compilatore
            double? tempVal;


            byte j, qlf;
            uint uiVal;
            byte idest;
            byte valLen;

            MeterTableDECF meterTabDECF = new MeterTableDECF();

            switch (byStruct)
            {
                case (byte)CTRStruct.TableDECF:
                    codValues = new ValType[]
                    {
                        ValType.TotVb,
                        ValType.TotVme,
                        ValType.TotVme_f1,
                        ValType.TotVme_f2,
                        ValType.TotVme_f3,
                        ValType.TotVcor_f1,
                        ValType.TotVcor_f2,
                        ValType.TotVcor_f3
                    };
                    meterTabDECF.Tipo = TipoTable.TableDECF;
                    break;

                case (byte)CTRStruct.TableDECF1:
                    codValues = new ValType[]
                    {
                        ValType.TotVb,
                        ValType.TotVbe,
                        ValType.TotVe_f1,
                        ValType.TotVe_f2,
                        ValType.TotVe_f3,
                        ValType.TotVcor_f1,
                        ValType.TotVcor_f2,
                        ValType.TotVcor_f3
                    };
                    meterTabDECF.Tipo = TipoTable.TableDECF1;
                    break;

                case (byte)CTRStruct.TableDECF2:
                    codValues = new ValType[]
                    {
                        ValType.TotVb,
                        ValType.TotVbe,
                        ValType.QbcMaxPf,
                        ValType.TotVcor_f1,
                        ValType.TotVcor_f2,
                        ValType.TotVcor_f3
                    };
                    meterTabDECF.Tipo = TipoTable.TableDECF2;
                    break;
            }

            meterTabDECF.Valori = new Val_Attr[13];
            meterTabDECF.Valori_pre = new Val_Attr[13];

            ix = 0;
            meterTabDECF.Channel = byChan;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!estraiDataShortTabella(TableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }
            meterTabDECF.OraEstiva = oraEstiva;
            meterTabDECF.ShiftAttivo = shift;
            meterTabDECF.DataS = date;

            wDiag = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;

            //Riporto la diagnostica nella MeterInfo
            sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)wDiag);

            meterTabDECF.NEventi = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;
            meterTabDECF.PT = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;
            meterTabDECF.PTpre = (ushort)UintHelper.ByteArrToUInt(TableData, ix, 2);
            ix += 2;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}", sr.CODUTE, codValues.Length), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (j = 0; j < codValues.Length; j++)
            {
                valLen = codValues[j] == ValType.QbcMaxPf ? (byte)3 : (byte)4;
                idest = (byte)codValues[j];
                qlf = TableData[ix++];
                uiVal = UintHelper.ByteArrToUInt(TableData, ix, valLen);
                ix += valLen;
                //Se l'oggetto è QbcMaxPf io leggo i primi 3 caratteri, ma in realtà ce ne sono 7. Devo incrementare l'indice di 4
                if (codValues[j] == ValType.QbcMaxPf)
                {
                    ix = (byte)(ix + 4);
                }
                meterTabDECF.Valori[idest] = new Val_Attr();
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, valLen);
                meterTabDECF.Valori[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
                meterTabDECF.Valori[idest].Check = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTabDECF.Valori[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori attuali : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        idest,
                        meterTabDECF.Valori[idest].Check,
                        meterTabDECF.Valori[idest].Fascia,
                        meterTabDECF.Valori[idest].Valore
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            //A questo punto non so se il byte "motivo" sia prima o dopo la data.
            //Estraggo la data come se fosse dopo. Se la data non è valida, provo a saltare un byte ed estrarre di nuovo la data.
            //Se anche in questo caso ottengo una data non valida esco.
            //Questa modifica si è resa necessaria perchè dalla documentazione non si capisce se il byte "motivo" debba essere prima o dopo.
            //Dalla documentazione sembrerebbe dopo, ma tutti lo mettono prima. Quindi provo a saltare un byte prima di leggere la data. 
            //Se non va bene torno indietro di un byte e riprovo a leggere la data. Se non va bene nemmeno adesso allora dichiaro che la data 
            //non è leggibile.

            byte index = (byte)(ix + 1);
            if (!estraiDataShortTabella(TableData, ref index, out oraEstiva, out shift, out date))
            {
                LoggerManager.GetInstance().Write("Data non corretta: verifico se il byte di motivazione viene dopo", LoggerLevel.Debug, LoggerTypes.TextFile);
                index = ix;
                if (!estraiDataShortTabella(TableData, ref index, out oraEstiva, out shift, out date))
                {
                    LoggerManager.GetInstance().Write("Errore nella lettura della data", LoggerLevel.Error, LoggerTypes.TextFile);
                    return false;
                }
                LoggerManager.GetInstance().Write("Data corretta: il byte di motivazione viene dopo", LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            meterTabDECF.OraEstiva_pre = oraEstiva;
            meterTabDECF.ShiftAttivo_pre = shift;
            meterTabDECF.DataS_pre = date;

            ix = (byte)(ix + 6);


            DiagnRSTabellaDECF(ref ix);

            for (j = 0; j < codValues.Length; j++)
            {
                valLen = codValues[j] == ValType.QbcMaxPf ? (byte)7 : (byte)4;
                idest = (byte)codValues[j];
                qlf = TableData[ix++];
                uiVal = UintHelper.ByteArrToUInt(TableData, ix, valLen);
                ix += valLen;
                //Se l'oggetto è QbcMaxPf io leggo i primi 3 caratteri, ma in realtà ce ne sono 7. Devo incrementare l'indice di 4
                if (codValues[j] == ValType.QbcMaxPf)
                {
                    ix = (byte)(ix + 4);
                }
                meterTabDECF.Valori_pre[idest] = new Val_Attr();

                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, valLen);
                meterTabDECF.Valori_pre[idest].Valore = tempVal.HasValue ? tempVal.Value : 0;
                meterTabDECF.Valori_pre[idest].Check = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterTabDECF.Valori_pre[idest].Fascia = CTRBaseProtocol.QLFGetFascia(qlf);

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                        sr.CODUTE,
                        idest,
                        meterTabDECF.Valori_pre[idest].Check,
                        meterTabDECF.Valori_pre[idest].Fascia,
                        meterTabDECF.Valori_pre[idest].Valore
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            LoggerManager.GetInstance().Write("result:\n" + LogHelper.DumpObject(meterTabDECF), LoggerLevel.Debug, LoggerTypes.TextFile);
            sr.StTable.Add(meterTabDECF);
            return true;
        }

        protected virtual void DiagnRSTabellaDECF(ref byte index)
        {
            //In realtà questi due bytes non ci sono in V2
            // DiagnRS: Diagnostica Storica Ridotta alla fine del periodo
            //ix += 2;
        }


        public virtual bool estraiDataShortTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date)
        {
            byte anno;
            byte mese;
            byte giorno;
            byte ora;
            byte minuti;

            bool retVal = false;

            date = DateTime.MinValue;
            oraEstiva = false;
            shift = false;

            anno = tableData[index++];
            mese = tableData[index++];
            giorno = tableData[index++];
            ora = tableData[index++];
            minuti = tableData[index++];
            // ora + 30 se ora estiva
            if (ora >= 30)
            {
                ora -= 30;
                oraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (minuti >= 60)
            {
                minuti -= 60;
                shift = true;
            }

            if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, ora, minuti, 0))
            {
                date = new DateTime(anno + 2000, mese, giorno, ora, minuti, 0);
                retVal = true;
            }
            return retVal;
        }


        public virtual bool estraiDataLongTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date)
        {
            byte anno;
            byte mese;
            byte giorno;
            byte giornoSett;
            byte ora;
            byte minuti;
            byte secondi;
            byte gmt;

            bool retVal = false;

            date = DateTime.MinValue;
            oraEstiva = false;
            shift = false;

            anno = tableData[index++];
            mese = tableData[index++];
            giorno = tableData[index++];
            giornoSett = tableData[index++];
            ora = tableData[index++];
            minuti = tableData[index++];
            secondi = tableData[index++];
            gmt = tableData[index++];
            // ora + 30 se ora estiva
            if (ora >= 30)
            {
                ora -= 30;
                oraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (minuti >= 60)
            {
                minuti -= 60;
                shift = true;
            }

            if (CalendarHelper.isAValidDate(anno + 2000, mese, giorno, ora, minuti, secondi))
            {
                date = new DateTime(anno + 2000, mese, giorno, ora, minuti, secondi);
                retVal = true;
            }
            return retVal;
        }


        public virtual bool DatiArrayEventiGet(byte[] byEvtsInfo, byte countA, StrategyResult sr)
        {
            for (ushort i = 0; i < countA; ++i)
            {
                CTRQ_ArrayEventAnswElement packEvent = new CTRQ_ArrayEventAnswElement();
                byte dimElem = (byte)packEvent.sizeOf();
                byte[] eventData = new byte[dimElem];
                Array.Copy(byEvtsInfo, i * dimElem, eventData, 0, dimElem);

                packEvent.byteArrayToStruct(eventData);

                if (packEvent.byCodice != 0xFF)
                {
                    MeterEvent meterEv = new MeterEvent();
                    meterEv.Descrizione = "?";
                    // ora + 30 se ora estiva
                    if (packEvent.byDataEvH >= 30)
                    {
                        packEvent.byDataEvH -= 30;
                    }
                    // minuto + 60 se shift orario in corso
                    if (packEvent.byDataEvm >= 60)
                    {
                        packEvent.byDataEvm -= 60;
                    }

                    if (CalendarHelper.isAValidDate(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                     packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0))
                    {
                        meterEv.DataEvento = new DateTime(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                     packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0);
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                    }

                    meterEv.ProgressivoEvento = UintHelper.SwapUshort(packEvent.wProgressivo);
                    byte type = packEvent.byType;
                    switch (type & 0x03)
                    {
                        case 0:
                            meterEv.InizioFine = EventStartEnd.NonDefinito;
                            break;

                        case 1:
                            meterEv.InizioFine = EventStartEnd.Inizio;
                            break;

                        case 2:
                            meterEv.InizioFine = EventStartEnd.Fine;
                            break;

                        default:
                            LoggerManager.GetInstance().Write(string.Format("EstraiDatiArrayEv(): evento (0), InizioFine = 3 non valido", meterEv.ProgressivoEvento), LoggerLevel.Warning, LoggerTypes.TextFile);
                            continue;
                    }
                    meterEv.IdLinea = (byte)((type & 0xFC) >> 2);


                    uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
                    uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
                    meterEv.HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.Descrizione = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.InfoAggiuntive1 = dwVal1.ToString("X8", CultureInfo.InvariantCulture);
                    meterEv.InfoAggiuntive2 = dwVal3.ToString("X8", CultureInfo.InvariantCulture);
                    meterEv.SourceQueue = (int)LogSource.Standard; // Gabriele: nel CTR suppongo che sia sempre la coda 0

                    LoggerManager.GetInstance().Write("DatiArrayEventiGet MeterEvent dump:\r\n" + LogHelper.DumpObject(meterEv), LoggerLevel.Debug, LoggerTypes.TextFile);
                    sr.Eventi.Add(meterEv);
                }
            }
            return true;
        }

        protected virtual bool DatiArrayVoluntaryEventGet(byte[] byEvtsInfo, StrategyResult sr)
        {
            ushort i;

            // si ipotizza che i 17 byte che descrivono un evento siano i campi:
            // anno, mese, giorno, ora, minuto, progressivo, type, codice, Add_field1, Add_field3
            for (i = 0; i < 6; i++)
            {
                CTRQ_ArrayEventAnswElement packEvent = new CTRQ_ArrayEventAnswElement();
                byte dimElem = (byte)packEvent.sizeOf();
                byte[] eventData = new byte[dimElem];
                Array.Copy(byEvtsInfo, i * dimElem, eventData, 0, dimElem);

                packEvent.byteArrayToStruct(eventData);

                if (packEvent.byCodice != 0xFF)
                {
                    MeterEvent meterEv = new MeterEvent();
                    meterEv.Descrizione = "?";
                    // ora + 30 se ora estiva
                    if (packEvent.byDataEvH >= 30)
                    {
                        packEvent.byDataEvH -= 30;
                    }
                    // minuto + 60 se shift orario in corso
                    if (packEvent.byDataEvm >= 60)
                    {
                        packEvent.byDataEvm -= 60;
                    }

                    if (packEvent.byDataEvM == 0)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Mese dell'evento è 0; data invalida, evento skippato", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        continue;
                    }
                    if (packEvent.byDataEvG == 0)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Giorno dell'evento è 0; data invalida, evento skippato", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        continue;
                    }



                    if (CalendarHelper.isAValidDate(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                     packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0))
                    {
                        meterEv.DataEvento = new DateTime(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                                     packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0);
                    }
                    else
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                    }

                    meterEv.ProgressivoEvento = UintHelper.SwapUshort(packEvent.wProgressivo);
                    byte type = packEvent.byType;
                    switch (type & 0x03)
                    {
                        case 0:
                            meterEv.InizioFine = EventStartEnd.NonDefinito;
                            break;

                        case 1:
                            meterEv.InizioFine = EventStartEnd.Inizio;
                            break;

                        case 2:
                            meterEv.InizioFine = EventStartEnd.Fine;
                            break;

                        default:
                            LoggerManager.GetInstance().Write(string.Format("PDR{0}: EstraiDatiArrayEv(): evento {1}, InizioFine = 3 non valido", sr.CODUTE, meterEv.ProgressivoEvento), LoggerLevel.Warning, LoggerTypes.TextFile);
                            continue;
                    }
                    meterEv.IdLinea = (byte)((type & 0xFC) >> 2);

                    uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
                    uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
                    meterEv.HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.Descrizione = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture);
                    meterEv.InfoAggiuntive1 = dwVal1.ToString("X4", CultureInfo.InvariantCulture);
                    meterEv.InfoAggiuntive2 = dwVal3.ToString("X4", CultureInfo.InvariantCulture);
                    meterEv.SourceQueue = (int)LogSource.Standard; // Gabriele: nel CTR suppongo che sia sempre la coda 0

                    LoggerManager.GetInstance().Write(string.Format("dump:\r\n{0}", LogHelper.DumpObject(meterEv)), LoggerLevel.Debug, LoggerTypes.TextFile);
                    sr.Eventi.Add(meterEv);
                }
            }
            return true;
        }

        public bool DatiRegisterGet(byte byChan, byte byNumObj, byte byTypeAtt, byte[] byObjsInfo, StrategyResult sr)
        {
            byte i, ix;
            ushort wObjId = 0;
            byte qlf;

            if ((byTypeAtt & 0x01) != 1)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} TypeAtt {1} non valido", sr.CODUTE, byTypeAtt), LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di oggetti {1}", sr.CODUTE, byNumObj), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (i = 0, ix = 0; i < byNumObj; i++)
            {
                wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione valore dell'oggetto {1}", sr.CODUTE, DescrizioneCTR(wObjId)), LoggerLevel.Debug, LoggerTypes.TextFile);
                ix += 2;

                CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
                if (objProps == null)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto 0x{1:x2} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                    // impossibile leggere il numero di byte per il valore dell'oggetto e quindi
                    // impossibile allinearsi all'oggetto successivo
                    return false;
                }
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} proprietà dell'oggetto: Codice={1}, Tipo={2}, Valore={3}", sr.CODUTE, objProps.destNameCode, objProps.valType, objProps.valLength), LoggerLevel.Debug, LoggerTypes.TextFile);

                qlf = byObjsInfo[ix++];
                if (qlf == 0xFF)    //Oggetto non implementato
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Qualificatore = FF, lettura skippata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                else
                {
                    CTRObj objectId = (CTRObj)wObjId;
                    DatiGetFromBuffer(objectId, byChan, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                }
            }
            return true;
        }

        protected virtual void DatiGetFromBuffer(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            switch (objectId)
            {
                case CTRObj.AllPa:
                    DatiMeterInfoGetAll_PA(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.BatterieAutonomiaResidua:
                    DatiMeterInfoGetBatterieAutonomiaResidua(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.BatterieOreUtilizzo:
                    DatiMeterInfoGetBatterieOreUtilizzo(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.IdentifSW:
                    DatiMeterInfoGetIdentifSW(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.Indirizzo:
                    DatiConfigurazioneGetIndirizzo(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.StatoDispositivo:
                    DatiConfigurazioneGetStatoDispositivo(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.StatoSigilli:
                    DatiConfigurazioneGetStatoSigilli(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.WakeUp:
                    DatiConfigurazioneGetWakeUp(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.RifTelServer1:
                case CTRObj.RifTelServer2:
                case CTRObj.RifTelServer3:
                case CTRObj.RifTelServer4:
                    DatiConfigurazioneGetServerReference(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.RifTelSAC1:
                case CTRObj.RifTelSAC2:
                case CTRObj.RifTelSAC3:
                case CTRObj.RifTelSAC4:
                    DatiConfigurazioneGetSacReference(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.GSM1:
                    DatiGetGSM1(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.CfgSpontanee0:
                case CTRObj.CfgSpontanee1:
                case CTRObj.CfgSpontanee2:
                    DatiConfigurazioneGetVoluntary(objectId, byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.ConfDo1:
                case CTRObj.ConfDo2:
                case CTRObj.ConfDo3:
                case CTRObj.ConfDo4:
                case CTRObj.ConfDo5:
                case CTRObj.ConfDo6:
                case CTRObj.ConfDo7:
                case CTRObj.ConfDo8:
                    DatiDigitalOuput(objectId, byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.EMSize:
                    DatiEMSize(objectId, byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.CCCode:
                    MeterInfo meterInfo = sr.MeterInfo != null ? sr.MeterInfo : new MeterInfo();
                    asciiOnly(ref byObjsInfo, ix, 12);
                    meterInfo.CCODE = Encoding.ASCII.GetString(byObjsInfo, ix, 12).Trim();
                    ix += 12;
                    break;

                case CTRObj.ImpVm:
                case CTRObj.ImpVbs:
                case CTRObj.Pb:
                case CTRObj.Ppcs:
                case CTRObj.Pro:
                case CTRObj.Pris:
                case CTRObj.Ppre:
                case CTRObj.Tb:
                case CTRObj.Tpcs:
                case CTRObj.Tcb:
                case CTRObj.Tro:
                case CTRObj.Tris:
                case CTRObj.Tpre:
                    DatiConfParametersGet(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.TrefAll:
                    DatiTempRefAllGet(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.PrefAll:
                    DatiPressRefAllGet(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.ZI:
                case CTRObj.RELDENSITY:
                case CTRObj.AIRDENSITY:
                case CTRObj.GASDENSITY:
                case CTRObj.H2C:
                case CTRObj.COC:
                case CTRObj.CH4C:
                case CTRObj.N2C:
                case CTRObj.CO2C:
                case CTRObj.ZbI:
                //case CTRObj.PCS_i:
                case CTRObj.PCSIV2:
                case CTRObj.PCSIV8:
                    DatiConfigurazioneGetGasComp_I(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.ClockLongFormat:
                    DatiClockValueGet(byTypeAtt, byObjsInfo, ref ix, sr);//  ExtractClockValue(out myData, buffer, offset + 1);
                    break;

                case CTRObj.OFG:
                    DatiOFGGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.DayLightSaving:
                    DatiOraLegaleValueGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.StatoValvola:
                    StatoValvolaGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.CAP:
                    asciiOnly(ref byObjsInfo, ix, 10);
                    ((TerminaleExtraInfo)sr.InternalInfo).Classe = Encoding.ASCII.GetString(byObjsInfo, ix, 10).Trim();
                    ix = (byte)(ix + 10);
                    break;

                case CTRObj.VFM:
                    if (sr.InternalInfo == null)
                        sr.InternalInfo = new ExtraInfo();
                    if (sr.InternalInfo.internalSoftware == null)
                        sr.InternalInfo.internalSoftware = new InternalSoftware();
                    asciiOnly(ref byObjsInfo, ix, 10);
                    sr.InternalInfo.internalSoftware.VFM = Encoding.ASCII.GetString(byObjsInfo, ix, 10).Trim();
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} {1} = {2}", sr.CODUTE, objectId, sr.InternalInfo.internalSoftware.VFM), LoggerLevel.Information, LoggerTypes.TextFile);
                    ix = (byte)(ix + 10);
                    break;

                case CTRObj.VFA:
                    if (sr.InternalInfo == null)
                        sr.InternalInfo = new ExtraInfo();
                    if (sr.InternalInfo.internalSoftware == null)
                        sr.InternalInfo.internalSoftware = new InternalSoftware();
                    asciiOnly(ref byObjsInfo, ix, 10);
                    sr.InternalInfo.internalSoftware.VFA = Encoding.ASCII.GetString(byObjsInfo, ix, 10).Trim();
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} {1} = {2}", sr.CODUTE, objectId, sr.InternalInfo.internalSoftware.VFA), LoggerLevel.Information, LoggerTypes.TextFile);
                    ix = (byte)(ix + 10);
                    break;

                case CTRObj.TotVbPf:
                case CTRObj.TotVmePf:
                case CTRObj.TotVb:
                case CTRObj.TotVbe:
                case CTRObj.TotVm:
                case CTRObj.TotVme:
                    DatiConfigurazioneGetTotPf(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.InboundDataCommunicationParameters:
                    InbaoundDataCPGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.DiagCorrente:
                    DiagCorrenteGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.NSA:
                    NSAGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.ShiftClock:
                    ShiftClockGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.GRPSDCE1:
                case CTRObj.GRPSDCE2:
                    GPRSDceGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.AnCont:
                    An_CONTGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.AnCorr:
                    An_CORRGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.PinDCE1:
                case CTRObj.PinDCE2:
                case CTRObj.PinDCE3:
                case CTRObj.PinDCE4:
                    PINGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.NEM:
                    NEMGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CTRObj.StatoComunicazione:
                    statoComunicazioneGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.PGV:
                    parametriValvolaPGV(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                default:
                    MeterReading meterRd = ExtractBinaryReading(CTRObjsInfo.GetObjProps(objectId), qlf, byTypeAtt, byObjsInfo, ref ix);
                    meterRd.Channel = byChannel;
                    sr.Letture.Add(meterRd);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} MeterReading dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(meterRd)), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

            }
        }

        private void parametriValvolaPGV(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                sr.ParametriGestioneValvola.Tipo = (byObjsInfo[ix++] << 8) | byObjsInfo[ix++];
                sr.ParametriGestioneValvola.GiorniNc = byObjsInfo[ix++];
                sr.ParametriGestioneValvola.TentFr = byObjsInfo[ix++];
                sr.ParametriGestioneValvola.PercBatt = (short)byObjsInfo[ix++];
                sr.ParametriGestioneValvola.TpsBatt = (short)byObjsInfo[ix++];
                ix += 8;
                sr.ParametriGestioneValvola.T = (short)((byObjsInfo[ix++] << 8) | byObjsInfo[ix++]);
                sr.ParametriGestioneValvola.Ql = (short)((byObjsInfo[ix++] << 8) | byObjsInfo[ix++]);
                sr.ParametriGestioneValvola.Tent = byObjsInfo[ix++];
                sr.ParametriGestioneValvola.Tent_pssw = byObjsInfo[ix++];
            }
        }

        private void statoComunicazioneGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                int index = ix;
                sr.EsitoTestComunicazione = new CallResult();

                DateTime inizio;
                try
                {
                    inizio = new DateTime(byObjsInfo[index] + 2000, byObjsInfo[index + 1] - 1, byObjsInfo[index + 2], byObjsInfo[index + 3], byObjsInfo[index + 4], byObjsInfo[index + 5]);
                }
                catch
                {
                    inizio = DateTime.Now;
                }
                sr.EsitoTestComunicazione.InizioUltimaSessione = inizio;

                DateTime fine;
                try
                {
                    fine = new DateTime(byObjsInfo[index + 6] + 2000, byObjsInfo[index + 7] - 1, byObjsInfo[index + 8], byObjsInfo[index + 9], byObjsInfo[index + 10], byObjsInfo[index + 11]);
                }
                catch
                {
                    fine = DateTime.Now;
                }
                sr.EsitoTestComunicazione.FineUltimaSessione = fine;

                sr.EsitoTestComunicazione.InCorso = byObjsInfo[index + 12];
                sr.EsitoTestComunicazione.Esito = byObjsInfo[index + 13];
            }
        }


        private bool An_CONTGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            byte[] byObsInfoCal = byObjsInfo;
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                //note2: ricaviamoci solo la matricola
                try
                {
                    ix += 4; // come da note2: il tipo non lo consideriamo
                    // Gestiamo il calibro.
                    uint nValLen = 3;  //tanto e' sempre 3
                    uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                    double? dVal = CTRBaseProtocol.QLFConvertVal(0, nVal, nValLen);
                    ((TerminaleExtraInfo)sr.InternalInfo).Calibro = dVal.ToString();
                    ix += 3;
                    asciiOnly(ref byObjsInfo, ix, 16);
                    ((TerminaleExtraInfo)sr.InternalInfo).MatricolaCont = Encoding.ASCII.GetString(byObjsInfo, ix, 16).Trim();
                    ix += 13;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto An_CONT", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).MatricolaCont = null;
                    return false;
                }
            }
            return true;
        }

        private bool DatiEMSize(CTRObj DOObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            sr.EventBufferInfo.Type = (int)byObjsInfo[ix];
            ix++;
            sr.EventBufferInfo.Size = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
            ix += 2;
            return true;
        }

        protected MeterReading ExtractBinaryReading(CTRObjProps objProps, byte qlf, byte byTypeAtt, byte[] buffer, ref byte offset)
        {
            MeterReading meterRd = new MeterReading();
            meterRd.Channel = 1;
            meterRd.Valore = null;
            meterRd.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterRd.Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
            meterRd.Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
            if ((byTypeAtt & 0x02) != 0)
            {
                uint nVal = UintHelper.ByteArrToUInt(buffer, offset, nValLen);
                offset += (byte)nValLen;
                meterRd.Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                switch (objProps.valType)
                {
                    case CTRObjType.SingleVal:
                        break;

                    case CTRObjType.SingleValHM:
                        if ((qlf & 0x18) == 0)
                        {
                            //meterRd.Ora = buffer[offset++];
                            //meterRd.Minuti = buffer[offset++];
                            meterRd.Timestamp = new DateTime(1, 1, 1, buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        else
                            offset += 2;
                        break;

                    case CTRObjType.SingleValDHM:
                        if ((qlf & 0x18) == 0)
                        {
                            //meterRd.Giorno = buffer[offset++];
                            //meterRd.Ora = buffer[offset++];
                            //meterRd.Minuti = buffer[offset++];
                            meterRd.Timestamp = new DateTime(1, 1, buffer[offset++], buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        else
                            offset += 3;
                        break;

                    case CTRObjType.SingleValMDHM:
                        if ((qlf & 0x18) == 0)
                        {
                            //meterRd.Mese = buffer[offset++];
                            //meterRd.Giorno = buffer[offset++];
                            //meterRd.Ora = buffer[offset++];
                            //meterRd.Minuti = buffer[offset++];
                            meterRd.Timestamp = new DateTime(1, buffer[offset++], buffer[offset++], buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        else
                            offset += 4;
                        break;

                    case CTRObjType.SingleValMDMD:
                        offset += 4;
                        break;

                    case CTRObjType.TimeMdsWithoutQlf:
                        offset += 5;
                        break;

                    case CTRObjType.ByteCoupleWithQlf:
                        offset++;
                        offset++;
                        break;
                }
            }
            if ((byTypeAtt & 0x04) != 0)
            {
                offset++;
            }
            if ((byTypeAtt & 0x08) != 0)
            {
                uint nValDef = UintHelper.ByteArrToUInt(buffer, offset, nValLen);
                offset += (byte)nValLen;        //!! Non è assolutamente vero! Ad es. per SingleVal_MDMD è nValLen + 4 !!!                
            }
            return meterRd;
        }

        //Estrazione CTRObj.ClockLongFormat 8.0.0
        //protected int ExtractClockValue(out ClockValue clockValue, byte[] clockRawValue, int offset)
        protected bool DatiClockValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            uint nValLen = (uint)CTRObjsInfo.GetObjProps(CTRObj.ClockLongFormat).valLength;

            //verifica dati sufficienti nel buffer per riempire i campi attesi .... skippo questo controllo perchè non viene fatto mai :-(
            //if (CTRObjsInfo.GetObjProps(CTRObj.ClockLongFormat).valLength > byObjsInfo.Length - ix)
            //{
            //    LoggerManager.GetInstance().Write(string.Format("PDR:{0}: valore raw del clock troppo corto", sr.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
            //    sr.InternalInfo.clockValue = null;
            //    return false;
            //}

            if ((byTypeAtt & 0x02) != 0)
            {
                //if (sr.InternalInfo == null) <-- Già inizializzata nel costruttore della StrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                try
                {
                    sr.InternalInfo.clockValue = new ClockValue();
                    sr.InternalInfo.clockValue.When = new DateTime(2000 + byObjsInfo[ix + 0],
                                                    byObjsInfo[ix + 1],
                                                    byObjsInfo[ix + 2],
                                                    byObjsInfo[ix + 4],
                                                    byObjsInfo[ix + 5],
                                                    byObjsInfo[ix + 6],
                                                    DateTimeKind.Local);
                    sr.InternalInfo.clockValue.Gmt = (sbyte)byObjsInfo[ix + 7];
                    sr.InternalInfo.clockValue.IsLegal = (byObjsInfo[ix + 8] != 0);
                    ix += (byte)nValLen;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica della data", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    sr.InternalInfo.clockValue = null;
                    return false;
                }
            }
            if ((byTypeAtt & 0x04) != 0)
                ix++;
            if ((byTypeAtt & 0x08) != 0)
                ix += (byte)nValLen;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} clockValue = {1}", sr.CODUTE, sr.InternalInfo.clockValue.When.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);

            return true;
        }

        protected bool DatiOFGGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //if (sr.ConfigurazioneCorrente == null) <-- Già inizializzata nel costruttore della StrategyResult
                //    sr.ConfigurazioneCorrente = new MeterConfiguration();
                try
                {
                    sr.ConfigurazioneCorrente.OraInizioGiornoGas = byObjsInfo[ix++];
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del OFG (Ora del giorno GAS)", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    sr.ConfigurazioneCorrente.OraInizioGiornoGas = null;
                    return false;
                }
            }
            //if ((byTypeAtt & 0x04) != 0)        //access
            //    ix++;
            //if ((byTypeAtt & 0x08) != 0)        //def
            //    ix++;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} OFG = {1}", sr.CODUTE, sr.ConfigurazioneCorrente.OraInizioGiornoGas), LoggerLevel.Debug, LoggerTypes.TextFile);

            return true;
        }

        protected bool InbaoundDataCPGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData = new InboundData();

                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Month = byObjsInfo[ix++];
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Delay = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Method = byObjsInfo[ix++];
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Retry = byObjsInfo[ix++];
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del InboundData", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData = null;
                    return false;
                }
            }
            return true;
        }

        protected bool NSAGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).NSA = Encoding.ASCII.GetString(byObjsInfo, ix, 16).Trim();
                    ix += 16;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del NSA (Serial number Apparato)", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).NSA = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool DiagCorrenteGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: Attenzione usata per implementare la diagcorrente sul palmare
                ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente = new List<MeterDiag>();
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ProcessDiag(((TerminaleExtraInfo)sr.InternalInfo).DiagCorrente.Value, ((TerminaleExtraInfo)sr.InternalInfo).listDiagCorrente);
                    ix += 2;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica della Diagnostica Corrente(formato ridotto)", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    sr = null;//Impossibile convertire il valore Null in 'ushort' perché è un tipo di valore non nullable
                    return false;
                }
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} DiagCorrente (formato ridotto) = {1}", sr.CODUTE, sr.InternalInfo.DiagnosticaRidotta), LoggerLevel.Debug, LoggerTypes.TextFile);

            return true;
        }

        protected bool ShiftClockGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).shiftClock = (short)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del ShiftClock", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).shiftClock = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool GPRSDceGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                ((TerminaleExtraInfo)sr.InternalInfo).gprsDce = new GprsDce();

                try
                {
                    byte search = 0;
                    byte begin = ix;
                    int indexEndAPN = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.Apn = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndAPN - ix).Trim();
                    ix = (byte)(indexEndAPN + 1);

                    int indexEndUser = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.User = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndUser - ix).Trim();
                    ix = (byte)(indexEndUser + 1);

                    int indexEndPass = Array.IndexOf(byObjsInfo, search, ix);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce.Password = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndPass - ix).Trim();
                    //ix = (byte)(indexEndPass + 1);
                    ix = (byte)(begin + 111);
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto GPRSDCE", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).gprsDce = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool An_CORRGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                //note2: ricaviamoci solo la matricola
                try
                {
                    ix += 4; // come da note2: il tipo non lo consideriamo
                    asciiOnly(ref byObjsInfo, ix, 16);
                    ((TerminaleExtraInfo)sr.InternalInfo).MatricolaCorr = Encoding.ASCII.GetString(byObjsInfo, ix, 16).Trim();
                    ix += 16;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto An_CORR", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).MatricolaCorr = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool PINGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).PIN = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                    ix += 4;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto An_CORR", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).Matricola = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool NEMGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).NEM = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                }
                catch
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella decodifica del oggetto NEM", sr.CODUTE), LoggerLevel.Error, LoggerTypes.TextFile);
                    ((TerminaleExtraInfo)sr.InternalInfo).Matricola = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool DatiOraLegaleValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: ix = {1}", sr.CODUTE, ix), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool result = false;

            if ((byTypeAtt & 0x02) != 0)    //val
            {
                //Verifica presenze strutture di ricezione
                //if (sr.InternalInfo == null)  <-- Già inizializzata nel costruttore della StrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                //Estrazone array di bytes da trama ricevuta e
                //Decodifica dati da array ad apposita struttura
                sr.InternalInfo.gestioneAutomaticaOraLegale = (byObjsInfo[ix++] == 1);
                //start
                byte start_mese = byObjsInfo[ix++];
                byte start_giorno = byObjsInfo[ix++];
                //stop
                byte stop_mese = byObjsInfo[ix++];
                byte stop_giorno = byObjsInfo[ix++];

                result = true;

                //LOG
                string start_date;
                if (start_mese == 0 && start_giorno == 0)
                    start_date = "ultima domenica di marzo";
                else
                    start_date = string.Format("{0}/{1}", start_giorno, start_mese);
                string stop_date;
                if (stop_mese == 0 && stop_giorno == 0)
                    stop_date = "ultima domenica di ottobre";
                else
                    stop_date = string.Format("{0}/{1}", stop_giorno, stop_mese);

                if (sr.InternalInfo.gestioneAutomaticaOraLegale)
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto OL(8.2.0):  gestione automatica ora legale attiva, dal {1} al {2}",
                                                                 sr.CODUTE,
                                                                 start_date,
                                                                 stop_date), LoggerLevel.Debug, LoggerTypes.TextFile);
                else
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto OL(8.2.0):  gestione automatica ora legale NON attiva", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            }

            if ((byTypeAtt & 0x04) != 0)    //access
            {
                ix++;
            }

            if ((byTypeAtt & 0x08) != 0)    //def
            {
                ix += 5;
            }
            return result;

        }

        protected virtual bool StatoValvolaGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: ix = {1}", sr.CODUTE, ix), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool result = false;

            if ((byTypeAtt & 0x02) != 0)    //val
            {

                if (sr.ConfigurazioneCorrente == null)
                    sr.ConfigurazioneCorrente = new MeterConfiguration();
                if (sr.ConfigurazioneCorrente.ValveStatus == null)
                    sr.ConfigurazioneCorrente.ValveStatus = new ValveStatusGroup();

                byte valveStatus = byObjsInfo[ix++];
                sr.ConfigurazioneCorrente.ValveStatus.ValveStatusValue = valveStatus;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Valve Status = {1}", sr.CODUTE, valveStatus), LoggerLevel.Debug, LoggerTypes.TextFile);
                switch (valveStatus)
                {
                    case 0:
                        //Valvola aperta: utenza connessa
                        sr.ConfigurazioneCorrente.ValveStatus.valveStatus = ValveStatus.Connected;
                        sr.ConfigurazioneCorrente.ValveStatus.controlState = ControlState.Connected;
                        break;

                    case 10:
                        //Valvola chiusa: utenza disconnessa
                        sr.ConfigurazioneCorrente.ValveStatus.valveStatus = ValveStatus.Disconnected;
                        sr.ConfigurazioneCorrente.ValveStatus.controlState = ControlState.Disconnected;
                        break;

                    case 40:
                        //Valvola chiusa ed abilitata alla riapertura: utenza disconnessa
                        sr.ConfigurazioneCorrente.ValveStatus.valveStatus = ValveStatus.Disconnected;
                        sr.ConfigurazioneCorrente.ValveStatus.controlState = ControlState.ReadyForReconnection;
                        break;

                    case 80:
                        //Valvola di intercettazione chiusa e abilitata all’apertura mediante password
                        sr.ConfigurazioneCorrente.ValveStatus.valveStatus = ValveStatus.Disconnected;
                        sr.ConfigurazioneCorrente.ValveStatus.controlState = ControlState.ReadyForReconnection;
                        break;

                    case 90:
                    case 91:
                    case 92:
                    case 93:
                    case 94:
                    case 95:
                        //Valvola di intercettazione chiusa, e si specifica la ragione della chiusura
                        sr.ConfigurazioneCorrente.ValveStatus.valveStatus = ValveStatus.Disconnected;
                        sr.ConfigurazioneCorrente.ValveStatus.controlState = ControlState.Disconnected;
                        sr.ConfigurazioneCorrente.ValveStatus.closureReason = (ClosureReason)valveStatus;
                        break;

                    default:
                        //Qui devo gestire i valori lasciati per le customizzazioni dei costruttori
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Custom or reserved valve status value: {1}", sr.CODUTE, valveStatus), LoggerLevel.Information, LoggerTypes.TextFile);
                        break;

                }
            }
            return result;
        }

        protected virtual bool DatiMeterInfoGetAll_PA(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.AllPa);
            uint nValLen = (uint)objProps.valLength;
            MeterInfo meterInfo = sr.MeterInfo != null ? sr.MeterInfo : new MeterInfo();
            if ((byTypeAtt & 0x02) != 0)
            {
                asciiOnly(ref byObjsInfo, ix, 12 + 5 + 4 + 6 + 3 + 4);
                meterInfo.CCODE = Encoding.ASCII.GetString(byObjsInfo, ix, 12).Trim();
                ix += 12;
                meterInfo.CIA = Encoding.ASCII.GetString(byObjsInfo, ix, 5);
                meterInfo.ByteCIA = new byte[5];
                Array.Copy(byObjsInfo, ix, meterInfo.ByteCIA, 0, 5);
                ix += 5;
                //meterInfo.CCA = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                ix += 4;
                meterInfo.VF = Encoding.ASCII.GetString(byObjsInfo, ix, 6).Trim();
                ix += 6;
                meterInfo.CAP = Encoding.ASCII.GetString(byObjsInfo, ix, 3).Trim();
                ix += 3;
                //meterInfo.VS_PRO = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
                ix += 4;
                //meterInfo.SYNCT = byObjsInfo[ix++];
                ix++;
            }
            if ((byTypeAtt & 0x04) != 0)
                ix++;
            if ((byTypeAtt & 0x08) != 0)
                ix += (byte)nValLen;
            sr.MeterInfo = meterInfo;
            this.meterInfo = meterInfo;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(meterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected void asciiOnly(ref byte[] array, int startIndex, int len)
        {
            if ((array == null) || (array.Length == 0))
                return;

            if ((array.Length <= startIndex) || (array.Length <= startIndex + len))
                return;

            for (int i = startIndex; i < startIndex + len; i++)
            {
                if ((array[i] < 32) || (array[i] > 126))
                    array[i] = 32;
            }
        }



        protected virtual bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //Meglio non usare le funzioni generiche perchè i valori cambiano da versione a versione
            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieAutonomiaResidua);
            //uint nValLen = (uint)objProps.valLength;
            uint nValLen = 3;
            uint nVal;

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge3 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge3: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge4 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge4: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.MeterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected virtual bool DatiMeterInfoGetBatterieOreUtilizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Metodo base", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected virtual bool DatiMeterInfoGetIdentifSW(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: ix = {1}", sr.CODUTE, ix), LoggerLevel.Debug, LoggerTypes.TextFile);
            bool result = false;

            if ((byTypeAtt & 0x02) != 0)    //val
            {
                //Verifica presenze strutture di ricezione
                if (sr.InternalInfo.internalSoftware == null)
                    sr.InternalInfo.internalSoftware = new InternalSoftware();
                //Estrazone array di bytes da trama ricevuta e
                //Decodifica dati da array ad apposita struttura
                sr.InternalInfo.internalSoftware.RunningID = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4);
                ix += 4;
                sr.InternalInfo.internalSoftware.ReadyID = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4);
                ix += 4;
                //Non esiste una funzione CTR per estrarre la data?
                try
                {
                    int anno, mese, giorno;
                    anno = byObjsInfo[ix++] + 2000;
                    mese = byObjsInfo[ix++];
                    giorno = byObjsInfo[ix++];
                    sr.InternalInfo.internalSoftware.ActivationDate = new DateTime(anno, mese, giorno);
                }
                catch (Exception)
                {
                    sr.InternalInfo.internalSoftware.ActivationDate = DateTime.MinValue;
                }
                result = true;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto ID_SFTW(9.2.5): ID_sftw_c {1} (0x{1:X8}), ID_sftw_f {2} (0x{2:X8}), data attivazione {3:d}",
                                                                 sr.CODUTE,
                                                                 sr.InternalInfo.internalSoftware.RunningID,
                                                                 sr.InternalInfo.internalSoftware.ReadyID,
                                                                 sr.InternalInfo.internalSoftware.ActivationDate), LoggerLevel.Information, LoggerTypes.TextFile);
            }

            if ((byTypeAtt & 0x04) != 0)    //access
            {
                ix++;
            }

            if ((byTypeAtt & 0x08) != 0)    //def
            {
                ix += 11;
            }
            return result;
            /*
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: ix = {1}", sr.CODUTE, ix), LoggerLevel.Debug, LoggerType.TextFile);
            string strIdSftwC = string.Empty;

            //Per log in formato esadecimale
            byte[] tmpByteArray = new byte[4];
            Array.Copy(byObjsInfo, ix, tmpByteArray, 0, 4);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto 9.2.5: ID_sftw_c (in esadecimale) = {1}", sr.CODUTE, LogHelper.HexFormat(tmpByteArray)), LoggerLevel.Debug, LoggerType.TextFile);


            //Per log in formato stringa
            for (int i = 0; i < 4; i++)
            {
                strIdSftwC = strIdSftwC + byObjsInfo[ix++].ToString();
                if (i < 3)
                {
                    strIdSftwC = strIdSftwC + ".";
                }
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto 9.2.5: ID_sftw_c (identify) = {1}", sr.CODUTE, strIdSftwC), LoggerLevel.Debug, LoggerType.TextFile);


            //Per log in formato esadecimale
            Array.Copy(byObjsInfo, ix, tmpByteArray, 0, 4);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto 9.2.5: ID_sftw_f (in esadecimale) = {1}", sr.CODUTE, LogHelper.HexFormat(tmpByteArray)), LoggerLevel.Debug, LoggerType.TextFile);


            //Per log in formato stringa            
            string strIdSftwF = string.Empty;
            for (int i = 0; i < 4; i++)
            {
                strIdSftwF = strIdSftwF + byObjsInfo[ix++].ToString();
                if (i < 3)
                {
                    strIdSftwF = strIdSftwF + ".";
                }
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto 9.2.5: ID_sftw_f = {1}", sr.CODUTE, strIdSftwF), LoggerLevel.Debug, LoggerType.TextFile);


            //Per log in formato stringa
            string date = string.Empty;
            int anno = byObjsInfo[ix++] + 2000;
            byte mese = byObjsInfo[ix++];
            byte giorno = byObjsInfo[ix++];

            date = giorno.ToString() + "-" + mese.ToString() + "-" + anno.ToString();

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Oggetto 9.2.5: data di attivazione = {1}", sr.CODUTE, date), LoggerLevel.Debug, LoggerType.TextFile);

            return true;
             */
        }

        private bool DatiConfigurazioneGetIndirizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.Indirizzo);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.ConfigurazioneCorrente.Indirizzo = (ushort?)CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Indirizzo: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.ConfigurazioneCorrente)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        private bool DatiConfigurazioneGetStatoDispositivo(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.StatoDispositivo);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.ConfigurazioneCorrente.StatoDispositivo = (byte)nVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} StatoDispositivo: nVal={1} nValLen={2}", sr.CODUTE, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.ConfigurazioneCorrente)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        private bool DatiConfigurazioneGetStatoSigilli(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.StatoSigilli);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            ((CTRConf)sr.ConfigurazioneCorrente).StatoSigilli = (ushort)nVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} StatoSigilli: nVal={1} nValLen={2}", sr.CODUTE, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.ConfigurazioneCorrente)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        protected virtual bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.WakeUpConfiguration == null)
                sr.ConfigurazioneCorrente.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.ConfigurazioneCorrente.WakeUpConfiguration;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.WakeUp);
            //uint nValLen = (uint)objProps.valLength;

            strategyWindow.DON = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            strategyWindow.DOFF = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            byte[] bytesPeriod = new byte[4];
            Array.Copy(byObjsInfo, ix, bytesPeriod, 0, bytesPeriod.Length);
            StringBuilder sbPeriod = new StringBuilder();

            for (byte i = 0; i < 32; i++)
            {
                int x = (i % 8);
                bool b = (bytesPeriod[i / 8] & (1 << x)) != 0;
                sbPeriod.Append(b ? "1" : "0");
            }

            strategyWindow.ODAY = sbPeriod.ToString();
            ix += 13;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(strategyWindow)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        //protected virtual bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        //{
        //    if ((byTypeAtt & 0x02) == 0)
        //        return false;

        //    if (sr.ConfigurazioneCorrente.SacReferences == null)
        //        sr.ConfigurazioneCorrente.SacReferences = new SACReferenceGroup();

        //    SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

        //    switch (byObjsInfo[ix])
        //    {
        //        case 0: //empty object
        //            ix += 15;
        //            return true;

        //        case 4:
        //            sacReference.Tipo = Tipo.Gprs;
        //            ix++;
        //            byte[] bytesIpAddress = new byte[4];
        //            Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
        //            sacReference.IP = new IPAddress(bytesIpAddress).ToString();
        //            ix += 4;
        //            sacReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
        //            ix += 10;
        //            break;

        //        case 3:
        //            sacReference.Tipo = Tipo.Gsm;
        //            ix++;
        //            sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            break;

        //        case 2:
        //            sacReference.Tipo = Tipo.Sms;
        //            ix++;
        //            sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            break;

        //        default:
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Sac Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Warning, LoggerType.TextFile);
        //            ix += 15;
        //            return false;
        //    }

        //    sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerType.TextFile);
        //    return true;
        //}

        //Quello che c'era non somigliava a quello descritto in nessuna secifica.
        //Metto la versione del CTRV2. Posso toglierla dal CTRV2_DataManager
        protected virtual bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.SacReferences == null)
                sr.ConfigurazioneCorrente.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

            switch (byObjsInfo[ix])
            {
                case 0: //empty object
                    ix += 21;
                    return true;

                case 4:
                    sacReference.Tipo = Tipo.Gprs;
                    ix += 15;
                    byte[] bytesIpAddress = new byte[4];
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    sacReference.IP = new IPAddress(bytesIpAddress).ToString();
                    ix += 4;
                    sacReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
                    ix += 2;
                    break;

                case 3:
                    sacReference.Tipo = Tipo.Gsm;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 20).Replace('\0', ' ').Trim();
                    ix += 20;
                    break;

                case 2:
                    sacReference.Tipo = Tipo.Sms;
                    ix++;
                    sacReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 20).Replace('\0', ' ').Trim();
                    ix += 20;
                    break;

                default:
                    ix += 21;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Sac Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    return false;
            }

            sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }


        protected virtual bool DatiConfigurazioneGetServerReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.ServerReferences == null)
                sr.ConfigurazioneCorrente.ServerReferences = new ServerReferenceGroup();

            ServerReferenceGroupEntry serverReference = new ServerReferenceGroupEntry();

            byte[] bytesIpAddress = new byte[4];
            string ipAdd = string.Empty;

            serverReference.Tipo = (ServRefType)byObjsInfo[ix];
            //switch (byObjsInfo[ix])
            switch (serverReference.Tipo)
            {
                case ServRefType.Nessuno: //empty object
                    ix += 22;
                    return true;

                case ServRefType.PSTN:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo PSTN: numtel = {1}", sr.CODUTE, serverReference.NumTel), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case ServRefType.GsmSms:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    ix += 14;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo GSM ed SMS: numtel = {1}", sr.CODUTE, serverReference.NumTel), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case ServRefType.SmsGsmGprs:
                    ix++;
                    serverReference.NumTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
                    
                    ix += 14;
                    Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                    ipAdd = new IPAddress(bytesIpAddress).ToString();
                    serverReference.IP = ipAdd;
                    ix += 4;
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo SMS/GSM/GPRS: numTel = {1}, ipAdd = {2}, ", sr.CODUTE, serverReference.NumTel, ipAdd), LoggerLevel.Debug, LoggerTypes.TextFile);
                    serverReference.Porta = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2).ToString(CultureInfo.InvariantCulture);
                    ix += 2;
                    break;


                case ServRefType.ADSL:
                    break;


                case ServRefType.ISDN:
                    break;


                case ServRefType.Ethernet:
                    break;


                case ServRefType.RouterWireless:
                    break;


                case ServRefType.RouterPLC:
                    break;


                case ServRefType.Dedicata:
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Server Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Warning, LoggerTypes.TextFile);
                    ix += 15;
                    return false;

            }

            sr.ConfigurazioneCorrente.ServerReferences.Entries.Add(serverReference);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(serverReference)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        //protected virtual bool DatiGetServerReference(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        //{
        //    //non so cosa fare con i dati, per il momento li stampo soltanto
        //    //SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

        //    string numTel = string.Empty;
        //    byte tipo = byObjsInfo[ix];
        //    byte IPPT = 0;
        //    bool ipFisso = false;
        //    byte[] bytesIpAddress = new byte[4];
        //    string ipAdd = string.Empty;

        //    switch (byObjsInfo[ix])
        //    {
        //        case 0: //empty object
        //            ix += 22;
        //            return true;

        //        case 1:
        //            //Tipo PSTN
        //            ix++;
        //            numTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo PSTN: numtel = {1}", sr.CODUTE, numTel), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;

        //        case 2:
        //            //Tipo GSM ed SMS
        //            ix++;
        //            numTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo GSM ed SMS: numtel = {1}", sr.CODUTE, numTel), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;

        //        case 3:
        //            //Tipo SMS/GSM/GPRS
        //            ix++;
        //            numTel = Encoding.ASCII.GetString(byObjsInfo, ix, 14).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            IPPT = byObjsInfo[ix++];
        //            if ((IPPT & 0x80) > 0)
        //            {
        //                ipFisso = true;
        //                IPPT = (byte)(IPPT - (byte)0x80);
        //            }
        //            //string strIPPT = IPPTbyteToString(IPPT);

        //            Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
        //            ipAdd = new IPAddress(bytesIpAddress).ToString();
        //            ix += 4;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo SMS/GSM/GPRS: ipFisso = {1}, IPPT = {2}, ipAdd = {3}, numTel = {4}", sr.CODUTE, ipFisso, IPPT, ipAdd, numTel), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;


        //        case 0x0A:
        //            //Tipo GPRS-TCP/IP
        //            ix++;
        //            IPPT = byObjsInfo[ix++];
        //            if ((IPPT & 0x80) > 0)
        //            {
        //                ipFisso = true;
        //                IPPT = (byte)(IPPT - (byte)0x80);
        //            }

        //            Array.Copy(byObjsInfo, ix, bytesIpAddress, 0, bytesIpAddress.Length);
        //            ipAdd = new IPAddress(bytesIpAddress).ToString();
        //            ix += 4;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo GSM GPRS-TCP/IP: ipFisso = {1}, IPPT = {2}, ipAdd = {3}", sr.CODUTE, ipFisso, IPPT, ipAdd), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;

        //        case 0x0B:
        //            //Tipo GSM (Solo dati)
        //            ix++;
        //            numTel = Encoding.ASCII.GetString(byObjsInfo, ix, 15).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo GSM (Solo dati): numtel = {1}", sr.CODUTE, numTel), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;

        //        case 0x0C:
        //            //Tipo SMS (Solo)
        //            ix++;
        //            numTel = Encoding.ASCII.GetString(byObjsInfo, ix, 15).Replace('\0', ' ').Trim();
        //            ix += 14;
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo SMS Solo: numtel = {1}", sr.CODUTE, numTel), LoggerLevel.Debug, LoggerType.TextFile);
        //            break;

        //        default:
        //            LoggerManager.GetInstance().Write(string.Format(CultureInfo.InvariantCulture, "PDR:{0} Tipo Server Reference {1} non gestito", sr.CODUTE, byObjsInfo[ix]), LoggerLevel.Warning, LoggerType.TextFile);
        //            ix += 15;
        //            return false;
        //    }

        //    //sr.ConfigurazioneCorrente.SacReferences.Entries.Add(sacReference);
        //    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sacReference)), LoggerLevel.Debug, LoggerType.TextFile);
        //    return true;
        //}

        protected virtual bool DatiConfigurazioneGetVoluntary(CTRObj voluntaryObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            int profile;
            switch (voluntaryObjId)
            {
                case CTRObj.CfgSpontanee0:
                    profile = 0;
                    break;
                case CTRObj.CfgSpontanee1:
                    profile = 1;
                    break;
                case CTRObj.CfgSpontanee2:
                    profile = 2;
                    break;
                default:
                    return false;
            }
            for (int i = 1; i <= 6; i++)
            {
                VoluntaryConfiguration voluntaryConfiguration = new VoluntaryConfiguration();
                voluntaryConfiguration.Profile = profile;
                voluntaryConfiguration.StructureToTransmit = byObjsInfo[ix];
                ix++;

                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                if (nVal != 0)
                {
                    ((CTRConf)sr.ConfigurazioneCorrente).VoluntaryConfigurations.Add(voluntaryConfiguration);
                }

                voluntaryConfiguration.ObjectToTransmit = CTRObjVal.ConvertObjectIdToString((CTRObj)nVal);
                ix += 2; ;

                voluntaryConfiguration.Period = byObjsInfo[ix];
                ix++;

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(voluntaryConfiguration)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return true;
        }

        public bool DatiAlarmEventGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.EventiA);
            uint nValLen = (uint)objProps.valLength;
            MeterEvent alarmEvent = new MeterEvent();
            if ((byTypeAtt & 0x02) != 0)
            {
                byte year = byObjsInfo[ix++];
                byte month = byObjsInfo[ix++];
                byte day = byObjsInfo[ix++];
                byte hour = byObjsInfo[ix++];
                byte minute = byObjsInfo[ix++];

                // ora + 30 se ora estiva
                if (hour >= 30)
                {
                    hour -= 30;
                }
                // minuto + 60 se shift orario in corso
                if (minute >= 60)
                {
                    minute -= 60;
                }

                if (CalendarHelper.isAValidDate(year + 2000, month, day, hour, minute, 0))
                {
                    alarmEvent.DataEvento = new DateTime(year + 2000, month, day, hour, minute, 0);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }


                alarmEvent.ProgressivoEvento = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                byte type = byObjsInfo[ix++];
                switch (type & 0x03)
                {
                    case 0:
                        alarmEvent.InizioFine = EventStartEnd.NonDefinito;
                        break;

                    case 1:
                        alarmEvent.InizioFine = EventStartEnd.Inizio;
                        break;

                    case 2:
                        alarmEvent.InizioFine = EventStartEnd.Fine;
                        break;

                    default:
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} evento {1}, InizioFine = 3 non valido", sr.CODUTE, alarmEvent.ProgressivoEvento), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return false;
                }
                alarmEvent.IdLinea = (byte)((type & 0xFC) >> 2);

                alarmEvent.HexEvento = byObjsInfo[ix++].ToString("X");
                alarmEvent.InfoAggiuntive1 = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4).ToString();
                ix += 4;
                alarmEvent.InfoAggiuntive2 = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4).ToString();
                ix += 4;
            }
            if ((byTypeAtt & 0x04) != 0)
                ix++;
            if ((byTypeAtt & 0x08) != 0)
                ix += (byte)nValLen;
            sr.AlarmEvent.Add(alarmEvent);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(alarmEvent)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        private bool DatiDigitalOuput(CTRObj DOObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            DigitalOutput digitalOutput = new DigitalOutput();
            digitalOutput.Name = string.Empty;
            char[] charArrayName = new char[10];
            byte[] byteOid3bytes = new byte[3];
            string[] byteOidstringArray = new String[3];
            int i = 0;

            if ((byTypeAtt & 0x02) != 0)
            {
                CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)DOObjId);
                uint nValLen = (uint)objProps.valLength;

                for (i = 0; i < 10; i++)
                {
                    if ((byObjsInfo[ix + i] >= 32) && (byObjsInfo[ix + i] <= 126))
                    {
                        //e' un ascii
                        charArrayName[i] = Convert.ToChar(byObjsInfo[ix++]);
                    }
                    else
                    {
                        //non e' un ascii
                        charArrayName[i] = '-';
                        ix++;
                    }
                    digitalOutput.Name = new string(charArrayName);
                }

                digitalOutput.Type = byObjsInfo[ix++];
                digitalOutput.Channel = byObjsInfo[ix++];

                ushort ushortOid2 = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                byteOid3bytes[2] = (byte)(ushortOid2 >> 8);
                byteOid3bytes[1] = (byte)((ushortOid2 >> 4) & 15);
                byteOid3bytes[0] = (byte)(ushortOid2 & 15);

                byteOidstringArray[2] = Convert.ToString(byteOid3bytes[2]);
                byteOidstringArray[1] = Convert.ToString(byteOid3bytes[1]);
                byteOidstringArray[0] = Convert.ToString(byteOid3bytes[0]);

                digitalOutput.ObjectID = byteOidstringArray[2] + "." +
                                            byteOidstringArray[1] + "." +
                                            byteOidstringArray[0];

                digitalOutput.Mask = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                digitalOutput.Prescaler = (uint)UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
                ix += 3;

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} DigitalOutput: objId = {1} nValLen={2}", sr.CODUTE, DOObjId, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(digitalOutput)), LoggerLevel.Debug, LoggerTypes.TextFile);

                return true;
            }
            else
            {
                return false;
            }
        }


        protected virtual bool DatiConfigurazioneGetGasComp_I(CTRObj gasCompObjId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.VolumeConversion == null)
                sr.ConfigurazioneCorrente.VolumeConversion = new VolumeConversionGroup();

            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)gasCompObjId);
            uint nValLen = (uint)objProps.valLength;  //tanto e' sempre 3
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            double? dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            ix = (byte)(ix + nValLen);
            switch (gasCompObjId)
            {
                case CTRObj.ZI:
                    sr.ConfigurazioneCorrente.VolumeConversion.ZI = dVal;
                    break;

                case CTRObj.RELDENSITY:
                    sr.ConfigurazioneCorrente.VolumeConversion.RELDENSITY = dVal;
                    break;

                case CTRObj.AIRDENSITY:
                    sr.ConfigurazioneCorrente.VolumeConversion.AIRDENSITY = dVal;
                    break;

                case CTRObj.GASDENSITY:
                    sr.ConfigurazioneCorrente.VolumeConversion.GASDENSITY = dVal;
                    break;

                case CTRObj.H2C:
                    sr.ConfigurazioneCorrente.VolumeConversion.H2C = dVal;
                    break;

                case CTRObj.COC:
                    sr.ConfigurazioneCorrente.VolumeConversion.COC = dVal;
                    break;

                case CTRObj.CH4C:
                    sr.ConfigurazioneCorrente.VolumeConversion.CH4C = dVal;
                    break;

                case CTRObj.N2C:
                    sr.ConfigurazioneCorrente.VolumeConversion.N2C = dVal;
                    break;

                case CTRObj.CO2C:
                    sr.ConfigurazioneCorrente.VolumeConversion.CO2C = dVal;
                    break;

                case CTRObj.ZbI:
                    sr.ConfigurazioneCorrente.VolumeConversion.ZbI = dVal;
                    break;

                //case CTRObj.PCS_i:
                //    sr.ConfigurazioneCorrente.VolumeConversion.PCS_i = dVal;
                //    break;

                case CTRObj.PCSIV2:
                case CTRObj.PCSIV8:
                    sr.ConfigurazioneCorrente.VolumeConversion.PCS = dVal;
                    break;

                default:
                    break;
            }
            return true;
        }


        protected virtual bool DatiGetGSM1(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            bool retval = false;

            if ((byTypeAtt & 0x02) != 0)
            {
                sr.MeterInfo.GSMSignal = getValoreCampoGsm((double)byObjsInfo[ix++], sr.MeterInfo.VF);
                LoggerManager.Debug("PDR:{0} sr.MeterInfo.GSMSignal = {1}", sr.CODUTE, sr.MeterInfo.GSMSignal);
                retval = true;
            }
            return retval;
        }

        //protected virtual double getValoreCampoGsm(double valoreGrezzo, string VF)
        //{
        //    return valoreGrezzo;
        //}

        protected virtual double getValoreCampoGsm(double valoreGrezzo, string VF)
        {
            sbyte tmp = (sbyte)valoreGrezzo;
            if ((tmp >= -113) && (tmp <= -51))
            {
                return tmp;
            }
            if ((tmp >= 0) && (tmp <= 31))
            {
                return valoreGrezzo * 2 - 113;
            }
            LoggerManager.Warn("GSM value {0} out of range", valoreGrezzo);
            return valoreGrezzo;
        }

        //protected virtual double getValoreCampoGsm(double valoreGrezzo, string VF)
        //{
        //    if ((valoreGrezzo >= 143) && (valoreGrezzo <= 205))
        //    {
        //        return valoreGrezzo - 256;
        //    }
        //    if ((valoreGrezzo >= 0) && (valoreGrezzo <= 31))
        //    {
        //        return valoreGrezzo * 2 - 113;
        //    }
        //    LoggerManager.Warn("GSM value {0} out of range", valoreGrezzo);
        //    return valoreGrezzo;
        //}

        protected virtual bool DatiConfParametersGet(CTRObj objId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            //In realtà questo metodo è molto simile al DatiConfigurazioneGetGasComp_I e pèotrebbe andare bene per tutti i valori su 3 bytes
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)objId);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen); //sempre 3
            double? dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            ix += (byte)nValLen;

            //Per il dump
            if (objProps.valType == CTRObjType.SingleVal)
            {
                SingleValueDumper singleValue = new SingleValueDumper();
                singleValue.Valore = dVal;
                singleValue.Grandezza = objProps.destNameCode;

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} objId = {1} nValLen={2}", sr.CODUTE, objId, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(singleValue)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} dVal = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            //Per il dump
            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} dVal = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerType.TextFile);

            saveConfParamsOnStrategyResult(objId, dVal, sr);

            return true;
        }


        protected virtual void saveConfParamsOnStrategyResult(CTRObj objId, double? dVal, StrategyResult sr)
        {
            if (sr.ConfigurazioneCorrente.ConfigParameters == null)
                sr.ConfigurazioneCorrente.ConfigParameters = new ConfigParametersGroup();
            switch (objId)
            {
                case CTRObj.ImpVm:
                    sr.ConfigurazioneCorrente.ConfigParameters.Imp_Vm = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Imp_Vm = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.ImpVbs:
                    sr.ConfigurazioneCorrente.ConfigParameters.Imp_Vbs = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Imp_Vbs = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Pb:
                    sr.ConfigurazioneCorrente.ConfigParameters.Pb = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Ppcs:
                    //sr.ConfigurazioneCorrente.ConfigParameters.PresRifPCS = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pp = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Pro:
                    //sr.ConfigurazioneCorrente.ConfigParameters.PresRifMassVol = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pro = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Pris:
                    //sr.ConfigurazioneCorrente.ConfigParameters.PresRifRiserva = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pris = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Ppre:
                    //sr.ConfigurazioneCorrente.ConfigParameters.PresRifPreset = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ppre = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tb:
                    sr.ConfigurazioneCorrente.ConfigParameters.Tb = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tpcs:
                    //sr.ConfigurazioneCorrente.ConfigParameters.TempRifPCS = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tpcs = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tcb:
                    //sr.ConfigurazioneCorrente.ConfigParameters.TempCombPCS = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tcb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tro:
                    //sr.ConfigurazioneCorrente.ConfigParameters.TempRifMassVol = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tro = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tris:
                    sr.ConfigurazioneCorrente.ConfigParameters.Tris = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tris = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case CTRObj.Tpre:
                    //sr.ConfigurazioneCorrente.ConfigParameters.TempRifPreset = dVal;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tpre = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                default:
                    break;
            }
        }

        protected virtual bool DatiTempRefAllGet(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            //Contiene un buffer di 18 bytes in cui si hanno i 5 valori di 3 bytes ciascuno per le varie temperature di riferimento.
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.ConfigParameters == null)
                sr.ConfigurazioneCorrente.ConfigParameters = new ConfigParametersGroup();

            uint nValLen = 3;
            uint nVal;
            double? dVal;

            //Primo valore: Tb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            sr.ConfigurazioneCorrente.ConfigParameters.Tb = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Secondo valore: Tpcs
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.TempRifPCS = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tpcs = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Terzo valore: Tcb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.TempCombPCS = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tcb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Quarto valore: Tro 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.TempRifMassVol = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tro = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Quinto valore: Tris
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            sr.ConfigurazioneCorrente.ConfigParameters.Tris = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tris = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Sesto valore: Tpre
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.TempRifPreset = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tpre = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile);
            ix += (byte)nValLen;

            return true;
        }


        protected virtual bool DatiPressRefAllGet(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            //Contiene un buffer di 15 bytes in cui si hanno i 5 valori di 3 bytes ciascuno per le varie pressioni di riferimento.

            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.ConfigurazioneCorrente.ConfigParameters == null)
                sr.ConfigurazioneCorrente.ConfigParameters = new ConfigParametersGroup();

            uint nValLen = 3;
            uint nVal;
            double? dVal;

            //Primo valore: Pb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            sr.ConfigurazioneCorrente.ConfigParameters.Pb = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pb = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Secondo valore: Ppcs
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.PresRifPCS = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pp = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Terzo valore: Pro 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.PresRifMassVol = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pro = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Quarto valore: Pris 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            sr.ConfigurazioneCorrente.ConfigParameters.Pris = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Pris = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            //Quinto valore: Ppre
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            dVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            //sr.ConfigurazioneCorrente.ConfigParameters.PresRifPreset = dVal;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ppre = {1}, ", sr.CODUTE, dVal), LoggerLevel.Debug, LoggerTypes.TextFile); ix += (byte)nValLen;

            return true;
        }

        protected virtual bool DatiConfigurazioneGetTotPf(CTRObj totPfObjId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            bool retVal = false;
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)totPfObjId);
            MeterReading meterRd = new MeterReading();
            meterRd.Channel = 1;
            meterRd.Valore = null;
            meterRd.Grandezza = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterRd.Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
            meterRd.Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
            if ((byTypeAtt & 0x02) != 0)
            {
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                meterRd.Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                meterRd.Timestamp = DateTime.Now;
                sr.Letture.Add(meterRd);
                retVal = true;
            }
            return retVal;
        }


        #region Post processing dati
        // ----------------------------------- Post processing dati -------------------------------------



        public override void ProcessDati(StrategyResult sr)
        {
            MeterTraceToMeterReadings(sr);

            foreach (MeterEvent meterEv in sr.Eventi)
            {
                CTR_ProcessaDatiEvento(meterEv);
            }

            ProcessDiag(sr);
        }

        public virtual void ProcessDiag(StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo, sr.MeterInfo.DiagnosticaRidotta = 0x{1}", sr.CODUTE, sr.InternalInfo.DiagnosticaRidotta.ToString("X2", CultureInfo.InvariantCulture)), LoggerLevel.Debug, LoggerTypes.TextFile);
            ProcessDiag(sr.InternalInfo.DiagnosticaRidotta, sr.Diagnostica);
        }

        public virtual void ProcessDiag(ushort DiagMask, List<MeterDiag> DiagList)
        {
            if ((DiagMask & 0x02) != 0)
            {
                DiagList.Add(MeterDiag.LowBattery);
            }
            if ((DiagMask & 0x04) != 0)
            {
                DiagList.Add(MeterDiag.RegistroEventi90);
            }
            if ((DiagMask & 0x08) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeGenerico);
            }
            if ((DiagMask & 0x10) != 0)
            {
                DiagList.Add(MeterDiag.NoConnessioneConvertitore);
            }
            if ((DiagMask & 0x20) != 0)
            {
                DiagList.Add(MeterDiag.RegistroEventiPieno);
            }
            if ((DiagMask & 0x40) != 0)
            {
                DiagList.Add(MeterDiag.DisallineamentoClock);
            }
            if ((DiagMask & 0x80) != 0)
            {
                DiagList.Add(MeterDiag.AllarmeHardware);       //Convertitore
            }
            if ((DiagMask & 0x0100) != 0)
            {
                DiagList.Add(MeterDiag.TemperaturaFuoriRange);
            }
            if ((DiagMask & 0x0200) != 0)
            {
                DiagList.Add(MeterDiag.PressioneFuoriRange);
            }
            if ((DiagMask & 0x0400) != 0)
            {
                DiagList.Add(MeterDiag.PortataContatoreFuoriLimite);
            }
            if ((DiagMask & 0x0800) != 0)
            {
                DiagList.Add(MeterDiag.ErroreValvolaInChiusura);
            }
            if ((DiagMask & 0x1000) != 0)
            {
                DiagList.Add(MeterDiag.ErroreValvolaInApertura);
            }
        }


        public virtual void CTR_ProcessaDatiEvento(MeterEvent meterEv)
        {
            byte byCode = 0;
            string strVal1;
            string strVal3;
            uint dwVal1 = 0;
            uint dwVal3 = 0;

            ushort us;
            ParseHelper.TryParse(meterEv.Descrizione, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out us);
            byCode = (byte)us;

            strVal1 = meterEv.InfoAggiuntive1;
            strVal3 = meterEv.InfoAggiuntive2;
            ParseHelper.TryParse(strVal1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal1);
            ParseHelper.TryParse(strVal3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out dwVal3);
            meterEv.InfoAggiuntive1 = "";
            meterEv.InfoAggiuntive2 = "";

            //gestione descrizione
            string Descrizione = string.Empty;
            DescrizioneGet(byCode, out Descrizione);
            meterEv.Descrizione = Descrizione;
            //gestione descrizione

            //gestione info aggiuntive
            string InfoAggiuntive1 = string.Empty;
            string InfoAggiuntive2 = string.Empty;
            InfoAggiuntiveGet(byCode, 0, dwVal1, dwVal3, out InfoAggiuntive1, out InfoAggiuntive2);
            meterEv.InfoAggiuntive1 = InfoAggiuntive1;
            meterEv.InfoAggiuntive2 = InfoAggiuntive2;
            //gestione info aggiuntive

            meterEv.SourceQueue = (int)LogSource.Standard; // Gabriele: nel CTR suppongo che sia sempre la coda 0

            return;
        }

        public virtual void DescrizioneGet(byte eventCode, out string Descrizione)
        {
            LoggerManager.GetInstance().Write(string.Format("Inizio metodo, eventCode = 0x{0:x2}", eventCode.ToString("X2", CultureInfo.InvariantCulture)), LoggerLevel.Debug, LoggerTypes.TextFile);
            Descrizione = ctrEventManager.GetEvDesc(eventCode);
        }

        /// <summary>
        /// Restituisce la stringa mnemonica usata nell'Enum che ha lo stesso valore del parametro
        /// </summary>
        /// <param name="wID">word con il valore numerico dell'oggetto CTR</param>
        /// <returns>stringa con il valore mnemonico dell'oggetto CTR</returns>
        public static string DescrizioneCTR(ushort wID)
        {
            string result;
            result = string.Format("{0:X}.{1:X}.{2:X}", (byte)(wID >> 8), (byte)((wID >> 4) & 0x0F), (byte)(wID & 0x0F));
            ushort iTmp = wID;
            if (Enum.IsDefined(typeof(CTRObj), iTmp))
                result += string.Format(" [{0}]", ((CTRObj)iTmp).ToString());
            return result;
        }

        public virtual void InfoAggiuntiveGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;
            bool aggiornaInfo1DaEventoCustom = true;
            LoggerManager.GetInstance().Write(string.Format("Info aggiuntive dell'evento ", eventCode.ToString("X2")), LoggerLevel.Debug, LoggerTypes.TextFile);

            if ((eventCode >= 0x00) && (eventCode <= 0x7F))
            {
                InfoAggiuntiveStandardGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
            }
            else if ((eventCode >= 0x80) && (eventCode <= 0xFF))
            {
                InfoAggiuntiveCustomGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2, out aggiornaInfo1DaEventoCustom);
            }

            if ((string.IsNullOrEmpty(InfoAggiuntive1)) && (aggiornaInfo1DaEventoCustom))
            {
                //Gli evento custom possono contenere informazioni da visualizzare nelle info aggiuntive oppure no.
                //Aggiorno le info aggiuntive solo se non sono state riempite fino ad ora, ed in caso si eventi custom, 
                //se l'evento custom non contiene i dati da mostrare nelle info aggiuntive. 
                InfoAggiuntive1Get(totVbQlf, addField1, out InfoAggiuntive1);
            }
        }

        public virtual void InfoAggiuntiveStandardGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            ushort wObjId;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            switch (eventCode)
            {
                case 0x30:
                    InfoAggiuntive2 = ctrEventManager.GetError((byte)addField3);
                    break;

                case 0x31:
                case 0x32:
                    wObjId = (ushort)(addField3 & 0x0000FFFF);
                    InfoAggiuntive2 = "Oggetto " + DescrizioneCTR(wObjId);
                    break;

                case 0x33:
                    InfoAggiuntive2 = string.Format("Profilo {0}, Operatore {1}, S/T {2}, S/T code {3:x}",
                                                    ctrEventManager.GetProfilo((byte)((addField3 & 0x0F000000) >> 24)), //Profilo: secondo nibble
                                                    (byte)(addField3 >> 28),                                             //Identificativo Operatore: primo nibble
                                                    ctrEventManager.GetST((byte)((addField3 & 0x00FF0000) >> 16)),      //S/T: secondo byte
                                                    (ushort)(addField3 & 0x0000FFFF)                                     //S/T code: terzo e quarto byte
                                                    );
                    break;

                case 0x34:
                    //Struttura | 0 | Obj.id1 | Obj.id0 | attributo |
                    wObjId = (ushort)((addField1 & 0x00FFFF00) >> 8);
                    InfoAggiuntive1 = "Oggetto " + DescrizioneCTR(wObjId) + ", attributo modificato: ";
                    byte attb = (byte)(addField1 & 0xFF);
                    if (attb == 0)
                        InfoAggiuntive1 += ".acces";
                    else if (attb == 1)
                        InfoAggiuntive1 += ".val";
                    else
                        InfoAggiuntive1 += string.Format(".val [{0}]", attb);

                    CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);

                    if (objProps == null)
                    {
                        LoggerManager.GetInstance().Write(string.Format("Oggetto {0} non trovato", DescrizioneCTR(wObjId)), LoggerLevel.Warning, LoggerTypes.TextFile);
                        break;
                    }

                    uint nValLen = (uint)objProps.valLength;
                    if (nValLen <= 3)
                    {
                        byte qlf = (byte)((addField3 & 0xFF000000) >> 24);
                        bool Check = CTRBaseProtocol.QLFGetValidatore(qlf) == 0;
                        byte Fascia = CTRBaseProtocol.QLFGetFascia(qlf);
                        //Il valore dove è allineato? A sinistra o a destra?
                        //uint nVal = (uint)((addField3 & 0x00FFFFFF) >> (byte)(3 - nValLen) * 8);
                        uint nVal = (uint)(addField3 & 0x00FFFFFF);
                        double? Valore = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                        InfoAggiuntive2 = string.Format("Valore precedente: {0} Fascia: {1} Check: {2}", Valore.HasValue ? Valore.Value : 0, Fascia, Check);
                    }
                    break;

                case 0x35:
                    byte guastoCode = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = ctrEventManager.GetGuasto(guastoCode);
                    break;

                case 0x36:
                case 0x3B:
                    break;

                case 0x37:
                    if (addField3 != 0)
                        InfoAggiuntive2 = "TresBat.val =  " + addField3;
                    break;

                case 0x38:
                case 0x3D:
                    if (addField1 != 0)
                    {
                        byte byAnno = (byte)((addField1 & 0xFF000000) >> 24);
                        byte byMese = (byte)((addField1 & 0x00FF0000) >> 16);
                        byte byGiorno = (byte)((addField1 & 0x0000FF00) >> 8);
                        byte byGiornoSettimana = (byte)(addField1 & 0x000000FF);
                        InfoAggiuntive1 = ctrEventManager.GetGiornoSettimana(byGiornoSettimana);
                        InfoAggiuntive1 = InfoAggiuntive1 + (InfoAggiuntive1 == string.Empty ? "" : " ") + byGiorno + "/" + byMese + "/" + (byAnno + 2000);
                    }
                    if (addField3 != 0)
                    {
                        byte byOra = (byte)((addField3 & 0xFF000000) >> 24);
                        byte byMinuti = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte bySecondi = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGMT = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = byOra + ":" + byMinuti + ":" + bySecondi + " GMT:" + byGMT;
                    }
                    break;

                case 0x3A:
                    InfoAggiuntive2 = string.Format("Sub code a cura dei costruttori = {0}", addField3);
                    break;

                case 0x3C:
                    byte numeroSigillo = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = ctrEventManager.GetSigillo(numeroSigillo);
                    break;

                case 0x3E:
                    {
                        InfoAggiuntive1 = string.Format("NEM prima del reset = {0}", addField1);
                        InfoAggiuntive2 = string.Format("numero di eventi cancellati = {0}", addField3);
                    }
                    break;

                case 0x3F:
                    if (addField1 == 0)
                        InfoAggiuntive1 = "Gestione automatica ora legale: inattiva";
                    else if (addField1 == 1)
                        InfoAggiuntive1 = "Gestione automatica ora legale: attiva";
                    else
                        InfoAggiuntive1 = "Gestione automatica ora legale: valore non valido";
                    byte byMeseInizio = (byte)((addField3 & 0xFF000000) >> 24);
                    byte byGiornoInizio = (byte)((addField3 & 0x00FF0000) >> 16);
                    byte byMeseFine = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte byGiornoFine = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = "Inizio: " + byGiornoInizio + "/" + byMeseInizio + "  Fine: " + byGiornoFine + "/" + byGiornoFine;
                    //infoAggiuntive1Modified = true;
                    break;

                case 0x40:
                    InfoAggiuntive1 = "Ampiezza buffer eventi: " + addField1;
                    byte byEvCode3 = (byte)((addField3 & 0xFF000000) >> 24);
                    byte byEvCode2 = (byte)((addField3 & 0x00FF0000) >> 16);
                    byte byEvCode1 = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte byEvCode0 = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = "Ultimi 4 eventi: " + byEvCode3 + " " + byEvCode2 + " " + byEvCode1 + " " + byEvCode0;
                    break;

                case 0x41:
                case 0x42:
                    byte byAPT = (byte)((addField1 & 0x00FF0000) >> 16);
                    ushort usIDPT = (ushort)(addField1 & 0x0000FFFF);
                    InfoAggiuntive1 = "Prog. tariff. " + usIDPT + ((byAPT == 0) ? " abilitato" : " disabilitato");
                    {
                        byte byAnno = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte byMese = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGiorno = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = "Data entrata in vigore: " + byGiorno + "/" + byMese + "/" + (byAnno + 2000);
                    }
                    break;

                case 0x43:
                    {
                        InfoAggiuntive1 = string.Format("Identificativo nuovo software: {0}", addField1);

                        byte byAnno = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte byMese = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGiorno = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = string.Format("Data di entrata in vigore: {0}/{1}/{2}", byGiorno, byMese, byAnno);
                    }
                    break;

                case 0x44:
                    InfoAggiuntive2 = string.Format("Identificativo nuovo software = {0}", addField3);
                    break;

                case 0x45:
                    break;

                case 0x46:
                    InfoAggiuntive2 = ctrEventManager.GetTentativoDiFrode((byte)addField3);
                    break;

                case 0x47:
                    byte oldSD = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte newSD = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = "old SD: " + oldSD + " new SD: " + newSD;
                    break;

                case 0x48:
                    InfoAggiuntive2 = string.Format("Profilo: {0}", ctrEventManager.GetProfilo((byte)addField3));
                    break;

                //Dal 0x49 al 0x4D sono stati definiti in versioni successive del protocollo

                default:
                    LoggerManager.GetInstance().Write(string.Format("codice (0), non gestito", eventCode), LoggerLevel.Warning, LoggerTypes.TextFile);
                    break;
            }

        }

        public virtual void InfoAggiuntive1Get(byte totVbQlf, uint addField1, out string InfoAggiuntive1)
        {
            InfoAggiuntive1 = string.Format("TotVb: {0}", addField1);
        }

        public virtual void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;
        }

        //Questo è usato dal CPL_DataManager per i domestici. Vedere se lasciarlo qui o spostarlo.
        protected virtual void MeterTraceToMeterReadings(StrategyResult sr)
        {
            MeterReading mr = null;
            DateTime dtStart = DateTime.MinValue;
            DateTime dt = DateTime.MinValue;
            List<MeterTrace> toRemove = new List<MeterTrace>();
            foreach (MeterTrace currMt in sr.Trace)
            {
                if ((currMt.Grandezza.ToString()).EndsWith("_g"))
                {
                    //Come timestamp del campione uso il giorno relativo al campione calcolato sulla base della data di riferimento della 
                    //Trace e sulla posizione del campione. Come orario metto le 6 di mattino. L'impostazione dell'orario è un po' brutale,
                    //vedere se si puo' parametrizzare magari con l'uso del TimeZoneHelper
                    dtStart = currMt.DataRif.Date;
                    dtStart = dtStart.AddHours(6);
                    //Non leggo l'ultimo campione che è quello che si chiuderà domattina alle 6
                    for (int i = 0; i < currMt.Valori.Length - 1; i++)
                    {
                        dt = dtStart.AddDays(-i);
                        if ((!TraceMeasures.Instance.IsMeasurePresent(sr.CODUTE, currMt.Grandezza, dt))
                            /*&& (sr.Letture.Find(mrr => mrr.Grandezza == currMt.Grandezza && mrr.Timestamp == dt) == null)*/
                            )
                        {
                            mr = new MeterReading();
                            mr.Channel = currMt.Channel;
                            mr.Grandezza = currMt.Grandezza;
                            //Metto -2 e non -1 perchè per noi il "totalizzatore di oggi" è quello che 
                            //si è chiuso stamattina mentre per il CTR è quello che si chiuderà domani.
                            mr.Valore = currMt.Valori[currMt.Valori.Length - 2 - i];
                            mr.Check = currMt.Check[currMt.Valori.Length - 2 - i];
                            mr.Timestamp = dt;
                            sr.Letture.Add(mr);
                            TraceMeasures.Instance.MeasureAcquired(sr.CODUTE, mr.Grandezza, dt);
                        }
                    }
                    toRemove.Add(currMt);
                }
            }
            foreach (MeterTrace currMt in toRemove)
            {
                sr.Trace.Remove(currMt);
            }
            sr.Letture = sr.Letture.OrderByDescending(metRead => metRead.Timestamp).ToList();
        }


        //******************************************************************************************************************************************
        #endregion

        public override byte[] FormatValue(CTRObj id, string value)
        {
            byte[] bytes = null;
            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            CTRObjProps props = CTRObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CTRObjType.SingleVal:
                    {
                        //Per gestire i valori decimali scritti con la virgola
                        value = value.Replace(',', '.');

                        double d = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                        bytes = CTRObjVal.FormatSingleValue(props.valLength, d);
                    }
                    break;

                case CTRObjType.SingleValHM:   //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "HHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 1)
                        {
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;

                case CTRObjType.SingleValDHM:  //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "ddHHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 2)
                        {
                            bytes[bytes.Length - 3] = (byte)date.Day;
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;

                case CTRObjType.SingleValMDHM:   //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "MMddHHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 3)
                        {
                            bytes[bytes.Length - 4] = (byte)date.Month;
                            bytes[bytes.Length - 3] = (byte)date.Day;
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;


                case CTRObjType.SingleValMDMD:
                    {
                        int numberOfBytes = 1 + props.valLength + 4;
                        bytes = new byte[numberOfBytes];
                        string[] valueParts = value.Split(';');
                        bytes[0] = 0; //.Qlf
                        bytes[1 + 0] = XmlConvert.ToByte(valueParts[0]);
                        bytes[1 + 1] = XmlConvert.ToByte(valueParts[1].Substring(0, 2));
                        bytes[1 + 2] = XmlConvert.ToByte(valueParts[1].Substring(2, 2));
                        bytes[1 + 3] = XmlConvert.ToByte(valueParts[2].Substring(0, 2));
                        bytes[1 + 4] = XmlConvert.ToByte(valueParts[2].Substring(2, 2));
                    }
                    break;

                //case CTRObjType.Time_MdsWithoutQlf:
                //    {
                //        string[] valueParts = value.Split(';');

                //        bytes = new byte[1 + 5];
                //        bytes[0] = 0;//qlf
                //        bytes[1 + 0] = XmlConvert.ToByte(valueParts[0]);
                //        bytes[1 + 1] = XmlConvert.ToByte(valueParts[1]);
                //        int seconds = XmlConvert.ToInt32(valueParts[2]);
                //        for (int i = 0; i < 3; i++)
                //        {
                //            bytes[1 + 2 + i] = (byte)(seconds >> ((2 - i) * 8) & 0xFF);
                //        }
                //    }
                //    break;

                case CTRObjType.TimeMdsWithoutQlf:
                    {
                        if (value == "disabilita")
                        {
                            bytes = new byte[1 + 5];
                            bytes[0] = 0; //qlf
                            bytes[1] = 0; //Mese 
                            bytes[2] = 1; //Giorno 
                            bytes[3] = 0; //Ritardo
                            bytes[4] = 0; //Ritardo
                            bytes[5] = 0; //Ritardo
                        }
                        else
                        {
                            //tipo;durata;O_start;M_start;S_start;O_end;M_end;S_end
                            bool parsed = false;

                            bytes = new byte[1 + 5];
                            bytes[0] = 0;//qlf

                            //Faccio la richiesta tutti i giorni
                            bytes[1] = 41;

                            //Il ritardo dei 3 bytes seguenti è relativo all'OFG e non alle fasce di wake up
                            bytes[2] = 1;

                            string[] valueParts = value.Split(';');

                            string fixedRandom = valueParts[0].ToLower();
                            if (fixedRandom == "r")
                            {
                                bytes[3] = 0xFF;
                                bytes[4] = 0xFF;
                                bytes[5] = 0xFF;
                            }
                            else if (fixedRandom == "f")
                            {
                                double dHourStart = 0;
                                double dMinutesStart = 0;
                                double dSecondsStart = 0;
                                DateTime ofg = DateTime.Today.AddHours(6);
                                LoggerManager.GetInstance().Write(string.Format("ofg = {0}", ofg), LoggerLevel.Debug, LoggerTypes.TextFile);

                                parsed = double.TryParse(valueParts[2], out dHourStart);
                                parsed = parsed && double.TryParse(valueParts[3], out dMinutesStart);
                                parsed = parsed && double.TryParse(valueParts[4], out dSecondsStart);

                                if (parsed)
                                {
                                    DateTime timeStart = DateTime.Today.AddHours(dHourStart);
                                    timeStart = timeStart.AddMinutes(dMinutesStart);
                                    timeStart = timeStart.AddSeconds(dSecondsStart);
                                    LoggerManager.GetInstance().Write(string.Format("timeStart = {0}", timeStart), LoggerLevel.Debug, LoggerTypes.TextFile);

                                    TimeSpan interval = timeStart.Subtract(ofg);
                                    if (interval.TotalMilliseconds < 0)
                                    {
                                        interval = interval.Add(new TimeSpan(24, 0, 0));
                                    }
                                    LoggerManager.GetInstance().Write(string.Format("interval.TotalSeconds = {0}", interval.TotalSeconds), LoggerLevel.Debug, LoggerTypes.TextFile);

                                    if ((interval.TotalSeconds >= 0) && (interval.TotalSeconds <= 86400))
                                    {
                                        uint uiInterval = (uint)interval.TotalSeconds;
                                        bytes[3] = (byte)((uiInterval >> 16) & 0xFF);
                                        bytes[4] = (byte)((uiInterval >> 8) & 0xFF);
                                        bytes[5] = (byte)(uiInterval & 0xFF);
                                    }
                                    else
                                    {
                                        LoggerManager.GetInstance().Write(string.Format("Intervallo superiore alle 24 ore = {0}", value), LoggerLevel.Warning, LoggerTypes.TextFile);
                                        bytes[3] = 0xFF;
                                        bytes[4] = 0xFF;
                                        bytes[5] = 0xFF;
                                    }
                                }
                                else
                                {
                                    LoggerManager.GetInstance().Write(string.Format("Stringa malformata = {0}", value), LoggerLevel.Warning, LoggerTypes.TextFile);
                                    bytes = null;
                                    break;
                                }
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("Stringa malformata = {0}", value), LoggerLevel.Warning, LoggerTypes.TextFile);
                                bytes = null;
                                break;
                            }
                        }
                    }
                    break;


                case CTRObjType.ByteCoupleWithQlf:
                    {
                        string[] valueParts = value.Split(';');

                        bytes = new byte[1 + 2];
                        bytes[0] = 0;//qlf
                        bytes[1 + 0] = XmlConvert.ToByte(valueParts[0]);
                        bytes[1 + 1] = XmlConvert.ToByte(valueParts[1]);
                    }
                    break;

                case CTRObjType.Voluntary:
                    {
                        int sizeOfSlot = 4;
                        int maxNumOfSlots = 4;

                        string[] singleIDs = value.Split(';');
                        int numOfSlots = Math.Min(singleIDs.Length, maxNumOfSlots);
                        int numberOfBytes = 1 + maxNumOfSlots * sizeOfSlot;
                        bytes = new byte[numberOfBytes];
                        int ix = 0;
                        for (int slot = 0; slot < numOfSlots; ++slot)
                        {
                            string singleID = singleIDs[slot];
                            byte[] bytesOfArgumentId = CTRObjVal.ConvertObjectIdToBytes(CTRObjVal.ParseObjectId(singleID));

                            bytes[1 + ix] = 0x53;
                            bytes[2 + ix] = bytesOfArgumentId[0];
                            bytes[3 + ix] = bytesOfArgumentId[1];
                            bytes[4 + ix] = 1;

                            ix += sizeOfSlot;
                        }
                    }
                    break;

                //Secondo CTRV2 descritto nella revisione di novembre 2009
                case CTRObjType.RifTelSACValue:
                    {
                        string[] valueParts = value.Split(';');
                        RifTelSACKind kind = (RifTelSACKind)Enum.Parse(typeof(RifTelSACKind), valueParts[0], false);
                        switch (kind)
                        {
                            case RifTelSACKind.GPRS:
                                bytes = new byte[1 + 21];
                                bytes[0] = 0; //qlf
                                bytes[1 + 0] = (byte)4;
                                Array.Copy(IPAddress.Parse(valueParts[1]).GetAddressBytes(), 0, bytes, 1 + 15, 4);
                                ushort gprsPort = Convert.ToUInt16(valueParts[2], CultureInfo.InvariantCulture);
                                bytes[1 + 19] = (byte)((gprsPort >> 8) & 0xFF);
                                bytes[1 + 20] = (byte)(gprsPort & 0xFF);
                                break;

                            case RifTelSACKind.SMS:
                            case RifTelSACKind.GSM:
                                bytes = new byte[1 + 21];
                                bytes[0] = 0; //qlf
                                bytes[1 + 0] = (byte)2;
                                if (kind == RifTelSACKind.GSM)
                                {
                                    bytes[1 + 0] = (byte)3;
                                }
                                byte[] bytesSms = Encoding.ASCII.GetBytes(valueParts[1]);
                                Array.Copy(bytesSms, 0, bytes, 1 + 1, bytesSms.Length);
                                break;

                            case RifTelSACKind.DISAB:
                                bytes = new byte[1 + 21];
                                break;
                        }
                    }
                    break;

                case CTRObjType.SingleByte:
                    {
                        bytes = new byte[4];
                        bytes[1] = Convert.ToByte(value, CultureInfo.InvariantCulture);
                        bytes[2] = 0x0f;
                    }
                    break;

                case CTRObjType.Octet:
                    {
                        bytes = new byte[1 + props.valLength];
                        bytes[0] = 0;//qlf
                        for (int i = 0; i < value.Length; i += 2)
                        {
                            string xd = value.Substring(i, 2);
                            bytes[1 + i / 2] = byte.Parse(xd, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case CTRObjType.PeriodoFatturazValue:
                    {
                        string[] valueParts = value.Split(';');

                        bytes = new byte[1 + 40];

                        int j = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            bytes[j++] = Convert.ToByte(valueParts[i], CultureInfo.InvariantCulture);
                        }
                        bytes[j] = 0xF;
                    }
                    break;

                case CTRObjType.VisualizzaStampaMessaggioValue:
                    {
                        string[] valueParts = value.Split(';');

                        int numberOfBytes = props.valLength;
                        bytes = new byte[numberOfBytes + 1];

                        bytes[0] = 0;
                        bytes[1] = 0;

                        bytes[2] = 1;   //Display locale

                        bytes[3] = (byte)(DateTime.Now.Year - 2000); //Giorno validità
                        bytes[4] = (byte)DateTime.Now.Month;
                        bytes[5] = (byte)DateTime.Now.Day;

                        bytes[6] = 0;
                        bytes[7] = 1;       //1 giorno di validità


                        //int i = 0;
                        int j = 8;

                        //ushort val = Convert.ToUInt16(valueParts[i++], CultureInfo.InvariantCulture);
                        //bytes[j++] = (byte)((val >> 8) & 0xFF);
                        //bytes[j++] = (byte)(val & 0xFF);

                        //bytes[j++] = Convert.ToByte(valueParts[i++], CultureInfo.InvariantCulture);

                        //for (; i < 4; i++)
                        //{
                        //DateTime date = XmlConvert.ToDateTime(valueParts[i], "yyMMddHH");
                        //bytes[j++] = (byte)date.Year;
                        //bytes[j++] = (byte)date.Month;
                        //bytes[j++] = (byte)date.Day;
                        //bytes[j++] = (byte)date.Hour;
                        //}

                        Encoding.ASCII.GetBytes(valueParts[4], 0, Math.Min(valueParts[4].Length, numberOfBytes - j + 1), bytes, j);
                    }
                    break;

                case CTRObjType.DOValue:
                    {
                        string[] valueParts = value.Split(';');
                        bytes = new byte[1 + 19];

                        int index = 0;
                        bytes[index++] = 0;

                        for (int i = 0; i < 10; i++)
                        {
                            bytes[index++] = 0;
                        }

                        if (valueParts[0].Contains("true"))
                        {
                            //devo abilitare il contatore ossia mettere il byte
                            //.val(TIPO) a normalmente aperto (0) Conteggio (1)
                            //il byte va a 1
                            bytes[index++] = 1;

                            //canale = 1
                            bytes[index++] = 1;

                            //Gli ObjectId
                            string[] oidStrings = valueParts[1].Split('.');
                            string[] newOidStrings = new string[3];
                            string oidString = string.Empty;
                            byte[] oidByteArray;
                            for (int j = 0; j < 3; j++)
                            {
                                if (oidStrings[j].Length == 1)
                                {
                                    newOidStrings[j] = "0" + oidStrings[j];
                                }
                                else
                                {
                                    newOidStrings[j] = oidStrings[j];
                                }
                                oidString = oidString + newOidStrings[j];
                            }
                            oidByteArray = Enumerable.Range(0, oidString.Length).Where(x => 0 == x % 2).Select(x => Convert.ToByte(oidString.Substring(x, 2), 16)).ToArray();

                            byte shift = 16;
                            bytes[index++] = oidByteArray[0];
                            bytes[index++] = (byte)((oidByteArray[1] * shift) + oidByteArray[2]);

                            //2 bytes per la mask
                            bytes[index++] = 0;
                            bytes[index++] = 0;
                        }
                        else //if (valueParts[0].Contains("false"))
                        {
                            //devo disabilitare il contatore ossia mettere il byte
                            //.val(TIPO) a normalmente aperto (0), stato diagnostico (3)
                            //il byte va a 3
                            bytes[index++] = 3;

                            //canale = 1
                            bytes[index++] = 1;

                            //L'objectid va a 00
                            bytes[index++] = 0x00;
                            bytes[index++] = 0x00;

                            //2 bytes per la mask
                            bytes[index++] = 0xFF;
                            bytes[index++] = 0xFF;
                        }

                        //3 bytes per il prescaler (metto il prescaler a 1
                        bytes[index++] = 0;
                        bytes[index++] = 0;
                        bytes[index++] = 1;
                    }
                    break;

                case CTRObjType.IdSigilloOre:
                    {
                        string[] valueParts = value.Split(';');
                        //non devo mettere il primo byte a 0 nelle execute
                        bytes = new byte[2];
                        for (int j = 0; j < valueParts.Length; j++)
                        {
                            bytes[j] = Convert.ToByte(valueParts[j], 16);
                        }
                    }
                    break;

                case CTRObjType.SingleHexVal:
                    {
                        //non devo mettere il primo byte a 0 nelle execute
                        bytes = new byte[1];
                        bytes[0] = Convert.ToByte(value, 16);
                    }
                    break;

                case CTRObjType.Key_Mabagement:
                    {
                        //NB: Questo va bene solo in versione V2 perche' in versione V8 la KEY_MANAGEMENT si modifica con una execute
                        //e non una write
                        //1) Qui sarebbe necessario un controllo sulla sunghezza della chiave che deve essere una stringa di 32 caratteri.
                        //2) Per il momento modifico solo la KeyC_0
                        bytes = new byte[17];
                        bytes[0] = 0;
                        //bytes[0] = (byte)(TimeZone.CurrentTimeZone.IsDaylightSavingTime(DateTime.Now) ? 0x20 : 0x00);
                        for (int i = 0; i < 16; i++)
                        {
                            bytes[i + 1] = (byte)int.Parse(value.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case CTRObjType.Bin2x:  //value := 1 valore in formato decimale su 16 bit (da 0 a 65.535)
                    {
                        //non devo mettere il primo byte a 0 nelle execute
                        UInt16 valore = Convert.ToUInt16(value);
                        bytes = new byte[2];
                        bytes[0] = (byte)(valore >> 8);
                        bytes[1] = (byte)(valore & 0xFF);
                    }
                    break;

                case CTRObjType.Bin3Bin3:        //2 valori interi (anziché in virgola mobile per semplificare il codice)  (su 24 bit: 0 - 16.777.215)
                    {                            //ore autonomia residua per batteria principale e secondaria
                        string[] valuePart = value.Split(';');
                        UInt32 valore;
                        bytes = new byte[7];
                        bytes[0] = 0;   //.qlf
                        valore = Convert.ToUInt32(valuePart[0], CultureInfo.InvariantCulture);
                        bytes[1] = (byte)(valore >> 16);
                        bytes[2] = (byte)(valore >> 8);
                        bytes[3] = (byte)(valore);
                        valore = Convert.ToUInt32(valuePart[1], CultureInfo.InvariantCulture);
                        bytes[4] = (byte)(valore >> 16);
                        bytes[5] = (byte)(valore >> 8);
                        bytes[6] = (byte)(valore);
                    }
                    break;

            }
            return bytes;
        }

        protected virtual bool StatoModemGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                try
                {
                    sr.ModemStatus = new ModemStatusInfo();
                    sr.ModemStatus.ModemStatus = byObjsInfo[ix++];
                    sr.ModemStatus.CallStatus = byObjsInfo[ix++];
                    sr.ModemStatus.SmsStatus = byObjsInfo[ix++];
                }
                catch
                {
                    sr.ModemStatus = null;
                    return false;
                }
            }
            return true;
        }

        #region null validity trace measues

        private List<MeterTrace> nullValTraceList = null;


        /// <summary>
        /// Il metodo aggiunge nella StrategyResult una misura fittizia con valore 0 e validità null.
        /// Questo serve per la gestione delle ripartenze. Così si evita di chiedere sempre dei dati 
        /// non presenti sul misuratore
        /// </summary>
        /// <param name="sr">la StrategyResult su cui agire</param>
        /// <param name="when">la data di riferimento a cui aggiungere la misura fittizia</param>
        /// <param name="outType">il tipo di dato: almeno inizialmente sarà PH, TH, QbH e Qm1h</param>
        /// <returns>true o false</returns>
        public virtual bool addNullValidityTrace(StrategyResult sr, DateTime when, OutType outType)
        {
            LoggerManager.GetInstance().Write(string.Format("Aggiungo alla lista una MeterTrace con data di riferimento {0}", when), LoggerLevel.Warning, LoggerTypes.TextFile);

            if (nullValTraceList == null)
            {
                nullValTraceList = new List<MeterTrace>();
            }

            bool retVal = false;
            if ((outType == OutType.PH) || (outType == OutType.TH) || (outType == OutType.QbH) || (outType == OutType.Qm1h))
            {
                MeterTrace meterTr = new MeterTrace();
                meterTr.DataRif = when;
                meterTr.DataS = DateTime.Now;
                meterTr.OraEstiva = when.IsDaylightSavingTime();
                meterTr.ShiftAttivo = false; //non posso saperlo
                meterTr.OFG = 6;
                meterTr.Diag = 0;
                meterTr.NEventi = 0;
                meterTr.Period = 1; //Non posso saperlo
                meterTr.Grandezza = outType;
                meterTr.ValoreTot = 0;
                meterTr.CheckTot = TMDeviceReadingValidity.Null;
                meterTr.FasciaTot = 0;
                meterTr.Valori = new double[25];
                meterTr.Check = new TMDeviceReadingValidity[25];
                for (int i = 0; i < 25; i++)
                {
                    meterTr.Check[i] = TMDeviceReadingValidity.Null;
                }
                meterTr.Fascia = new byte[25];
                //sr.Trace.Add(meterTr);
                nullValTraceList.Add(meterTr);
                retVal = true;
            }
            return retVal;
        }


        public virtual void addNullValidityTracesToSr(StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("Aggiungo alla StrategyResult {0} MeterTrace", nullValTraceList.Count), LoggerLevel.Information, LoggerTypes.TextFile);

            if (nullValTraceList != null)
            {
                sr.Trace.AddRange(nullValTraceList);
            }
        }

        public virtual void clearNullValidityTraceList()
        {
            if (nullValTraceList != null)
            {
                LoggerManager.GetInstance().Write(string.Format("Svuoto la lista dei MeterTrace", nullValTraceList.Count), LoggerLevel.Information, LoggerTypes.TextFile);
                nullValTraceList.Clear();
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("La lista dei MeterTrace è già vuota"), LoggerLevel.Information, LoggerTypes.TextFile);
            }
        }

        #endregion

    }
}
