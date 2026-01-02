using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_Elster_DataManager : IEC62056_DataManager
    {
        public string DeviceType;

        #region COMANDI =======================================================================================================
        public IEC62056Command COMMAND_SHIFT_TIME;

        public IEC62056Command COMMAND_SCHIDENTIFICATION;

        public IEC62056Command COMMAND_CUMULATIVE;
        public IEC62056Command COMMAND_MAXDEMAND;

        public IEC62056Command COMMAND_DBASE15REQ;
        public IEC62056Command COMMAND_DBASE15GET;

        public IEC62056Command COMMAND_BILLINGDATA;

        public IEC62056_Elster_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
  
            COMMAND_SHIFT_TIME = new IEC62056Command('1', "862001");
            COMMAND_DATE = new IEC62056Command('1', "861001");

            COMMAND_SCHIDENTIFICATION = new IEC62056Command('1', "795001");

            COMMAND_CUMULATIVE = new IEC62056Command('1', "507");
            COMMAND_MAXDEMAND = new IEC62056Command('1', "510");

            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('1', "701"), new IEC62056Command('1', "693"), new IEC62056Command('1', "694") }; //Era 544

            COMMAND_DBASE15REQ = new IEC62056Command('1', "551001");
            COMMAND_DBASE15GET = new IEC62056Command('1', "550");

            // non utilizzato per richiedere dati ma utilizzato per scrivere nel log da IEC62056Strategy.AskDbase15()
            // quindi va lasciata questa inizializzazione
            COMMAND_DBASE15 = new IEC62056Command('1', "551001", "1yyMMddHHmm");

            COMMAND_BILLINGDATA = new IEC62056Command('1', "543");

        }

        #endregion

        #region SchemeIdentification ==========================================================================================
        public enum schemeIdentification
        {
            none,
            MUNLmod2,
            FNL34WB
        }

        public schemeIdentification DecodeSchIdent(string schData)
        {
            schemeIdentification schId = schemeIdentification.none;

            if (schData == "4D554E4C6D6F6432")
            {
                schId = schemeIdentification.MUNLmod2;
            }
            else if (schData == "464E4C333457422D" || schData == "535441323231392D" || schData == "4D554E4C6D6F6433")
            {   //Il nuovo modello MUNLmod3 è compatibile con FNL34WB- e STA2219-  
                schId = schemeIdentification.FNL34WB;
            }
            return schId;
        }

        #endregion

        #region Eventi ========================================================================================================
        public virtual List<MeterEvent> ExtractElsterEventLogs(string sData, int nLogQueue, DateTime dtSelectiveAccessStart)
        {
            return new List<MeterEvent>();
        }


        public override List<MeterEvent> UpdateEventDescriptionShared(MeterEvent mEv)
        {
            return new List<MeterEvent>() { mEv };
        }


        #endregion

        #region Estrazione dati DB15 ==========================================================================================
        // Indice per mettere nel giusto slot le misure di power down nel giorno di cambio da ora legale a solare (un'ora in più) 
        int IndexForSpecialDay = 0;
        // dati complessivi di un giorno di profiling
        private string _lpData;

        private bool _lpHeaderValid;

        // data del profiling
        private DateTime _dateProf;

        // numero canali acquisiti
        private int _nCh;

        // numero di canale delle grandezze da estrarre (se -1 non acquisita)
        private int _lpEImpMis;
        private int _lpEExpMis;
        private int _lpEQ1Mis;
        private int _lpEQ2Mis;
        private int _lpEQ3Mis;
        private int _lpEQ4Mis;

        private class periodMis
        {
            public double? EaImp;
            public double? ErIndImp;
            public double? ErCapImp;
            public double? EaExp;
            public double? ErIndExp;
            public double? ErCapExp;
            public string status;
        }

        public delegate string GetProfileMoreDataDelegate();

        /// <summary>
        /// Imposta i dati del primo pacchetto dei dati del profilo 
        /// </summary>
        /// <param name="header"></param>
        /// <returns></returns>
        public bool SetLoadProfileHeaderPack(string header, out string error)
        {
            _lpData = header;
            _lpHeaderValid = false;
            error = "";

            // verifica marker inizio
            if (_lpData.Substring(0, 2) != "E4")
            {
                error = "new day marker 'E4' not found";
                return false;
            }

            // estrae timestamp
            DecodeTST(_lpData.Substring(2, 8), out _dateProf);

            // estrae configurazione canali              102M139G_Final Updated New Logo.pdf 2.11.1
            string scc = _lpData.Substring(10, 4);
            UInt16 chcfg;
            if (UInt16.TryParse(scc, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out chcfg) == false)
            {
                error = "invalid channels config";
                return false;
            }

            int numCh = 0;
            _lpEImpMis = -1;
            if ((chcfg & 0x0001) == 0x0001)
            {
                _lpEImpMis = numCh++;
            }
            _lpEExpMis = -1;
            if ((chcfg & 0x0002) == 0x0002)
            {
                _lpEExpMis = numCh++;
            }
            _lpEQ1Mis = -1;
            if ((chcfg & 0x0004) == 0x0004)
            {
                _lpEQ1Mis = numCh++;
            }
            _lpEQ2Mis = -1;
            if ((chcfg & 0x0008) == 0x0008)
            {
                _lpEQ2Mis = numCh++;
            }
            _lpEQ3Mis = -1;
            if ((chcfg & 0x0010) == 0x0010)
            {
                _lpEQ3Mis = numCh++;
            }
            _lpEQ4Mis = -1;
            if ((chcfg & 0x0020) == 0x0020)
            {
                _lpEQ4Mis = numCh++;
            }

            // calcola il numero di canali acquisiti
            _nCh = 0;
            for (int i = 0; i < 7; i++)
            {
                if ((chcfg >> i & 0x0001) == 0x0001)
                {
                    _nCh++;
                }
            }
            for (int i = 8; i < 15; i++)
            {
                if ((chcfg >> i & 0x0001) == 0x0001)
                {
                    _nCh++;
                }
            }

            // verifica che il campionamento sia al quarto d'ora
            if (_lpData.Substring(14, 2) != "77")
            {
                error = "sample period <> 15 min";
                return false;
            }


            _lpHeaderValid = true;
            return true;
        }

        /// <summary>
        /// Decodifica una stringa sTst esadecimale epochtime con LSB in testa e MSB in coda
        /// e valorizza un datetime dt
        /// </summary>
        /// <param name="sTst"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        protected static bool DecodeTST(string sTst, out DateTime dt)
        {
            dt = DateTime.MinValue;

            string ts = sTst.Substring(6, 2) + sTst.Substring(4, 2) + sTst.Substring(2, 2) + sTst.Substring(0, 2);
            UInt32 idata;
            if (UInt32.TryParse(ts, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out idata) == false)
            {
                return false;
            }
            dt = new DateTime(1970, 1, 1, 0, 0, 0);
            dt = dt.AddSeconds(idata);
            return true;
        }

        /// <summary>
        /// Ritorna il numero di pacchetti successivi al primo, teoricamente necessari per ricavare
        /// tutti i dati del profilo di un giorno
        /// </summary>
        /// <returns></returns>
        public int GetLoadProfileNumOfPack()
        {
            // numero massimo di misure al quarto d'ora considerando anche la 25-esima ora del cambio ora legale 
            const int nMisDay = 100;

            if (!_lpHeaderValid)
            {
                return 0;
            }

            // byte totali
            // 8 header + misuregiorno * (1 'status + 3 * nch)
            int nb = 8 + nMisDay * (1 + 3 * _nCh);
            int np = (int)Math.Ceiling(nb / 64.0);

            return np - 1;
        }

        /// <summary>
        ///  Aggiunge i dati del profilo successivi al primo pacchetto
        /// </summary>
        /// <param name="s"></param>
        public void AppendLoadProfilePack(string s)
        {
            _lpData += s;
        }

        /// <summary>
        /// Estrae come stringa i dati del profilo
        /// sData = data (yyMMddHHmm) + numero periodi (nnn)
        /// sAnswer = data (yyMMddHHmm) + numero di campioni nel giorno (nnn) + per ogni intervallo 6 misure in kW (n.ddddd) + una coppia di caratteri di stato (SS)
        /// EAImp, ERIndImp, ERCapImp, EAExp, ERCapExp, ERIndExp
        /// se una grandezza non e' disponibile la misura e' 0.0000
        /// </summary>
        /// <param name="sData">dati complessivi del profilo</param>
        /// <param name="sAnswer">dati delle singole misure del profilo</param>
        /// <returns></returns>
        public bool GetLoadProfileData(out string sAnswer, GetProfileMoreDataDelegate GetProfileMoreData)
        {
            /* 
             E4 New day
             E5 Power up
             E6 Power down
             E8 Configuration change
             E9 Force end of demand
             EA Time change
             EB Load profile cleared 
             ED Daylight Saving 
             */
                                     
            sAnswer = "";

            TimeSpan spanPeriod = new TimeSpan(0, 15, 0);
            DateTime dtPeriod = _dateProf;           // datetime del periodo corrente

            int ix = 16;                             // offset del primo valore misurato
            int periodChars = (1 + 3 * _nCh) * 2;    // numero di caratteri di tutte le misure acquisite su un periodo

            periodMis[] misure = new periodMis[100];
            int specAct = 0;
            bool powerDown = false;

            int ip = 0;
            while (true)
            {
                if (ix + periodChars > _lpData.Length)
                {
                    // se si arriva qui' significa che i dati letti non sono sufficienti
                    // si devono leggere altri pacchetti
                    string moreData = GetProfileMoreData();

                    if (moreData == "")
                    {
                        sAnswer = "(ERROR)";
                        return false;
                    }
                    _lpData += moreData;
                    continue;
                    //break;
                }

                string periodData = _lpData.Substring(ix, periodChars);
                DateTime dt;
                string sTst;
                if (periodData.Substring(0, 1) == "E")
                {
                    // marker
                    char m = periodData[1];
                    if (m == '4')
                    {
                        // new day marker
                        IndexForSpecialDay = 0;
                        break;
                    }
                    switch (m)
                    {
                        case 'A':           //Time change
                            specAct = 1;    // join con precedente
                            sTst = periodData.Substring(2, 8);
                            DecodeTST(sTst, out dt);
                            // Devo recuperare il problema del cambio ora legale->solare del 2017
                            //if (dt.Year == 2017 && dt.Month == 10 && dt.Day == 30)
                            //    ip--; // in questo modo introduco per questo giorno 25 ore che poi rimetterò a posto in seguito unendole alla trace del giorno prima che ne aveva solo 24
                            //else
                            //{// Devo recuperare il problema del doppio set del clock operato dalla connessione con Server6
                            //    if (dt.Year == 2017 && dt.Month == 10 && dt.Day == 29 && dt.Hour > 3)
                            //        IndexForSpecialDay = 4;  // in questo modo i campioni dell'ora in più non sono sovrascritti negli slot ma sono accodati generando così le 25 ore
                            //                                 // se fosse stata una trace regolare di fine DST IndexForSpecialDay sarebbe già 4 
                            ip = (int)((dt - _dateProf).Ticks / spanPeriod.Ticks) + IndexForSpecialDay;
                            //}
                            //ip--;
                            ix += 10;       // EA + 8 di timestamp
                            continue;

                        case 'B':           // Load profile cleared 
                            specAct = 2;    // join con precedente
                            ip--;
                            ix += 10;       // EB + 8 di timestamp
                            continue;

                        case '9':          // Force end of demand
                            specAct = 3;    // join con precedente
                            ip--;
                            ix += 10;       // E9 + 8 di timestamp
                            continue;

                        case '6':           
                            powerDown = true;    // power down
                            if (specAct == 4)
                            {
                                // se c'e' stata una sequenza power down -> power up e specAct e' stato impostato a 4 per segnalare che il periodo e' incompleto,
                                // se si torna in power down se resetta specAct, il periodo sara' invalido a causa di power down
                                specAct = 0;
                            }
                            ix += 10;       // E6 + 8 di timestamp
                            continue;

                        case '5':
                            powerDown = false;    // power up

                            // Ripristinato codice commentato per inserire i valori con power up nello slot corretto
                            sTst = periodData.Substring(2, 8);
                            //DateTime dt;
                            DecodeTST(sTst, out dt);
                            //// determina l'indice della successiva misura
                            ip = (int)((dt - _dateProf).Ticks / spanPeriod.Ticks)+ IndexForSpecialDay;
                            //dtPeriod = _dateProf + new TimeSpan(ip * spanPeriod.Ticks);
                            specAct = 4;    // periodo parziale dopo power up 
                            ix += 10;       // E5 + 8 di timestamp                          
                            continue;

                        case 'D':           // Daylight Saving
                            ix += 10;       // ED + 8 di timestamp
                            //DateTime dts;
                            DecodeTST(periodData.Substring(2, 8), out dt);
                            IndexForSpecialDay = (dt.Date == CalendarHelper.GetEndOfDaylightSaving(dt.Year).Date) ? 4 : 0;

                            // Devo capire se è il caso del 2017 in cui a ED (fine DST) segue un EA (set del clock). In questo caso il salto dell'ora non c'è stato
                            if (periodData.Substring(10, 2) == "EA")
                                IndexForSpecialDay = 0;

                            // Caso di inizio DST traslo ip avanti di 4 perchè le misure tra le 2 e le 3 non ci sono
                            if (dt.Date == CalendarHelper.GetStartOfDaylightSaving(dt.Year).Date)
                                ip += 4;

                            continue;

                        case '8':  // Configuration change
                            break;

                    }
                }
                if (periodData.Substring(0, 1) == "F")
                {
                    // fine dati
                    break;
                }

                //if (specAct >= 1 && specAct <= 3)
                //{
                    periodMis misAgg = new periodMis();
                    ExtractMeasures(out misAgg, periodData);
                    switch (specAct)
                    {
                        case 0:
                            misAgg.status = (powerDown) ? "E6" : "00";
                            break;
                        case 1:
                            misAgg.status = "EA";
                            break;
                        case 2:
                            misAgg.status = "EB";
                            break;
                        case 3:
                            misAgg.status = "E9";
                            break;
                        case 4:
                            misAgg.status = "E5";
                            break;
                    }
                    JoinMeasures(ref misure[ip], misAgg);
                    specAct = 0;
                //}
                //else if (specAct == 4)
                //{
                //    ExtractMeasures(out misure[ip], periodData);
                //    misure[ip].status = "E5";
                //    specAct = 0;
                //}
                //else
                //{
                //    ExtractMeasures(out misure[ip], periodData);
                //    if (powerDown == true)
                //    {
                //        misure[ip].status = "E6";
                //    }
                //}

                ix += periodChars;
                ip++;
                dtPeriod = _dateProf + new TimeSpan(ip * spanPeriod.Ticks);

            }

            const string formatMis = "F3";
            const string noMis = "0.000";
            string sData = _dateProf.ToString("yyMMddHHmm");
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("(" + sData + ")(" + ip.ToString("D3") + ")");
            for (int i = 0; i < ip; i++)
            {
                periodMis mis = misure[i];
                string sMis;
                if (mis != null)
                {
                    sMis = "";
                    sMis += "(" + (mis.EaImp == null ? noMis : ((double)mis.EaImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndImp == null ? noMis : ((double)mis.ErIndImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapImp == null ? noMis : ((double)mis.ErCapImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.EaExp == null ? noMis : ((double)mis.EaExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapExp == null ? noMis : ((double)mis.ErCapExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndExp == null ? noMis : ((double)mis.ErIndExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + mis.status + ")";
                }
                else
                {
                    sMis = "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(FF)";
                }
                sb.Append(sMis);
            }
            sAnswer = sb.ToString();
            return true;
        }

        /// <summary>
        /// Genera l'oggetto periodMis con le misure del periodo campionato
        /// L'oggetto contiene i valori in W VA VAr
        /// e contiene una coppia di caratteri di stato (00)
        /// </summary>
        /// <param name="misPeriod">oggetto con i valori estratti</param>
        /// <param name="periodData">stringa con le misure</param>
        /// <returns></returns>
        private bool ExtractMeasures(out periodMis misPeriod, string periodData)
        {
            // periodData 00 040640 000000 174720 000000 000000 000000

            //string misureper = "";
            string mis;
            double? val;

            misPeriod = new periodMis();

            val = null;
            if (_lpEImpMis != -1)
            {
                mis = periodData.Substring(2 + _lpEImpMis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.EaImp = val;

            val = null;
            if (_lpEQ1Mis != -1)
            {
                mis = periodData.Substring(2 + _lpEQ1Mis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.ErIndImp = val;

            val = null;
            if (_lpEQ4Mis != -1)
            {
                mis = periodData.Substring(2 + _lpEQ4Mis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.ErCapImp = val;

            val = null;
            if (_lpEExpMis != -1)
            {
                mis = periodData.Substring(2 + _lpEExpMis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.EaExp = val;

            val = null;
            if (_lpEQ2Mis != -1)
            {
                mis = periodData.Substring(2 + _lpEQ2Mis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.ErCapExp = val;

            val = null;
            if (_lpEQ3Mis != -1)
            {
                mis = periodData.Substring(2 + _lpEQ3Mis * 6, 6);
                val = ExtractValue(mis);
            }
            misPeriod.ErIndExp = val;

            misPeriod.status = "00";          // misure OK

            return true;
        }

        /// <summary>
        /// Somma i dati di misJoin in mis (se in ambedue le misure corrispondenti sono != null)
        /// </summary>
        /// <param name="mis">misura in cui sommare</param>
        /// <param name="misJoin">misura da cui prelevare il valore da sommare</param>
        private void JoinMeasures_old(ref periodMis mis, periodMis misJoin)
        {

            if (mis.EaImp != null)
            {
                mis.EaImp = misJoin.EaImp == null ? null : mis.EaImp + misJoin.EaImp;
            }

            if (mis.ErIndImp != null)
            {
                mis.ErIndImp = misJoin.ErIndImp == null ? null : mis.ErIndImp + misJoin.ErIndImp;
            }

            if (mis.ErCapImp != null)
            {
                mis.ErCapImp = misJoin.ErCapImp == null ? null : mis.ErCapImp + misJoin.ErCapImp;
            }

            if (mis.EaExp != null)
            {
                mis.EaExp = misJoin.EaExp == null ? null : mis.EaExp + misJoin.EaExp;
            }

            if (mis.ErIndExp != null)
            {
                mis.ErIndExp = misJoin.ErIndExp == null ? null : mis.ErIndExp + misJoin.ErIndExp;
            }

            if (mis.ErCapExp != null)
            {
                mis.ErCapExp = misJoin.ErCapExp == null ? null : mis.ErCapExp + misJoin.ErCapExp;
            }

            mis.status = misJoin.status;
        }

        /// <summary>
        /// Somma i dati di misJoin in mis (se in ambedue le misure corrispondenti sono != null)
        /// </summary>
        /// <param name="mis">misura in cui sommare</param>
        /// <param name="misJoin">misura da cui prelevare il valore da sommare</param>
        private void JoinMeasures(ref periodMis mis, periodMis misJoin)
        {
            if (misJoin != null)
            {
                if (mis == null)
                    mis = new periodMis();

                if (mis.EaImp != null)
                {
                    mis.EaImp = misJoin.EaImp == null ? mis.EaImp : mis.EaImp + misJoin.EaImp;
                }
                else
                {
                    mis.EaImp = misJoin.EaImp;
                }

                if (mis.ErIndImp != null)
                {
                    mis.ErIndImp = misJoin.ErIndImp == null ? mis.ErIndImp : mis.ErIndImp + misJoin.ErIndImp;
                }
                else
                {
                    mis.ErIndImp = misJoin.ErIndImp;
                }

                if (mis.ErCapImp != null)
                {
                    mis.ErCapImp = misJoin.ErCapImp == null ? mis.ErCapImp : mis.ErCapImp + misJoin.ErCapImp;
                }
                else
                {
                    mis.ErCapImp = misJoin.ErCapImp;
                }

                if (mis.EaExp != null)
                {
                    mis.EaExp = misJoin.EaExp == null ? mis.EaExp : mis.EaExp + misJoin.EaExp;
                }
                else
                {
                    mis.EaExp = misJoin.EaExp;
                }

                if (mis.ErIndExp != null)
                {
                    mis.ErIndExp = misJoin.ErIndExp == null ? mis.ErIndExp : mis.ErIndExp + misJoin.ErIndExp;
                }
                else
                {
                    mis.ErIndExp = misJoin.ErIndExp;
                }
                if (mis.ErCapExp != null)
                {
                    mis.ErCapExp = misJoin.ErCapExp == null ? mis.ErCapExp : mis.ErCapExp + misJoin.ErCapExp;
                }
                else
                {
                    mis.ErCapExp = misJoin.ErCapExp;
                }

                mis.status = misJoin.status;
            }
        }

        /// <summary>
        /// Converte in double la stringa "ABCDEF" in cui ABCD sono il valore e F l'esponente di una grandezza espressa in millesimi
        /// Ritorna la stringa che rappresenta il valore in unita'
        /// </summary>
        /// <param name="sdata"></param>
        /// <returns></returns>
        public double ExtractValue(string sdata)
        {
            double v = 0.0;
            string sval = sdata.Substring(0, 5);
            string sexp = sdata.Substring(5, 1);

            Double.TryParse(sval + "E" + sexp, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v);

            // i valori sono in potenza media nel quarto d'ora in millesimi mW, mVAR, mVA
            // si dividono per 1000 per averli in unita  W, VAR, VA ancora come potenza media nel quarto d'ora
            v /= 1000;

            return v;
        }

        #endregion

        #region Estrazione dati Billing =======================================================================================
        public virtual int TotalLength { get { return 0; } }
        public virtual int ComulativeTotalOff { get { return -1; } }
        public virtual int MaximumDemandOff { get { return -1; } }
        public virtual int BillCountOff { get { return -1; } }
        public virtual int BillPeriodOff { get { return -1; } }

        protected const int CumulativeTotalSize = 160; // 8 byte x 10 = 80 byte -> 160 char
        protected const int MaximumDemandTotalSize = 576; // (4 UTC + 1 source + 7 val) * 3 (3 massimi) * 8 (canali) = 288 byte -> 576 char


        public bool ExtractBillingReadings(string sData, out MeterReading[] mr, out string sError)
        {
            mr = null;
            sError = string.Empty;
            string s;

            // controlla che gli offset siano impostati
            if (TotalLength == 0)
            {
                sError = "Error: offset of data items not set";
                return false;
            }

            // verifica le dimensioni totali dei dati
            if (sData.Length != TotalLength)
            {
                sError = string.Format("Error: data length ({0}) not valid (correct lenght {1})", sData.Length, TotalLength);
                return false;
            }

            s = sData.Substring(BillCountOff, 4);
            string s1 = SwapByte(s);

            if (!uint.TryParse(s1, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out uint bc))
            {
                sError = string.Format("Error decoding billing count, string count = {0}", s);
                return false;
            }

            DateTime dtRif;
            s = sData.Substring(BillPeriodOff, 8);
            if (DecodeTST(s, out dtRif) == false)
            {
                sError = string.Format("Error decoding end of billing period, date = {0}", s);
                return false;
            }

            string sCumulativeRegisters = sData.Substring(ComulativeTotalOff, CumulativeTotalSize);

            if (!ExtractCumulativeEnergies(sCumulativeRegisters, out double EEA_Tot, out double EEAexp_Tot, out double EERInd_Tot, out double EERCap_Tot, out double EERexpInd_Tot, out double EERexpCap_Tot, out sError))
            {
                return false;
            }

            string sMaximumDemand = sData.Substring(MaximumDemandOff, MaximumDemandTotalSize);

            if (!ExtractMaximumDemandPower(sMaximumDemand, out double EMaxP_F1, out ClockValue timePMax, out double EMaxQ_F1, out ClockValue timePMaxExp, out sError))
            {
                return false;
            }

            mr = new MeterReading[]
            {
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EP_pf, Timestamp = dtRif, Value = EEA_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EPexp_pf, Timestamp = dtRif, Value = EEAexp_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EQInd_pf, Timestamp = dtRif, Value = EERInd_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EQCap_pf, Timestamp = dtRif, Value = EERCap_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EQexpInd_pf, Timestamp = dtRif, Value = EERexpInd_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.Tot_EQexpCap_pf, Timestamp = dtRif, Value = EERexpCap_Tot },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.PiccoPotAtt_pf, Timestamp = dtRif, Value = EMaxP_F1 },
                new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = OutType.PiccoPotAttExp_pf, Timestamp = dtRif, Value = EMaxQ_F1 }
            };

            return true;
        }

        //public bool ExtractBillingData(string sData, out ElectricalBillingTable mt, out string sError)
        //{
        //    mt = new ElectricalBillingTable();
        //    sError = string.Empty;
        //    string s;

        //    mt.Tipo = TipoTable.TableDatiFattElettrico;

        //    mt.LettureAConsumo = true;   //I valori di energia di fascia sono i consumi del mese

        //    // controlla che gli offset siano impostati
        //    if (TotalLength == 0)
        //    {
        //        sError = "Error: offset of data items not set";
        //        return false;
        //    }

        //    // verifica le dimensioni totali dei dati
        //    if (sData.Length != TotalLength)
        //    {
        //        sError = string.Format("Error: data length ({0}) not valid (correct lenght {1})", sData.Length, TotalLength);
        //        return false;
        //    }

        //    // billing count
        //    s = sData.Substring(BillCountOff, 4);
        //    string s1 = SwapByte(s);
        //    uint bc;
        //    if (ParseHelper.TryParse(s1, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out bc) == false)
        //    {
        //        sError = string.Format("Error decoding billing count, string count = {0}", s);
        //        return false;
        //    }
        //    mt.Counter = bc;

        //    // end of billing period
        //    DateTime dtRif;
        //    s = sData.Substring(BillPeriodOff, 8);
        //    if (DecodeTST(s, out dtRif) == false)
        //    {
        //        sError = string.Format("Error decoding end of billing period, date = {0}", s);
        //        return false;
        //    }
        //    mt.DataS = dtRif;

        //    string sCumulativeRegisters = sData.Substring(ComulativeTotalOff, CumulativeTotalSize);

        //    if (ExtractCumulativeEnergies(sCumulativeRegisters, out mt.EEA_Tot, out mt.EEAexp_Tot, out mt.EERInd_Tot, out mt.EERCap_Tot, out mt.EERexpInd_Tot, out mt.EERexpCap_Tot, out sError) == false)
        //    {
        //        return false;
        //    }

        //    string sMaximumDemand = sData.Substring(MaximumDemandOff, MaximumDemandTotalSize);
        //    ClockValue timePMax;
        //    ClockValue timePMaxExp;
        //    if (ExtractMaximumDemandPower(sMaximumDemand, out mt.EMaxP_F1, out timePMax, out mt.EMaxQ_F1, out timePMaxExp, out sError) == false)
        //    {
        //        return false;
        //    }
        //    mt.ETimeStampMaxP_F1 = timePMax;
        //    mt.ETimeStampMaxQ_F1 = timePMaxExp;

        //    return true;
        //}
        #endregion

        #region Istantaneous data =============================================================================================

        public bool ExtractIstantData(string sDataCumulative, string sDataMaxDemand, out List<MeterReading> mr, out string sError)
        {
            sError = string.Empty;
            mr = new List<MeterReading>();
            double EEA, EEAexp, EERInd, EERCap, EERexpInd, EERexpCap;

            if (ExtractCumulativeEnergies(sDataCumulative, out EEA, out EEAexp, out EERInd, out EERCap, out EERexpInd, out EERexpCap, out sError) == false)
            {
                return false;
            }

            double PMax, PmaxExp;
            ClockValue timePMax;
            ClockValue timePMaxExp;
            if (ExtractMaximumDemandPower(sDataMaxDemand, out PMax, out timePMax, out PmaxExp, out timePMaxExp, out sError) == false)
            {
                return false;
            }

            MeterReading mrEA = new MeterReading();
            mrEA.PhysicalQuantity = OutType.Tot_EP;
            mrEA.Value = EEA;
            mr.Add(mrEA);

            MeterReading mrEAExp = new MeterReading();
            mrEAExp.PhysicalQuantity = OutType.Tot_EPexp;
            mrEAExp.Value = EEAexp;
            mr.Add(mrEAExp);

            MeterReading mrEInd = new MeterReading();
            mrEInd.PhysicalQuantity = OutType.Tot_EQInd;
            mrEInd.Value = EERInd;
            mr.Add(mrEInd);

            MeterReading mrECap = new MeterReading();
            mrECap.PhysicalQuantity = OutType.Tot_EQCap;
            mrECap.Value = EERCap;
            mr.Add(mrECap);

            MeterReading mrEExpInd = new MeterReading();
            mrEExpInd.PhysicalQuantity = OutType.Tot_EQexpInd;
            mrEExpInd.Value = EERexpInd;
            mr.Add(mrEExpInd);

            MeterReading mrEExpCap = new MeterReading();
            mrEExpCap.PhysicalQuantity = OutType.Tot_EQexpCap;
            mrEExpCap.Value = EERexpCap;
            mr.Add(mrEExpCap);

            MeterReading mrPMax = new MeterReading();
            mrPMax.PhysicalQuantity = OutType.PiccoPotAtt;
            mrPMax.Value = PMax;
            mr.Add(mrPMax);

            MeterReading mrPMaxExp = new MeterReading();
            mrPMaxExp.PhysicalQuantity = OutType.PiccoPotAttExp;
            mrPMaxExp.Value = PmaxExp;
            mr.Add(mrPMaxExp);

            DateTime dt = DateTime.Now;
            foreach (MeterReading item in mr)
            {
                item.Check = ValidityCheck.Ok;
                item.Timestamp = dt;
            }

            return true;
        }
        #endregion

        #region utils =========================================================================================================

        protected bool ExtractCumulativeEnergies(string sData, out double dEA, out double dEAexp, out double dERInd, out double dERCap, out double dERIndExp, out double dERCapExp, out string sError)
        {
            dEA = dEAexp = dERInd = dERCap = dERIndExp = dERCapExp = 0;
            sError = "";
            string s, s1;

            // total energy import
            s = sData.Substring(0, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dEA) == false)
            {
                sError = string.Format("Error decoding Total energy import, data = {0}", s);
                return false;
            }

            // total energy export
            s = sData.Substring(16, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dEAexp) == false)
            {
                sError = string.Format("Error decoding Total energy export, data = {0}", s);
                return false;
            }

            // total reactive energy Inductive imported Q1
            s = sData.Substring(32, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dERInd) == false)
            {
                sError = string.Format("Error decoding Total reactive Ind energy import, data = {0}", s);
                return false;
            }

            // total reactive energy Capacitive imported Q2
            s = sData.Substring(48, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dERCap) == false)
            {
                sError = string.Format("Error decoding Total reactive Cap energy import, data = {0}", s);
                return false;
            }

            // total reactive energy Inductive exported Q3
            s = sData.Substring(64, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dERIndExp) == false)
            {
                sError = string.Format("Error decoding Total reactive Ind energy export, data = {0}", s);
                return false;
            }

            // total reactive energy Capacitive import Q4
            s = sData.Substring(80, 16);
            s1 = SwapByte(s);
            if (ConvertMis(s1, 3, out dERCapExp) == false)
            {
                sError = string.Format("Error decoding Total reactive Cap energy export, data = {0}", s);
                return false;
            }

            return true;
        }

        protected bool ExtractMaximumDemandPower(string sData, out double dPMax, out ClockValue timePMax, out double dPMaxExp, out ClockValue timePMaxExp, out string sError)
        {
            dPMax = dPMaxExp = 0;
            timePMax = timePMaxExp = null;
            sError = "";

            // si ricercano le misure con register source 01 PotenzaAttivaImportata, 02 PotenzaAttivaEsportata
            for (byte iRs = 1; iRs <= 2; iRs++)
            {
                // scandisce tutte i valori ed estrae il massimo per il source register corrente
                int off = 0;
                double d, maxVal = -1;
                DateTime maxDate = DateTime.MinValue;
                string s, s1;
                for (int i = 0; i < 24; i++, off += 24)     // 24 valori di maximum demand, 24 caratteri per ogni item
                {
                    s = sData.Substring(off + 8, 2);
                    if (!byte.TryParse(s, out byte rs))
                    {
                        sError = string.Format("Error decoding maximum demand register source, data = {0}", s);
                        return false;
                    }

                    if (rs != iRs)
                    {
                        continue;
                    }

                    s = sData.Substring(off + 10, 14);
                    s1 = SwapByte(s);
                    if (ConvertMis(s1, 3, out d) == false)
                    {
                        sError = string.Format("Error decoding {0} MaximumDemand value, data = {1}", iRs == 0 ? "Imported" : "Exported", s);
                        return false;
                    }
                    if (d > maxVal)
                    {
                        maxVal = d;

                        s = sData.Substring(off, 8);
                        DateTime dt;
                        if (DecodeTST(s, out dt) == false)
                        {
                            sError = string.Format("Error decoding {0} MaximumDemand timestamp, data = {1}", iRs == 0 ? "Imported" : "Exported", s);
                            return false;
                        }
                        maxDate = dt;
                    }
                }
                if (maxDate != DateTime.MinValue)
                {
                    if (iRs == 1)
                    {
                        dPMax = maxVal;
                        timePMax = new ClockValue();
                        timePMax.When = maxDate;
                        timePMax.IsLegal = CalendarHelper.TimeStampInDstRange(timePMax.When);
                    }
                    else
                    {
                        dPMaxExp = maxVal;
                        timePMaxExp = new ClockValue();
                        timePMaxExp.When = maxDate;
                        timePMaxExp.IsLegal = CalendarHelper.TimeStampInDstRange(timePMaxExp.When);
                    }
                }
            }
            return true;
        }

        protected string SwapByte(string s)
        {
            string swapped = string.Empty;
            int nByte = s.Length / 2;

            for (int i = 0; i < nByte; i++)
            {
                swapped += s.Substring((nByte - 1 - i) * 2, 2);
            }

            return swapped;
        }

        protected bool ConvertMis(string s, int nDecimal, out double d)
        {
            d = double.MinValue;

            if (ulong.TryParse(s, out ulong n))
            {
                d = n;
                for (int i = 0; i < nDecimal; i++)
                {
                    d /= 10;
                }
                return true;
            }
            else
            {
                return false;
            }
        }


        #endregion

        #region PostProcess ===================================================================================================

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            //Recupero dati dalla risposta del log
            IEC62056PostProcessDbUnit pack = (IEC62056PostProcessDbUnit)dataPack;
            DateTime dtRequestedDay = ExtractDbaseTimeStamp(pack.Data).When;

            EstraiDatiBlock(pack.Answer, dtRequestedDay, sr);

            // Occorre controllare che la trace del giorno richiesto non sia nulla, in quel caso occorre inserire una trace vuota

            if (!DBDayFeeder_15.IsTracePresent(dtRequestedDay, sr))
            {
                ClockValue CV = new ClockValue();
                CV.When = dtRequestedDay.AddMinutes(15);
                CV.IsLegal = dtRequestedDay.IsDaylightSavingTime();
                DBDayFeeder Feeder = new DBDayFeederElster_15(new string[] { "0", "0" }, CV, sr, GetValidityFromStatus);
            }
            return GestionePUPD(dtRequestedDay, sr);
        }

        protected override bool EstraiDatiBlock(string body, DateTime dtRequestedDay, IStrategyResult sr)
        {
            int iBeginOfData, nSamplesPerLine;
            DBDayFeeder Feeder = null;
            string[] items = null;
            try
            {
                items = body.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                nSamplesPerLine = 7;
                iBeginOfData = 2;
                ClockValue cvTimestampFirstSample = ExtractDbaseTimeStamp(items[0]);
                // aggiungo 15 min perchè l'elster registra solo la data di inizio della prima lettura
                cvTimestampFirstSample.When = cvTimestampFirstSample.When.AddMinutes(15);
                // nell'elster la validità viene gestita a livello di singole letture, mettendo il 7 elemento con lo status
                if (!DBDayFeeder_15.AreCongruentDates(cvTimestampFirstSample.When, dtRequestedDay))
                {
                    LoggerManager.Info("ID {0} - Retrieved data not for {1:G} for {2:d}", sr.IDTLT, cvTimestampFirstSample.When, dtRequestedDay);
                    return true;
                }
                Feeder = new DBDayFeederElster_15(new string[] { "0", "0" }, cvTimestampFirstSample, sr, GetValidityFromStatus);
            }
            catch (Exception ex)
            {
                LoggerManager.Info("ID {0} - Exception building traces for day {1:d}: {2}", sr.IDTLT, dtRequestedDay, ex.Message);
                return false;
            }

            for (int n = iBeginOfData; n <= items.Length - nSamplesPerLine; n += nSamplesPerLine)
            {
                Feeder.FeedNewData(items.Skip(n).Take(nSamplesPerLine).ToArray());
            }
            return true;
        }

        public override void ProcessDiag(IStrategyResult sr)
        {
            //DateTime dt = new DateTime(2017, 10, 29);
            //// Funzione provvisoria che bonifica alcune trace dell'Elster nel cambio da ora legale a solare per il problema del set del clock nell'ora ambigua
            //// Cerchiamo tra tutte le trace quelle che hanno data di riferimento 29-10-2017 e 30-10-2017. Se entrambe presenti "stacchiamo le prime 4 misure del 30 e la mettiamo come ultime del 29 e trasliamo il 30 in su di 4
            //int posizione29=-1;
            //int posizione30=-1;
            //for (int i=0; i<sr.Trace.Count;i+=6)
            //{
            //    if (sr.Trace[i].DataRif == dt)
            //        posizione29 = i;
            //    if (sr.Trace[i].DataRif == dt.AddDays(1))
            //        posizione30 = i;
            //}

            //// Verifico che il 29 ottobre abbia 24 ore valide e il 30 ottobre 25
            //if ((posizione29 >= 0) && (posizione30 >= 0))
            //{
            //    if ((sr.Trace[posizione29].Check[96] == ValidityCheck.Null) && (sr.Trace[posizione30].Check[96] == ValidityCheck.Ok))
            //    {
            //        // Copio la prima ora del 30 negli ultimi slot del 29
            //        for (int i=0;i<6;i++)
            //        {
            //            for (int j = 0; j < 4; j++)
            //            {
            //                sr.Trace[posizione29 + i].Check[96 + j] = sr.Trace[posizione30 + i].Check[j];
            //                sr.Trace[posizione29 + i].Valori[96 + j] = sr.Trace[posizione30 + i].Valori[j];
            //            }
            //        }

            //        // Traslo la trace del 30 in su di 4 ed annullo le ultime 4
            //        for (int i = 0; i < 6; i ++)
            //        {
            //            for (int j = 0; j < 96; j++)
            //            {
            //                sr.Trace[posizione30 + i].Check[j] = sr.Trace[posizione30 + i].Check[j + 4];
            //                sr.Trace[posizione30 + i].Valori[j] = sr.Trace[posizione30 + i].Valori[j + 4];
            //            }
            //            for (int ii=96;ii<100;ii++)
            //            {
            //                sr.Trace[posizione30 + i].Check[ii] = ValidityCheck.Null;
            //                sr.Trace[posizione30 + i].Valori[ii] = 0;
            //            }
                    
            //        }
            //    }
            //}
            //LoggerManager.Debug("ID {0}: sr.MeterInfo.DiagnosticaRidotta = 0x{1}", sr.IDTLT, sr.MeterInfo.DiagnosticaRidotta.ToString("X2", CultureInfo.InvariantCulture);
        }

        protected override ValidityCheck GetValidityFromStatus(uint status)
        {
            return ValidityCheck.Ok;
        }

        public class DBDayFeederElster_15 : DBDayFeeder_15
        {
            public DBDayFeederElster_15(string[] sHeaderParts, ClockValue cvTimeStamp, IStrategyResult sr, GetValidityFromStatusDelegate GetValidity)
                : base(sHeaderParts, cvTimeStamp, sr, GetValidity)
            { }

            public override int FeedNewData(string[] sParts)
            {
                if (mtTraces == null)
                {
                    LoggerManager.Debug("ID {0} - Skipping ... slot #{1} ", sr.IDTLT, iSlot);
                }
                else
                {
                    // verifica la validità per la lettura corrente: ritorna this.validity se questa è diversa da ValidityCheck.Ok, altrimenti verifica il valore di sParts[6]
                    ValidityCheck validity_15 = CheckValidity(sParts[6]);
                    mtTraces[0].Values[iSlot] = double.Parse(sParts[0], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[0].Check[iSlot] = validity_15;
                    mtTraces[1].Values[iSlot] = double.Parse(sParts[1], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[1].Check[iSlot] = validity_15;
                    mtTraces[2].Values[iSlot] = double.Parse(sParts[2], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[2].Check[iSlot] = validity_15;
                    mtTraces[3].Values[iSlot] = double.Parse(sParts[3], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[3].Check[iSlot] = validity_15;
                    mtTraces[4].Values[iSlot] = double.Parse(sParts[4], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[4].Check[iSlot] = validity_15;
                    mtTraces[5].Values[iSlot] = double.Parse(sParts[5], System.Globalization.CultureInfo.InvariantCulture);
                    mtTraces[5].Check[iSlot] = validity_15;
                }
                //L'incremento dello slot è corretto se il dispositivo inserisce una nuova intestazione al cambio del giorno:
                //nella mie verifiche questa ipotesi è stata *sempre* confermata (Simone)
                //Meglio comunque continuare a chiedere solo giorni singoli!!!
                iSlot++;
                return iSlot;
            }

            protected ValidityCheck CheckValidity(string status)
            {
                if (validity != ValidityCheck.Ok)
                    return validity;

                switch (status)
                {
                    case "EB": // Load Profile cleared marker
                        return ValidityCheck.Invalid;
                    case "EA": // Time change marker
                    case "ED": // Daylight Saving marker
                    case "00": // ok
                    case "E6": // Load Profile power down marker  // Spostati tra gli OK per fare in modo che le letture relative a quei periodi siano comunque OK
                    case "E5": // Load Profile power up marker 
                    default:
                        return ValidityCheck.Ok;
                }
            }

        }

        protected enum ElsterEvent
        {
            FaseFail,
            PowerFail,
            ReverseRun,
            FaseOverCurrent
        }

        public static readonly string[] DescrizioniEventLog = new string[] {
            "Start phase fail on phase",
            "End phase fail on phase",
            "Power fail",
            "Start reverse run",
            "End reverse run",
            "Phase over current"
       };
        #endregion


        protected class parametri
        {
            public int NumeroEventi { get { return _NumeroEventi; } }
            public string HexEvento { get { return _HexEvento; } }
            public int ixPhaseOff { get { return _ixPhaseOff; } }
            public int timeIniPhaseOff { get { return _timeIniPhaseOff; } }
            public int timeEndPhaseOff { get { return _timeEndPhaseOff; } }
            public int Lenght { get { return _Lenght; } }

            readonly private int _NumeroEventi;
            readonly private string _HexEvento;
            readonly private int _ixPhaseOff;
            readonly private int _timeIniPhaseOff;
            readonly private int _timeEndPhaseOff;
            readonly private int _Lenght;

            public parametri(schemeIdentification schema, ElsterEvent tipoEvento)
            {
                if (schema == schemeIdentification.FNL34WB)
                {
                    switch (tipoEvento)
                    {
                        case ElsterEvent.FaseFail:
                            _NumeroEventi = 5;
                            _HexEvento = "693";
                            _ixPhaseOff = 116;
                            _timeIniPhaseOff = 36;
                            _timeEndPhaseOff = 76;
                            _Lenght = 126;
                            break;
                        case ElsterEvent.PowerFail:
                            _NumeroEventi = 5;
                            _HexEvento = "701";
                            _ixPhaseOff = 0;
                            _timeIniPhaseOff = 12;
                            _timeEndPhaseOff = 52;
                            _Lenght = 92;
                            break;
                        case ElsterEvent.ReverseRun:
                            _NumeroEventi = 5;
                            _HexEvento = "694";
                            _ixPhaseOff = 0;
                            _timeIniPhaseOff = 12;
                            _timeEndPhaseOff = 52;
                            _Lenght = 92;
                            break;
                        default:
                            _NumeroEventi = 0;
                            break;
                    }
                }
                else if (schema == schemeIdentification.MUNLmod2)
                {
                    switch (tipoEvento)
                    {
                        case ElsterEvent.FaseFail:
                            _NumeroEventi = 3;
                            _HexEvento = "693";
                            _ixPhaseOff = 28;
                            _timeIniPhaseOff = 4;
                            _timeEndPhaseOff = 0;
                            _Lenght = 34;
                            break;
                        case ElsterEvent.PowerFail:
                            _NumeroEventi = 3;
                            _HexEvento = "695";
                            _ixPhaseOff = 0;
                            _timeIniPhaseOff = 4;
                            _timeEndPhaseOff = 0;
                            _Lenght = 28;
                            break;
                        case ElsterEvent.ReverseRun:
                            _NumeroEventi = 3;
                            _HexEvento = "694";
                            _ixPhaseOff = 0;
                            _timeIniPhaseOff = 4;
                            _timeEndPhaseOff = 0;
                            _Lenght = 28;
                            break;
                        default:
                            _NumeroEventi = 0;
                            break;
                    }
                }
                else
                {
                    _NumeroEventi = 0;
                }
            }
        }

        protected List<MeterEvent> ExtractElsterEvent(string sData, int nLogQueue, DateTime dtSelectiveAccessStart, schemeIdentification Schema, ElsterEvent TipoEvento)
        {

            parametri param = new parametri(Schema, TipoEvento);
            string sixPhase = string.Empty;

            List<MeterEvent> lEventi = new List<MeterEvent>();

            if (sData.Length != param.Lenght)
            {
                return lEventi;
            }

            for (int i = 0; i < param.NumeroEventi; i++)
            {
                if (TipoEvento == ElsterEvent.FaseFail)
                    sixPhase = sData.Substring(param.ixPhaseOff + 2 * i, 2);

                DateTime dt;
                if (sixPhase != "00")
                {
                    string time = sData.Substring(param.timeIniPhaseOff + 8 * i, 8);
                    if (time != "00000000" && DecodeTST(time, out dt) && dt > dtSelectiveAccessStart)
                    {
                        string Descrizione = ((int)TipoEvento).ToString();
                        lEventi.Add(CreaMeterEvent(dt, EventStartEnd.Inizio, param.HexEvento, Descrizione, sixPhase, nLogQueue));
                    }

                    // Fine
                    if (Schema == schemeIdentification.FNL34WB)
                    {
                        time = sData.Substring(param.timeEndPhaseOff + 8 * i, 8);
                        if (time != "00000000" && DecodeTST(time, out dt) && dt > dtSelectiveAccessStart)
                        {
                            string Descrizione = ((int)TipoEvento).ToString();
                            lEventi.Add(CreaMeterEvent(dt, EventStartEnd.Fine, param.HexEvento, Descrizione, sixPhase, nLogQueue));
                        }
                    }
                }
            }
            return lEventi;
        }

        MeterEvent CreaMeterEvent(DateTime dt, EventStartEnd InizioFine, string HexEvento, string Descrizione, string InfoAggiuntive, int SourceQueue)
        {
            //HexEvento="693" Descrizione="0" InfoAggiuntive="03", InizioFine=Inizio 
            //Descrizione è inutile perchè uguale a :
            //FaseFail=0
            //PowerFail=1,
            //ReverseRun=2,
            //FaseOverCurrent=3 (Non usato)

            //Creo la chiave
            string Info = string.IsNullOrEmpty(InfoAggiuntive) ? "00" : InfoAggiuntive;
            string Key = $"{HexEvento}{Info}{(int)InizioFine}";

            //Converto la chiave in un intero
            if (!int.TryParse(Key, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out int KeyInt))
            {
                LoggerManager.Error("ID {0} - Error converting key {1} to int", SourceQueue, Key);
                return null;
            }

            //Esempio:
            //693030  -> RawCode = "693", RawDescription = "Phase fail on phase C", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.MissingVoltage }
            var item = DeviceEventsMapper.GetInfo(Cost, KeyInt, MdmDeviceEventQueue.NonMetrological);

            MeterEvent mev = new MeterEvent();
            mev.DataEvento = dt;
            uint seconds;
            UInt32.TryParse(InfoAggiuntive, out seconds);
            mev.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(mev.DataEvento.AddSeconds(seconds));
            mev.InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing);
            mev.HexEvento = item.RawCode;
            if (!string.IsNullOrEmpty(item.RawDescription))
                mev.Descrizione = item.RawDescription;
            else
                mev.Descrizione = Key;

            mev.InfoAggiuntive1 = InfoAggiuntive;            
            mev.SourceQueue = SourceQueue;
            mev.GlobalID= (int)item.Value;
            return mev;
        }
    }

    public class IEC62056_Elster_DataManager_MUNL : IEC62056_Elster_DataManager
    {
        public override int TotalLength { get { return 743 * 2; } }
        public override int ComulativeTotalOff { get { return 0; } }
        public override int MaximumDemandOff { get { return 440 * 2; } }
        public override int BillCountOff { get { return 728 * 2; } }
        public override int BillPeriodOff { get { return 734 * 2; } }

        public IEC62056_Elster_DataManager_MUNL(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
        }

        public override List<MeterEvent> ExtractElsterEventLogs(string sData, int nLogQueue, DateTime dtSelectiveAccessStart)
        {
            switch (nLogQueue)
            {
                case 0:  //Non sono sicuro che il Power Fail sia implementato per questo schema quindi chiedo il Power Down (695)
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.MUNLmod2, ElsterEvent.PowerFail);
                case 1: // Phase Failure
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.MUNLmod2, ElsterEvent.FaseFail);
                case 2: // Reverse run
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.MUNLmod2, ElsterEvent.ReverseRun);
                default:
                    return null;
            }
        }
    }

    public class IEC62056_Elster_DataManager_FNL : IEC62056_Elster_DataManager
    {
        public override int TotalLength { get { return 863 * 2; } }
        public override int ComulativeTotalOff { get { return 0; } }
        public override int MaximumDemandOff { get { return 440 * 2; } }
        public override int BillCountOff { get { return 848 * 2; } }
        public override int BillPeriodOff { get { return 854 * 2; } }

        public IEC62056_Elster_DataManager_FNL(DeviceParameters Parameters, Costruttore Cost, DateTime dti) : base(Parameters, Cost, dti) { }

        public override List<MeterEvent> ExtractElsterEventLogs(string sData, int nLogQueue, DateTime dtSelectiveAccessStart)
        {
            switch (nLogQueue)
            {
                case 0:  //Power Fail
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.FNL34WB, ElsterEvent.PowerFail);
                case 1: // Phase Failure
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.FNL34WB, ElsterEvent.FaseFail);
                case 2: // Reverse run
                    return ExtractElsterEvent(sData, nLogQueue, dtSelectiveAccessStart, schemeIdentification.FNL34WB, ElsterEvent.ReverseRun);
                default:
                    return null;
            }
        }
    }

    

}
