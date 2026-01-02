using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SharedDataStore;
using System;
using System.Collections.Generic;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_Siemens_DataManager : IEC62056_DataManager
    {
        #region COMANDI =========================================================================================================

        public IEC62056_Siemens_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            COMMAND_TIME = new IEC62056Command('6', "200");
            COMMAND_DATE = new IEC62056Command('6', "201");
            COMMAND_DATETIME = new IEC62056Command('2', "C001");
            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('6', "P.98", "1yyMMddHHmmss") }; //P.200
            COMMAND_DBASE15 = new IEC62056Command('6', "P.01", "1yyMMddHHmm");
            //COMMAND_BILLINGCOUNTER = new IEC62056Command('6', "700");
            //COMMAND_BILLINGDATE = new IEC62056Command('6', "203");

            //180       A+      READOUT_EEA_Tot
            //380       A-      READOUT_EEAexp_Tot
            //580       Q1      READOUT_EERInd_Tot      (Inductive import)
            //680       Q2      READOUT_EERCap_Tot      (Capacitive import)
            //780       Q3      READOUT_EERexpInd_Tot   (Inductive export)
            //880       Q4      READOUT_EERexpCap_Tot   (Capacitive export)

            READOUT_BILLINGCOUNTER = new tReadoutElement("700");
            READOUT_BILLINGDATE = new tReadoutElement("203");

            READOUT_EEA_Tot = new tReadoutElement("180");  //A+
            READOUT_EEA_F1 = new tReadoutElement("191");
            READOUT_EEA_F2 = new tReadoutElement("192");
            READOUT_EEA_F3 = new tReadoutElement("193");

            READOUT_EEAexp_Tot = new tReadoutElement("380");  //A-
            READOUT_EEAexp_F1 = new tReadoutElement("391");
            READOUT_EEAexp_F2 = new tReadoutElement("392");
            READOUT_EEAexp_F3 = new tReadoutElement("393");

            READOUT_EERInd_Tot = new tReadoutElement("580");  //Q1
            READOUT_EERInd_F1 = new tReadoutElement("591");
            READOUT_EERInd_F2 = new tReadoutElement("592");
            READOUT_EERInd_F3 = new tReadoutElement("593");

            READOUT_EERexpCap_Tot = new tReadoutElement("880");    //Q4
            READOUT_EERexpCap_F1 = new tReadoutElement("891");
            READOUT_EERexpCap_F2 = new tReadoutElement("892");
            READOUT_EERexpCap_F3 = new tReadoutElement("893");

            READOUT_EERexpInd_Tot = new tReadoutElement("780"); //Q3
            READOUT_EERexpInd_F1 = new tReadoutElement("791");
            READOUT_EERexpInd_F2 = new tReadoutElement("792");
            READOUT_EERexpInd_F3 = new tReadoutElement("793");

            READOUT_EERCap_Tot = new tReadoutElement("680");    //Q2
            READOUT_EERCap_F1 = new tReadoutElement("691");
            READOUT_EERCap_F2 = new tReadoutElement("692");
            READOUT_EERCap_F3 = new tReadoutElement("693");

            READOUT_EPAMax_F1 = new tReadoutElement("161");
            READOUT_EPAMax_F2 = new tReadoutElement("162");
            READOUT_EPAMax_F3 = new tReadoutElement("163");
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1C1");
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1C2");
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1C3");

            READOUT_EPAexpMax_F1 = new tReadoutElement("361");
            READOUT_EPAexpMax_F2 = new tReadoutElement("362");
            READOUT_EPAexpMax_F3 = new tReadoutElement("363");
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("3C1");
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("3C2");
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("3C3");

        }
        #endregion

        #region Time Extraction Helpers =========================================================================================

        //public override DateTime ExtractDbaseTimeStamp(string sOrario) //XyyMMddHHmm
        //{
        //    return ExtractTimeStamp(sOrario.Substring(1) + "00");
        //}

        public override ClockValue ExtractBillingMaxTimeStamp(string sOrario) //MMddHHmm
        {
            ClockValue cv = new ClockValue();
            cv.When = DateTime.MinValue;

            if (!string.IsNullOrEmpty(sOrario) && sOrario.Length == 8)
            {
                int iYear, iMonth, iDay, iHour, iMinute;
                if (int.TryParse(sOrario.Substring(0, 2), out iMonth) &&
                    int.TryParse(sOrario.Substring(2, 2), out iDay) &&
                    int.TryParse(sOrario.Substring(4, 2), out iHour) &&
                    int.TryParse(sOrario.Substring(6, 2), out iMinute))
                {
                    //Poichè abbiamo solo memoria di un periodo di fatturazione l'anno lo ricavo dal mese: se il mese segnato è il 12 significa che adsso che lo leggo sono nell'anno successivo
                    iYear = DateTime.Now.Year;
                    if (iMonth == 12)
                        iYear--;
                    //Il siemens riporta come ora valida le 24.00 (nel periodo di fatturazione) non posso quindi usare questo valore di ora per la creazione diretta del DateTime
                    try
                    {
                        cv.When = new DateTime(iYear, iMonth, iDay, 0, 0, 0);
                        cv.When += new TimeSpan(iHour, iMinute, 0);
                    }
                    catch (Exception)
                    {
                        LoggerManager.Warn("Bad format conversion for DateTime: " + sOrario);
                    }
                }
            }
            cv.IsLegal = CalendarHelper.TimeStampInDstRange(cv.When);
            return cv;
        }



        #endregion

        protected override string AddInfoAggiuntive2(uint uiDescrizione)
        {
            return StringBitHelper.PrintSpaced((ushort)uiDescrizione);
        }

        protected override uint GetMaskEventi(uint uiDescrizione)
        {
            return uiDescrizione;
        }

        public override List<MeterReading> ExtractMeterReadings(int index, DateTime dt, tReadOut readout)
        {
            List<MeterReading> list = base.ExtractMeterReadings(index, dt, readout);

            // Per ora ignora i totalizzatori per fascia
            //Recupero dell'eventuale MAX in fascia 4
            double maxF4;
            MeterReading mr;
            OutType type;

            maxF4 = GetWatt(readout.GetBillingPar("164", 0, index));
            type = (index == -1) ? OutType.PiccoPotAtt : OutType.PiccoPotAtt_pf;
            mr = list.Find(p => p.PhysicalQuantity == type);
            if (mr != null && maxF4 > mr.Value)
                mr.Value = maxF4;

            maxF4 = GetWatt(readout.GetBillingPar("364", 0, index));
            type = (index == -1) ? OutType.PiccoPotAttExp : OutType.PiccoPotAttExp_pf;
            mr = list.Find(p => p.PhysicalQuantity == type);
            if (mr != null && maxF4 > mr.Value)
                mr.Value = maxF4;

            return list;
        }

        public override MeterReading[] ExtractBillingReadings(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        {
            MeterReading[] mr = base.ExtractBillingReadings(iIndex, iID, dtRif, ReadOut);

            bool extended = mr.Length > 7;

            double dTmp = GetWatt(ReadOut.GetBillingPar("164", 0, iIndex));
            int EMaxP_F1_index = extended ? 6 : 4;
            if (dTmp > mr[EMaxP_F1_index].Value)
            {
                mr[EMaxP_F1_index].Value = dTmp;

            }

            if (!extended) return mr;

            dTmp = GetWatt(ReadOut.GetBillingPar("364", 0, iIndex));
            int EMaxQ_F1_index = 9;

            if (dTmp > mr[EMaxQ_F1_index].Value)
            {
                mr[EMaxQ_F1_index].Value = dTmp;
            }

            return mr;
        }

        //public override MeterTable ExtractBillingTable(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        //{
        //    //Ricerca valori ed inserimento diretto in Billing Table elettrica
        //    ElectricalBillingTable billing = (ElectricalBillingTable)base.ExtractBillingTable(iIndex, iID, dtRif, ReadOut);

        //    //Somma della IV fascia alla I
        //    //Prelievo
        //    billing.EEA_F1 += GetWatt(ReadOut.GetBillingPar("194", 0, iIndex));
        //    billing.EERInd_F1 += GetWatt(ReadOut.GetBillingPar("594", 0, iIndex));
        //    billing.EERCap_F1 += GetWatt(ReadOut.GetBillingPar("894", 0, iIndex));
        //    //Recupero dell'eventuale MAX in fascia 4
        //    double dTmp;
        //    dTmp = GetWatt(ReadOut.GetBillingPar("164", 0, iIndex));
        //    if (dTmp > billing.EMaxP_F1)
        //    {
        //        billing.EMaxP_F1 = dTmp;
        //        billing.ETimeStampMaxP_F1 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar("1C4", 0, iIndex));
        //    }
        //    //Scambio
        //    if (billing.EEAexp_Tot > 0)
        //    {
        //        billing.EEAexp_F1 += GetWatt(ReadOut.GetBillingPar("394", 0, iIndex));
        //        billing.EERexpCap_F1 += GetWatt(ReadOut.GetBillingPar("694", 0, iIndex));
        //        billing.EERexpInd_F1 += GetWatt(ReadOut.GetBillingPar("794", 0, iIndex));
        //        dTmp = GetWatt(ReadOut.GetBillingPar("364", 0, iIndex));
        //        if (dTmp > billing.EMaxQ_F1)
        //        {
        //            billing.EMaxQ_F1 = dTmp;
        //            billing.ETimeStampMaxQ_F1 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar("3C4", 0, iIndex));
        //        }
        //    }
        //    return billing;
        //}


        //public override bool EstraiBillingValues(string sReadout, DateTime dtBilling, StrategyResult sr)     //Il dtBilling non serve nel caso di singolo billing
        //{
        //    Readout = new tReadOut_Siemens(sReadout);
        //    //Ricerca valori ed inserimento diretto in Billing Table elettrica
        //    ElectricalBillingTable billing = new ElectricalBillingTable();
        //    billing.Tipo = TipoTable.TableDatiFattElettrico;
        //    billing.DataS = DateTime.Now;
        //    billing.DataRif = dtBilling;

        //    int iBillingCounter = GetBillingCounter(dtBilling, sr.IDTLT);
        //    if (iBillingCounter < 0)
        //    {
        //        billing.Check = ValidityCheck.Invalid; //TODO Simone: oppure è meglio Null?
        //    }
        //    else
        //    {
        //        billing.LettureAConsumo = true;   //I valori di energia di fascia sono i consumi del mese
        //        billing.Counter = (uint)iBillingCounter;
        //        string sKeyString = iBillingCounter.ToString("00");

        //        billing.EEA_Tot = GetWatt(Readout.GetBillingPar("180", iBillingCounter, 0));
        //        billing.EEA_F1 = GetWatt(Readout.GetBillingPar("191", iBillingCounter, 0));
        //        billing.EEA_F2 = GetWatt(Readout.GetBillingPar("192", iBillingCounter, 0));
        //        billing.EEA_F3 = GetWatt(Readout.GetBillingPar("193", iBillingCounter, 0));
        //        billing.EEA_F1 += GetWatt(Readout.GetBillingPar("194", iBillingCounter, 0));

        //        billing.EEAexp_Tot = GetWatt(Readout.GetBillingPar("380", iBillingCounter, 0));
        //        billing.EEAexp_F1 = GetWatt(Readout.GetBillingPar("391", iBillingCounter, 0));
        //        billing.EEAexp_F2 = GetWatt(Readout.GetBillingPar("392", iBillingCounter, 0));
        //        billing.EEAexp_F3 = GetWatt(Readout.GetBillingPar("393", iBillingCounter, 0));
        //        billing.EEAexp_F1 += GetWatt(Readout.GetBillingPar("394", iBillingCounter, 0));

        //        billing.EERInd_Tot = GetWatt(Readout.GetBillingPar("580", iBillingCounter, 0));
        //        billing.EERInd_F1 = GetWatt(Readout.GetBillingPar("591", iBillingCounter, 0));
        //        billing.EERInd_F2 = GetWatt(Readout.GetBillingPar("592", iBillingCounter, 0));
        //        billing.EERInd_F3 = GetWatt(Readout.GetBillingPar("593", iBillingCounter, 0));
        //        billing.EERInd_F1 += GetWatt(Readout.GetBillingPar("594", iBillingCounter, 0));

        //        billing.EERexpCap_Tot = GetWatt(Readout.GetBillingPar("680", iBillingCounter, 0));
        //        billing.EERexpCap_F1 = GetWatt(Readout.GetBillingPar("691", iBillingCounter, 0));
        //        billing.EERexpCap_F2 = GetWatt(Readout.GetBillingPar("692", iBillingCounter, 0));
        //        billing.EERexpCap_F3 = GetWatt(Readout.GetBillingPar("693", iBillingCounter, 0));
        //        billing.EERexpCap_F1 += GetWatt(Readout.GetBillingPar("694", iBillingCounter, 0));

        //        billing.EERexpInd_Tot = GetWatt(Readout.GetBillingPar("780", iBillingCounter, 0));
        //        billing.EERexpInd_F1 = GetWatt(Readout.GetBillingPar("791", iBillingCounter, 0));
        //        billing.EERexpInd_F2 = GetWatt(Readout.GetBillingPar("792", iBillingCounter, 0));
        //        billing.EERexpInd_F3 = GetWatt(Readout.GetBillingPar("793", iBillingCounter, 0));
        //        billing.EERexpInd_F1 += GetWatt(Readout.GetBillingPar("794", iBillingCounter, 0));

        //        billing.EERCap_Tot = GetWatt(Readout.GetBillingPar("880", iBillingCounter, 0));
        //        billing.EERCap_F1 = GetWatt(Readout.GetBillingPar("891", iBillingCounter, 0));
        //        billing.EERCap_F2 = GetWatt(Readout.GetBillingPar("892", iBillingCounter, 0));
        //        billing.EERCap_F3 = GetWatt(Readout.GetBillingPar("893", iBillingCounter, 0));
        //        billing.EERCap_F1 += GetWatt(Readout.GetBillingPar("894", iBillingCounter, 0));

        //        //-----------------------------------------------------------------------------------------------------------------
        //        billing.ETimeStampMaxP_F1 = new ClockValue();
        //        billing.ETimeStampMaxP_F2 = new ClockValue();
        //        billing.ETimeStampMaxP_F3 = new ClockValue();
        //        double dTmp1, dTmp2;
        //        dTmp1 = GetWatt(Readout.GetBillingPar("161", iBillingCounter, 0));
        //        dTmp2 = GetWatt(Readout.GetBillingPar("164", iBillingCounter, 0));
        //        if (dTmp1 >= dTmp2)
        //        {
        //            billing.EMaxP_F1 = dTmp1;
        //            billing.ETimeStampMaxP_F1.When = ExtractTimeStamp(Readout.GetBillingPar("161", iBillingCounter, 1));
        //        }
        //        else
        //        {
        //            billing.EMaxP_F1 = dTmp2;
        //            billing.ETimeStampMaxP_F1.When = ExtractTimeStamp(Readout.GetBillingPar("164", iBillingCounter, 1));
        //        }
        //        billing.EMaxP_F2 = GetWatt(Readout.GetBillingPar("162", iBillingCounter, 0));
        //        billing.ETimeStampMaxP_F2.When = ExtractTimeStamp(Readout.GetBillingPar("162", iBillingCounter, 1));
        //        billing.EMaxP_F3 = GetWatt(Readout.GetBillingPar("163", iBillingCounter, 0));
        //        billing.ETimeStampMaxP_F3.When = ExtractTimeStamp(Readout.GetBillingPar("163", iBillingCounter, 1));

        //        //-----------------------------------------------------------------------------------------------------------------
        //        billing.ETimeStampMaxQ_F1 = new ClockValue();
        //        billing.ETimeStampMaxQ_F2 = new ClockValue();
        //        billing.ETimeStampMaxQ_F3 = new ClockValue();


        //        dTmp1 = GetWatt(Readout.GetBillingPar("361", iBillingCounter, 0));
        //        dTmp2 = GetWatt(Readout.GetBillingPar("364", iBillingCounter, 0));
        //        if (dTmp1 >= dTmp2)
        //        {
        //            billing.EMaxQ_F1 = dTmp1;
        //            billing.ETimeStampMaxQ_F1.When = ExtractTimeStamp(Readout.GetBillingPar("361", iBillingCounter, 1));
        //        }
        //        else
        //        {
        //            billing.EMaxQ_F1 = dTmp2;
        //            billing.ETimeStampMaxQ_F1.When = ExtractTimeStamp(Readout.GetBillingPar("364", iBillingCounter, 1));
        //        }
        //        billing.EMaxQ_F2 = GetWatt(Readout.GetBillingPar("362", iBillingCounter, 0));
        //        billing.ETimeStampMaxQ_F2.When = ExtractTimeStamp(Readout.GetBillingPar("362", iBillingCounter, 1));
        //        billing.EMaxQ_F3 = GetWatt(Readout.GetBillingPar("363", iBillingCounter, 0));
        //        billing.ETimeStampMaxQ_F3.When = ExtractTimeStamp(Readout.GetBillingPar("363", iBillingCounter, 1));

        //        billing.Check = ValidityCheck.Ok;
        //    }
        //    sr.StTable.Add(billing);
        //    return (billing.Check == ValidityCheck.Ok);
        //}

        public override tReadOut GetReadout(string sTxt)
        {
            return new tReadOut_Siemens(sTxt);
        }

        protected class tReadOut_Siemens : tReadOut
        {
            public tReadOut_Siemens(string sTxt)
                : base(sTxt)
            {
            }
            public override string FormatBillingKey(string key, int iPostfixIndex)
            {
                return key + iPostfixIndex.ToString("00");
            }
        }
    }
}
