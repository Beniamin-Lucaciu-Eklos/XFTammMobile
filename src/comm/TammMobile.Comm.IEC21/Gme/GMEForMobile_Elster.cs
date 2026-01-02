using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Protocols.Abstractions.Iec;

namespace TammMobile.Comm.IEC21.Gme
{
    public class GMEMobileElster : GMEMobile
    {
        /// <summary>
        /// Punto d'ingresso, estrae la trama e restituisce le 6 curve quartorarie
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="input"></param>
        /// <param name="Address"></param>
        /// <returns></returns>
        public override List<MeterTrace> Extract(DateTime dt, string input, string Address)
        {
            string sAnswer = input.IecP01Normalize();
            string sData = string.Format("{0:yyMMdd}0000", dt);
            //sData = dt.ToString("yyMMddHHmm");
            string Command = "Unused";
            _lpData += input;
            string error;
            SetLoadProfileHeaderPack(sAnswer, out error);
            GetLoadProfileData(out sAnswer);
            ElementsForPostProcess = new IEC62056PostProcessDbUnit(Command, sData, sAnswer);

            return EstraiDati(ElementsForPostProcess);
        }

        int IndexForSpecialDay = 0;
        // dati complessivi di un giorno di profiling
        private string _lpData;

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

        public bool SetLoadProfileHeaderPack(string header, out string error)
        {
            _lpData = header;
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

            return true;
        }

        public bool GetLoadProfileData(out string sAnswer)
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
                    break;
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
                            ip = (int)((dt - _dateProf).Ticks / spanPeriod.Ticks) + IndexForSpecialDay;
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
                if (mis is not null)
                {
                    sMis = "";
                    sMis += "(" + (mis.EaImp is null ? noMis : ((double)mis.EaImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndImp is null ? noMis : ((double)mis.ErIndImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapImp is null ? noMis : ((double)mis.ErCapImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.EaExp is null ? noMis : ((double)mis.EaExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapExp is null ? noMis : ((double)mis.ErCapExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndExp is null ? noMis : ((double)mis.ErIndExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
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

        private void JoinMeasures(ref periodMis mis, periodMis misJoin)
        {
            if (misJoin is not null)
            {
                if (mis is null)
                    mis = new periodMis();

                if (mis.EaImp is not null)
                {
                    mis.EaImp = misJoin.EaImp is null ? mis.EaImp : mis.EaImp + misJoin.EaImp;
                }
                else
                {
                    mis.EaImp = misJoin.EaImp;
                }

                if (mis.ErIndImp is not null)
                {
                    mis.ErIndImp = misJoin.ErIndImp is null ? mis.ErIndImp : mis.ErIndImp + misJoin.ErIndImp;
                }
                else
                {
                    mis.ErIndImp = misJoin.ErIndImp;
                }

                if (mis.ErCapImp is not null)
                {
                    mis.ErCapImp = misJoin.ErCapImp is null ? mis.ErCapImp : mis.ErCapImp + misJoin.ErCapImp;
                }
                else
                {
                    mis.ErCapImp = misJoin.ErCapImp;
                }

                if (mis.EaExp is not null)
                {
                    mis.EaExp = misJoin.EaExp is null ? mis.EaExp : mis.EaExp + misJoin.EaExp;
                }
                else
                {
                    mis.EaExp = misJoin.EaExp;
                }

                if (mis.ErIndExp is not null)
                {
                    mis.ErIndExp = misJoin.ErIndExp is null ? mis.ErIndExp : mis.ErIndExp + misJoin.ErIndExp;
                }
                else
                {
                    mis.ErIndExp = misJoin.ErIndExp;
                }
                if (mis.ErCapExp is not null)
                {
                    mis.ErCapExp = misJoin.ErCapExp is null ? mis.ErCapExp : mis.ErCapExp + misJoin.ErCapExp;
                }
                else
                {
                    mis.ErCapExp = misJoin.ErCapExp;
                }

                mis.status = misJoin.status;
            }
        }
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

        public static bool DecodeTST(string sTst, out DateTime dt)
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

        protected override ValidityCheck GetValidityFromStatus(uint status)
        {
            return ValidityCheck.Ok;
        }

        public List<MeterTrace> EstraiDati(IEC62056PostProcessDbUnit pack)
        {

            DateTime dtRequestedDay = ExtractDbaseTimeStamp(pack.Data).When;

            List<MeterTrace> Trace = EstraiDatiBlock(pack.Answer, dtRequestedDay);

            // Occorre controllare che la trace del giorno richiesto non sia nulla, in quel caso occorre inserire una trace vuota

            if (!Trace?.Exists(t => t.ReferenceDate == dtRequestedDay) ?? false)
            {
                ClockValue CV = new ClockValue();
                CV.When = dtRequestedDay.AddMinutes(15);
                CV.IsLegal = dtRequestedDay.IsDaylightSavingTime();
                DBDayFeeder Feeder = new DBDayFeederElster_15(new string[] { "0", "0" }, CV, GetValidityFromStatus);
            }
            return GestionePUPD(dtRequestedDay, Trace);
        }

        protected List<MeterTrace> EstraiDatiBlock(string body, DateTime dtRequestedDay)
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
                    return null;
                }
                Feeder = new DBDayFeederElster_15(new string[] { "0", "0" }, cvTimestampFirstSample, GetValidityFromStatus);
            }
            catch (Exception ex)
            {
                _ = ex;
                return null;
            }

            for (int n = iBeginOfData; n <= items.Length - nSamplesPerLine; n += nSamplesPerLine)
            {
                Feeder.FeedNewData(items.Skip(n).Take(nSamplesPerLine).ToArray());
            }
            return Feeder.Traces;
        }


        public class DBDayFeederElster_15 : DBDayFeeder_15
        {
            public DBDayFeederElster_15(string[] sHeaderParts, ClockValue cvTimeStamp, GetValidityFromStatusDelegate GetValidity)
                : base(sHeaderParts, cvTimeStamp, GetValidity)
            { }

            public override int FeedNewData(string[] sParts)
            {
                if (Traces is null)
                {
                }
                else
                {
                    // verifica la validità per la lettura corrente: ritorna this.validity se questa è diversa da ValidityCheck.Ok, altrimenti verifica il valore di sParts[6]
                    ValidityCheck validity_15 = CheckValidity(sParts[6]);
                    Traces[0].Values[iSlot] = float.Parse(sParts[0], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[0].Check[iSlot] = validity_15;
                    Traces[1].Values[iSlot] = float.Parse(sParts[1], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[1].Check[iSlot] = validity_15;
                    Traces[2].Values[iSlot] = float.Parse(sParts[2], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[2].Check[iSlot] = validity_15;
                    Traces[3].Values[iSlot] = float.Parse(sParts[3], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[3].Check[iSlot] = validity_15;
                    Traces[4].Values[iSlot] = float.Parse(sParts[4], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[4].Check[iSlot] = validity_15;
                    Traces[5].Values[iSlot] = float.Parse(sParts[5], System.Globalization.CultureInfo.InvariantCulture);
                    Traces[5].Check[iSlot] = validity_15;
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
    }
}
