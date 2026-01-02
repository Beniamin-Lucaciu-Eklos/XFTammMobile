using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Net;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV2_PF_EventDictionaries
    {
        public static Dictionary<byte, string> DictCodiciEventi;

        static CTRV2_PF_EventDictionaries()
        {
            if (DictCodiciEventi == null)
            {
                DictCodiciEventi = new Dictionary<byte, string>();

                DictCodiciEventi.Add(0x80, "(PF) Annullamento della procedura di configurazione");
                DictCodiciEventi.Add(0x81, "(PF) Guasto dell’apparato");
                DictCodiciEventi.Add(0x82, "(PF) Guasto del sensore di pressione");
                DictCodiciEventi.Add(0x83, "(PF) Guasto del sensore di temperatura");
                DictCodiciEventi.Add(0x84, "(PF) Cambiamento di stato a NON-CONFIGURATO");
                DictCodiciEventi.Add(0x85, "(PF) Cambiamento di stato a NORMALE");
                DictCodiciEventi.Add(0x86, "(PF) Cambiamento di stato a PROGRAMMAZIONE");
                DictCodiciEventi.Add(0x87, "(PF) Cambiamento di stato a MANUTENZIONE");
                DictCodiciEventi.Add(0x88, "(PF) Warm restart dell’apparato");
                DictCodiciEventi.Add(0x89, "(PF) Cold restart dell’apparato");
                DictCodiciEventi.Add(0x8D, "(PF) Accensione modem fallita");
                DictCodiciEventi.Add(0x8E, "(PF) Terminazione automa senza invio dati");
                DictCodiciEventi.Add(0x8F, "(PF) Reset tempo di vita nanopico");
                DictCodiciEventi.Add(0x9A, "(PF) Registro eventi al 90%");
            }
        }
    }

    public class CTRV2_PF_EventManager : CTR_EventManager
    {
        public override string GetEvDesc(byte byCode)
        {
            if (CTRV2_PF_EventDictionaries.DictCodiciEventi.ContainsKey(byCode))
                return CTRV2_PF_EventDictionaries.DictCodiciEventi[byCode];
            return base.GetEvDesc(byCode);
        }
    }

    public class Cartolina
    {
        //public string Causale { get; set; }  //Custom
        //public string Pdr { get; set; }
        public byte anno;
        public byte mese;
        public byte giorno;
        public byte giornoSett;
        public byte ora;
        public byte minuti;
        public byte secondi;
        public byte GMT;
        public byte periodo;
        public ushort DiagRid;
        //public ushort NEM { get; set; }
        //Qui potrei usare l'enumerativo StatoPDR, ma i valori non combaciano.
        //Adesso uso delle stringhe
        //??public string StatoDispositivo { get; set; }
        public TMDeviceReadingValidity TotVm_Check { get; set; }  //tot_vm
        public double TotVm { get; set; }                 //tot_vm
        public bool TotVmSkipped { get; set; }
        public TMDeviceReadingValidity TotVb_Check { get; set; }   //tot_vb
        public double TotVb { get; set; }                  //tot_vb
        public bool TotVbSkipped { get; set; }
        //public string AnagraficaCorrettore { get; set; }
        //public byte NC_Corr { get; set; }           //Custom
        //public AnagraficaDCE anagraficaDCE { get; set; }    //Custom
        //public ServerReferenceGroupEntry RifTelServer { get; set; }
        //public AnagraficaContatore anagraficaCONT { get; set; }
        //public byte NC_Met { get; set; }    //Custom          
        //public ushort PesoImpulsiVolMis { get; set; }
        //public uint DISCO { get; set; }    //Custom
        //public byte UOT { get; set; }    //Custom
        //public Georeferenziazione GEO { get; set; }
    }

    class CTRV2_PF_DataManager : CTRV2_DataManager
    {
        public CTRV2_PF_DataManager()
        {
            ctrEventManager = new CTRV2_PF_EventManager();
        }

        protected override bool EstraiDatiCustom(CtrPacket ctrPack, StrategyResult sr)
        {
            bool rc = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura custom ctrPack.byStruct = {1}", sr.CODUTE, ctrPack.byStruct), LoggerLevel.Debug, LoggerTypes.TextFile);

            if (ctrPack.byStruct == 0x80)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati cartolina", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                rc = EstraiDatiCartolina(ctrPack, sr);
            }
            else if (ctrPack.byStruct == 0x81)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura custom 0x81", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                rc = EstraiDati0x81(ctrPack, sr);
            }
            return rc;
        }

        private bool EstraiDatiCartolina(CtrPacket ctrPack, StrategyResult sr)
        {
            bool rc = false;
            byte[] byObjsInfo;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati cartolina", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            CTRV2Q_TableAnsw packDataV2 = new CTRV2Q_TableAnsw(ctrPack.packetData);

            byObjsInfo = packDataV2.getByTableInfoCopy();

            switch (ctrPack.byStruct)
            {
                case 0x80:
                    // Table Cartolina
                    rc = DatiTableCartolina(ctrPack.byChan, ctrPack.byStruct, byObjsInfo, sr);
                    break;

                default:
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} struttura custom dati 0x{1:x2} non gestita",
                        sr.CODUTE,
                        ctrPack.byStruct),
                        LoggerLevel.Warning, LoggerTypes.TextFile);
                    rc = false;
                    break;
            }
            return rc;
        }

        //Non si conoscono il nome e le specifiche di questa struttura. 
        //Si tenta una estrazione di dati sulla base di alcuni SMS ricevuti.
        private bool EstraiDati0x81(CtrPacket ctrPack, StrategyResult sr)
        {
            //bool rc = false;
            byte[] byObjsInfo;
            int index = 0;
            double? tempVal;

            MeterTrace meterQmTr = new MeterTrace();
            MeterTrace meterQbTr = new MeterTrace();

            meterQmTr.Channel = ctrPack.byChan;
            meterQbTr.Channel = ctrPack.byChan;

            meterQmTr.Grandezza = OutType.Qm1h;
            meterQbTr.Grandezza = OutType.QbH;

            meterQmTr.DataS = DateTime.Now;
            meterQbTr.DataS = DateTime.Now;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            //Uso questo tipo di oggetto im maniera un po' impropria, ma fa al caso mio
            CTRV2Q_TableAnsw packDataV2 = new CTRV2Q_TableAnsw(ctrPack.packetData);

            byObjsInfo = packDataV2.getByTableInfoCopy();
            byte[] byPDR = new byte[7];
            Array.Copy(byObjsInfo, index, byPDR, 0, 7);
            index = index + 7;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: PDR = {1}", sr.CODUTE, LogHelper.HexFormat(byPDR)), LoggerLevel.Debug, LoggerTypes.TextFile);

            meterQmTr.OFG = byObjsInfo[index++];
            meterQbTr.OFG = meterQmTr.OFG;

            byte[] byDiagRid = new byte[2];
            Array.Copy(byObjsInfo, index, byDiagRid, 0, 2);
            ushort usDiagRid = BitConverter.ToUInt16(byDiagRid, 0);
            meterQmTr.Diag = UintHelper.SwapUshort(usDiagRid);
            meterQbTr.Diag = meterQmTr.Diag;
            sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)meterQmTr.Diag);
            index = index + 2;

            //Salto 1 byte di cui non conosco il significato
            index = index + 1;

            byte[] byNem = new byte[2];
            Array.Copy(byObjsInfo, index, byNem, 0, 2);

            ushort usNem = BitConverter.ToUInt16(byNem, 0);
            meterQmTr.NEventi = UintHelper.SwapUshort(usNem);
            meterQbTr.NEventi = meterQmTr.NEventi;
            index = index + 2;

            byte anno = byObjsInfo[index++];
            byte mese = byObjsInfo[index++];
            byte giorno = byObjsInfo[index++];
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: anno: {1}  mese: {2}  giorno: {3}", sr.CODUTE, anno, mese, giorno), LoggerLevel.Debug, LoggerTypes.TextFile);

            if (CalendarHelper.isAValidDate((int)(2000 + anno), (int)mese, (int)giorno, 0, 0, 0))
            {
                DateTime datarif = new DateTime((int)(2000 + anno), (int)mese, (int)giorno);
                meterQmTr.DataRif = datarif;
                meterQbTr.DataRif = datarif;
            }
            else
            {
                LoggerManager.GetInstance().Write("Errore nella lettura della data", LoggerLevel.Warning, LoggerTypes.TextFile);
                return false;
            }

            //Totalizzatore QM_h
            //Metto il qualificatore del totalizzatore fisso a 0x02 perchè prevedo 2 cifre decimali, 
            //ed il campo totalizzatore è di 4 bytes con lo 00 in testa. Quindi il primo dei 4 bytes non 
            //è il qualificatore ma fa parte del valore.

            byte byTotQmHQlf = byObjsInfo[index + 8];
            byte[] byTotQmH = new byte[4];
            Array.Copy(byObjsInfo, index, byTotQmH, 0, 4);

            uint uiTotQmH = BitConverter.ToUInt32(byTotQmH, 0);

            uint nVal = UintHelper.SwapUint(uiTotQmH);
            tempVal = CTRBaseProtocol.QLFConvertVal(byTotQmHQlf, nVal, 4);
            double ValoreTot = tempVal.HasValue ? tempVal.Value : 0;
            meterQmTr.ValoreTot = ValoreTot;
            TMDeviceReadingValidity CheckTot = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(byTotQmHQlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
            meterQmTr.CheckTot = CheckTot;

            //Inutile mettere la gestione della fascia su un qualificatore che mi sono inventato io
            byte FasciaTot = CTRBaseProtocol.QLFGetFascia(byTotQmHQlf);
            meterQmTr.FasciaTot = FasciaTot;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: byTotQmHQlf: {1}", sr.CODUTE, byTotQmHQlf), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: CheckTot: {1}", sr.CODUTE, CheckTot.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: ValoreTot: {1}", sr.CODUTE, ValoreTot), LoggerLevel.Debug, LoggerTypes.TextFile);
            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: FasciaTot: {1}", sr.CODUTE, FasciaTot), LoggerLevel.Debug, LoggerType.TextFile);
            index = index + 4;


            //Totalizzatore QbH
            //Metto il qualificatore del totalizzatore fisso a 0x02 perchè prevedo 2 cifre decimali, 
            //ed il campo totalizzatore è di 4 bytes con lo 00 in testa. Quindi il primo dei 4 bytes non 
            //è il qualificatore ma fa parte del valore.

            byte byTotQbHQlf = byTotQmHQlf;
            byte[] byTotQbH = new byte[4];
            Array.Copy(byObjsInfo, index, byTotQbH, 0, 4);

            uint uiTotQbH = BitConverter.ToUInt32(byTotQbH, 0);

            nVal = UintHelper.SwapUint(uiTotQbH);
            tempVal = CTRBaseProtocol.QLFConvertVal(byTotQbHQlf, nVal, 4);
            ValoreTot = tempVal.HasValue ? tempVal.Value : 0;
            meterQbTr.ValoreTot = ValoreTot;
            CheckTot = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(byTotQbHQlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
            meterQbTr.CheckTot = CheckTot;

            //Inutile mettere la gestione della fascia su un qualificatore che mi sono inventato io
            FasciaTot = CTRBaseProtocol.QLFGetFascia(byObjsInfo[index]);
            meterQbTr.FasciaTot = FasciaTot;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: byTotQbHQlf: {1}", sr.CODUTE, byTotQbHQlf), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: CheckTot: {1}", sr.CODUTE, CheckTot.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: ValoreTot: {1}", sr.CODUTE, ValoreTot), LoggerLevel.Debug, LoggerTypes.TextFile);
            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione dati struttura 0x81: FasciaTot: {1}", sr.CODUTE, FasciaTot), LoggerLevel.Debug, LoggerType.TextFile);
            index = index + 4;

            //Salto 6 bytes di cui non conosco il significato
            index = index + 6;

            //Prima trace dei Qm_h
            //Validita[] arrayCheck = new Validita[25];
            //double[] arrayValori = new double[25];
            //byte[] arrayFascia = new byte[25];
            meterQmTr.Check = new TMDeviceReadingValidity[25];
            meterQmTr.Fascia = new byte[25];
            meterQmTr.Valori = new double[25];
            uint j = (uint)index;
            uint i = 0;
            for (i = 0, j = (uint)index; i < 25; i++, j += 2)
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTraceC(meterTr, i, nDimArrayVal);

                byte qlf = byObjsInfo[j];
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, 1);
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 1);
                meterQmTr.Valori[i + daylightSavingFixer] = tempVal.HasValue ? tempVal.Value : 0;
                meterQmTr.Check[i + daylightSavingFixer] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterQmTr.Fascia[i + daylightSavingFixer] = CTRBaseProtocol.QLFGetFascia(qlf);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3} Valore={4}",
                        sr.CODUTE,
                        i + daylightSavingFixer,
                        meterQmTr.Check[i + daylightSavingFixer],
                        meterQmTr.Fascia[i + daylightSavingFixer],
                        meterQmTr.Valori[i + daylightSavingFixer]
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            //Seconda trace dei QbH
            //arrayCheck = new Validita[25];
            //arrayValori = new double[25];
            //arrayFascia = new byte[25];
            meterQbTr.Check = new TMDeviceReadingValidity[25];
            meterQbTr.Fascia = new byte[25];
            meterQbTr.Valori = new double[25];
            for (i = 0, j = (uint)index; i < 25; i++, j += 2)
            {
                int daylightSavingFixer = 0; //GetDaylightSavingFixerForTraceC(meterTr, i, nDimArrayVal);

                byte qlf = byObjsInfo[j];
                nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, 1);
                tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, 1);
                meterQbTr.Valori[i + daylightSavingFixer] = tempVal.HasValue ? tempVal.Value : 0;
                meterQbTr.Check[i + daylightSavingFixer] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                meterQbTr.Fascia[i + daylightSavingFixer] = CTRBaseProtocol.QLFGetFascia(qlf);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori precedenti : Dest={1:x2} Check={2} Fascia={3} Valore={4}",
                        sr.CODUTE,
                        i + daylightSavingFixer,
                        meterQbTr.Check[i + daylightSavingFixer],
                        meterQbTr.Fascia[i + daylightSavingFixer],
                        meterQbTr.Valori[i + daylightSavingFixer]
                    ), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            sr.Trace.Add(meterQmTr);
            sr.Trace.Add(meterQbTr);
            return true;
        }

        private bool DatiTableCartolina(byte byChan, byte byStruct, byte[] tableData, StrategyResult sr)
        {
            TableCartolinaIDSizeTuple[] valueDefs = new TableCartolinaIDSizeTuple[]
            {
                new TableCartolinaIDSizeTuple(TableCartolinaID.Causale, 1, false), //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaID.Pdr, 7, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.DataOra, 9, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.DiagRid, 2, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.NEM, 2, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.StatoDisp, 1, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.TotVm, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaID.TotVb, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaID.AN_Corr, 20, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.NC_cor, 1, false),  //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaID.AN_DCE, 10, false),  //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaID.RifTelSer1, 21, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.AN_Cont, 23, false),
                new TableCartolinaIDSizeTuple(TableCartolinaID.NC_met, 1, false),  //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaID.IMP_Vm, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaID.DISCO, 4, false),   //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaID.UOT, 1, false),     //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaID.GEO, 9, false)
            };

            return DatiTableCartolina(byChan, byStruct, tableData, valueDefs, sr);
        }


        private bool DatiTableCartolina(byte byChan, byte byStruct, byte[] tableData, TableCartolinaIDSizeTuple[] valueDefs, StrategyResult sr)
        {
            byte ix = 0;
            Cartolina cartolina = new Cartolina();
            cartolina.TotVmSkipped = false; //inutile
            cartolina.TotVbSkipped = false; //inutile

            //Con questo sistema pero' non mi accorgo se gli oggetti della table arrivano nel giusto ordine
            foreach (TableCartolinaIDSizeTuple spc in valueDefs)
            {
                AssignFieldOfTableCartolina(tableData, ref ix, spc, sr, cartolina);
            }

            //Riporto la diagnostica nella MeterInfo
            sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)cartolina.DiagRid);

            //Creo i MeterReading
            if (cartolina.TotVbSkipped == true)
            {
                MeterReading totVbMeterRd = new MeterReading();
                totVbMeterRd.Channel = 0;
                totVbMeterRd.Valore = cartolina.TotVm;
                totVbMeterRd.Check = cartolina.TotVm_Check;
                totVbMeterRd.Timestamp = new DateTime(DateTime.Today.Year, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, 0, DateTimeKind.Unspecified); //Ipotizzo che l'orario riportatodal meter sia lo stesso del TimeZoneInfo del luogo                
                totVbMeterRd.Grandezza = OutType.TotVb;

                sr.Letture.Add(totVbMeterRd);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} MeterReading dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(totVbMeterRd)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Qualificatore = FF, lettura skippata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            if (cartolina.TotVmSkipped == true)
            {
                MeterReading totVmMeterRd = new MeterReading();
                totVmMeterRd.Channel = 0;
                totVmMeterRd.Valore = cartolina.TotVb;
                totVmMeterRd.Check = cartolina.TotVb_Check;
                totVmMeterRd.Timestamp = new DateTime(DateTime.Today.Year, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, 0, DateTimeKind.Unspecified);
                totVmMeterRd.Grandezza = OutType.TotVm;

                sr.Letture.Add(totVmMeterRd);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} MeterReading dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(totVmMeterRd)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Qualificatore = FF, lettura skippata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return true;
        }


        protected new bool InbaoundDataCPGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData = new InboundData();

                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Month = byObjsInfo[ix];
                    ix += 2;
                    ((TerminaleExtraInfo)sr.InternalInfo).inboundData.Delay = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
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


        private void AssignFieldOfTableCartolina(byte[] tableData, ref byte ix, TableCartolinaIDSizeTuple spc, StrategyResult sr, Cartolina cartolina)
        {
            switch (spc.Position)
            {
                case TableCartolinaID.Causale:
                    byte causale = tableData[ix++];
                    string strCausale = string.Empty;
                    switch (causale)
                    {
                        case 1:
                            strCausale = "START: nuovo impianto";
                            break;

                        case 2:
                            strCausale = "START: impianto modificato";
                            break;

                        case 99:
                            //indica la fine del'impianto attuale a causa di una modifica.
                            strCausale = "END: impianto modificato";
                            break;

                        case 100:
                            strCausale = "END: eliminazione dell'impiando";
                            break;

                        case 110:
                            strCausale = "ALIGN: allineamento totalizzatori";
                            break;

                        case 111:
                            strCausale = "ALIGN: sostituzione PICO";
                            break;

                        case 112:
                            strCausale = "ALIGN: sostituzione SIM";
                            break;

                        case 113:
                            strCausale = "ALIGN: sostituzione BATTERIA";
                            break;

                        case 114:
                            strCausale = "ALIGN: verifica metrologica";
                            break;
                    }
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} meterTabCart.Causale = {1}", sr.CODUTE, strCausale), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                //C.0.0
                case TableCartolinaID.Pdr:
                    byte[] byPdr = new byte[7];
                    string strPdr = string.Empty;
                    for (int i = 0; i < 7; ++i)
                    {
                        byPdr[i] = tableData[ix++];
                    }
                    strPdr = StringByteHelper.ByteArrayToString(byPdr);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. PDR in cartolina = {1}", sr.CODUTE, strPdr), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                //8.0.0
                case TableCartolinaID.DataOra:
                    {
                        //Questo potrei metterlo nel processa...
                        cartolina.anno = tableData[ix++];
                        cartolina.mese = tableData[ix++];
                        cartolina.giorno = tableData[ix++];
                        cartolina.giornoSett = tableData[ix++];
                        cartolina.ora = tableData[ix++];
                        cartolina.minuti = tableData[ix++];
                        cartolina.secondi = tableData[ix++];
                        cartolina.GMT = tableData[ix++];
                        cartolina.periodo = tableData[ix++];
                        //DateTime DataS = new DateTime(anno + 2000, mese, giorno, ora, minuti, secondi);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. Data&OraL: anno = {1},  mese = {2},  giorno = {3},  ora = {4},  minuti = {5},  secondi = {6}",
                            sr.CODUTE, cartolina.anno, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, cartolina.secondi), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    break;

                //12.2.0
                case TableCartolinaID.DiagRid:
                    //la diagnostica ridotta va riportata nella sr.MeterInfo.
                    ushort DiagRid = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    ix += 2;
                    //Riporto la diagnostica nella MeterInfo
                    sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)DiagRid);
                    break;

                //10.1.0
                case TableCartolinaID.NEM:
                    ushort NEM = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. NEM = {1}", sr.CODUTE, NEM), LoggerLevel.Debug, LoggerTypes.TextFile);
                    ix += 2;
                    break;

                //12.0.0
                case TableCartolinaID.StatoDisp:
                    byte stato = tableData[ix++];
                    string strStato = string.Empty;
                    switch (stato)
                    {
                        //i valori dell'enumerativo StatoPDR non 
                        //corrispondono a quelli del CTRV2 quindi non li uso
                        case 0:
                            //da configurare
                            strStato = "Da configurare";
                            break;

                        case 1:
                            //normale
                            strStato = "Normale";
                            break;

                        case 2:
                            //in manutenzione
                            strStato = "In manutenzione";
                            break;

                        case 3:
                            //in configurazione
                            strStato = "In configurazione";
                            break;

                    }
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. meterTabCart.StatoDispositivo = {1}",
                        sr.CODUTE, strStato), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                //2.0.0
                case TableCartolinaID.TotVm:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;

                            double? tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, spc.Size);
                            double valore = spc.WithQualifier ? tempVal.HasValue ? tempVal.Value : 0 : uiVal;
                            TMDeviceReadingValidity Validita = !tempVal.HasValue ? TMDeviceReadingValidity.Null : spc.WithQualifier ? (CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido) : TMDeviceReadingValidity.Ok;

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. Dest={1} Check={2} Valore={3}",
                                sr.CODUTE, spc.Position, Validita, valore), LoggerLevel.Debug, LoggerTypes.TextFile);

                            cartolina.TotVm_Check = Validita;
                            cartolina.TotVm = valore;
                        }
                        else
                        {
                            cartolina.TotVmSkipped = true;
                        }
                    }
                    break;

                //2.1.0
                case TableCartolinaID.TotVb:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;

                            double? tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, spc.Size);
                            double valore = spc.WithQualifier ? tempVal.HasValue ? tempVal.Value : 0 : uiVal;
                            TMDeviceReadingValidity Validita = !tempVal.HasValue ? TMDeviceReadingValidity.Null : spc.WithQualifier ? (CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido) : TMDeviceReadingValidity.Ok;

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. Dest={1} Check={2} Valore={3}",
                                sr.CODUTE, spc.Position, Validita, valore), LoggerLevel.Debug, LoggerTypes.TextFile);

                            cartolina.TotVb_Check = Validita;
                            cartolina.TotVb = valore;
                        }
                        else
                        {
                            cartolina.TotVbSkipped = true;
                        }
                    }
                    break;

                //C.2.1
                case TableCartolinaID.AN_Corr:
                    {
                        char[] tipoCharArray = new char[4];
                        for (int i = 0; i < 4; i++)
                        {
                            tipoCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }

                        char[] matricolaCharArray = new char[16];
                        for (int i = 0; i < 16; i++)
                        {
                            matricolaCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }
                        String tipo = new String(tipoCharArray);
                        String matricola = new String(matricolaCharArray);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_Corr, meterTabCart.AnagraficaCorrettore: tipo = {1}, matricola = {2}",
                            sr.CODUTE, tipo, matricola), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    break;

                //8C.2.1 //Custom Numero di cifre del CORRETTORE
                case TableCartolinaID.NC_cor:
                    byte numCifreCorr = tableData[ix++];
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. NC_Cor, Numero di cifre del correttore = {1}",
                        sr.CODUTE, numCifreCorr), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                //8C.2.2 //Custom
                case TableCartolinaID.AN_DCE: //Custom
                    {
                        //AnagraficaDCE anagraficaDCE = new AnagraficaDCE();
                        char[] tipoCharArray = new char[3];
                        for (int i = 0; i < 3; i++)
                        {
                            tipoCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }
                        string tipo = new String(tipoCharArray);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.tipo = {1}",
                            sr.CODUTE, tipo), LoggerLevel.Debug, LoggerTypes.TextFile);

                        byte tmpAnno = tableData[ix++];
                        byte anno = (byte)(tmpAnno & 0x7F);

                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.anno = {1}",
                            sr.CODUTE, anno), LoggerLevel.Debug, LoggerTypes.TextFile);

                        byte MSB = (byte)(tmpAnno & 0x80);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_DCE MSB = {1}",
                            sr.CODUTE, MSB), LoggerLevel.Debug, LoggerTypes.TextFile);


                        ushort progressivo = (ushort)((UintHelper.ByteArrToUInt(tableData, ix, 2) * 2) + MSB);
                        ix += 2;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.progressivo = {1}",
                            sr.CODUTE, progressivo), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    break;

                //E.2.1
                case TableCartolinaID.RifTelSer1:
                    {
                        byte tipo = tableData[ix++];
                        byte[] bytesIpAddress = new byte[4];
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. RifTelSer: tipo = {1}",
                            sr.CODUTE, tipo), LoggerLevel.Debug, LoggerTypes.TextFile);

                        if (tipo == 3)
                        {
                            string NumTel = Encoding.ASCII.GetString(tableData, ix, 14).Replace('\0', ' ').Trim();
                            ix += 14;
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.NumTel = {1}",
                                sr.CODUTE, NumTel), LoggerLevel.Debug, LoggerTypes.TextFile);

                            Array.Copy(tableData, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                            string IPaddress = new IPAddress(bytesIpAddress).ToString();
                            ix += 4;
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.IP = {1}",
                                sr.CODUTE, IPaddress), LoggerLevel.Debug, LoggerTypes.TextFile);

                            string Porta = UintHelper.ByteArrToUInt(tableData, ix, 2).ToString(CultureInfo.InvariantCulture);
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.Porta = {1}",
                                sr.CODUTE, Porta), LoggerLevel.Debug, LoggerTypes.TextFile);
                            ix += 2;
                        }
                        else
                        {
                            ix += 20;
                        }
                    }
                    break;

                //C.2.0
                case TableCartolinaID.AN_Cont:
                    {
                        char[] tipoCharArray = new char[4];
                        for (int i = 0; i < 4; i++)
                        {
                            tipoCharArray[i] = Convert.ToChar(tableData[ix++]);
                            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina caso AN_Cont: tipoCharArray[{1}] = {2}", 
                            //    sr.CODUTE, i, tipoCharArray[i]), LoggerLevel.Debug, LoggerType.TextFile);
                        }

                        uint calibro = UintHelper.ByteArrToUInt(tableData, ix, 3);
                        ix += 3;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_Cont: calibro = {1}",
                            sr.CODUTE, calibro), LoggerLevel.Debug, LoggerTypes.TextFile);

                        char[] matricolaCharArray = new char[16];
                        for (int i = 0; i < 16; i++)
                        {
                            matricolaCharArray[i] = Convert.ToChar(tableData[ix++]);
                            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina caso AN_Cont: matricolaCharArray[{1}] = {2}", 
                            //    sr.CODUTE, i, matricolaCharArray[i]), LoggerLevel.Debug, LoggerType.TextFile);
                        }

                        string tipo = new String(tipoCharArray);
                        string matricola = new String(matricolaCharArray);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_Cont: tipo = {1}", sr.CODUTE, tipo), LoggerLevel.Debug, LoggerTypes.TextFile);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. AN_Cont: matricola = {1}", sr.CODUTE, matricola), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    break;

                //8C.2.0  //Custom Numero di cifre del CONTATORE
                case TableCartolinaID.NC_met:
                    byte numCifCont = tableData[ix++];
                    break;

                //13.7.1
                case TableCartolinaID.IMP_Vm:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;

                            double? tempVal = CTRBaseProtocol.QLFConvertVal(qlf, uiVal, spc.Size);
                            double valore = spc.WithQualifier ? tempVal.HasValue ? tempVal.Value : 0 : uiVal;
                            TMDeviceReadingValidity Validita = !tempVal.HasValue ? TMDeviceReadingValidity.Null : spc.WithQualifier ? (CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido) : TMDeviceReadingValidity.Ok;

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. Dest={1} Check={2} Valore={3}",
                                sr.CODUTE, spc.Position, Validita, valore), LoggerLevel.Debug, LoggerTypes.TextFile);

                            //TotalizzatoreVolumiCondTermRifCheck = Validita;
                            ushort PesoImpulsiVolMis = (ushort)valore;
                        }
                    }
                    //meterTabCart.PesoImpulsiVolMis = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 3);
                    //ix += 3;
                    break;

                //97.0.0 //Custom
                case TableCartolinaID.DISCO:
                    uint DISCO = UintHelper.ByteArrToUInt(tableData, ix, 4);
                    ix += 3;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. DISCO = {1}", sr.CODUTE, DISCO), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                //97.0.1 Custom
                case TableCartolinaID.UOT:
                    byte UOT = tableData[ix++];
                    break;

                //C.0.5
                case TableCartolinaID.GEO:
                    ushort latitudine = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 3);
                    ix += 3;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. GEO meterTabCart.GEO.latitudine = {1}",
                        sr.CODUTE, latitudine), LoggerLevel.Debug, LoggerTypes.TextFile);

                    uint longitudine = UintHelper.ByteArrToUInt(tableData, ix, 4);
                    ix += 4;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. GEO meterTabCart.GEO.longitudine = {1}",
                        sr.CODUTE, longitudine), LoggerLevel.Debug, LoggerTypes.TextFile);

                    ushort altimetria = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    ix += 2;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati cartolina. GEO meterTabCart.GEO.altimetria = {1}",
                        sr.CODUTE, altimetria), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;
            }
        }

        public class TableCartolinaIDSizeTuple
        {
            public TableCartolinaID Position { get; private set; }
            public byte Size { get; private set; }
            public bool WithQualifier { get; private set; }

            public TableCartolinaIDSizeTuple(TableCartolinaID p, byte s, bool wq)
            {
                Position = p;
                Size = s;
                WithQualifier = wq;
            }
        }

        public enum TableCartolinaID
        {
            Causale, //Custom 8F.6.0
            Pdr,
            DataOra,
            DiagRid,
            NEM,
            StatoDisp,
            TotVm,
            TotVb,
            AN_Corr,
            NC_cor, //Custom 8C.2.1
            AN_DCE, //Custom 8C.2.2
            RifTelSer1,
            AN_Cont,
            NC_met, //Custom 8C.2.0
            IMP_Vm,
            DISCO,  //Custom  97.0.0
            UOT,    //Custom  97.0.1
            GEO
        };



        public bool EstraiTotVmeG(CtrPacket answPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            ushort wObjId = 0;
            uint nVal, nValLen;
            int nDimArrayVal;
            double? tempVal;

            if (answPack.byStruct == (byte)CTRStruct.Trace)
            {
                CTRV2Q_TraceAnsw traceAnswer = new CTRV2Q_TraceAnsw(answPack.packetData);

                DateTime traceAnswerDataStart;
                if (CalendarHelper.isAValidDate(traceAnswer.byDataStartA + 2000, traceAnswer.byDataStartM, traceAnswer.byDataStartG, 0, 0, 0))
                {
                    traceAnswerDataStart = new DateTime(traceAnswer.byDataStartA + 2000, traceAnswer.byDataStartM, traceAnswer.byDataStartG);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella lettura della data RIF", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} traceAnswerDataStart = {1}", sr.CODUTE, traceAnswerDataStart.ToString()), LoggerLevel.Warning, LoggerTypes.TextFile);

                byObjsInfo = traceAnswer.getByObjsInfoCopy();
                wObjId = UintHelper.SwapUshort(traceAnswer.wIdObj);
                CTRObjProps objProps = CTRObjsInfo.GetObjProps(wObjId);
                if (objProps == null)
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} oggetto {1:x4} non trovato", sr.CODUTE, wObjId), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }

                nValLen = (uint)objProps.valLength;
                nDimArrayVal = traceAnswer.byNRecords;  //Sarà sempre 1!!

                TMDeviceReadingValidity[] checkArray = new TMDeviceReadingValidity[nDimArrayVal];

                byte[] fascia = new byte[nDimArrayVal];
                double[] Valori = new double[nDimArrayVal];

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} numero di valori: {1}", sr.CODUTE, nDimArrayVal), LoggerLevel.Debug, LoggerTypes.TextFile);

                for (uint i = 0, j = 0; i < nDimArrayVal; i++, j += (nValLen + 1))
                {
                    byte qlf = byObjsInfo[j];
                    nVal = UintHelper.ByteArrToUInt(byObjsInfo, j + 1, nValLen);
                    tempVal = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
                    Valori[i] = tempVal.HasValue ? tempVal.Value : 0;
                    checkArray[i] = !tempVal.HasValue ? TMDeviceReadingValidity.Null : CTRBaseProtocol.QLFGetValidatore(qlf) == 0 ? TMDeviceReadingValidity.Ok : TMDeviceReadingValidity.Invalido;
                    fascia[i] = CTRBaseProtocol.QLFGetFascia(qlf);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dei valori di TotVmeG : Dest={1:x2} Check={2} Fascia={3:x2} Valore={4}",
                            sr.CODUTE, i, checkArray[i], fascia[i], Valori[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
                }

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} traceAnswerDataStart = {1}", sr.CODUTE, traceAnswerDataStart.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
                foreach (MeterTrace mt in sr.Trace)
                {
                    if (mt.Grandezza == OutType.PH)
                    {
                        if (mt.DataRif == traceAnswerDataStart)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} sostituisco checkTot = {1}, valoreTot = {2} nella meterTrace PH per il giorno {3}", sr.CODUTE, checkArray[0], Valori[0], traceAnswerDataStart.ToString()), LoggerLevel.Debug, LoggerTypes.TextFile);
                            mt.CheckTot = checkArray[0];
                            mt.ValoreTot = Valori[0];
                        }
                    }
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Struttura sbagliata: la struttura 0x{1:x2} non è una TRACE_C", sr.CODUTE, answPack.byStruct),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
            }
            return true;
        }



        protected override void DatiGetFromBuffer(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: objectId = {1}", sr.CODUTE, DescrizioneCTR((ushort)objectId)), LoggerLevel.Debug, LoggerTypes.TextFile);
            switch (objectId)
            {
                case CTRObj.TotVmePf:
                    DatiMeterInfoGet_TotVmePf(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.ModemStatus:
                    StatoModemGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CTRObj.InboundDataCommunicationParameters:
                    InbaoundDataCPGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        protected void DatiMeterInfoGet_TotVmePf(CTRObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo: objectId = {1}", sr.CODUTE, DescrizioneCTR((ushort)objectId)), LoggerLevel.Debug, LoggerTypes.TextFile);
            MeterReading meterRd = ExtractBinaryReading(CTRObjsInfo.GetObjProps(objectId), qlf, byTypeAtt, byObjsInfo, ref ix);
            DatiGet_TotVmePf(meterRd, sr);
        }

        private void DatiGet_TotVmePf(MeterReading meterRd, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            //Tra tutte le meterTrace cerco quella del PH
            foreach (MeterTrace trace in sr.Trace)
            {
                //Nella MeterRd non ho la datarif, quindi devo trovare un altro modo per rintracciare la trace PH in cui sostituire il totalizzatore. 
                //Potrei semplicemente sostituirlo in tutte le trace PH del mese corrente che hanno checkTot == Validita.Null.
                //Infatti se la trace non è del mese corrente non faccio nemmeno la query register di cui adesso sto gestendo la risposta, e tale risposta
                //va bene per tutte le trace del mese corrente, quindi posso sostituirla a tutte quelle che hanno checkTot == Validita.Null. 
                //Alle altre lo ho già sostituito in altro modo

                ////Debug
                //if (trace.Grandezza == OutType.PH)
                //{
                //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} currTrace.DataRif.Month = {1}, currTrace.DataRif.Day = {2}, currTrace.CheckTot = {3}", 
                //        sr.CODUTE, trace.DataRif.Month, trace.DataRif.Day, trace.CheckTot), LoggerLevel.Debug, LoggerType.TextFile);
                //}
                ////Debug

                if ((trace.Grandezza == OutType.PH) &&
                    (trace.DataRif.Year == DateTime.Today.Year) &&
                    (trace.DataRif.Month == DateTime.Today.Month) &&
                    (trace.CheckTot == TMDeviceReadingValidity.SkipSavingForBug))
                {
                    //Ho trovato la trace si cui mettere il valore
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho trovato la trace si cui mettere il valore: Datarif = {1}. Al momento il totalizzatore vale {2}", sr.CODUTE, trace.DataRif.ToString(), trace.ValoreTot),
                        LoggerLevel.Debug, LoggerTypes.TextFile);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sostituisco col valore {1} e check {2}", sr.CODUTE, meterRd.Valore, meterRd.Check),
                        LoggerLevel.Debug, LoggerTypes.TextFile);
                    trace.ValoreTot = (double)meterRd.Valore;
                    trace.CheckTot = meterRd.Check;
                }
            }
            return;
        }




        //--------------------------  PROCESS DEI DATI  --------------------------//

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Format("Evento custom 0x{0:X2} Fiorentini V2", eventCode);
        }

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //Meglio non usare le funzioni generiche perchè i valori cambiano da versione a versione
            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieAutonomiaResidua);
            //uint nValLen = (uint)objProps.valLength;

            uint nValLen = 3;
            uint nVal;

            //Batteria Principale
            if (byObjsInfo[ix] >= 128)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Valore del tempo residuo negativo: metto 0", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                for (uint i = 0; i < nValLen; i++)
                {
                    byObjsInfo[ix + i] = 0;
                }
            }
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge3 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge3: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);

            //Batteria secondaria
            if (byObjsInfo[ix] >= 128)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Valore del tempo residuo negativo: metto 0", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                for (uint i = 0; i < nValLen; i++)
                {
                    byObjsInfo[ix + i] = 0;
                }
            }
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.MeterInfo.BatteryCharge4 = CTRBaseProtocol.QLFConvertVal(qlf, nVal, nValLen);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} BatteryCharge4: qlf={1} nVal={2} nValLen={3}", sr.CODUTE, qlf, nVal, nValLen), LoggerLevel.Debug, LoggerTypes.TextFile);
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} dump:\r\n{1}", sr.CODUTE, LogHelper.DumpObject(sr.MeterInfo)), LoggerLevel.Debug, LoggerTypes.TextFile);
            return true;
        }

        //Questo estrae i dati per il backup delle entry della tabella dei riferimenti del SAC
        public bool EstraiDatiRifSacPreDwld(CtrPacket smsPack, StrategyResult sr, ref byte[][] rifTelSacTable)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;
            ushort wObjId = 0;
            byte qlf = 0;

            CTRV2Q_RegAnsw packDataV2 = new CTRV2Q_RegAnsw(smsPack.packetData);

            byNumObj = packDataV2.byNObjs;
            byTypeAtt = packDataV2.byTypeAttr;
            byObjsInfo = packDataV2.getByObjsInfoCopy();
            uint index = 0;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} byNumObj = {1}", sr.CODUTE, byNumObj), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (int i = 0; i < byNumObj; i++)
            {
                wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, index, 2);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione valore dell'oggetto 0x{1:x2}", sr.CODUTE, wObjId), LoggerLevel.Debug, LoggerTypes.TextFile);
                index += 2;
                qlf = byObjsInfo[index++];

                //Mi copio solo il valore: il qualificatore non mi serve quindi copio 21 bytes
                if ((wObjId >= (ushort)CTRObj.RifTelSAC1) && (wObjId <= (ushort)CTRObj.RifTelSAC8))
                {
                    rifTelSacTable[i] = new byte[21];
                    Array.Copy(byObjsInfo, (int)index, rifTelSacTable[i], 0, 21);
                    index += 21;
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} L'oggetto non e' un riferimento del SAC", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }
            }

            return true;
        }

        //PER DEBUG
        public bool EstraiDatiDwldCommParams(CtrPacket smsPack, StrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            byte byTypeAtt;
            ushort wObjId = 0;
            byte qlf = 0;
            byte[] data = new byte[5];

            CTRV2Q_RegAnsw packDataV2 = new CTRV2Q_RegAnsw(smsPack.packetData);

            byNumObj = packDataV2.byNObjs;
            byTypeAtt = packDataV2.byTypeAttr;
            byObjsInfo = packDataV2.getByObjsInfoCopy();
            uint index = 0;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} byNumObj = {1}", sr.CODUTE, byNumObj), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (int i = 0; i < byNumObj; i++)
            {
                wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, index, 2);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} estrazione valore dell'oggetto 0x{1:x2}", sr.CODUTE, wObjId), LoggerLevel.Debug, LoggerTypes.TextFile);
                index += 2;
                qlf = byObjsInfo[index++];

                LoggerManager.GetInstance().Write(string.Format("PDR:{0} qlf = {1}", sr.CODUTE, qlf), LoggerLevel.Debug, LoggerTypes.TextFile);


                if (wObjId == (ushort)CTRObj.TOSes0)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        data[j] = byObjsInfo[index++];
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} caso Toses0 data[{1}] = {2}", sr.CODUTE, j, data[j]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }

                    //Solo per log
                    uint TOses_0 = (uint)(data[0] << 16) + (uint)(data[1] << 8) + (uint)data[2];
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Toses0 = {1}", sr.CODUTE, TOses_0), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
                else if (wObjId == (ushort)CTRObj.CallDataCenterForDataStrategy)
                {
                    data[3] = byObjsInfo[index++];
                    data[4] = byObjsInfo[index++];
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} caso CallDataCenterForDataStrategy data[3] = {1}", sr.CODUTE, data[3]), LoggerLevel.Debug, LoggerTypes.TextFile);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} caso CallDataCenterForDataStrategy data[4] = {1}", sr.CODUTE, data[4]), LoggerLevel.Debug, LoggerTypes.TextFile);

                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} L'oggetto non e' uno di quelli gestiti in questo metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    return false;
                }
            }
            return true;
        }

        protected override bool PINGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, StrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ix += 1;
                    byte[] interestingBytes = new byte[6];
                    Array.Copy(byObjsInfo, ix, interestingBytes, 0, 6);

                    int last0index = 0;
                    for (int i = interestingBytes.Length - 1; i < interestingBytes.Length; i--)
                    {
                        if (interestingBytes[i] == 0)
                            last0index = i;
                        else
                            break;
                    }
                    ((TerminaleExtraInfo)sr.InternalInfo).PIN = Encoding.ASCII.GetString(interestingBytes, 0, last0index).Trim();
                    ix += 6;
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
    }
}
