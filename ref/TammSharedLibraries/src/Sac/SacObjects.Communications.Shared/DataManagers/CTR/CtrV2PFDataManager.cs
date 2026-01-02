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
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV2PfEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrPfCustomEventCodes;

        static CtrV2PfEventDictionaries()
        {
            if (CtrPfCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrPfCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x80] = new EgId.EInfoBase("(PF) Annullamento della procedura di configurazione", EventStartEnd.NonDefinito),
                    [0x81] = new EgId.EInfoBase("(PF) Guasto dell’apparato", EventStartEnd.NonDefinito),
                    [0x82] = new EgId.EInfo("(PF) Guasto del sensore di pressione", EventStartEnd.NonDefinito, EgId.GuastoSensorePressione),
                    [0x83] = new EgId.EInfo("(PF) Guasto del sensore di temperatura", EventStartEnd.NonDefinito, EgId.GuastoSensoreTemperatura),
                    [0x84] = new EgId.EInfoBase("(PF) Cambiamento di stato a NON-CONFIGURATO", EventStartEnd.NonDefinito),
                    [0x85] = new EgId.EInfoBase("(PF) Cambiamento di stato a NORMALE", EventStartEnd.NonDefinito),
                    [0x86] = new EgId.EInfoBase("(PF) Cambiamento di stato a PROGRAMMAZIONE", EventStartEnd.NonDefinito),
                    [0x87] = new EgId.EInfoBase("(PF) Cambiamento di stato a MANUTENZIONE", EventStartEnd.NonDefinito),
                    [0x88] = new EgId.EInfo("(PF) Warm restart dell’apparato", EventStartEnd.NonDefinito, EgId.WarmRestart),
                    [0x89] = new EgId.EInfo("(PF) Cold restart dell’apparato", EventStartEnd.NonDefinito, EgId.ColdRestart),
                    [0x8D] = new EgId.EInfoBase("(PF) Accensione modem fallita", EventStartEnd.NonDefinito),
                    [0x8E] = new EgId.EInfoBase("(PF) Terminazione automa senza invio dati", EventStartEnd.NonDefinito),
                    [0x8F] = new EgId.EInfoBase("(PF) Reset tempo di vita nanopico", EventStartEnd.NonDefinito),
                    [0x9A] = new EgId.EInfo("(PF) Registro eventi al 90%", EventStartEnd.NonDefinito, EgId.RegistroEventi90)
                };

                CtrPfCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrPfCustomEventCodes);
            }
        }
    }

    public class CtrV2PfEventManager : CtrEventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV2PfEventDictionaries.CtrPfCustomEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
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
        //Adesso uso delle stringhe
        //??public string StatoDispositivo { get; set; }
        public ValidityCheck TotVm_Check { get; set; }  //tot_vm
        public double TotVm { get; set; }                 //tot_vm
        public bool TotVmSkipped { get; set; }
        public ValidityCheck TotVb_Check { get; set; }   //tot_vb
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

    public class CtrV2PfDataManager : CtrV2DataManager
    {
        public CtrV2PfDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV2PfEventManager();
        }

        protected override void DatiGetFromBuffer(CtrObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            switch (objectId)
            {
                case CtrObj.CustomA004Object:
                    ModemStatusGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                default:
                    base.DatiGetFromBuffer(objectId, byChannel, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
            }
        }

        ////Nel CTRV8 l'oggetto E.3.1 è fatto così:
        //// * 1 byte per il tipo
        //// * 14 bytes in cui possono esserci numero telefonico OPPURE indirizzo IP e porta 
        ////Nel CTRV2 l'oggetto E.3.1 è fatto così:
        //// * 1 byte per il tipo
        //// * 20 bytes in cui possono esserci numero telefonico OPPURE indirizzo IP e porta
        ////Negli Explorer Mini, che sarebbero CTRV2, l'oggetto E.3.1 non segue la specifica, ma è fatto come 
        ////l'oggetto E.2.1 che è uguale all'oggetto E.3.1 ma con una differenza, nel buffer ci sono
        ////prima 14 bytes dedicati al numero di telefono e DOPO ci sono i 6 bytes dedicati
        ////all'indirizzo IP e la porta. Ossia...
        ////Nell' Explorer Mini l'oggetto E.2.1 è fatto così:
        //// * 1 byte per il tipo
        //// * 20 bytes di cui i primi 14 sono destinati a contenere il numero di telefono e gli
        ////   ultimi 6 sono destinati a contenere l'indirizzo IP e la porta.
        ////In realtà questo non e vero!!
        ////La posizione dell'indirizzo IP all'interno del buffer di 20 bytes dipende da dove li
        ////ha scritti il programma usato per configurare l'apparato. Ad esempio, la vecchia
        ////versione di mobile, per errore, scriveva l'indirizzo IP dopo i numero di telefono, ossia
        ////negli ultimi 6 bytes del buffer. Se adesso rileggo lo stesso buffer con un programma che
        ////rispetta la specifica e che cerca l'indirizzo IP nei primi 6 bytes del buffer, non lo trovo.
        ////Conscio del fatto che, per quanto detto sopra, alcune letture del buffer potrebbero fallire,
        ////scelgo di rispettare la specifica CTR e quidi di cercare l'indirizzo IP nei primi 6 bytes del buffer.
        ////Pertanto commento il metodo sottostante che invece lo cerca negli ultimi 6 bytes.
        ///
        //protected override void ExtractRiftelSacGprs(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        //{
        //    sacReference.Tipo = Tipo.Gprs;
        //    index += 14;
        //    sacReference.IP = DecodeRiftelIPAdd(byObjsInfo, ref index);
        //    sacReference.Porta = DecodeRiftelPort(byObjsInfo, ref index);
        //}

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

        protected override bool EstraiDatiCustom(CtrPacket ctrPack, IStrategyResult sr)
        {
            bool rc = false;
            LoggerManager.Debug($"ID {sr.IDTLT} custom struct 0x{ctrPack.ByStruct:X2}");

            if (ctrPack.ByStruct == 0x80)
            {
                rc = EstraiDatiCartolina(ctrPack, sr);
            }
            else if (ctrPack.ByStruct == 0x81)
            {
                rc = EstraiDati0x81(ctrPack, sr);
            }
            return rc;
        }

        private bool EstraiDatiCartolina(CtrPacket ctrPack, IStrategyResult sr)
        {
            bool rc = false;
            byte[] byObjsInfo;
            LoggerManager.Debug($"ID {sr.IDTLT}: estrazione dati cartolina");
            CtrV2TableAnsw packDataV2 = new CtrV2TableAnsw(ctrPack.PacketData);

            byObjsInfo = packDataV2.GetByTableInfoCopy();

            switch (ctrPack.ByStruct)
            {
                case 0x80:
                    // Table Cartolina
                    rc = DatiTableCartolina(ctrPack.ByChan, ctrPack.ByStruct, byObjsInfo, sr);
                    break;

                default:
                    LoggerManager.Debug($"ID {sr.IDTLT}: struttura custom dati 0x{ctrPack.ByStruct:X2} non gestita");
                    rc = false;
                    break;
            }
            return rc;
        }

        //Non si conoscono il nome e le specifiche di questa struttura. 
        //Si tenta una estrazione di dati sulla base di alcuni SMS ricevuti.
        //Questa è la struttura custom Trace_Q_zip di Fiorentini. Abbiamo 
        //un documento che la descrive, ma purtroppo nel documento ci sono diversi errori.
        //Nel senso che il contenuto vero degli SMS ricevuti non rispecchia quanto è scritto
        //nel documento.
        //In particolare:
        //1) Negli SMS ricevuti dall'apparato, tra la diagostica ed il NEM c'è un byte
        //   che non è menzionato nel documento.
        //2) Dopo il NEM la DataRif è composta da 3 bytes, mentre nel documento si dice
        //   che sono solo due
        //3) Nel documento si dice che dopo la DataRif ci sono 4 bytes che contengono
        //   il Tot_Vme_g, ossia il Totalizzatore giornaliero misurato in errore.
        //   da prove fatte sul campo si è visto che non è vero. Il vero totalizzatore
        //   presente negli SMS è il Tot_Vm_g, ossia il Totalizzatore giornaliero misurato

        private bool EstraiDati0x81(CtrPacket ctrPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            int index = 0;

            //Uso questo tipo di oggetto im maniera un po' impropria, ma fa al caso mio
            CtrV2TableAnsw packDataV2 = new CtrV2TableAnsw(ctrPack.PacketData);

            byObjsInfo = packDataV2.GetByTableInfoCopy();
            byte[] byPDR = new byte[7];
            Array.Copy(byObjsInfo, index, byPDR, 0, 7);
            index = index + 7;
            LoggerManager.Debug($"ID {sr.IDTLT} 0x81 struct: PDR: {LogHelper.HexFormat(byPDR)}");

            //OFG
            index++;

            byte[] byDiagRid = new byte[2];
            Array.Copy(byObjsInfo, index, byDiagRid, 0, 2);
            ushort usDiagRid = BitConverter.ToUInt16(byDiagRid, 0);
            ushort diag = UintHelper.SwapUshort(usDiagRid);
            //sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)meterQmTr.Diag);
            sr.InternalInfo.DiagnosticaRidotta = diag; //Si tratta della diagnostica corrente, pertanto la sovrascrivo.

            index += 2;

            //Salto 1 byte di cui non conosco il significato
            index++;

            //Salto il NEM
            index += 2;

            byte anno = byObjsInfo[index++];
            byte mese = byObjsInfo[index++];
            byte giorno = byObjsInfo[index++];
            LoggerManager.Debug($"ID {sr.IDTLT} 0x81 struct: year:{anno}  month:{mese}  day:{giorno}");

            if (!CalendarHelper.IsAValidDate(2000 + anno, mese, giorno, 0, 0, 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} 0x81 struct: Error in getting date");
                return false;
            }

            DateTime datarif = new DateTime(2000 + anno, mese, giorno);

            //Nella documentazione di Fiorentini si dice che nella struttura 0x81 in questo punto
            //c'è il totalizzatore misurato giornaliero in errore. Non è vero!
            //Da verifiche fatte con gli SMS ricevuti dal campo abbiamo visto che si tratta del 
            //Totalizzatore misurato giornaliero Tot_Vm_g
            byte Kmolt = byObjsInfo[index + 8];
            byte byTotVmgQlf = BuildQualifier(Kmolt, 0, datarif);
            byte[] byTotVmg = new byte[4];
            Array.Copy(byObjsInfo, index, byTotVmg, 0, 4);

            uint uiTotVmg = BitConverter.ToUInt32(byTotVmg, 0);

            uint nVal = UintHelper.SwapUint(uiTotVmg);
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(byTotVmgQlf, nVal, 4);

            //Inutile mettere la gestione della fascia su un qualificatore che mi sono inventato io
            byte FasciaTot = CtrQlf.GetFascia(byTotVmgQlf);

            //Nella documentazione di Fiorentini si dice che nella struttura 0x81 in questo punto
            //c'è il totalizzatore misurato giornaliero in errore. Non è vero!
            //Da verifiche fatte con gli SMS ricevuti dal campo abbiamo visto che si tratta del 
            //Totalizzatore misurato giornaliero Tot_Vm_g

            sr.Readings.Add(new MeterReading()
            {
                Value = ValueAndCheck.Value,
                PhysicalQuantity = OutType.Tot_Vm_g,
                Check = ValueAndCheck.Check,
                //Il timestamp del totalizzatore deve essere uguale al timestamp dell'ultimo campione della curva.
                //L'ultimo campione della curva oraria che ha una certa data di riferimento si chiude alla ofg del giorno 
                //successivo alla data di riferimento
                Timestamp = datarif.AddDays(1).AddHours(ofgc),
                TariffId = FasciaTot
            });

            LoggerManager.Debug($"ID {sr.IDTLT}: 0x81 struct: Tot_Vm_g byTotQmHQlf: {byTotVmgQlf}");
            LoggerManager.Debug($"ID {sr.IDTLT}: 0x81 struct: Tot_Vm_g TotalizerCheck: {ValueAndCheck.Check}");
            LoggerManager.Debug($"ID {sr.IDTLT}: 0x81 struct: Tot_Vm_g TotalizerValue: {ValueAndCheck.Value}");
            index += 4;


            //Totalizzatore Tot_Vb_g
            byte byTotVbgQlf = BuildQualifier(Kmolt, 0, datarif);
            byte[] byTotVbg = new byte[4];
            Array.Copy(byObjsInfo, index, byTotVbg, 0, 4);

            uint uiTotVbg = BitConverter.ToUInt32(byTotVbg, 0);

            nVal = UintHelper.SwapUint(uiTotVbg);
            ValueAndCheck = CtrQlf.GetValueAndCheck(byTotVbgQlf, nVal, 4);

            //Inutile mettere la gestione della fascia su un qualificatore che mi sono inventato io
            FasciaTot = CtrQlf.GetFascia(byObjsInfo[index]);

            sr.Readings.Add(new MeterReading()
            {
                Value = ValueAndCheck.Value,
                PhysicalQuantity = OutType.Tot_Vb_g,
                Check = ValueAndCheck.Check,
                //Il timestamp del totalizzatore deve essere uguale al timestamp dell'ultimo campione della curva.
                //L'ultimo campione della curva oraria che ha una certa data di riferimento si chiude alla ofg del giorno 
                //successivo alla data di riferimento
                Timestamp = datarif.AddDays(1).AddHours(ofgc),
                TariffId = FasciaTot
            });


            LoggerManager.Debug($"ID {sr.IDTLT} 0x81 struct: Tot_Vb_g byTotQbHQlf: {byTotVbgQlf}");
            LoggerManager.Debug($"ID {sr.IDTLT} 0x81 struct: Tot_Vb_g TotalizerCheck: {ValueAndCheck.Check}");
            LoggerManager.Debug($"ID {sr.IDTLT} 0x81 struct: Tot_Vb_g TotalizerValue: {ValueAndCheck.Value}");
            index += 4;

            //Salto 6 bytes di cui non conosco il significato
            index += 6;

            DateTime ReadTime = DateTime.Now;

            //Prima trace dei Qm_h
            MeterTrace meterQmTr = ExtractQmhTrace(ReadTime, diag, datarif, ref index, Kmolt, byObjsInfo, sr);

            //Seconda trace dei Qb_h
            MeterTrace meterQbTr = ExtractQbhTrace(ReadTime, diag, datarif, ref index, Kmolt, byObjsInfo, sr);

            sr.Trace.Add(meterQmTr);
            sr.Trace.Add(meterQbTr);
            return true;
        }

        private byte BuildQualifier(byte k, byte qMsb, DateTime dataRif)
        {
            //Estraggo i bit Val0 e Val1 dal MSB della portata
            byte qlf = (byte)(qMsb & (byte)0xC0);

            //Posizioni i bit Val1 e Val0 in modo che occupino la corretta posizione all'interno del qualificatore
            qlf = (byte)(qlf >> 3);

            //Per sicurezza maschero K in modo da estrarre solo i bytes del Kmolt
            byte kmolt = (byte)(k & 0x07);

            //Unisco i due byt in un unico QLF
            qlf = (byte)(qlf | kmolt);

            //Aggiungo il flag di ora legale
            if (dataRif.IsDaylightSavingTime())
            {
                qlf = (byte)(qlf | 0x20);
            }

            return qlf;
        }

        private MeterTrace ExtractQmhTrace(DateTime readingTime, ushort diag, DateTime dataRif, ref int index, byte Kmolt, byte[] byObjsInfo, IStrategyResult sr)
        {
            uint Val;

            MeterTrace MeterQmTr = new MeterTrace();
            MeterQmTr.PhysicalQuantity = OutType.Qm_1h;
            MeterQmTr.TraceReadingTime = readingTime;
            MeterQmTr.Diag = diag;
            MeterQmTr.ReferenceDate = dataRif;

            MeterQmTr.Check = new ValidityCheck[25];
            MeterQmTr.TariffId = new byte[25];
            MeterQmTr.Values = new double[25];

            (double Value, ValidityCheck Check) ValueAndCheck;
            for (uint i = 0; i < 25; i++, index += 2)
            {
                byte qlf = BuildQualifier(Kmolt, byObjsInfo[index], MeterQmTr.ReferenceDate);
                Val = UintHelper.ByteArrToUInt(byObjsInfo, (uint)index, 2);
                //I due bit piu significativi devono essere abassati perchè secondo la documentazione...
                //In ogni blocco ogni 2 byte rappresentano il valore delle portate espresse in mc su 14 bit meno significativi (b0-b13);
                //i 2 bit più significativi (b14 , b15) sono rispettivamente i bit VAL0 e VAL1 del qualificatore
                Val &= 0x3FFF;
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, Val, 1);
                MeterQmTr.Values[i] = ValueAndCheck.Value;
                MeterQmTr.Check[i] = ValueAndCheck.Check;

                MeterQmTr.TariffId[i] = CtrQlf.GetFascia(qlf);

                LoggerManager.Debug($"ID {sr.IDTLT} Sample {i}: Check:{MeterQmTr.Check[i]} Fascia:{MeterQmTr.TariffId[i]} Value:{MeterQmTr.Values[i]}");
            }

            return MeterQmTr;
        }

        private MeterTrace ExtractQbhTrace(DateTime readingTime, ushort diag, DateTime dataRif, ref int index, byte Kmolt, byte[] byObjsInfo, IStrategyResult sr)
        {
            uint Val;

            MeterTrace MeterQbTr = new MeterTrace();
            MeterQbTr.PhysicalQuantity = OutType.Qb_h;
            MeterQbTr.TraceReadingTime = readingTime;
            MeterQbTr.Diag = diag;
            MeterQbTr.ReferenceDate = dataRif;

            MeterQbTr.Check = new ValidityCheck[25];
            MeterQbTr.TariffId = new byte[25];
            MeterQbTr.Values = new double[25];

            (double Value, ValidityCheck Check) ValueAndCheck;
            for (uint i = 0; i < 25; i++, index += 2)
            {
                byte qlf = BuildQualifier(Kmolt, byObjsInfo[index], MeterQbTr.ReferenceDate);
                Val = UintHelper.ByteArrToUInt(byObjsInfo, (uint)(index), 2);
                //I due bit piu significativi devono essere abassati perchè secondo la documentazione...
                //In ogni blocco ogni 2 byte rappresentano il valore delle portate espresse in mc su 14 bit meno significativi (b0-b13);
                //i 2 bit più significativi (b14 , b15) sono rispettivamente i bit VAL0 e VAL1 del qualificatore
                Val &= 0x3FFF;
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, Val, 1);
                MeterQbTr.Values[i] = ValueAndCheck.Value;
                MeterQbTr.Check[i] = ValueAndCheck.Check;
                MeterQbTr.TariffId[i] = CtrQlf.GetFascia(qlf);

                LoggerManager.Debug($"ID {sr.IDTLT} Sample {i}: Check:{MeterQbTr.Check[i]} Fascia:{MeterQbTr.TariffId[i]} Value:{MeterQbTr.Values[i]}");
            }

            return MeterQbTr;
        }

        private bool DatiTableCartolina(byte byChan, byte byStruct, byte[] tableData, IStrategyResult sr)
        {
            TableCartolinaIDSizeTuple[] valueDefs = new TableCartolinaIDSizeTuple[]
            {
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.Causale, 1, false), //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.Pdr, 7, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.DataOra, 9, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.DiagRid, 2, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.NEM, 2, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.StatoDisp, 1, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.Tot_Vm, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.Tot_Vb, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.AN_Corr, 20, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.NC_cor, 1, false),  //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.AN_DCE, 10, false),  //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.RifTelSer1, 21, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.AN_Cont, 23, false),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.NC_met, 1, false),  //Custom: 1 byte
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.IMP_Vm, 4, true),
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.DISCO, 4, false),   //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.UOT, 1, false),     //Custom: dimensione ignota
                new TableCartolinaIDSizeTuple(TableCartolinaIDs.GEO, 9, false)
            };

            return DatiTableCartolina(tableData, valueDefs, sr);
        }

        private bool DatiTableCartolina(byte[] tableData, TableCartolinaIDSizeTuple[] valueDefs, IStrategyResult sr)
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
            //sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)cartolina.DiagRid);
            sr.InternalInfo.DiagnosticaRidotta = cartolina.DiagRid; //Si tratta della diagnostica corrente, pertanto la sovrascrivo.

            //Creo i MeterReading
            if (cartolina.TotVbSkipped)
            {
                MeterReading totVbMeterRd = new MeterReading();
                totVbMeterRd.Value = cartolina.TotVm;
                totVbMeterRd.Check = cartolina.TotVm_Check;
                totVbMeterRd.Timestamp = new DateTime(DateTime.Today.Year, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, 0, DateTimeKind.Unspecified); //Ipotizzo che l'orario riportatodal meter sia lo stesso del TimeZoneInfo del luogo                
                totVbMeterRd.PhysicalQuantity = OutType.Tot_Vb;

                sr.Readings.Add(totVbMeterRd);
                LoggerManager.Debug($"ID {sr.IDTLT}: MeterReading dump:\r\n{LogHelper.DumpObject(totVbMeterRd)}");
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Qualifier:0xFF, skip reading");
            }

            if (cartolina.TotVmSkipped)
            {
                MeterReading totVmMeterRd = new MeterReading();
                totVmMeterRd.Value = cartolina.TotVb;
                totVmMeterRd.Check = cartolina.TotVb_Check;
                totVmMeterRd.Timestamp = new DateTime(DateTime.Today.Year, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, 0, DateTimeKind.Unspecified);
                totVmMeterRd.PhysicalQuantity = OutType.Tot_Vm;

                sr.Readings.Add(totVmMeterRd);
                LoggerManager.Debug($"ID {sr.IDTLT}: MeterReading dump:\r\n{LogHelper.DumpObject(totVmMeterRd)}");
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Qualifier:0xFF, skip reading");
            }
            return true;
        }

        private void AssignFieldOfTableCartolina(byte[] tableData, ref byte ix, TableCartolinaIDSizeTuple spc, IStrategyResult sr, Cartolina cartolina)
        {
            switch (spc.Position)
            {
                case TableCartolinaIDs.Causale:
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
                    LoggerManager.Debug($"ID {sr.IDTLT}: meterTabCart.Causale: {strCausale}");
                    break;

                //C.0.0
                case TableCartolinaIDs.Pdr:
                    byte[] byPdr = new byte[7];
                    string strPdr = string.Empty;
                    for (int i = 0; i < 7; ++i)
                    {
                        byPdr[i] = tableData[ix++];
                    }
                    strPdr = StringByteHelper.ByteArrayToString(byPdr);
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. PDR in cartolina: {strPdr}");
                    break;

                //8.0.0
                case TableCartolinaIDs.DataOra:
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
                        LoggerManager.Debug("ID {0}: Estrazione dati cartolina. Data&OraL: anno: {1},  mese: {2},  giorno: {3},  ora: {4},  minuti: {5},  secondi: {6}",
                            sr.IDTLT, cartolina.anno, cartolina.mese, cartolina.giorno, cartolina.ora, cartolina.minuti, cartolina.secondi);
                    }
                    break;

                //12.2.0
                case TableCartolinaIDs.DiagRid:
                    //la diagnostica ridotta va riportata nella sr.MeterInfo.
                    ushort DiagRid = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    ix += 2;
                    //Riporto la diagnostica nella MeterInfo
                    //sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)DiagRid);
                    sr.InternalInfo.DiagnosticaRidotta = DiagRid; //Si tratta della diagnostica corrente, pertanto la sovrascrivo.
                    break;

                //10.1.0
                case TableCartolinaIDs.NEM:
                    ushort NEM = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. NEM: {NEM}");
                    ix += 2;
                    break;

                //12.0.0
                case TableCartolinaIDs.StatoDisp:
                    byte stato = tableData[ix++];
                    string strStato = string.Empty;
                    switch (stato)
                    {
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
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. meterTabCart.StatoDispositivo: {strStato}");
                    break;

                //2.0.0
                case TableCartolinaIDs.Tot_Vm:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;
                            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, spc.Size);

                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. Dest: {spc.Position} Check: {ValueAndCheck.Check} Valore: {ValueAndCheck.Value}");

                            cartolina.TotVm_Check = ValueAndCheck.Check;
                            cartolina.TotVm = ValueAndCheck.Value;
                        }
                        else
                        {
                            cartolina.TotVmSkipped = true;
                        }
                    }
                    break;

                //2.1.0
                case TableCartolinaIDs.Tot_Vb:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;

                            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, spc.Size);
                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. Dest: {spc.Position} Check: {ValueAndCheck.Check} Valore: {ValueAndCheck.Value}");
                            cartolina.TotVb_Check = ValueAndCheck.Check;
                            cartolina.TotVb = ValueAndCheck.Value;
                        }
                        else
                        {
                            cartolina.TotVbSkipped = true;
                        }
                    }
                    break;

                //C.2.1
                case TableCartolinaIDs.AN_Corr:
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
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_Corr, meterTabCart.AnagraficaCorrettore: tipo: {tipo}, matricola: {matricola}");
                    }
                    break;

                //8C.2.1 //Custom Numero di cifre del CORRETTORE
                case TableCartolinaIDs.NC_cor:
                    byte numCifreCorr = tableData[ix++];
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. NC_Cor, Numero di cifre del correttore: {numCifreCorr}");
                    break;

                //8C.2.2 //Custom
                case TableCartolinaIDs.AN_DCE: //Custom
                    {
                        //AnagraficaDCE anagraficaDCE = new AnagraficaDCE();
                        char[] tipoCharArray = new char[3];
                        for (int i = 0; i < 3; i++)
                        {
                            tipoCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }
                        string tipo = new String(tipoCharArray);
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.tipo: {tipo}");

                        byte tmpAnno = tableData[ix++];
                        byte anno = (byte)(tmpAnno & 0x7F);

                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.anno: {anno}");

                        byte MSB = (byte)(tmpAnno & 0x80);
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_DCE MSB: {MSB}");


                        ushort progressivo = (ushort)((UintHelper.ByteArrToUInt(tableData, ix, 2) * 2) + MSB);
                        ix += 2;
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_DCE meterTabCart.anagraficaDCE.progressivo: {progressivo}");
                    }
                    break;

                //E.2.1
                case TableCartolinaIDs.RifTelSer1:
                    {
                        byte tipo = tableData[ix++];
                        byte[] bytesIpAddress = new byte[4];
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. RifTelSer: tipo: {tipo}");

                        if (tipo == 3)
                        {
                            string NumTel = Encoding.ASCII.GetString(tableData, ix, 14).Replace('\0', ' ').Trim();
                            ix += 14;
                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.NumTel: {NumTel}");

                            Array.Copy(tableData, ix, bytesIpAddress, 0, bytesIpAddress.Length);
                            string IPaddress = new IPAddress(bytesIpAddress).ToString();
                            ix += 4;
                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.IP: {IPaddress}");

                            string Porta = UintHelper.ByteArrToUInt(tableData, ix, 2).ToString(CultureInfo.InvariantCulture);
                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. RifTelSer, meterTabCart.RifTelServer.Porta: {Porta}");
                            ix += 2;
                        }
                        else
                        {
                            ix += 20;
                        }
                    }
                    break;

                //C.2.0
                case TableCartolinaIDs.AN_Cont:
                    {
                        char[] tipoCharArray = new char[4];
                        for (int i = 0; i < 4; i++)
                        {
                            tipoCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }

                        uint calibro = UintHelper.ByteArrToUInt(tableData, ix, 3);
                        ix += 3;
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_Cont: calibro: {calibro}");

                        char[] matricolaCharArray = new char[16];
                        for (int i = 0; i < 16; i++)
                        {
                            matricolaCharArray[i] = Convert.ToChar(tableData[ix++]);
                        }

                        string tipo = new String(tipoCharArray);
                        string matricola = new String(matricolaCharArray);
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_Cont: tipo: {tipo}");
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. AN_Cont: matricola: {matricola}");
                    }
                    break;

                //8C.2.0  //Custom Numero di cifre del CONTATORE
                case TableCartolinaIDs.NC_met:
                    byte numCifCont = tableData[ix++];
                    break;

                //13.7.1
                case TableCartolinaIDs.IMP_Vm:
                    {
                        byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
                        if (qlf != 0xFF)
                        {
                            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
                            ix += spc.Size;

                            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, spc.Size);
                            LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. Dest: {spc.Position} Check: {ValueAndCheck.Check}  Valore: {ValueAndCheck.Value}");
                        }
                    }
                    break;

                //97.0.0 //Custom
                case TableCartolinaIDs.DISCO:
                    uint DISCO = UintHelper.ByteArrToUInt(tableData, ix, 4);
                    ix += 3;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. DISCO: {DISCO}");
                    break;

                //97.0.1 Custom
                case TableCartolinaIDs.UOT:
                    //byte UOT = tableData[ix++];
                    break;

                //C.0.5
                case TableCartolinaIDs.GEO:
                    ushort latitudine = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 3);
                    ix += 3;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. GEO meterTabCart.GEO.latitudine: {latitudine}");

                    uint longitudine = UintHelper.ByteArrToUInt(tableData, ix, 4);
                    ix += 4;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. GEO meterTabCart.GEO.longitudine {longitudine}");

                    ushort altimetria = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
                    ix += 2;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati cartolina. GEO meterTabCart.GEO.altimetria: {altimetria}");
                    break;
            }
        }

        public class TableCartolinaIDSizeTuple
        {
            public TableCartolinaIDs Position { get; private set; }
            public byte Size { get; private set; }
            public bool WithQualifier { get; private set; }

            public TableCartolinaIDSizeTuple(TableCartolinaIDs p, byte s, bool wq)
            {
                Position = p;
                Size = s;
                WithQualifier = wq;
            }
        }

        public enum TableCartolinaIDs
        {
            Causale, //Custom 8F.6.0
            Pdr,
            DataOra,
            DiagRid,
            NEM,
            StatoDisp,
            Tot_Vm,
            Tot_Vb,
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


        //--------------------------  PROCESS DEI DATI  --------------------------//

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = $"Evento custom 0x{eventCode:X2} Fiorentini V2";
        }

        protected override bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            uint nValLen = 3;
            uint nVal;

            //Batteria Principale
            if (byObjsInfo[ix] >= 128)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Valore del tempo residuo negativo: metto 0");
                for (uint i = 0; i < nValLen; i++)
                {
                    byObjsInfo[ix + i] = 0;
                }
            }
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            sr.MeterInfo.BatteryDataLogger = ValueAndCheck.Value;
            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            //Batteria secondaria
            if (byObjsInfo[ix] >= 128)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Valore del tempo residuo negativo: metto 0");
                for (uint i = 0; i < nValLen; i++)
                {
                    byObjsInfo[ix + i] = 0;
                }
            }
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            sr.MeterInfo.BatteryModem = ValueAndCheck.Value;
            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryModem: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");

            return true;
        }

        //PER DEBUG
        public bool EstraiDatiDwldCommParams(CtrPacket smsPack, IStrategyResult sr)
        {
            byte[] byObjsInfo;
            byte byNumObj;
            ushort wObjId;
            byte qlf;
            byte[] data = new byte[5];

            CtrV2RegAnsw packDataV2 = new CtrV2RegAnsw(smsPack.PacketData);

            byNumObj = packDataV2.byNObjs;
            byObjsInfo = packDataV2.byObjsInfo;
            uint index = 0;

            LoggerManager.Debug($"ID {sr.IDTLT}: byNumObj: {byNumObj}");

            for (int i = 0; i < byNumObj; i++)
            {
                wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, index, 2);
                LoggerManager.Debug($"ID {sr.IDTLT}: estrazione valore dell'oggetto 0x{wObjId:X4}");
                index += 2;
                qlf = byObjsInfo[index++];

                LoggerManager.Debug($"ID {sr.IDTLT}: qlf: {qlf}");


                if (wObjId == (ushort)CtrObj.TOSes_0)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        data[j] = byObjsInfo[index++];
                        LoggerManager.Debug($"ID {sr.IDTLT}: caso TOSes_0 data[{j}]: {data[j]}");
                    }

                    //Solo per log
                    uint TOses_0 = (uint)(data[0] << 16) + (uint)(data[1] << 8) + (uint)data[2];
                    LoggerManager.Debug($"ID {sr.IDTLT}: TOSes_0: {TOses_0}");
                }
                else if (wObjId == (ushort)CtrObj.CallDataCenterForDataStrategy)
                {
                    data[3] = byObjsInfo[index++];
                    data[4] = byObjsInfo[index++];
                    LoggerManager.Debug($"ID {sr.IDTLT}: caso CallDataCenterForDataStrategy data[3]: {data[3]}");
                    LoggerManager.Debug($"ID {sr.IDTLT}: caso CallDataCenterForDataStrategy data[4]: {data[4]}");

                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: L'oggetto non e' uno di quelli gestiti in questo metodo");
                    return false;
                }
            }
            return true;
        }
    }
}
