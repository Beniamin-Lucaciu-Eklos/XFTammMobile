using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_Iskra_DataManager : IEC62056_DataManager
    {
        #region COMANDI =======================================================================================================

        public IEC62056_Iskra_DataManager(DeviceParameters Parameters,Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            COMMAND_TIME = new IEC62056Command('1', "0.9.1");
            COMMAND_DATE = new IEC62056Command('1', "0.9.2");
            COMMAND_DATETIME = new IEC62056Command('1', "0.9.4");
            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('5', "P.98", "1yyMMddHHmmss") };

            COMMAND_DBASE15 = new IEC62056Command('5', "P.01", "1yyMMddHHmm");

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

            READOUT_EERCap_Tot = new tReadoutElement("6.8.0");
            READOUT_EERCap_F1 = new tReadoutElement("6.8.1");
            READOUT_EERCap_F2 = new tReadoutElement("6.8.2");
            READOUT_EERCap_F3 = new tReadoutElement("6.8.3");

            READOUT_EERexpCap_Tot = new tReadoutElement("8.8.0");
            READOUT_EERexpCap_F1 = new tReadoutElement("8.8.1");
            READOUT_EERexpCap_F2 = new tReadoutElement("8.8.2");
            READOUT_EERexpCap_F3 = new tReadoutElement("8.8.3");

            READOUT_EERexpInd_Tot = new tReadoutElement("7.8.0");
            READOUT_EERexpInd_F1 = new tReadoutElement("7.8.1");
            READOUT_EERexpInd_F2 = new tReadoutElement("7.8.2");
            READOUT_EERexpInd_F3 = new tReadoutElement("7.8.3");

            READOUT_EPAMax_Tot = new tReadoutElement("1.6.0");
            READOUT_EPAMax_F1 = new tReadoutElement("1.6.1");
            READOUT_EPAMax_F2 = new tReadoutElement("1.6.2");
            READOUT_EPAMax_F3 = new tReadoutElement("1.6.3");
            READOUT_EPAMax_F4 = new tReadoutElement("1.6.4");
            READOUT_ETimeStampMaxP_Tot = new tReadoutElement("1.6.0", 1);
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1.6.1", 1);
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1.6.2", 1);
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1.6.3", 1);

            READOUT_EPAexpMax_Tot = new tReadoutElement("2.6.0");
            READOUT_EPAexpMax_F1 = new tReadoutElement("2.6.1");
            READOUT_EPAexpMax_F2 = new tReadoutElement("2.6.2");
            READOUT_EPAexpMax_F3 = new tReadoutElement("2.6.3");
            READOUT_EPAexpMax_F4 = new tReadoutElement("2.6.4");
            READOUT_ETimeStampMaxPexp_Tot = new tReadoutElement("2.6.0", 1);
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("2.6.1", 1);
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("2.6.2", 1);
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("2.6.3", 1);

        }

        #endregion

        #region Eventi ========================================================================================================

        //Generalizzato abbastanza nella classe base da potere fare a meno di questo metodo specifico
        //protected override bool ExtractSingleEventLog(string sEvent, int nLogQueue, List<MeterEvent> lme, ref UInt32? previousStatus, ref DateTime dtLastEvent)
        //{
        //    //(130527091017)(0010)
        //    string[] sPart;
        //    string sHeader;
        //    if (!DecodeRow(sEvent, out sHeader, out sPart))
        //        return false;
        //    //ISKRA ritorna header vuoto se la lettura è corretta, altrimenti è un ER
        //    if (sHeader == null || sHeader.Length != 0)
        //        return false;
        //    MeterEvent mev = new MeterEvent();
        //    mev.Canale = 0;
        //    mev.DataEvento = ExtractEventTimeStamp(sPart[0]);// DateTime.ParseExact(sPart[0], "yyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        //    mev.Descrizione = sPart[1];
        //    mev.SourceQueue = nLogQueue;
        //    lme.Add(mev);
        //    if (dtLastEvent < mev.DataEvento)
        //        dtLastEvent = mev.DataEvento;
        //    return true;
        //}

        #endregion

        #region Estrazione dati DB15 ==========================================================================================

        /// <summary>
        /// Estrae dalla riga di Db la stringa di 12 caratteri corrispondente al timestamp del campione
        /// </summary>
        /// <param name="sHeaderParts">Campi del record (valori tra parentesi)</param>
        /// <returns>Stringa nel formato yyMMddHHmmss</returns>
        public override string GetTimestampStringFromDbHeader(string[] sHeaderParts)
        {
            return sHeaderParts[0];
        }

        #endregion

        #region PostProcess ===================================================================================================



        /// <summary>
        /// Esplicita il valore numerico dell'evento fornendo la descrizione corrispondente e altre informazioni di contorno
        /// </summary>
        /// <param name="mEv">Evento da esplicitare</param>
        /// <returns>Vero se il codice è stato riconosciuto ed elaborato</returns>
        public override List<MeterEvent> UpdateEventDescriptionShared(MeterEvent mEv)
        {
            List<MeterEvent> Result = new List<MeterEvent>();

            UInt32 numericValue;
           
            if (UInt32.TryParse(mEv.Descrizione, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out numericValue))
            {               
                if (numericValue <= 0x7FFF)
                {
                    Result.AddRange(base.UpdateEventDescriptionShared(mEv));
                    //string InfoAggiuntive2 = StringBitHelper.PrintSpaced((UInt16)numericValue); //Formato binario
                    //foreach (MeterEvent eve in Result)
                    //    eve.InfoAggiuntive2 = InfoAggiuntive2;
                }
                else
                {
                    Result.Add(DecodeEventNetQualShared(numericValue, mEv));
                }                
            }
                
            return Result;
        }

        protected override string AddInfoAggiuntive2(uint uiDescrizione)
        {
            return StringBitHelper.PrintSpaced((ushort)uiDescrizione);
        }



        protected MeterEvent DecodeEventNetQualShared(uint numericValue, MeterEvent mEv)
        {
            DeviceEventInfoV1 item = DeviceEventsMapper.GetInfo(Cost, (int)numericValue, MdmDeviceEventQueue.NonMetrological);

            mEv.HexEvento = mEv.Descrizione;

            if (!string.IsNullOrEmpty(item.RawDescription))
            {
               mEv.Descrizione = item.RawDescription;
            }

            mEv.GlobalID = (int)item.Value;
            mEv.InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing);

            return mEv;          
        }

       
        #endregion

        //Usare il base
        //public override MeterTable ExtractBillingTable(int iIndex, int iID, DateTime dtBilling, tReadOut ReadOut)
        //{
        //    return base.ExtractBillingTable(iIndex, iID, dtBilling, ReadOut);
        //}

        public override tReadOut GetReadout(string sTxt)
        {
            return new tReadOut_Iskra(sTxt);
        }

        protected class tReadOut_Iskra : tReadOut
        {
            public tReadOut_Iskra(string sTxt)
                : base(sTxt)
            {
            }
            public override string FormatBillingKey(string key, int iPostfixIndex)
            {
                return key + "*" + iPostfixIndex.ToString("00");
            }
        }
    }
}
