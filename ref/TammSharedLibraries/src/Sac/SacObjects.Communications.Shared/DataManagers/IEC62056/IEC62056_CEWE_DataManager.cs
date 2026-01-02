using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_CEWE_DataManager : IEC62056_DataManager
    {
        public string DeviceType;

        #region COMANDI =======================================================================================================
        public IEC62056Command COMMAND_FIRMWARE_VERSION;
        public IEC62056Command COMMAND_FIRMWARE_VERSION_OLD;
        public IEC62056Command COMMAND_SHIFT_TIME;
        //public IEC62056Command COMMAND_DATETIME;

        public IEC62056Command COMMAND_LOGNUMCH;
        public IEC62056Command COMMAND_LOGCHCONFIG;

        public IEC62056Command COMMAND_DBASE15REQ;
        public IEC62056Command COMMAND_DBASE15GET;

        public IEC62056Command COMMAND_BILLINGCHCONFIG;
        public IEC62056Command COMMAND_BILLINGDATE;
        public IEC62056Command COMMAND_BILLINGCOUNTERS;
        public IEC62056Command COMMAND_BILLINGCOUNTERSRATE;
        public IEC62056Command COMMAND_BILLINGMAXDEM;

        public IEC62056Command COMMAND_ENERGYCOUNTERS;
        public IEC62056Command COMMAND_ENERGYMAXDEMAND;

        public IEC62056_CEWE_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
 

            COMMAND_FIRMWARE_VERSION = new IEC62056Command('1', "10DA00");
            COMMAND_FIRMWARE_VERSION_OLD = new IEC62056Command('1', "102500");  // reported by old manual

            COMMAND_SHIFT_TIME = new IEC62056Command('1', "108A00");

            COMMAND_DATETIME = new IEC62056Command('1', "100C00");

            COMMAND_LOGNUMCH = new IEC62056Command('1', "100D00");
            COMMAND_LOGCHCONFIG = new IEC62056Command('1', "100F00");

            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('1', "102") };

            COMMAND_DBASE15REQ = new IEC62056Command('1', "101100");
            COMMAND_DBASE15GET = new IEC62056Command('1', "101200");

            // non utilizzato per richiedere dati ma utilizzato per scrivere nel log da IEC62056Strategy.AskDbase15()
            // quindi va lasciata questa inizializzazione
            COMMAND_DBASE15 = new IEC62056Command('1', "101100", "1yyMMddHHmm");

            COMMAND_BILLINGCHCONFIG = new IEC62056Command('1', "10D200");
            COMMAND_BILLINGDATE = new IEC62056Command('1', "10370");
            COMMAND_BILLINGCOUNTERS = new IEC62056Command('1', "10380");
            COMMAND_BILLINGCOUNTERSRATE = new IEC62056Command('1', "105");
            COMMAND_BILLINGMAXDEM = new IEC62056Command('1', "104");

            COMMAND_ENERGYCOUNTERS = new IEC62056Command('1', "100800");
            COMMAND_ENERGYMAXDEMAND = new IEC62056Command('1', "10650");
        }

        #endregion

        #region MeterInfo
        public bool DecodeFW(string fv, out int major, out int minor, out int rev)
        {
            major = 0;
            minor = 0;
            rev = 0;

            bool b = true;

            string[] fwdata = fv.Split(',');

            b = int.TryParse(fwdata[0], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out major);
            if (b)
            {
                b = int.TryParse(fwdata[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out minor);
            }
            if (b)
            {
                b = int.TryParse(fwdata[2], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out rev);
            }
            return b;
        }
        #endregion


        #region Eventi ========================================================================================================
        public List<MeterEvent> ExtractCEWEEventLogs(string sLogHeader, List<string> sData, int nLogQueue, DateTime dtSelectiveAccessStart)
        {
            List<MeterEvent> lEventi = new List<MeterEvent>();

            foreach (string item in sData)
            {
                // dataevento (YYMMDDHHmmSS),codiceevento (int),datievento (up to 6 hex digit)
                string[] datiEV = item.Split(',');
                if (datiEV.Count() != 3)
                {
                    continue;
                }
                DateTime dt;
                if (DateTime.TryParseExact(datiEV[0], "yyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt) == false)
                {
                    LoggerManager.Warn("ID {0} - Error decoding event date, event data {1}", sLogHeader, item);
                    continue;
                }

                int evCode = -1;
                if (int.TryParse(datiEV[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out evCode) == false)
                {
                    LoggerManager.Warn("ID {0} - Error decoding event code, event data {1}", sLogHeader, item);
                    continue;
                }

                DeviceEventInfoV1 EveDescription = DeviceEventsMapper.GetInfo(Cost, evCode, MdmDeviceEventQueue.NonMetrological);

                MeterEvent mev = new MeterEvent();
                mev.DataEvento = dt;
                mev.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(mev.DataEvento);
                mev.InizioFine = SharedMappedHelper.TimingToStartEnd(EveDescription.Timing);
                mev.HexEvento = EveDescription.RawCode;
                mev.GlobalID = (int)EveDescription.Value;
                if (!string.IsNullOrEmpty(EveDescription.RawDescription))
                    mev.Descrizione = EveDescription.RawDescription;
                else
                    mev.Descrizione = evCode.ToString();
                mev.InfoAggiuntive1 = GetInfoAggiuntive1(evCode, datiEV[2]);
                mev.SourceQueue = nLogQueue;
                lEventi.Add(mev);              
            }

            return lEventi;
        }

        protected string GetInfoAggiuntive1(int evCode, string param)
        {
            string infoAggiuntive = null;
            switch (evCode)
            {
                case 1:
                    int phaseNum = DecodeVal(param.Substring(0, 1), 1) + 1;
                    infoAggiuntive = "Phase L" + phaseNum.ToString();
                    break;                        
                case 4:
                    infoAggiuntive = "Logger num " + DecodeVal(param.Substring(0, 1), 1).ToString();
                    break;
                case 9:
                    infoAggiuntive = "Logger num " + DecodeVal(param.Substring(0, 1), 1).ToString();
                    break;
                case 14:
                    int period = DecodeVal(param.Substring(0, 4), 4);
                    infoAggiuntive = "duration {0} s " + (period < 2 ? "< 2" : period.ToString());
                    break;
                case 15:
                    period = DecodeVal(param.Substring(0, 4), 4);
                    infoAggiuntive = "duration {0} s " + (period < 2 ? "< 2" : period.ToString());
                    break;
                case 16:
                    period = DecodeVal(param.Substring(0, 4), 4);
                    infoAggiuntive = "duration {0} s " + (period < 2 ? "< 2" : period.ToString());
                    break;             
                case 26:
                    infoAggiuntive = string.Format("Phase L{0}, Harmonic no {1}",
                        DecodeVal(param.Substring(0, 1), 1).ToString(), DecodeVal(param.Substring(1, 1), 1).ToString());
                    break;
                case 27:
                    infoAggiuntive = string.Format("Phase L{0}, Harmonic no {1}",
                        DecodeVal(param.Substring(0, 1), 1).ToString(), DecodeVal(param.Substring(1, 1), 1).ToString());
                    break;

                case 28:
                    infoAggiuntive = string.Format("Input no {0}, Harmonic no {1}",
                        DecodeVal(param.Substring(0, 1), 1).ToString(), DecodeVal(param.Substring(1, 2), 2).ToString());
                    break;

                case 29:
                    infoAggiuntive = string.Format("Input no {0}, Harmonic no {1}",
                        DecodeVal(param.Substring(0, 1), 1).ToString(), DecodeVal(param.Substring(1, 2), 2).ToString());
                    break;

                case 30:
                    int faseMask = DecodeVal(param.Substring(0, 1), 1);
                    infoAggiuntive = "Phase: ";
                    if ((faseMask & 0x1) != 0)
                    {
                        infoAggiuntive += "L1 ";
                    }
                    if ((faseMask & 0x2) != 0)
                    {
                        infoAggiuntive += "L2 ";
                    }
                    if ((faseMask & 0x4) != 0)
                    {
                        infoAggiuntive += "L3 ";
                    }
                    break;
                case 45:
                    faseMask = DecodeVal(param.Substring(0, 1), 1);
                    infoAggiuntive = "Phase: ";
                    if ((faseMask & 0x1) != 0)
                    {
                        infoAggiuntive += "L1 ";
                    }
                    if ((faseMask & 0x2) != 0)
                    {
                        infoAggiuntive += "L2 ";
                    }
                    if ((faseMask & 0x4) != 0)
                    {
                        infoAggiuntive += "L3 ";
                    }
                    break;             
                default:
                    break;
            }

            return infoAggiuntive;

        }

        protected int DecodeVal(string s, int cifre)
        {
            string sVal = "";
            int val;
            for (int i = cifre; i > 0; i--)
            {
                sVal += s[i - 1];

            }
            if (int.TryParse(sVal, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out val) == true)
            {
                return val;
            }
            return -1;
        }

        public override List<MeterEvent> UpdateEventDescriptionShared(MeterEvent mEv)
        {
            return new List<MeterEvent>() { mEv };
        }

        #endregion

        #region Estrazione dati DB15 ==========================================================================================
        // dati globali per profiling
        // numero canali configurati
        private int _nCh;

        // numero di canale delle grandezze da estrarre (se -1 non acquisita)
        private int _lpEImpMis;
        private int _lpEExpMis;
        private int _lpEQ1Mis;
        private int _lpEQ2Mis;
        private int _lpEQ3Mis;
        private int _lpEQ4Mis;

        private string _chConfigDataFV2;

        private string _lpData;

        private class periodMis
        {
            public DateTime dtSample;
            public TimeSpan span;
            public int tag;
            public double? EaImp;
            public double? ErIndImp;
            public double? ErCapImp;
            public double? EaExp;
            public double? ErIndExp;
            public double? ErCapExp;

            public static periodMis operator -(periodMis m2, periodMis m1)
            {
                periodMis res = new periodMis();

                res.dtSample = m2.dtSample;  //Era m1.dtSample prima del refactoring 
                res.span = m2.dtSample - m1.dtSample;
                res.tag = m2.tag;
                res.EaImp = (m1.EaImp != null && m2.EaImp != null) ? m2.EaImp - m1.EaImp : null;
                res.ErIndImp = (m1.ErIndImp != null && m2.ErIndImp != null) ? m2.ErIndImp - m1.ErIndImp : null;
                res.ErCapImp = (m1.ErCapImp != null && m2.ErCapImp != null) ? m2.ErCapImp - m1.ErCapImp : null;
                res.EaExp = (m1.EaExp != null && m2.EaExp != null) ? m2.EaExp - m1.EaExp : null;
                res.ErIndExp = (m1.ErIndExp != null && m2.ErIndExp != null) ? m2.ErIndExp - m1.ErIndExp : null;
                res.ErCapExp = (m1.ErCapExp != null && m2.ErCapExp != null) ? m2.ErCapExp - m1.ErCapExp : null;

                return res;
            }
        }


        public bool SetLoadProfileNumCh(string data, out string error)
        {
            error = string.Empty;
            _nCh = 0;
            _lpData = string.Empty;
            _chConfigDataFV2 = string.Empty;

            // estrae numero di canali
            if (string.IsNullOrEmpty(data))
            {
                error = "number of channels not retrieved";
                return false;
            }

            UInt16 chcfg;
            if (UInt16.TryParse(data, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out chcfg) == false)
            {
                error = "invalid number of channels";
                return false;
            }
            _nCh = chcfg;
            return true;
        }

        public int GetLoadProfileNumCh()
        {
            return _nCh;
        }

        public bool SetLoadProfileChConfig(string data, out string error)
        {
            error = string.Empty;
            _lpEImpMis = -1;
            _lpEExpMis = -1;
            _lpEQ1Mis = -1;
            _lpEQ2Mis = -1;
            _lpEQ3Mis = -1;
            _lpEQ4Mis = -1;

            // estrae configurazione canali
            if (string.IsNullOrEmpty(data))
            {
                error = "config of channels not retrieved";
                return false;
            }

            if (data.Length < _nCh * 2)
            {
                error = "config of channels, few available values";
                return false;
            }

            for (int i = 0; i < _nCh; i++)
            {
                string chIx = data.Substring(i * 2, 2);

                switch (chIx)
                {
                    case "00":
                        _lpEImpMis = i;
                        break;

                    case "01":
                        _lpEExpMis = i;
                        break;

                    case "06":
                        _lpEQ1Mis = i;
                        break;

                    case "07":
                        _lpEQ2Mis = i;
                        break;

                    case "08":
                        _lpEQ3Mis = i;
                        break;

                    case "09":
                        _lpEQ4Mis = i;
                        break;
                }
            }

            return true;
        }

        public void AppendLoadProfileChConfigFV2(string s)
        {
            _chConfigDataFV2 += s;
        }

        public bool ProcessLoadProfileChConfigFV2(out string error)
        {
            error = string.Empty;
            _lpEImpMis = -1;
            _lpEExpMis = -1;
            _lpEQ1Mis = -1;
            _lpEQ2Mis = -1;
            _lpEQ3Mis = -1;
            _lpEQ4Mis = -1;

            // estrae configurazione canali
            if (string.IsNullOrEmpty(_chConfigDataFV2))
            {
                error = "config of channels not retrieved";
                return false;
            }

            string[] configs = _chConfigDataFV2.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);

            if (configs.Length < _nCh)
            {
                error = "config of channels, few available values";
                return false;
            }

            for (int i = 0; i < _nCh; i++)
            {
                string[] chConfig = configs[i].Split(',');
                if (chConfig[1] == "0")
                {
                    // se dato complessivo fase == 0
                    string chIx = chConfig[0];

                    switch (chIx)
                    {
                        case "0":
                            _lpEImpMis = i;
                            break;

                        case "1":
                            _lpEExpMis = i;
                            break;

                        case "6":
                            _lpEQ1Mis = i;
                            break;

                        case "7":
                            _lpEQ2Mis = i;
                            break;

                        case "8":
                            _lpEQ3Mis = i;
                            break;

                        case "9":
                            _lpEQ4Mis = i;
                            break;
                    }
                }
            }

            return true;
        }




        // dati complessivi di un giorno di profiling
        public void ResetLoadProfileData()
        {
            _lpData = string.Empty;
        }

        /// <summary>
        ///  Aggiunge i dati del profilo relativi ad un  pacchetto
        /// </summary>
        /// <param name="s"></param>
        public void AppendLoadProfilePack(string s)
        {
            _lpData += s;
        }

        /// <summary>
        /// Inserisce il sample in testa al load profile
        /// </summary>
        /// <param name="LastSample"></param>
        public void HeadInsertLoadProfilePack(string LastSample, DateTime dt)
        {
            string sData = string.Format("{0:yyMMdd}0000", dt);// "17060120000";
            _lpData = "(" + sData+LastSample.Substring(10) + ")" +_lpData;
        }

        /// <summary>
        /// Estrae come stringa i dati del profilo
        /// sAnswer = data (yyMMddHHmm) + numero di campioni nel giorno (nnn) + per ogni intervallo 6 misure in kW (n.ddddd) + una coppia di ratteri di stato (SS)
        /// EAImp, ERIndImp, ERCapImp, EAExp, ERCapExp, ERIndExp
        /// se una grandezza non e' disponibile la misura e' 0.0000
        /// </summary>
        /// <param name="sAnswer">dati delle singole misure del profilo</param>
        /// <returns></returns>
        public bool GetLoadProfileData(out string sAnswer, out string error)
        {
            sAnswer = "";
            error = "";

            // ricava i singoli campioni ognuno relativo ad un campionamento al quarto d'ora
            // N.B.  il capione e' la misura del totalizzatore, il valore relativo al quarto d'ora 
            // si ottiene come differenza tra il campione precedente e quello successivo

            string[] samples = _lpData.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            periodMis[] misure = new periodMis[100];

            periodMis sampleIni = DecodeSample(samples[0]);
            DateTime currDay = sampleIni.dtSample.Date;
            int ip;
            for (ip = 0; ip < samples.GetLength(0) - 1; ip++)
            {
                // esegue
                periodMis sampleEnd = DecodeSample(samples[ip + 1]);
                periodMis perMis = new periodMis();

                if (sampleIni != null && sampleEnd != null)
                {
                    perMis = sampleEnd - sampleIni;
                    if (perMis.span != new TimeSpan(0, 15, 0))
                    {
                        error = "timespan between two samples != 15 min.";
                        sAnswer = "(ERROR)";
                        return false;
                    }
                    if (perMis.dtSample.Date > currDay)
                    {
                        break;
                    }
                    misure[ip] = perMis;

                    // le misure del quarto d'ora sono ricavate come differenza tra le letture di fine e di inizo
                    // quindi sono wh varh nel quarto d'ora
                    // la potenza media si ottiene moltiplicando l'energia in un quarto d'ora per 4
                    if (misure[ip].EaImp != null)
                        misure[ip].EaImp *= 4;
                    if (misure[ip].ErIndImp != null)
                        misure[ip].ErIndImp *= 4;
                    if (misure[ip].ErCapImp != null)
                        misure[ip].ErCapImp *= 4;
                    if (misure[ip].EaExp != null)
                        misure[ip].EaExp *= 4;
                    if (misure[ip].ErIndExp != null)
                        misure[ip].ErIndExp *= 4;
                    if (misure[ip].ErCapExp != null)
                        misure[ip].ErCapExp *= 4;

                    sampleIni = sampleEnd;
                }
            }



            const string formatMis = "F3";
            const string noMis = "0.000";
            string sData = currDay.ToString("yyMMddHHmm");
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("(" + sData + ")(" + ip.ToString("D3") + ")");
            if (ip > 100)
                ip = 100;
            for (int i = 0; i < ip; i++)
            {
                periodMis mis = misure[i];
                string sMis;
                if (mis != null)
                {
                    string status = mis.tag.ToString("X4"); // stringa con valore numerico esadecimale significativo per i songoli bit 
                    sMis = "";
                    sMis += "(" + (mis.EaImp == null ? noMis : ((double)mis.EaImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndImp == null ? noMis : ((double)mis.ErIndImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapImp == null ? noMis : ((double)mis.ErCapImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.EaExp == null ? noMis : ((double)mis.EaExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErCapExp == null ? noMis : ((double)mis.ErCapExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + (mis.ErIndExp == null ? noMis : ((double)mis.ErIndExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                    sMis += "(" + status + ")";
                }
                else
                {
                    sMis = "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(00FF)";
                }
                sb.Append(sMis);
            }
            sAnswer = sb.ToString();
            return true;
        }

        /// <summary>
        /// Cerca l'ultimo sample tra quelli relativi alla data dt
        /// </summary>
        /// <param name="PreviousDaySamples"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public string FindLastSampleOfDay(string PreviousDaySamples,DateTime dt)
        {
            try
            {
                string[] samples = PreviousDaySamples.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                for( int i=samples.Length-1; i>=0; i--)
                {
                    periodMis LastSample = DecodeSample(samples[i]);
                    if (LastSample!=null)
                        if (LastSample.dtSample.Date == dt.Date)
                        {
                            return samples[i];
                        }
                }
                return "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// Controlla che il primo campione abbia timestamp 00:00 (e che la data sia quella attesa).
        /// Per evitare di andare avanti nella ricerca del sample precedente, se non c'è neanche un campione per la data richiesta ritorno false
        /// </summary>
        /// <returns>True se non presente, false se è presente o se non presente neanche un sample per quella data</returns>
        public bool IsFirstSampleNotPresent(DateTime dt)
        {
            try
            {
                string[] samples = _lpData.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                periodMis FirstSample = DecodeSample(samples[0]);              
                if (FirstSample.dtSample.Date == dt.Date)
                {
                   
                    if ((FirstSample.dtSample.Hour == 0) && (FirstSample.dtSample.Minute == 0))
                    {                        
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                // Ritorno false così non chiedo il giorno precedente. L'errore verrà intrappolato in seguito seguendo il normale flusso
                return false; 
            }
        }


        /// <summary>
        /// Estrae come stringa i dati del profilo
        /// sAnswer = data (yyMMddHHmm) + numero di campioni nel giorno (nnn) + per ogni intervallo 6 misure in kW (n.ddddd) + una coppia di ratteri di stato (SS)
        /// EAImp, ERIndImp, ERCapImp, EAExp, ERCapExp, ERIndExp
        /// se una grandezza non e' disponibile la misura e' 0.0000
        /// </summary>
        /// <param name="sAnswer">dati delle singole misure del profilo</param>
        /// <returns></returns>
        public bool GetLoadProfileData2(out string sAnswer, DateTime dt, out string error)
        {
            sAnswer = "";
            error = "";
            // ricava i singoli campioni ognuno relativo ad un campionamento al quarto d'ora
            // N.B.  il campione e' la misura del totalizzatore, il valore relativo al quarto d'ora 
            // si ottiene come differenza tra il campione precedente e quello successivo
            try
            {
                string[] samples = _lpData.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                periodMis[] misure = new periodMis[100];

                periodMis sampleIni = DecodeSample(samples[0]);
                DateTime currDay = sampleIni.dtSample.Date;
                int ip;
                for (ip = 0; ip < samples.GetLength(0) - 1; ip++)
                {
                    // esegue
                    periodMis sampleEnd = DecodeSample(samples[ip + 1]);
                    periodMis perMis = new periodMis();

                    if (sampleIni != null && sampleEnd != null)
                    {
                        if (sampleEnd.dtSample.Date > currDay && !(sampleEnd.dtSample.Hour == 0 && sampleEnd.dtSample.Minute == 0))
                        {
                            // Se è il giorno seguente ma non è il campione delle 00:00 non devo aggiungerlo (caso di power down e power up per esempio alle 10:00 del giorno dopo)
                            break;
                        }
                        perMis = sampleEnd - sampleIni;

                        misure[ip] = perMis;

                        // le misure del quarto d'ora sono ricavate come differenza tra le letture di fine e di inizo
                        // quindi sono wh varh nel quarto d'ora
                        // la potenza media si ottiene moltiplicando l'energia in un quarto d'ora per 4
                        if (misure[ip].EaImp != null)
                            misure[ip].EaImp *= 4;
                        if (misure[ip].ErIndImp != null)
                            misure[ip].ErIndImp *= 4;
                        if (misure[ip].ErCapImp != null)
                            misure[ip].ErCapImp *= 4;
                        if (misure[ip].EaExp != null)
                            misure[ip].EaExp *= 4;
                        if (misure[ip].ErIndExp != null)
                            misure[ip].ErIndExp *= 4;
                        if (misure[ip].ErCapExp != null)
                            misure[ip].ErCapExp *= 4;

                        sampleIni = sampleEnd;
                    }
                }

                const string formatMis = "F3";
                const string noMis = "0.000";
                //string sData = currDay.ToString("yyMMddHHmm");
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                //sb.Append("(" + sData + ")(" + ip.ToString("D3") + ")");
                if (ip > 100)
                    ip = 100;

                //Controllo la prima misura, se la data è corretta ma non è 0:00 vuol dire che c'è stato un power down e non sono riuscito a ricavare l'ultimo sample dai giorni precedenti
                // Inserisco una misura zero con status particolare per poi segnalare null o invalid quel valore perso (il meter ha dato la misura ma non ho potuto fare la differenza)
                //1706130000,34,0,0,0,0,0,0
                string sData = string.Format("{0:yyMMdd}", dt);
                //Controllo che la data sia quella attesa (caso di nessun sample per il giorno richiesto)
                if (sData == samples[0].Substring(0, 6))
                {
                    if ((samples[0].Substring(6, 2) != "00") && (samples[0].Substring(8, 2) != "00"))
                    {
                        string FirtsMeasure = "(" + misure[0].dtSample.AddMinutes(-15).ToString("yyMMddHHmm") + ")" + "(0)(0)(0)(0)(0)(0)(00FF)STOP";
                        sb.Append(FirtsMeasure);
                    }
                }
                for (int i = 0; i < ip; i++)
                {
                    periodMis mis = misure[i];
                    string sMis;
                    if (mis != null)
                    {
                        string status = mis.tag.ToString("X4"); // stringa con valore numerico esadecimale significativo per i songoli bit 
                        sMis = "";
                        sMis += "(" + mis.dtSample.ToString("yyMMddHHmm") + ")";
                        sMis += "(" + (mis.EaImp == null ? noMis : ((double)mis.EaImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + (mis.ErIndImp == null ? noMis : ((double)mis.ErIndImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + (mis.ErCapImp == null ? noMis : ((double)mis.ErCapImp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + (mis.EaExp == null ? noMis : ((double)mis.EaExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + (mis.ErCapExp == null ? noMis : ((double)mis.ErCapExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + (mis.ErIndExp == null ? noMis : ((double)mis.ErIndExp).ToString(formatMis, System.Globalization.CultureInfo.InvariantCulture)) + ")";
                        sMis += "(" + status + ")";
                        sMis += "STOP";

                        sb.Append(sMis);
                    }
                    //else
                    //{
                    //sMis = "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(" + noMis + ")" + "(00FF)";
                    //}

                }
                sAnswer = sb.ToString();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                sAnswer = "(ERROR)";
                return false;
            }
        }

        private periodMis DecodeSample(string s)
        {
            // singolo campione 1602120000,  0, 1.76863266e7,4.03333273e-1,2.50953456e6,0,8.86207927e1,4.27361034e4,2.50953456e6,4.28247241e4,2,2
            //                  data       tag  n misure su n canali configurati
            periodMis misura = new periodMis();

            string[] misure = s.Split(new char[] { ','}, StringSplitOptions.RemoveEmptyEntries);

            DateTime dt;
            if (DateTime.TryParseExact(misure[0], "yyMMddHHmm",  System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt) == false)
            {
               return null;
            }

            misura.dtSample = dt;
            misura.tag = DecodeTag(misure[1]);
            misura.EaImp = (_lpEImpMis != -1) ? DecodeValue(misure[_lpEImpMis + 2]) : null;
            misura.EaExp = (_lpEExpMis != -1) ? DecodeValue(misure[_lpEExpMis + 2]) : null;
            misura.ErIndImp = (_lpEQ1Mis != -1) ? DecodeValue(misure[_lpEQ1Mis + 2]) : null;
            misura.ErCapImp = (_lpEQ4Mis != -1) ? DecodeValue(misure[_lpEQ4Mis + 2]) : null;
            misura.ErIndExp = (_lpEQ3Mis != -1) ? DecodeValue(misure[_lpEQ3Mis + 2]) : null;
            misura.ErCapExp = (_lpEQ2Mis != -1) ? DecodeValue(misure[_lpEQ2Mis + 2]) : null;

            return misura;
        }

        private double? DecodeValue(string s)
        {
            double v;
            if (s == null)
                return null;
            if (double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v))
                return v;
            return null;
        }

        private int DecodeTag(string s)
        {
            int v;
            if (int.TryParse(s, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out v))
            {
                return v;
            }
            return 0;
        }

        #endregion

       // #region Estrazione dati Billing =======================================================================================

        // numero di canale delle grandezze da estrarre (se -1 non acquisita)
        private enum billingMis 
        {
            EImp,
            EExp,
            EQ1,
            EQ2,
            EQ3,
            EQ4
        }
        private Dictionary<billingMis, int> _billMisCh;
        private string _billingData;

        public override void ProcessEventi(IStrategyResult sr)
        {
            // Events post processing is not required
            LoggerManager.Debug("All events described");
        }

        public bool SetBillingChConfig(string data, out string error)
        {
            _billMisCh = new Dictionary<billingMis,int>();

            // estrae configurazione canali
            if (string.IsNullOrEmpty(data))
            {
                error = "config of channels not retrieved";
                return false;
            }

            if (data.Length != 16)
            {
                error = "config of channels, invalid length";
                return false;
            }
            error = string.Empty;

            for (int i = 0; i < 8; i++)
            {
                string chIx = data.Substring(i * 2, 2);
                switch (chIx)
                {
                    case "00":
                        //Potrebbero arrivare diversi 00 e quindi li mettiamo una volta sola nel dizionario
                        if (_billMisCh.ContainsKey(billingMis.EImp) == false)
                        {
                            _billMisCh[billingMis.EImp] = i;
                        }
                        break;
                    case "01":
                        //Potrebbero arrivare diversi 01 (??) e quindi li mettiamo una volta sola nel dizionario
                        if (_billMisCh.ContainsKey(billingMis.EExp) == false)
                        {
                            _billMisCh[billingMis.EExp] = i;
                        }
                        break;
                    case "06":
                        _billMisCh[billingMis.EQ1] = i;
                        break;
                    case "07":
                        _billMisCh[billingMis.EQ2] = i;
                        break;
                    case "08":
                        _billMisCh[billingMis.EQ3] = i;
                        break;
                    case "09":
                        _billMisCh[billingMis.EQ4] = i;
                        break;
                }
            }
            return true;
        }

        public List<int> GetBillingChannelConfig()
        {
            return new List<int>(_billMisCh.Values);
        }

        /// <summary>
        /// Ritorna gli indici dei due canali di Eimp e EExp
        /// Cambiata strategia, li chiedo tutti finchè non trovo lo 0 e 1
        /// </summary>
        /// <returns></returns>
        public List<int> GetBillingChannelMaxDem()
        {
            List<int> maxDemIx = new List<int>();
            maxDemIx.Add(0);
            maxDemIx.Add(1);
            maxDemIx.Add(2);
            maxDemIx.Add(3);
            maxDemIx.Add(4);
            maxDemIx.Add(5);
            maxDemIx.Add(6);
            maxDemIx.Add(7);
            //if (_billMisCh.ContainsKey(billingMis.EImp))
            //{
            //    maxDemIx.Add(_billMisCh[billingMis.EImp]);
            //}
            //if (_billMisCh.ContainsKey(billingMis.EExp))
            //{
            //    maxDemIx.Add(_billMisCh[billingMis.EExp]);
            //}

            return maxDemIx;
        }
        // dati complessivi di un periodo di billing


        public void ResetBillingData()
        {
            _billingData = string.Empty;
        }

        /// <summary>
        ///  Aggiunge i dati del profilo relativi ad un  pacchetto
        /// </summary>
        /// <param name="s"></param>
        public void AppendBillingData(string s)
        {
            _billingData += s;
        }

        private MeterReading ExtractSingleMeterReading(string strVal, DateTime dt, OutType type)
        {
            MeterReading mr = new MeterReading();
            mr.PhysicalQuantity = type;
            double ?v = DecodeValue(strVal);
            if (v != null)
            {
                mr.Value = v.Value;
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Value = 0;
                mr.Check = ValidityCheck.Null;
            }
            mr.Timestamp = dt;
            return mr;
        }

        public List<MeterReading> ExtractMeterReadings(bool isCurrent, ref DateTime dt)
        {
            string[] datas = _billingData.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            int datasOffset = 0;

            if (!isCurrent)
            {
                string tmp = datas[datasOffset].Substring(9, 6);
                TimeSpan tsOrario = ExtractTime(tmp);
                if (tsOrario > new TimeSpan(0, 0, 10))
                {
                    //sError = string.Format("Error end of billing period, date = {0} {1}", dtGiorno.ToString("yyyy/MM/dd"), tsOrario.ToString());
                    return new List<MeterReading>();
                }
                tmp = datas[datasOffset++].Substring(2, 6);
                dt = ExtractDate(tmp);
            }
            List<MeterReading> list = new List<MeterReading>();

            // totalizzatori complessivi
            string[] misTotaliz = datas[datasOffset++].Split(',');

            // total energy import
            list.Add(ExtractSingleMeterReading(misTotaliz[0],dt, (isCurrent) ? OutType.Tot_EP : OutType.Tot_EP_pf));

            // total energy export
            list.Add(ExtractSingleMeterReading(misTotaliz[1],dt, (isCurrent) ? OutType.Tot_EPexp: OutType.Tot_EPexp_pf));

            // total reactive energy Inductive imported Q1
            list.Add(ExtractSingleMeterReading(misTotaliz[2],dt, (isCurrent) ? OutType.Tot_EQInd : OutType.Tot_EQInd_pf));

            // total reactive energy Capacitive imported Q2
            list.Add(ExtractSingleMeterReading(misTotaliz[3],dt, (isCurrent) ? OutType.Tot_EQCap : OutType.Tot_EQCap_pf));

            // total reactive energy Inductive exported Q3
            list.Add(ExtractSingleMeterReading(misTotaliz[4],dt, (isCurrent) ? OutType.Tot_EQexpInd : OutType.Tot_EQexpInd_pf));

            // total reactive energy Capacitive export Q4
            list.Add(ExtractSingleMeterReading(misTotaliz[5], dt,(isCurrent) ? OutType.Tot_EQexpCap : OutType.Tot_EQexpCap_pf));

            string[] dataMaxDem;
            // Maximum Active Import

            // Posso aver trovato i massimi per l'energy imp ed exp oppure no. Comunque le letture presenti possono essere solo 0 e 1 e sono di 7 elementi
            for (int i = 0; i < 2; i++)
            {
                if (datas.Length <= datasOffset)
                    break;
                dataMaxDem = datas[datasOffset].Split(',');
                if (dataMaxDem.Length == 7)
                {
                    DateTime ora = DateTime.Now;
                    if (dataMaxDem[0] == "0")
                    {
                        ClockValue TS = ExtractDbaseTimeStamp(dataMaxDem[1]);      //[S]yyMMddHHmm[ss]
                        // Può succedere che se non sono memorizzati massimi la data sia molto nel futuro (ho trovato 2070!)
                        if (TS.When < ora)
                            list.Add(ExtractSingleMeterReading(dataMaxDem[2], dt, (isCurrent) ? OutType.PiccoPotAtt : OutType.PiccoPotAtt_pf));
                    }
                    else if (dataMaxDem[0] == "1")
                    {
                        ClockValue TS = ExtractDbaseTimeStamp(dataMaxDem[1]);      //[S]yyMMddHHmm[ss]
                        if (TS.When < ora)
                            list.Add(ExtractSingleMeterReading(dataMaxDem[2], dt, (isCurrent) ? OutType.PiccoPotAttExp : OutType.PiccoPotAttExp_pf));
                    }
                    datasOffset++;
                }
                else
                    break;
            }
            // Set the date and other common parameters
            //foreach (MeterReading m in list)
            //    m.Timestamp = dt;
            return list;
        }

#if false 
        // Probabilmente sara' codice da dismettere.
        // Aspettare a cancellarlo perche' contiene eventuali info per leggere i dati per fascia.

        public bool ExtractBillingData(out ElectricalBillingTable mt, out string sError)
        {
            mt = new ElectricalBillingTable();
            sError = string.Empty;

            //string s;
            //double d;

            mt.Tipo = TipoTable.TableDatiFattElettrico;

            mt.LettureAConsumo = true;   //I valori di energia di fascia sono i consumi del mese

            string[] datas = _billingData.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            // [0] data e ora
            // [1] totalizzatori
            // [2 ... 3] maximum demand
            // [4 ... ] totalizzatori per fasce

            //// billing count
            //s = sData.Substring(BillCountOff, 4);
            //string s1 = SwapByte(s);
            //uint bc;
            //if (ParseHelper.TryParse(s1, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out bc) == false)
            //{
            //    sError = string.Format("Error decoding billing count, string count = {0}", s);
            //    return false;
            //}
            //mt.Counter = bc;

            // end of billing period
            string retValOra = datas[0].Substring(9, 6);
            string retValData = datas[0].Substring(2, 6);
            DateTime dtGiorno = ExtractDate(retValData);
            TimeSpan tsOrario = ExtractTime(retValOra);

            if (tsOrario != new TimeSpan(0))
            {
                sError = string.Format("Error end of billing period, date = {0} {1}", dtGiorno.ToString("yyyy/MM/dd"), tsOrario.ToString());
                return false;
            }
            mt.DataS = dtGiorno;

            // totalizzatori complessivi
            string[] misTotaliz = datas[1].Split(',');
            double? v;

            // total energy import (Fatto)
            v = DecodeValue(misTotaliz[0]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total energy import, data = {0}", misTotaliz[0]);
                return false;
            }
            mt.EEA_Tot = (double)v;

            // total energy export (Fatto)
            v = DecodeValue(misTotaliz[1]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total energy export, data = {0}", misTotaliz[1]);
                return false;
            }
            mt.EEAexp_Tot = (double)v;

            // total reactive energy Inductive imported Q1 (Fatto)
            v = DecodeValue(misTotaliz[2]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total reactive Ind energy import, data = {0}", misTotaliz[2]);
                return false;
            }
            mt.EERInd_Tot = (double)v;

            // total reactive energy Capacitive imported Q2 (Fatto)
            v = DecodeValue(misTotaliz[3]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total reactive Cap energy import, data = {0}", misTotaliz[3]);
                return false;
            }
            mt.EERCap_Tot = (double)v;

            // total reactive energy Inductive exported Q3
            v = DecodeValue(misTotaliz[4]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total reactive Ind energy export, data = {0}", misTotaliz[4]);
                return false;
            }
            mt.EERexpInd_Tot = (double)v;

            // total reactive energy Capacitive export Q4
            v = DecodeValue(misTotaliz[5]);
            if (v == null)
            {
                sError = string.Format("Error decoding Total reactive Cap energy export, data = {0}", misTotaliz[5]);
                return false;
            }
            mt.EERexpCap_Tot = (double)v;

            
            // maximum demand
            // Eimp
            string[] dataMaxDem = datas[2].Split(',');
            if (dataMaxDem[0] != "0")
            {
                sError = string.Format("Error decoding Eimp max demand, data = {0}", datas[2]);
                return false;
            }
            DateTime maxTime = DecodeMaxDemDatetime(dataMaxDem[1]);
            if (maxTime != DateTime.MinValue)
            {
                v = DecodeValue(dataMaxDem[2]);
                if (v == null)
                {
                    sError = string.Format("Error decoding Maximum demand Eimp, data = {0}", dataMaxDem[2]);
                    return false;
                }
                mt.EMaxP_F1 = (double)v;
                mt.ETimeStampMaxP_F1 = new ClockValue();
                mt.ETimeStampMaxP_F1.When = maxTime;
                mt.ETimeStampMaxP_F1.IsLegal = CalendarHelper.TimeStampInDstRange(mt.ETimeStampMaxP_F1.When);
            }

            //EExp
            dataMaxDem = datas[3].Split(',');
            if (dataMaxDem[0] != "1")
            {
                sError = string.Format("Error decoding Eexp max demand, data = {0}", datas[3]);
                return false;
            }
            maxTime = DecodeMaxDemDatetime(dataMaxDem[1]);
            if (maxTime != DateTime.MinValue)
            {
                v = DecodeValue(dataMaxDem[2]);
                if (v == null)
                {
                    sError = string.Format("Error decoding Maximum demand Eimp, data = {0}", dataMaxDem[2]);
                    return false;
                }
                mt.EMaxQ_F1 = (double)v;
                mt.ETimeStampMaxQ_F1 = new ClockValue();
                mt.ETimeStampMaxQ_F1.When = maxTime;
                mt.ETimeStampMaxQ_F1.IsLegal = CalendarHelper.TimeStampInDstRange(mt.ETimeStampMaxQ_F1.When);
            }

            // totalizzatori per fascia
            foreach (KeyValuePair<billingMis, int> a in _billMisCh)
            {
                int ixCh = a.Value;
                string[] totFasc = datas[4 + ixCh].Split(',');
                double[] valFasc = new double[3];

                for (int i = 0; i < 3; i++)
                {
                    v = DecodeValue(totFasc[i]);
                    if (v == null)
                    {
                        sError = string.Format("Error decoding counter, data = {0}", totFasc[i]);
                        return false;
                    }
                    valFasc[i] = (double)v;
                }

                switch (a.Key)
                {
                    case billingMis.EImp:
                        mt.EEA_F1 = valFasc[0];
                        mt.EEA_F2 = valFasc[1];
                        mt.EEA_F3 = valFasc[2];
                        break;

                    case billingMis.EExp:
                        mt.EEAexp_F1 = valFasc[0];
                        mt.EEAexp_F2 = valFasc[1];
                        mt.EEAexp_F3 = valFasc[2];
                        break;

                    case billingMis.EQ1:
                        mt.EERInd_F1 = valFasc[0];
                        mt.EERInd_F2 = valFasc[1];
                        mt.EERInd_F3 = valFasc[2];
                        break;

                    case billingMis.EQ2:
                        mt.EERCap_F1 = valFasc[0];
                        mt.EERCap_F2 = valFasc[1];
                        mt.EERCap_F3 = valFasc[2];
                        break;

                    case billingMis.EQ3:
                        mt.EERexpInd_F1 = valFasc[0];
                        mt.EERexpInd_F2 = valFasc[1];
                        mt.EERexpInd_F3 = valFasc[2];
                        break;

                    case billingMis.EQ4:
                        mt.EERexpCap_F1 = valFasc[0];
                        mt.EERexpCap_F2 = valFasc[1];
                        mt.EERexpCap_F3 = valFasc[2];
                        break;

                    default:
                        break;
                }
            }

            return true;
        }
#endif

        private DateTime DecodeMaxDemDatetime(string s)
        {
            if (s == "7001010000")
            {
                // valore che indica che il massimo non esiste
                return DateTime.MinValue;
            }

            string retValOra = s.Substring(6, 4) + "00";
            string retValData = s.Substring(0, 6);
            DateTime dtGiorno = ExtractDate(retValData);
            TimeSpan tsOrario = ExtractTime(retValOra);
            dtGiorno += tsOrario;
            return dtGiorno;
        }


       // #endregion

        #region PostProcess ===================================================================================================

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            //Recupero dati dalla risposta del log
            IEC62056PostProcessDbUnit pack = (IEC62056PostProcessDbUnit)dataPack;
            DateTime dtRequestedDay = ExtractDbaseTimeStamp(pack.Data).When;

            string sAnswer = pack.Answer;
            string[] sBlocks = sAnswer.Split(new string[] { "STOP" }, StringSplitOptions.RemoveEmptyEntries);
            //EstraiDatiBlock(pack.Answer, dtRequestedDay, sr);

            foreach (string item in sBlocks)
            {
                if (EstraiDatiBlock(item, dtRequestedDay, sr) == false)
                {
                    // se un blocco fallisce si deve rimuovere tutte la traces, in modo che non risulti acquisito niente
                    // e alla successiva comunicazione sia riletta 
                    DBDayFeeder_15.RemoveAllTraces(dtRequestedDay, sr);

                    // termina il ciclo, eventuali altri blocchi non devono essere gestiti perche' l'intero giorno deve andare perso
                    return false;
                }
            }
            // Occorre controllare che la trace del giorno richiesto non sia nulla, in quel caso occorre inserire una trace vuota
            // Nota (il CEWE non crea eccezione se per quel giorno non ci sono misure (non è mai vuoto perchè legge le misure presenti anche se di altri giorni)
            if (!DBDayFeeder_15.IsTracePresent(dtRequestedDay, sr))
            {
                ClockValue CV = new ClockValue();
                CV.When = dtRequestedDay.AddMinutes(15);
                CV.IsLegal = dtRequestedDay.IsDaylightSavingTime();
                DBDayFeeder Feeder = new DBDayFeederCEWE_15(new string[] { "0", "0" }, CV, sr, GetValidityFromStatus);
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
                iBeginOfData = 1; //Era 2
                ClockValue cvTimestampFirstSample = ExtractDbaseTimeStamp(items[0]);

                // aggiungo 15 min perchè l'elster registra solo la data di inizio della prima lettura
                //R cvTimestampFirstSample.When = cvTimestampFirstSample.When.AddMinutes(15);

                // nell'elster la validità viene gestita a livello di singole letture, mettendo il 7 elemento con lo status
                if (!DBDayFeeder_15.AreCongruentDates(cvTimestampFirstSample.When, dtRequestedDay))
                {
                    LoggerManager.Info("ID {0} - Retrieved data not for {1:G} for {2:d}", sr.IDTLT, cvTimestampFirstSample.When, dtRequestedDay);
                    return true;
                }
                Feeder = new DBDayFeederCEWE_15(new string[] { "0", "0" }, cvTimestampFirstSample, sr, GetValidityFromStatus);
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
            //FixDstStartInvalid(sr);
            return true;
        }
   
        protected override ValidityCheck GetValidityFromStatus(uint status)
        {
            return ValidityCheck.Ok;
        }

        //protected bool FixDstStartInvalid(IStrategyResult sr)
        //{
        //    // Dobbiamo mettere invalid le misure tra le 2 e le 3 nel giorno d'inizio dell'ora legale (le letture sono state già traslate)
        //    try
        //    {
        //        if (sr.Trace != null)
        //        {
        //            if (sr.Trace[0].DataRif == CalendarHelper.GetStartOfDaylightSaving(sr.Trace[0].DataRif.Year).Date)
        //            {
        //                if (sr.Trace[0].Valori.Length == 100)
        //                {
        //                    foreach (MeterTrace mt in sr.Trace)
        //                    {
        //                        // Traslo le misure
        //                        for (int i = 8; i < 12; i++)
        //                            mt.Check[i] = ValidityCheck.Invalid;
        //                    }
        //                }
        //            }
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Info("ID {0} - {1} ", sr.IDTLT, ex.Message);
        //        return false;
        //    }
        //}
        public class DBDayFeederCEWE_15 : DBDayFeeder_15
        {
            public DBDayFeederCEWE_15(string[] sHeaderParts, ClockValue cvTimeStamp, IStrategyResult sr, GetValidityFromStatusDelegate GetValidity)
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
                iSlot++;
                return iSlot;
            }

            protected ValidityCheck CheckValidity(string status)
            {
                if (validity != ValidityCheck.Ok)
                    return validity;

                UInt32 uiValidatore;
                if (UInt32.TryParse(status, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out uiValidatore) == false)
                {
                    return ValidityCheck.Invalid;
                }


                //0: Time set
                //1: Disturbed
                //2: User alarm
                //3: Parameter data change1
                //4: Reverse running
                //5: Meter clock in daylight saving time
                //6: Voltage lost/missing
                //7: Corrupted
                //8: Battery
                //9-15: reserved

                //Domanda: Allora quali dei seguenti bit vanno ritenuti invalidanti per la misura? 
                //Risposta (email di Andrea Ferraiuolo di mercoledì 26/07/2017 10:53:): Soltanto Il bit 7
                uiValidatore &= 0x0080;  // esclude tutti tranne il bit 7 Corrupted
                if (uiValidatore != 0)
                {
                        return ValidityCheck.Invalid;
                }

                return ValidityCheck.Ok;
            }

        }
        #endregion
    }


}
