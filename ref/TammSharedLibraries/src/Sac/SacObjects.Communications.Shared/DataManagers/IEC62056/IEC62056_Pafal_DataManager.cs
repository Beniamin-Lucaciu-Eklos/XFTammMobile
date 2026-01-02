using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_Pafal_DataManager : IEC62056_DataManager
    {
        #region COMANDI =========================================================================================================

        public IEC62056_Pafal_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            COMMAND_TIME = new IEC62056Command('6', "0.9.1");
            COMMAND_DATE = new IEC62056Command('6', "0.9.2");
            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('6', "P.200", "1yyMMddHHmmss") };
            COMMAND_DBASE15 = new IEC62056Command('6', "P.01", "1yyMMddHHmm");
            //COMMAND_BILLINGCOUNTER = new IEC62056Command('6', "0.1.0");
            //COMMAND_BILLINGDATE = new IEC62056Command('6', "0.1.2");

            READOUT_BILLINGCOUNTER = new tReadoutElement("0.1.0");
            READOUT_BILLINGDATE = new tReadoutElement("0.1.2");

            READOUT_EEA_Tot = new tReadoutElement("1.8.0");
            READOUT_EEA_F1 = new tReadoutElement("1.8.1");
            READOUT_EEA_F2 = new tReadoutElement("1.8.2");
            READOUT_EEA_F3 = new tReadoutElement("1.8.3");

            READOUT_EEAexp_Tot = new tReadoutElement("2.8.0");
            READOUT_EEAexp_F1 = new tReadoutElement("2.8.1");
            READOUT_EEAexp_F2 = new tReadoutElement("2.8.2");
            READOUT_EEAexp_F3 = new tReadoutElement("2.8.3");

            READOUT_EERInd_Tot = new tReadoutElement("5.8.0");
            READOUT_EERInd_F1 = new tReadoutElement("5.8.1");
            READOUT_EERInd_F2 = new tReadoutElement("5.8.2");
            READOUT_EERInd_F3 = new tReadoutElement("5.8.3");

            READOUT_EERexpCap_Tot = new tReadoutElement("6.8.0");
            READOUT_EERexpCap_F1 = new tReadoutElement("6.8.1");
            READOUT_EERexpCap_F2 = new tReadoutElement("6.8.2");
            READOUT_EERexpCap_F3 = new tReadoutElement("6.8.3");

            READOUT_EERexpInd_Tot = new tReadoutElement("7.8.0");
            READOUT_EERexpInd_F1 = new tReadoutElement("7.8.1");
            READOUT_EERexpInd_F2 = new tReadoutElement("7.8.2");
            READOUT_EERexpInd_F3 = new tReadoutElement("7.8.3");

            READOUT_EERCap_Tot = new tReadoutElement("8.8.0");
            READOUT_EERCap_F1 = new tReadoutElement("8.8.1");
            READOUT_EERCap_F2 = new tReadoutElement("8.8.2");
            READOUT_EERCap_F3 = new tReadoutElement("8.8.3");

            READOUT_EPAMax_F1 = new tReadoutElement("1.6.1");
            READOUT_EPAMax_F2 = new tReadoutElement("1.6.2");
            READOUT_EPAMax_F3 = new tReadoutElement("1.6.3");
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1.6.1", 1);
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1.6.2", 1);
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1.6.3", 1);

            READOUT_EPAexpMax_F1 = new tReadoutElement("2.6.1");
            READOUT_EPAexpMax_F2 = new tReadoutElement("2.6.2");
            READOUT_EPAexpMax_F3 = new tReadoutElement("2.6.3");
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("2.6.1", 1);
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("2.6.2", 1);
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("2.6.3", 1);
        }
        
        #endregion

        //Questo metodo esplicita la registrazione degli eventi dalle memorizazzione della Diagnostica effettuata dal Pafal
        //Più eventi potrebbero derivare da una singola registrazione Momentanemente la lascio commentata perché non saprei
        //da dove andare a riprendere l'ultimo stato noto della diagnostica per effettuare i confronti, inoltre il Pafal non lo abbiamo in produzione :-)
        //protected override bool ExtractSingleEventLog(string sEvent, int nLoqQueue, List<MeterEvent> lme, ref UInt32? previousStatus, ref DateTime dtLastEvent)
        //{

        //    string[] sPart;
        //    string sHeader;
        //    if (!DecodeRow(sEvent, out sHeader, out sPart))
        //        return false;
        //    if (sHeader != COMMAND_EVENTLOG[0].Address) //VERIFICARE: non sono sicuro che ogni riga contenga l'intestazione
        //        return false;
        //    if (sPart[0] == "ERROR")
        //        return false;

        //    UInt32 NuovoStato = UInt32.Parse(sPart[1], System.Globalization.NumberStyles.HexNumber);

        //    if (!previousStatus.HasValue)
        //    {
        //        previousStatus = NuovoStato;
        //        return true;
        //    }
            
        //    DateTime timeStampEvento = DateTime.ParseExact(sPart[0].Substring(1), "yyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        //    UInt32 StatoVariato = NuovoStato ^ previousStatus.Value;
        //    previousStatus = NuovoStato;

        //    //Ho il sospetto che DUE variazioni contemporanee possano essere registrate in un colpo solo quindi scansiono l'intero stato
        //    //ATTENZIONE: rimane un buco se due eventi diversi vengono memorizzati con lo stesso timestamp e sono gli ultimi eventi letti dalla precedente comunicazione.
        //    //            In questo (improbabile) caso il secondo evento viene considerato come nuovo (e risulterà quindi duplicato al momento dell'insersione nel DB)
        //    UInt32 shiftMask;
        //    int i;
        //    for (i = 0, shiftMask = 1; shiftMask != 0; i++, shiftMask <<= 1)
        //    {
        //        if ((StatoVariato & shiftMask) != 0)
        //        {
        //            MeterEvent me = new MeterEvent();
        //            me.Canale = 0;
        //            me.DataEvento = timeStampEvento;
        //            me.Descrizione = i.ToString();
        //            me.InizioFine = ((NuovoStato & shiftMask) != 0) ? EventStartEnd.Inizio : EventStartEnd.Fine;
        //            me.InfoAggiuntive1 = sPart[2];
        //            me.InfoAggiuntive2 = sPart[3];
        //            me.SourceQueue = nLoqQueue;
        //            lme.Add(me);
        //        }
        //    }
        //    if (dtLastEvent < timeStampEvento)
        //        dtLastEvent = timeStampEvento;
        //    return true;
        //}

        #region Time Extraction Helpers =========================================================================================

        public override TimeSpan ExtractTime(string sOrario)
        {
            //Il primo carattere potrebbe indicare il DST attivo? A settembre riporta 1, da verificare in regime di ora solare
            return GetTime(sOrario.Substring(1));
        }

        public override DateTime ExtractDate(string sOrario)
        {
            return GetDate(sOrario.Substring(1));
        }

        //public override DateTime ExtractTimeStamp(string sOrario)
        //{
        //    return base.ExtractTimeStamp(sOrario.Substring(1));
        //}

        #endregion

        public override MeterReading[] ExtractBillingReadings(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        {
            MeterReading[] mr = base.ExtractBillingReadings(iIndex, iID, dtRif, ReadOut);

            bool extended = mr.Length > 7;

            double dTmp = GetWatt(ReadOut.GetBillingPar("1.6.4", 0, iIndex));
            int EMaxP_F1_index = extended ? 6 : 4;
            if (dTmp > mr[EMaxP_F1_index].Value)
            {
                mr[EMaxP_F1_index].Value = dTmp;

            }
            dTmp = GetWatt(ReadOut.GetBillingPar("2.6.4", 0, iIndex));

            int EMaxQ_F1_index = extended ? 9 : -1;
            if (EMaxQ_F1_index != -1 && dTmp > mr[EMaxQ_F1_index].Value)
            {
                mr[EMaxQ_F1_index].Value = dTmp;
            }

            return mr;
        }

        //Purtroppo non corrispondono!
        static readonly string[] EventiPafal = new string[] {
            "Mancanza fase 1",                       //Ipotesi              0
            "Mancanza fase 2",                       //Ipotesi              1
            "Mancanza fase 3",                       //Ipotesi              1
            "Manipolazione coprimorsetto",           //Ipotesi da manuale   0  CMQ non funziona sul modello in test

            "Tensione superiore alla soglia in L1",  //Ipotesi              0
            "Tensione superiore alla soglia in L2",  //Ipotesi              0
            "Tensione superiore alla soglia in L3",  //Ipotesi              0
            "Unknown",                               //Ipotesi              0

            "Accesso di lettura non permesso",       //Ipotesi da manuale   0
            "Accesso di scrittura non permesso",     //Ipotesi              0
            "Interruzione consumi",                  //VERIFICATO
            "Unknown",                               //Ipotesi              1

            "Unknown",                               //Ipotesi              1
            "Log book cancellato",                   //Ipotesi da manuale   0
            "Unknown",                               //Ipotesi              0
            "Unknown",                               //Ipotesi              1

            //TODO (Simone) La decodifica dell'evento è tratta dal manuale utente ... mancano molte informazioni
            //
            //DIAGNOSTICA
            //                                  C.86.0 (0 0 0 0 0 0 0 0)
            //Rilevamento di manipolazione -------------+ | | | | | | |
            //Sequenza fasi errata -----------------------+ | | | | | |
            //Libero ---------------------------------------+ | | | | |
            //Direzione negativa energia ---------------------+ | | | |
            //Interruzione corrente ----------------------------+ | | |
            //Superamento corrente massima -----------------------+ | |
            //Tensione inferiore alla soglia -----------------------+ |
            //Tensione superiore alla soglia -------------------------+

            //Valori trovati sui manuali ......
            //"Tensione superiore alla soglia in L1",
            //"Tensione superiore alla soglia in L2",
            //"Tensione superiore alla soglia in L3",
            //"Unknown",
            //"Tensione inferiore alla soglia in L1",
            //"Tensione inferiore alla soglia in L2",
            //"Tensione inferiore alla soglia in L3",
            //"Unknown",
            //"Superamento corrente massima in L1",
            //"Superamento corrente massima in L2",
            //"Superamento corrente massima in L3",
            //"Unknown",
            //"Interruzione corrente",
            //"Log book cancellato",                      //????
            //"Accesso read non autorizzato",             //????
            //"Accesso write non autorizzato",            //????
            //"Direzione energia negativa L1 (attiva)",
            //"Direzione energia negativa L2 (attiva)",
            //"Direzione energia negativa L3 (attiva)",
            //"Unknown",
            //"Unknown",
            //"Unknown",
            //"Unknown",
            //"Unknown",
            //"Unknown",
            //"Senso ciclico negativo",
            //"Sbilanciamento corrente",
            //"Sbilanciamento tensione",
            //"Rilevata manipolazione calotta",
            //"Rilevata manipolazione coprimorsetto"
        };



        //public override bool EstraiBillingValues(string sReadout, DateTime dtBilling, StrategyResult sr)
        //{
        //    Readout = new tReadOut(sReadout);

        //    //Ricerca valori ed inserimento diretto in Billing Table elettrica
        //    ElectricalBillingTable billing = new ElectricalBillingTable();
        //    billing.Tipo = TipoTable.TableDatiFattElettrico;
        //    billing.DataS = DateTime.Now;

        //    int iBillingCounter = GetBillingCounter(dtBilling, sr.IDTLT);
        //    if (iBillingCounter < 0)
        //    {
        //        billing.DataRif = dtBilling;
        //        billing.Check = ValidityCheck.Invalid;
        //    }
        //    else
        //    {
        //        billing.LettureAConsumo = true;   //I valori di energia di fascia sono i consumi del mese
        //        billing.Counter = (uint)iBillingCounter;
        //        string sKeyString = iBillingCounter.ToString();

        //        billing.DataRif = ExtractTimeStamp(Readout.GetBillingPar(COMMAND_BILLINGDATE.Address, iBillingCounter, 0));

        //        billing.EEA_Tot = GetWatt(Readout.GetBillingPar("1.8.0", iBillingCounter, 0));
        //        billing.EEA_F1 = GetWatt(Readout.GetBillingPar("1.8.1", iBillingCounter, 0));
        //        billing.EEA_F2 = GetWatt(Readout.GetBillingPar("1.8.2", iBillingCounter, 0));
        //        billing.EEA_F3 = GetWatt(Readout.GetBillingPar("1.8.3", iBillingCounter, 0));
        //        billing.EEA_F1 += GetWatt(Readout.GetBillingPar("1.8.4", iBillingCounter, 0));

        //        billing.EEAexp_Tot = GetWatt(Readout.GetBillingPar("2.8.0", iBillingCounter, 0));
        //        billing.EEAexp_F1 = GetWatt(Readout.GetBillingPar("2.8.1", iBillingCounter, 0));
        //        billing.EEAexp_F2 = GetWatt(Readout.GetBillingPar("2.8.2", iBillingCounter, 0));
        //        billing.EEAexp_F3 = GetWatt(Readout.GetBillingPar("2.8.3", iBillingCounter, 0));
        //        billing.EEAexp_F1 += GetWatt(Readout.GetBillingPar("2.8.4", iBillingCounter, 0));

        //        billing.EERInd_Tot = GetWatt(Readout.GetBillingPar("5.8.0", iBillingCounter, 0));
        //        billing.EERInd_F1 = GetWatt(Readout.GetBillingPar("5.8.1", iBillingCounter, 0));
        //        billing.EERInd_F2 = GetWatt(Readout.GetBillingPar("5.8.2", iBillingCounter, 0));
        //        billing.EERInd_F3 = GetWatt(Readout.GetBillingPar("5.8.3", iBillingCounter, 0));
        //        billing.EERInd_F1 += GetWatt(Readout.GetBillingPar("5.8.4", iBillingCounter, 0));

        //        billing.EERexpCap_Tot = GetWatt(Readout.GetBillingPar("6.8.0", iBillingCounter, 0));
        //        billing.EERexpCap_F1 = GetWatt(Readout.GetBillingPar("6.8.1", iBillingCounter, 0));
        //        billing.EERexpCap_F2 = GetWatt(Readout.GetBillingPar("6.8.2", iBillingCounter, 0));
        //        billing.EERexpCap_F3 = GetWatt(Readout.GetBillingPar("6.8.3", iBillingCounter, 0));
        //        billing.EERexpCap_F1 += GetWatt(Readout.GetBillingPar("6.8.4", iBillingCounter, 0));

        //        billing.EERexpInd_Tot = GetWatt(Readout.GetBillingPar("7.8.0", iBillingCounter, 0));
        //        billing.EERexpInd_F1 = GetWatt(Readout.GetBillingPar("7.8.1", iBillingCounter, 0));
        //        billing.EERexpInd_F2 = GetWatt(Readout.GetBillingPar("7.8.2", iBillingCounter, 0));
        //        billing.EERexpInd_F3 = GetWatt(Readout.GetBillingPar("7.8.3", iBillingCounter, 0));
        //        billing.EERexpInd_F1 += GetWatt(Readout.GetBillingPar("7.8.4", iBillingCounter, 0));

        //        billing.EERCap_Tot = GetWatt(Readout.GetBillingPar("8.8.0", iBillingCounter, 0));
        //        billing.EERCap_F1 = GetWatt(Readout.GetBillingPar("8.8.1", iBillingCounter, 0));
        //        billing.EERCap_F2 = GetWatt(Readout.GetBillingPar("8.8.2", iBillingCounter, 0));
        //        billing.EERCap_F3 = GetWatt(Readout.GetBillingPar("8.8.3", iBillingCounter, 0));
        //        billing.EERCap_F1 += GetWatt(Readout.GetBillingPar("8.8.4", iBillingCounter, 0));

        //        //-----------------------------------------------------------------------------------------------------------------
        //        billing.ETimeStampMaxP_F1 = new ClockValue();
        //        billing.ETimeStampMaxP_F2 = new ClockValue();
        //        billing.ETimeStampMaxP_F3 = new ClockValue();

        //        double dTmp1, dTmp2;
        //        dTmp1 = GetWatt(Readout.GetBillingPar("1.6.1", iBillingCounter, 0));
        //        dTmp2 = GetWatt(Readout.GetBillingPar("1.6.4", iBillingCounter, 0));
        //        if (dTmp1 >= dTmp2)
        //        {
        //            billing.EMaxP_F1 = dTmp1;
        //            billing.ETimeStampMaxP_F1.When = ExtractTimeStamp(Readout.GetBillingPar("1.6.1", iBillingCounter, 1));
        //        }
        //        else
        //        {
        //            billing.EMaxP_F1 = dTmp2;
        //            billing.ETimeStampMaxP_F1.When = ExtractTimeStamp(Readout.GetBillingPar("1.6.4", iBillingCounter, 1));
        //        }
        //        billing.EMaxP_F2 = GetWatt(Readout.GetBillingPar("1.6.2", iBillingCounter, 0));
        //        billing.ETimeStampMaxP_F2.When = ExtractTimeStamp(Readout.GetBillingPar("1.6.2", iBillingCounter, 1));
        //        billing.EMaxP_F3 = GetWatt(Readout.GetBillingPar("1.6.3", iBillingCounter, 0));
        //        billing.ETimeStampMaxP_F3.When = ExtractTimeStamp(Readout.GetBillingPar("1.6.3", iBillingCounter, 1));

        //        //-----------------------------------------------------------------------------------------------------------------
        //        billing.ETimeStampMaxQ_F1 = new ClockValue();
        //        billing.ETimeStampMaxQ_F2 = new ClockValue();
        //        billing.ETimeStampMaxQ_F3 = new ClockValue();

        //        dTmp1 = GetWatt(Readout.GetBillingPar("2.6.1", iBillingCounter, 0));
        //        dTmp2 = GetWatt(Readout.GetBillingPar("2.6.4", iBillingCounter, 0));
        //        if (dTmp1 >= dTmp2)
        //        {
        //            billing.EMaxQ_F1 = dTmp1;
        //            billing.ETimeStampMaxQ_F1.When = ExtractTimeStamp(Readout.GetBillingPar("2.6.1", iBillingCounter, 1));
        //        }
        //        else
        //        {
        //            billing.EMaxQ_F1 = dTmp2;
        //            billing.ETimeStampMaxQ_F1.When = ExtractTimeStamp(Readout.GetBillingPar("2.6.4", iBillingCounter, 1));
        //        }
        //        billing.EMaxQ_F2 = GetWatt(Readout.GetBillingPar("2.6.2", iBillingCounter, 0));
        //        billing.ETimeStampMaxQ_F2.When = ExtractTimeStamp(Readout.GetBillingPar("2.6.2", iBillingCounter, 1));
        //        billing.EMaxQ_F3 = GetWatt(Readout.GetBillingPar("2.6.3", iBillingCounter, 0));
        //        billing.ETimeStampMaxQ_F3.When = ExtractTimeStamp(Readout.GetBillingPar("2.6.3", iBillingCounter, 1));

        //        billing.Check = ValidityCheck.Ok;
        //    }
        //    sr.StTable.Add(billing);
        //    return billing.Check == ValidityCheck.Ok;
        //}
    }
}
