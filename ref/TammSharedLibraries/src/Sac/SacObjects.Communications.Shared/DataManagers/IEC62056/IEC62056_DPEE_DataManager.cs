using SharedDataStore;
using System;

/*
Codice	    Esempio Valore	    Descrizione
0-0:F.F.0	00000000	        Registro errori fatali
1-0:0.0.0	12090053	        Matricola software
1-0:0.0.1	000000000000	    ID 1
1-0:0.0.2	000000000000	    ID 2
1-0:0.9.1	111020	            Ora
1-0:0.9.2	160301	            Data
1-1:1.8.0	00000002.332*kWh	L123 Energia attiva assorbita
1-1:1.8.1	00000001.755*kWh	L123 Energia attiva assorbita Tariffa 1
1-1:1.8.2	00000000.382*kWh	L123 Energia attiva assorbita Tariffa 2
1-1:1.8.3	00000000.195*kWh	L123 Energia attiva assorbita Tariffa 3
1-1:1.8.4	00000000.000*kWh	
1-1:1.8.0*1	00000002.329*kWh	L123 Energia attiva assorbita VP (RTC,Comm.,IN)
1-1:1.8.1*1	00000001.755*kWh	L123 Energia attiva assorbita Tariffa 1 VP (RTC,Comm.,IN)
1-1:1.8.2*1	00000000.382*kWh	L123 Energia attiva assorbita Tariffa 2 VP (RTC,Comm.,IN)
1-1:1.8.3*1	00000000.192*kWh	L123 Energia attiva assorbita Tariffa 3 VP (RTC,Comm.,IN)
1-1:1.8.4*1	00000000.000*kWh	
1-1:1.8.0*2	00000002.245*kWh	L123 Energia attiva assorbita VP (RTC,Comm.,IN)
1-1:2.8.0	00005120.810*kWh	L123 Energia attiva erogata
1-1:2.8.1	00003519.626*kWh	L123 Energia attiva erogata Tariffa 1
1-1:2.8.2	00000745.257*kWh	L123 Energia attiva erogata Tariffa 2
1-1:2.8.3	00000855.926*kWh	L123 Energia attiva erogata Tariffa 3
1-1:2.8.4	00000000.000*kWh	
1-1:2.8.0*1	00005118.763*kWh	L123 Energia attiva erogata VP (RTC,Comm.,IN)
1-1:2.8.1*1	00003517.612*kWh	L123 Energia attiva erogata Tariffa 1 VP (RTC,Comm.,IN)
1-1:2.8.2*1	00000745.224*kWh	L123 Energia attiva erogata Tariffa 2 VP (RTC,Comm.,IN)
1-1:2.8.3*1	00000855.926*kWh	L123 Energia attiva erogata Tariffa 3 VP (RTC,Comm.,IN)
1-1:2.8.4*1	00000000.000*kWh	
1-1:2.8.0*2	00005015.123*kWh	L123 Energia attiva erogata VP (RTC,Comm.,IN)
1-1:3.8.0	00000090.663*kvarh	L123 Energia reattiva assorbita
1-1:3.8.1	00000054.551*kvarh	L123 Energia reattiva assorbita Tariffa 1
1-1:3.8.2	00000017.281*kvarh	L123 Energia reattiva assorbita Tariffa 2
1-1:3.8.3	00000018.831*kvarh	L123 Energia reattiva assorbita Tariffa 3
1-1:3.8.4	00000000.000*kvarh	
1-1:3.8.0*1	00000090.626*kvarh	L123 Energia reattiva assorbita VP (RTC,Comm.,IN)
1-1:3.8.1*1	00000054.522*kvarh	L123 Energia reattiva assorbita Tariffa 1 VP (RTC,Comm.,IN)
1-1:3.8.2*1	00000017.272*kvarh	L123 Energia reattiva assorbita Tariffa 2 VP (RTC,Comm.,IN)
1-1:3.8.3*1	00000018.831*kvarh	L123 Energia reattiva assorbita Tariffa 3 VP (RTC,Comm.,IN)
1-1:3.8.4*1	00000000.000*kvarh	
1-1:4.8.0	00000172.986*kvarh	L123 Energia reattiva erogata
1-1:4.8.1	00000008.527*kvarh	L123 Energia reattiva erogata Tariffa 1
1-1:4.8.2	00000043.944*kvarh	L123 Energia reattiva erogata Tariffa 2
1-1:4.8.3	00000120.514*kvarh	L123 Energia reattiva erogata Tariffa 3
1-1:4.8.4	00000000.000*kvarh	
1-1:4.8.0*1	00000172.884*kvarh	L123 Energia reattiva erogata VP (RTC,Comm.,IN)
1-1:4.8.1*1	00000008.527*kvarh	L123 Energia reattiva erogata Tariffa 1 VP (RTC,Comm.,IN)
1-1:4.8.2*1	00000043.944*kvarh	L123 Energia reattiva erogata Tariffa 2 VP (RTC,Comm.,IN)
1-1:4.8.3*1	00000120.412*kvarh	L123 Energia reattiva erogata Tariffa 3 VP (RTC,Comm.,IN)
1-1:4.8.4*1	00000000.000*kvarh	
1-1:5.8.0	00000000.381*kvarh	L123 Energia reattiva Q1
1-1:5.8.1	00000000.187*kvarh	L123 Energia reattiva Q1 Tariffa 1
1-1:5.8.2	00000000.133*kvarh	L123 Energia reattiva Q1 Tariffa 2
1-1:5.8.3	00000000.061*kvarh	L123 Energia reattiva Q1 Tariffa 3
1-1:5.8.4	00000000.000*kvarh	
1-1:5.8.0*1	00000000.381*kvarh	L123 Energia reattiva Q1 VP (RTC,Comm.,IN)
1-1:5.8.1*1	00000000.187*kvarh	L123 Energia reattiva Q1 Tariffa 1 VP (RTC,Comm.,IN)
1-1:5.8.2*1	00000000.133*kvarh	L123 Energia reattiva Q1 Tariffa 2 VP (RTC,Comm.,IN)
1-1:5.8.3*1	00000000.061*kvarh	L123 Energia reattiva Q1 Tariffa 3 VP (RTC,Comm.,IN)
1-1:5.8.4*1	00000000.000*kvarh	
1-1:5.8.0*2	00000000.368*kvarh	L123 Energia reattiva Q1 VP (RTC,Comm.,IN)
1-1:6.8.0	00000090.281*kvarh	L123 Energia reattiva Q2
1-1:6.8.1	00000054.364*kvarh	L123 Energia reattiva Q2 Tariffa 1
1-1:6.8.2	00000017.147*kvarh	L123 Energia reattiva Q2 Tariffa 2
1-1:6.8.3	00000018.770*kvarh	L123 Energia reattiva Q2 Tariffa 3
1-1:6.8.4	00000000.000*kvarh	
1-1:6.8.0*1	00000090.244*kvarh	L123 Energia reattiva Q2 VP (RTC,Comm.,IN)
1-1:6.8.1*1	00000054.335*kvarh  L123 Energia reattiva Q2 Tariffa 1 VP (RTC,Comm.,IN)
1-1:6.8.2*1	00000017.139*kvarh	L123 Energia reattiva Q2 Tariffa 2 VP (RTC,Comm.,IN)
1-1:6.8.3*1	00000018.770*kvarh	L123 Energia reattiva Q2 Tariffa 3 VP (RTC,Comm.,IN)
1-1:6.8.4*1	00000000.000*kvarh	
1-1:6.8.0*2	00000087.615*kvarh	L123 Energia reattiva Q2 VP (RTC,Comm.,IN)
1-1:7.8.0	00000167.294*kvarh	L123 Energia reattiva Q3
1-1:7.8.1	00000007.118*kvarh	L123 Energia reattiva Q3 Tariffa 1
1-1:7.8.2	00000041.932*kvarh	L123 Energia reattiva Q3 Tariffa 2
1-1:7.8.3	00000118.242*kvarh	L123 Energia reattiva Q3 Tariffa 3
1-1:7.8.4	00000000.000*kvarh	
1-1:7.8.0*1	00000167.289*kvarh	L123 Energia reattiva Q3 VP (RTC,Comm.,IN)
1-1:7.8.1*1	00000007.118*kvarh	L123 Energia reattiva Q3 Tariffa 1 VP (RTC,Comm.,IN)
1-1:7.8.2*1	00000041.932*kvarh	L123 Energia reattiva Q3 Tariffa 2 VP (RTC,Comm.,IN)
1-1:7.8.3*1	00000118.238*kvarh  L123 Energia reattiva Q3 Tariffa 3 VP (RTC,Comm.,IN)
1-1:7.8.4*1	00000000.000*kvarh	
1-1:7.8.0*2	00000162.788*kvarh	L123 Energia reattiva Q3 VP (RTC,Comm.,IN)
1-1:8.8.0	00000005.692*kvarh	L123 Energia reattiva Q4
1-1:8.8.1	00000001.408*kvarh	L123 Energia reattiva Q4 Tariffa 1
1-1:8.8.2	00000002.012*kvarh	L123 Energia reattiva Q4 Tariffa 2
1-1:8.8.3	00000002.271*kvarh	L123 Energia reattiva Q4 Tariffa 3
1-1:8.8.4	00000000.000*kvarh	
1-1:8.8.0*1	00000005.595*kvarh	L123 Energia reattiva Q4 VP (RTC,Comm.,IN)
1-1:8.8.1*1	00000001.408*kvarh	L123 Energia reattiva Q4 Tariffa 1 VP (RTC,Comm.,IN)
1-1:8.8.2*1	00000002.012*kvarh	L123 Energia reattiva Q4 Tariffa 2 VP (RTC,Comm.,IN)
1-1:8.8.3*1	00000002.174*kvarh	L123 Energia reattiva Q4 Tariffa 3 VP (RTC,Comm.,IN)
1-1:8.8.4*1	00000000.000*kvarh	
1-1:8.8.0*2	00000003.794*kvarh  L123 Energia reattiva Q4 VP (RTC,Comm.,IN)
1-1:1.6.0	00.0005*kW: 16-03-01 00:16	L123 Massima potenza attiva assorbita
1-1:1.6.1	00.0000*kW: 00-00-00 00:00	
1-1:1.6.2	00.0000*kW: 00-00-00 00:00	
1-1:1.6.3	00.0005*kW: 16-03-01 00:16	
1-1:1.6.4	00.0000*kW: 00-00-00 00:00	
1-1:1.6.0*1	00.0033*kW: 16-02-03 17:17	
1-1:1.6.1*1	00.0033*kW: 16-02-03 17:17	
1-1:1.6.2*1	00.0026*kW: 16-02-06 17:41	
1-1:1.6.3*1	00.0028*kW: 16-02-28 17:58	
1-1:1.6.4*1	00.0000*kW: 00-00-00 00:00	
1-1:2.6.0	01.1087*kW: 16-03-01 11:09	L123 Massima potenza attiva erogata
1-1:2.6.1	01.1087*kW: 16-03-01 11:09	
1-1:2.6.2	00.0537*kW: 16-03-01 07:59	
1-1:2.6.3	00.0000*kW: 00-00-00 00:00	
1-1:2.6.4	00.0000*kW: 00-00-00 00:00	
1-1:2.6.0*1	01.2312*kW: 16-02-19 12:22	
1-1:2.6.1*1	01.2312*kW: 16-02-19 12:22	
1-1:2.6.2*1	01.1083*kW: 16-02-20 12:22	
1-1:2.6.3*1	01.0990*kW: 16-02-21 12:42	
1-1:2.6.4*1	00.0000*kW: 00-00-00 00:00	
1-1:31.7.0	001.574*A       L1 Corrente di fase
1-1:51.7.0	001.582*A       L2 Corrente di fase
1-1:71.7.0	001.569*A       L3 Corrente di fase
1-1:32.7.0	239.34*V	    L1 Tensione di fase
1-1:52.7.0	239.60*V	    L2 Tensione di fase
1-1:72.7.0	238.99*V	    L3 Tensione di fase
1-1:13.7.0	1.000	        L123 Fattore di potenza
1-1:33.7.0	1.000	        L1 Fattore di potenza
1-1:53.7.0	1.000	        L2 Fattore di potenza
1-1:73.7.0	1.000	        L3 Fattore di potenza
1-1:1.7.0	00.0000*kW	    L123 Potenza attiva istantanea assorbita
1-1:2.7.0	01.1290*kW	    L123 Potenza attiva istantanea erogata
1-1:3.7.0	00.0085*kvar	L123 Potenza reattiva R+ istantanea assorbita
1-1:4.7.0	00.0000*kvar	L123 Potenza reattiva R- istantanea erogata
*/

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_DPEE_DataManager : IEC62056_DataManager
    {
        #region COMANDI =======================================================================================================

        public IEC62056_DPEE_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            COMMAND_TIME = new IEC62056Command('1', "1-0:0.9.1");       // OK
            COMMAND_DATE = new IEC62056Command('1', "1-0:0.9.2");       // OK
            COMMAND_DATETIME = new IEC62056Command('1', "0.9.4");
            //COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('5', "P.98", "1yyMMddHHmmss") };

            COMMAND_DBASE15 = new IEC62056Command('5', "P.01", "1yyMMddHHmm");

            READOUT_BILLINGCOUNTER = new tReadoutElement("1-0:0.1.0");  // non presente
            READOUT_BILLINGDATE = new tReadoutElement("1-0:0.1.2");     // non presente

            READOUT_EEA_Tot = new tReadoutElement("1-1:1.8.0");
            READOUT_EEA_F1 = new tReadoutElement("1-1:1.8.1");
            READOUT_EEA_F2 = new tReadoutElement("1-1:1.8.2");
            READOUT_EEA_F3 = new tReadoutElement("1-1:1.8.3");

            READOUT_EEAexp_Tot = new tReadoutElement("1-1:2.8.0");
            READOUT_EEAexp_F1 = new tReadoutElement("1-1:2.8.1");
            READOUT_EEAexp_F2 = new tReadoutElement("1-1:2.8.2");
            READOUT_EEAexp_F3 = new tReadoutElement("1-1:2.8.3");

            READOUT_EERInd_Tot = new tReadoutElement("1-1:5.8.0");
            READOUT_EERInd_F1 = new tReadoutElement("1-1:5.8.1");
            READOUT_EERInd_F2 = new tReadoutElement("1-1:5.8.2");
            READOUT_EERInd_F3 = new tReadoutElement("1-1:5.8.3");

            READOUT_EERCap_Tot = new tReadoutElement("1-1:6.8.0");
            READOUT_EERCap_F1 = new tReadoutElement("1-1:6.8.1");
            READOUT_EERCap_F2 = new tReadoutElement("1-1:6.8.2");
            READOUT_EERCap_F3 = new tReadoutElement("1-1:6.8.3");

            READOUT_EERexpCap_Tot = new tReadoutElement("1-1:8.8.0");
            READOUT_EERexpCap_F1 = new tReadoutElement("1-1:8.8.1");
            READOUT_EERexpCap_F2 = new tReadoutElement("1-1:8.8.2");
            READOUT_EERexpCap_F3 = new tReadoutElement("1-1:8.8.3");

            READOUT_EERexpInd_Tot = new tReadoutElement("1-1:7.8.0");
            READOUT_EERexpInd_F1 = new tReadoutElement("1-1:7.8.1");
            READOUT_EERexpInd_F2 = new tReadoutElement("1-1:7.8.2");
            READOUT_EERexpInd_F3 = new tReadoutElement("1-1:7.8.3");

            READOUT_EPAMax_Tot = new tReadoutElement("1-1:1.6.0");
            READOUT_EPAMax_F1 = new tReadoutElement("1-1:1.6.1");
            READOUT_EPAMax_F2 = new tReadoutElement("1-1:1.6.2");
            READOUT_EPAMax_F3 = new tReadoutElement("1-1:1.6.3");
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1-1:1.6.1", 1);
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1-1:1.6.2", 1);
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1-1:1.6.3", 1);

            READOUT_EPAexpMax_Tot = new tReadoutElement("1-1:2.6.0");
            READOUT_EPAexpMax_F1 = new tReadoutElement("1-1:2.6.1");
            READOUT_EPAexpMax_F2 = new tReadoutElement("1-1:2.6.2");
            READOUT_EPAexpMax_F3 = new tReadoutElement("1-1:2.6.3");
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("1-1:2.6.1", 1);
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("1-1:2.6.2", 1);
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("1-1:2.6.3", 1);
        }

        #endregion

        #region Eventi ========================================================================================================

        //Generalizzato abbastanza nella classe base da potere fare a meno di questo metodo specifico

        #endregion

        #region Estrazione dati DB15 ==========================================================================================

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="sHeaderParts"></param>
        /// <returns></returns>
        public override string GetTimestampStringFromDbHeader(string[] sHeaderParts)
        {
            return sHeaderParts[0];
        }

        #endregion

        #region Estrazione dati billing ====================================================================================
        public override ClockValue ExtractBillingMaxTimeStamp(string sOrario)  //[S]yyMMddHHmm[ss]
        {
            ClockValue cv = new ClockValue();
            if (string.IsNullOrEmpty(sOrario))
            {
                cv.When = DateTime.MinValue;
            }
            else
            {
                string data = sOrario.Substring(0, 2) + sOrario.Substring(3, 2) + sOrario.Substring(6, 2);
                string ora = sOrario.Substring(9, 2) + sOrario.Substring(12, 2) + "00";
                DateTime dtTmp = GetDate(data);
                if (dtTmp != DateTime.MinValue)
                    dtTmp += GetTime(ora);
                cv.When = dtTmp;
            }
            return cv;
        }
        #endregion


        #region PostProcess ===================================================================================================

        

        #endregion

        //Usare il base
        //public override MeterTable ExtractBillingTable(int iIndex, int iID, DateTime dtBilling, tReadOut ReadOut)
        //{
        //    return base.ExtractBillingTable(iIndex, iID, dtBilling, ReadOut);
        //}

        public override tReadOut GetReadout(string sTxt)
        {
            return new tReadOut_DPEE(sTxt);
        }

        protected class tReadOut_DPEE : tReadOut
        {
            public tReadOut_DPEE(string sTxt)
                : base(sTxt)
            {
            }
            public override string FormatBillingKey(string key, int iPostfixIndex)
            {
                return key + "*" + iPostfixIndex.ToString("0");
            }
        }
    }
}
