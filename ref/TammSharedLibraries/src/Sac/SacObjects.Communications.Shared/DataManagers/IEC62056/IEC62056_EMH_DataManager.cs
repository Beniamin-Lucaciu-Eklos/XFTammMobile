using SACObjects.Communications;
using SharedDataStore;
using System;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;


namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_EMH_DataManager : IEC62056_DataManager
    {
        #region COMANDI =========================================================================================================

        public IEC62056_EMH_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            COMMAND_TIME = new IEC62056Command('6', "0.9.1");
            COMMAND_DATE = new IEC62056Command('6', "0.9.2");
            COMMAND_DATETIME = new IEC62056Command('2', "C003");
            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('6', "P.98", "yyMMddHHmm") };
            COMMAND_DBASE15 = new IEC62056Command('6', "P.01", "1yyMMddHHmm");
            COMMAND_VF = new IEC62056Command('6', "0.2.0");
            //COMMAND_BILLINGCOUNTER = new IEC62056Command('6', "0.1.0");
            //COMMAND_BILLINGDATE = new IEC62056Command('6', "0.1.2");

            READOUT_BILLINGCOUNTER = new tReadoutElement("0.1.0");
            READOUT_BILLINGDATE = new tReadoutElement("0.1.2");
                                            
            READOUT_EEA_Tot = new tReadoutElement("1.8.0");   //Come da mail di tomi.balen@azurenergia.it del 26-01-2021: 
            READOUT_EEA_F1 = new tReadoutElement("1.8.1");    //totalizzatori di fasce 1.8.1; 1.8.2; 1.8.3 ogni fine mese si azzerano e ricominciano da zero, 
            READOUT_EEA_F2 = new tReadoutElement("1.8.2");    //Invece il totalizzatore 1.8.0 é sempre progressivo e non azzera mai.
            READOUT_EEA_F3 = new tReadoutElement("1.8.3");    //

            READOUT_EEAexp_Tot = new tReadoutElement("2.8.0");  //Energy Active power Export Energy tariff 0
            READOUT_EEAexp_F1 = new tReadoutElement("2.8.1");
            READOUT_EEAexp_F2 = new tReadoutElement("2.8.2");
            READOUT_EEAexp_F3 = new tReadoutElement("2.8.3");

            READOUT_EERInd_Tot = new tReadoutElement("5.8.0");  //Energy Reactive power Q1 Energy tariff 0
            READOUT_EERInd_F1 = new tReadoutElement("5.8.1");
            READOUT_EERInd_F2 = new tReadoutElement("5.8.2");
            READOUT_EERInd_F3 = new tReadoutElement("5.8.3");

            READOUT_EERexpCap_Tot = new tReadoutElement("8.8.0");   //Energy Reactive power Q4 Energy tariff 0
            READOUT_EERexpCap_F1 = new tReadoutElement("8.8.1");
            READOUT_EERexpCap_F2 = new tReadoutElement("8.8.2");
            READOUT_EERexpCap_F3 = new tReadoutElement("8.8.3");

            READOUT_EERexpInd_Tot = new tReadoutElement("7.8.0");  // Q3
            READOUT_EERexpInd_F1 = new tReadoutElement("7.8.1");
            READOUT_EERexpInd_F2 = new tReadoutElement("7.8.2");
            READOUT_EERexpInd_F3 = new tReadoutElement("7.8.3");

            READOUT_EERCap_Tot = new tReadoutElement("6.8.0"); // Q2
            READOUT_EERCap_F1 = new tReadoutElement("6.8.1");
            READOUT_EERCap_F2 = new tReadoutElement("6.8.2");
            READOUT_EERCap_F3 = new tReadoutElement("6.8.3");

            READOUT_EPAMax_Tot = new tReadoutElement("1.6.0");
            READOUT_EPAMax_F1 = new tReadoutElement("1.6.1");       //Maximum Active power Import Max.-Tariff 1
            READOUT_EPAMax_F2 = new tReadoutElement("1.6.2");       //Maximum Active power Import Max.-Tariff 2
            READOUT_EPAMax_F3 = new tReadoutElement("1.6.3");       //Maximum Active power Import Max.-Tariff 3
            READOUT_EPAMax_F4 = new tReadoutElement("1.6.4");       //Maximum Active power Import Max.-Tariff 4
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1.6.1", 1);  
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1.6.2", 1);
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1.6.3", 1);

            READOUT_EPAexpMax_Tot = new tReadoutElement("2.6.0");
            READOUT_EPAexpMax_F1 = new tReadoutElement("2.6.1");   //Non c'è
            READOUT_EPAexpMax_F2 = new tReadoutElement("2.6.2");
            READOUT_EPAexpMax_F3 = new tReadoutElement("2.6.3");
            READOUT_EPAexpMax_F4 = new tReadoutElement("2.6.4");
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("2.6.1", 1);
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("2.6.2", 1);
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("2.6.3", 1);
        }

        #endregion
        public override ClockValue ExtractDbaseTimeStamp(string sOrario)       //[S]yyMMddHHmm[ss]
        {
            //L'EMH IEC nel giorno di fine DST fornisce un timestamp relativo al passaggio fatto in questo modo:
            //P.01(1231029030000)
            //Mentre tutti gli altri IEC forniscono
            //P.01(1231029020000)
            //Questo comporta la creazione di una curva sbagliata. Siccome è l'unica anomalia lo correggo per farlo uguale agli altri IEC

            ClockValue Clock =  DefaultTimeStamp(sOrario);

            if (Clock.When.Hour == 3 && Clock.When.Date == CalendarHelper.GetEndOfDaylightSaving(Clock.When.Year).Date)
                Clock.When = Clock.When.AddHours(-1);

            return Clock;


        }

        public override MeterReading[] ExtractBillingReadings(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        {
            MeterReading[] mr =  base.ExtractBillingReadings(iIndex, iID, dtRif, ReadOut);

            bool extended = mr.Length > 7;

            double dTmp = GetWatt(ReadOut.GetBillingPar("1.6.4", 0, iIndex));
            int EMaxP_F1_index = extended ? 6 : 4;
            if (dTmp > mr[EMaxP_F1_index].Value)
            {
                mr[EMaxP_F1_index].Value = dTmp;
                
            }
            dTmp = GetWatt(ReadOut.GetBillingPar("2.6.4", 0, iIndex));

            int EMaxQ_F1_index = extended ? 9 : -1;
            if(EMaxQ_F1_index != -1 && dTmp > mr[EMaxQ_F1_index].Value)
            {
                mr[EMaxQ_F1_index].Value = dTmp;
            }

            return mr;
        }

        protected override uint GetMaskEventi(uint uiDescrizione)
        {
            return uiDescrizione;
        }

        public override MeterEvent CreateNewEvent(uint Code, uint uiDescrizione, MeterEvent eve)
        {
            MeterEvent NewEvent = new MeterEvent();

            DeviceEventInfoV1 item = DeviceEventsMapper.GetInfo(Cost, (int)Code, MdmDeviceEventQueue.NonMetrological);
            if (!string.IsNullOrEmpty(item.RawDescription))
                NewEvent.Descrizione = item.RawDescription;
            else
                NewEvent.Descrizione = Code.ToString("X");
            NewEvent.GlobalID = (int)item.Value;
            NewEvent.InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing);
            NewEvent.HexEvento = item.RawCode;
            NewEvent.ProgressivoEvento = eve.ProgressivoEvento;
            NewEvent.DataEvento = eve.DataEvento;
            NewEvent.SourceQueue = eve.SourceQueue;
            return NewEvent;
        }

        //Come da manuale EMH
        static readonly string[] EventiEMH = new string[] {
            "There is a critical meter error (certification relevant error)",
            "Running reserve of the meter clock is exhausted", 
            "Measured value interfered",   
            "Season change has taken place (summer time after winter time or vice versa)",  

            "Reset / Cumulation was carried out", 
            "Meter clock was set", 
            "Voltage return (1-phase) recognized after 3 phase voltage failure",
            "Voltage failure (3-phase) recognized",

            "A variable was changed by setting", 
            "There is at least one illegal operating condition",
            "Reserved for future extensions (always 0)",
            "There is at least one illegal external activation",

            "Reserved for future extensions (always 0)",
            "Log book was completely deleted",
            "Load profile memory was completely deleted",
            "The status word was logged before execution of the last setting of the time setting",
        };


        public override tReadOut GetReadout(string sTxt)
        {
            return new tReadOut_EMH(sTxt);
        }

        protected class tReadOut_EMH : tReadOut
        {
            public tReadOut_EMH(string sTxt)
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
