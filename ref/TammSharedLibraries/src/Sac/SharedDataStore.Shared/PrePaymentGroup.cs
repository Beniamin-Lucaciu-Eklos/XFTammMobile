using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class PrePaymentGroup
    {
        public string PrepaymentCfg { get; set; }  //DataUltimaLettura;UltimoTotalzzatore;Credito
        public string TariffGroups { get; set; }  //TotaizzatoreLimiteTariffa;Tariffa0$TotaizzatoreLimiteTariffa;Tariffa0

        //Variabili di appoggio
        public DateTime? totTimeStamp;
        public double? lastTotalizer;
        public double? balance;

        //Variabili per dati che arrivano dal meter Non servono per il calcolo della soglia ma solo per controllo
        public double? balanceOnDevice;
        public DateTime? devBalanceTimeStamp;


        public void updatePrepaymentCfg()
        {
            string ppCftTemp = string.Empty;
            if(balance!= null)
                PrepaymentGroupManager.updatePrepaymentCfg(ref ppCftTemp, totTimeStamp, lastTotalizer, balance);
            PrepaymentCfg = ppCftTemp;
        }
    }

    public class PrepaymentGroupManager
    {
        public static PrepaymentCfgValues parsePrepaymentCfgString(string strValue)
        {
            PrepaymentCfgValues retVal = new PrepaymentCfgValues();

            //Estraggo i tre valori del PrepaymentCfg
            string[] values = strValue.Split(';');
            if (values.Length != 3)
            {
                return retVal;
            }

            if (!string.IsNullOrEmpty(values[0]))
            {
                DateTime timeStamp;
                if (DateTime.TryParse(values[0], out timeStamp))
                    retVal.totTimeStamp = timeStamp;
            }

            if (!string.IsNullOrEmpty(values[1]))
            {
                double tmp;
                if (double.TryParse(values[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out tmp))
                    retVal.totalizer = tmp;
            }

            if (!string.IsNullOrEmpty(values[2]))
            {
                double tmp;
                if (double.TryParse(values[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out tmp))
                    retVal.balance = tmp;
            }
            return retVal;
        }

        public static void updatePrepaymentCfg(ref string PrepaymentCfg, DateTime? timeStamp, double? totalizer, double? balance)
        {
            if ((timeStamp == null) && (totalizer == null) && (balance == null))
                return;

            string[] values = new string[3];
            DateTime? currtimeStamp = null;
            double? currTot = null;
            double? currBalance = null;

            if (string.IsNullOrEmpty(PrepaymentCfg))
                PrepaymentCfg = ";;";

            //Estraggo i valori dalla vecchia stringa
            try
            {
                values = PrepaymentCfg.Split(';');
                if (!string.IsNullOrEmpty(values[0]))
                    currtimeStamp = DateTime.Parse(values[0]);

                if (!string.IsNullOrEmpty(values[1]))
                    currTot = double.Parse(values[1]);

                if (!string.IsNullOrEmpty(values[2]))
                    currBalance = double.Parse(values[2]);
            }
            catch (Exception)
            {
                //LoggerManager.Warn($"Error while prepayment values from cfg:  \"{ ex.Message }\"");
            }

            //Aggiorno i valori correnti
            if (timeStamp != null)
                currtimeStamp = timeStamp;

            if (totalizer != null)
                currTot = totalizer;

            if (balance != null)
                currBalance = balance;

            //Ricompongo la stringa
            values[0] = currtimeStamp == null ? string.Empty : currtimeStamp.ToString();
            values[1] = currTot == null ? string.Empty : ((double)currTot).ToString(System.Globalization.CultureInfo.InvariantCulture);
            values[2] = currBalance == null ? string.Empty : ((double)currBalance).ToString(System.Globalization.CultureInfo.InvariantCulture);

            PrepaymentCfg = values[0] + ";" + values[1] + ";" + values[2];
        }

        public static List<Recharge> parseRecharges(string recharges)
        {
            if (string.IsNullOrEmpty(recharges))
                return null;

            List<Recharge> rechargesList = new List<Recharge>();
            string[] rechargesStrings = recharges.Split('$');
            Recharge currRec;
            foreach (string tr in rechargesStrings)
            {
                currRec = parseRecharge(tr);
                if (currRec != null)
                    rechargesList.Add(currRec);
            }
            return rechargesList;
        }

        public static Recharge parseRecharge(string recharge)
        {
            if (string.IsNullOrEmpty(recharge))
                return null;

            string[] values = recharge.Split(';');
            if (values.Length != 2)
                return null;

            Recharge r = new Recharge();
            try
            {
                r.cubicMeters = double.Parse(values[0], System.Globalization.CultureInfo.InvariantCulture);
            }
            catch(Exception)
            {
                return null;
            }

            try
            {
                r.tariff = double.Parse(values[1], System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return null;
            }

            return r;
        }

        public static List<TariffRate> parseTariffRatesString(string tariffValues)
        {
            if (string.IsNullOrEmpty(tariffValues))
                return null;

            List<TariffRate> tariffList = new List<TariffRate>();
            string[] tariffRatesStrings = tariffValues.Split('$');
            TariffRate currTr;
            foreach (string tr in tariffRatesStrings)
            {
                currTr = parseTariffValue(tr);
                if (currTr != null)
                    tariffList.Add(currTr);
            }
            return tariffList.OrderBy(tr => tr.totalizer).ToList();
        }

        public static TariffRate parseTariffValue(string tariffValue)
        {
            if (string.IsNullOrEmpty(tariffValue))
                return null;

            string[] values = tariffValue.Split(';');
            if (values.Length != 2)
                return null;

            TariffRate tr = new TariffRate();
            try
            {
                tr.totalizer = double.Parse(values[0], System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return null;
            }

            try
            {
                tr.tariff = double.Parse(values[1], System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return null;
            }

            return tr;
        }

        public static bool updateTariffRatesString(ref string tariffRates, string prepaymentCfg, string recharges)
        {
            //Se non ho la ricarica non faccio niente.
            if (string.IsNullOrEmpty(recharges))
                return false;

            List<Recharge> rechargeList = parseRecharges(recharges);
            if (rechargeList == null)
            {
                throw new FormatException($"Malformed recharge string '{recharges}'");
            }

            if (string.IsNullOrEmpty(tariffRates))
            {
                //Se prepaymentCfg e tariffrates sono vuote è la prima volta che esamino le ricariche
                if (string.IsNullOrEmpty(prepaymentCfg))
                {
                    tariffRates = string.Empty;
                    for (int i = 0; i < rechargeList.Count; i++)
                    {
                        updateTariffRatesString(ref tariffRates, 0, rechargeList[i]);
                    }
                }
                else
                {
                    //Se tariffrates è vuota ma prepaymentCfg non lo è potrebbe essere un meter su cui è stata cambiata la modalità di pagamento.
                    //quindi questa è la prima ricarica, ma il totalizzatore non è a zero. Uso il totalizzatore dell'ultima chiamata per inizializzare
                    //la variabile di tariffrate
                    PrepaymentCfgValues cfgValues = null;
                    cfgValues = parsePrepaymentCfgString(prepaymentCfg);
                    if (cfgValues.totalizer == null)//Probabilmente è la prima ricarica uso il valore 0
                        cfgValues.totalizer = 0;

                    for (int i = 0; i < rechargeList.Count; i++)
                    {
                        updateTariffRatesString(ref tariffRates, (double)cfgValues.totalizer, rechargeList[i]);
                    }
                }
                return true;
            }
            else if (string.IsNullOrEmpty(prepaymentCfg))
            {
                //caso anomalo: le tariff rates è valorizzata ma non lo è la prepaymentCfg
                throw new Exception(string.Format("Missing prepayment configuration"));
            }

            //Se arrivo qui tutte le variabili sono valorizzate
            //Se tutte e tre le variabili sono popolate sono a regime col prepagato faccio l'update normale 
            for (int i = 0; i < rechargeList.Count; i++)
            {
                updateTariffRatesString(ref tariffRates, 0, rechargeList[i]);
            }
            return true;
        }

        private static bool updateTariffRatesString(ref string tariffRates, double initialTotalizer, Recharge recharge)
        {
            try
            {
                if (string.IsNullOrEmpty(tariffRates))
                {
                    tariffRates = (initialTotalizer + recharge.cubicMeters).ToString(System.Globalization.CultureInfo.InvariantCulture) + ";" + recharge.tariff.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                else
                {
                    List<TariffRate> tariffRateList = parseTariffRatesString(tariffRates);
                    updateTariffRates(recharge, tariffRateList);
                    writeTariffValues(ref tariffRates, tariffRateList);
                }
            }
            catch (Exception)
            {
                //LoggerManager.Warn($"Exception {e.Message} in updating tariff rates string.");
                return false;
            }
            return true;
        }

        private static bool updateTariffRates(Recharge recharge, List<TariffRate> tariffRateList)
        {
            //Se la tariffa è la stessa dell'ultima ricarica: devo solo aggiornare il totalizzatore
            if (tariffRateList[tariffRateList.Count - 1].tariff == recharge.tariff)
            {
                tariffRateList[tariffRateList.Count - 1].totalizer = tariffRateList[tariffRateList.Count - 1].totalizer + recharge.cubicMeters;
            }
            else
            {
                TariffRate newTr = new TariffRate();
                newTr.tariff = recharge.tariff;
                newTr.totalizer = tariffRateList[tariffRateList.Count - 1].totalizer + recharge.cubicMeters;
                tariffRateList.Add(newTr);
            }
            return true;
        }

        private static bool writeTariffValues(ref string tariffRates, List<TariffRate> tariffRateList)
        {
            tariffRates = string.Empty;
            for (int i = 0; i < tariffRateList.Count; i++)
            {
                tariffRates = tariffRates + tariffRateList[i].ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (i != tariffRateList.Count - 1)
                    tariffRates = tariffRates + "$";
            }
            return true;
        }

        public static double computeAddedBalance(string recharges)
        {
            //Se non ho la ricarica non faccio niente. Il balance aggiunto è 0
            if (string.IsNullOrEmpty(recharges))
                return 0;

            List<Recharge> rechargeList = parseRecharges(recharges);
            if (rechargeList == null)
            {
                throw new FormatException($"Malformed recharge string '{recharges}'");
            }

            double retVal = 0;
            foreach (Recharge rec in rechargeList)
            {
                retVal = retVal + (int)(rec.cubicMeters * rec.tariff); //Devo aggiungere un fattore moltiplicativo? 
            }
            return retVal;
        }
    }

    public class PrepaymentCfgValues
    {
        public DateTime? totTimeStamp;
        public double? totalizer;
        public double? balance;

        public PrepaymentCfgValues() : this (null, null, null)
        {
        }

        public PrepaymentCfgValues(DateTime? totTime, double? tot, double? bal)
        {
            totTimeStamp = totTime;
            totalizer = tot;
            balance = bal;
        }
    }

    public class Recharge
    {
        public double cubicMeters;
        public double tariff;
    }

    public class TariffRate
    {
        public double totalizer;
        public double tariff;

        public override string ToString()
        {
            return totalizer.ToString() + ";" + tariff.ToString();
        }

        public string ToString(IFormatProvider provider)
        {
            return totalizer.ToString(provider) + ";" + tariff.ToString(provider);
        }
    }
}
