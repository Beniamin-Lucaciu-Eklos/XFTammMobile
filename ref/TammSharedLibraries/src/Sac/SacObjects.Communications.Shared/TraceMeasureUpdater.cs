using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class TraceMeasureUpdater
    {
        public delegate int GrandezzaPerTraceMeasureMethod(OutType Grandezza);

        /// <summary>
        /// Popola i campi TM della StrategyResult con gli intervalli di giorni in anagrafica che sono i più aggiornati. 
        /// Inoltre aggiorna la DTM cache (utilizzata solo nel ReceivingService)
        /// Popola anche la TM1 con la TraceMeasureLastTime se presente
        /// </summary> 
        public static TMR UpdateTraceMeasureDTM(StrategyRegistryEnhanced anagrafica, GrandezzaPerTraceMeasureMethod grandezzaPerTraceMeasure)
        {
            //Invece dell'intera anagrafica si potrrebbe passare solo 'anagrafica.Parameters' e 'DTI'
            TMR Result = new TMR();

            DateTime Adesso = DateTime.Now;
            foreach (KeyValuePair<OutType, DaysIntervalsCollection> v in anagrafica.Parameters.MeasuresRange)
            {
                int index = grandezzaPerTraceMeasure(v.Key);
                if (index >= 0)
                {
                    Result.x[index] = anagrafica.Parameters.CreateTMAndTrim(v.Key, v.Value, Adesso, anagrafica.DTI);
                }
            }

            //Aggiornamento delle TraceMeasureLastTime
            //Salvo nella TM1 della StrategyResult la stringa che rappresenta il contenuto del
            //dizionario anagrafica.Parameters.MeasuresLastTime
            //Attenzione!! Questo meccanismo funziona solo se i meter usano solo la TM o solo la LastTime.
            //Attualmente è così e posso permettermi di usare la TM1 per memorizzare la lastTime senza
            //danneggiare la TM. Se mai ci sarà un apparato che usa sia TM che LastTime potremo fare un override
            //del metodo GrandezzaPerTraceMeasure per quell'apparato in modo da garantire che la TM1 rimanga 
            //libera per poter essere utilizzata dalla LastTime.
            string lastTimeString = anagrafica.Parameters.GetTmLastTimeString();
            if (!string.IsNullOrEmpty(lastTimeString))
                Result.x[0] = lastTimeString;

            anagrafica.Parameters.AggiornaDTMCache(Result.x); //Per aggiornare la DTMCache (nel caso il meter richiamasse)
            //Sarebbe il posto adatto per pubblicare su Redis per aggiornare anche gli altri SAC
            return Result;
        }

        /// <summary>
        /// Opera sulle trace lette aggiornando la TM e rimuovendo le eventuali curve già acquisite 
        /// </summary>
        /// <param name="idtlt"></param>
        /// <param name="trace"></param>
        /// <param name="Grandezza">Grandezza da verificare (non ne prevedo un gruppo perchè le curve vengono lette singolarmente)</param>
        /// <param name="parameters">TM</param>
        public static void InsertTmOrRemoveTrace(string idtlt, List<MeterTrace> trace, OutType[] grandezze, DeviceParameters parameters)
        {
            //Semplice ma priva di log
            //trace.RemoveAll(t => t.PhysicalQuantity == Grandezza && !parameters.MeasureAcquired(Grandezza, t.ReferenceDate));
            foreach (MeterTrace item in trace.Where(t => t.PhysicalQuantity == grandezze[0]).OrderBy(t => t.ReferenceDate).ToArray())
            {
                if (parameters.MeasureAcquired(grandezze[0], item.ReferenceDate))
                    LoggerManager.Debug($"ID {idtlt} - Acquired {grandezze[0]} Trace for {item.ReferenceDate}");
                else
                {
                    LoggerManager.Debug($"ID {idtlt} - Rejected {grandezze[0]} Trace for {item.ReferenceDate}");
                    trace.Remove(item);
                    if (grandezze.Length > 1)
                        trace.RemoveAll(t => grandezze.Skip(1).Contains(t.PhysicalQuantity) && t.ReferenceDate == item.ReferenceDate);
                }
            }
        }

        /// <summary>
        /// Opera sulle letture effettuate aggiornando la TM e rimuovendo le eventuali misure già acquisite 
        /// </summary>
        /// <param name="idtlt"></param>
        /// <param name="readings">Letture da ripulire</param>
        /// <param name="grandezze">Set di grandezze che fanno 'gruppo'</param>
        /// <param name="parameters">TM</param>
        public static void InsertTmOrRemoveReadings(string idtlt, List<MeterReading> readings, OutType[] grandezze, DeviceParameters parameters)
        {
            LoggerManager.Debug($"ID {idtlt} - Beginning readings: {readings.Count}");
            foreach (MeterReading item in readings.Where(t => t.PhysicalQuantity == grandezze[0]).OrderBy(t => t.Timestamp).ToArray())  //Il ToArray() svincola dalla Lista che potrà così essere modificata nel ciclo
            {
                if (parameters.MeasureAcquiredWithPeriod(grandezze[0], item.Timestamp))
                {
                    LoggerManager.Debug($"ID {idtlt} - Acquired {grandezze[0]} measure for: {item.Timestamp}");
                }
                else
                {
                    LoggerManager.Debug($"ID {idtlt} - Already known {grandezze[0]} measure for: {item.Timestamp}");
                    //Rimuovo tutte le letture con lo stesso timestamp (o lo stesso mese se grandezza relativa al pf)
                    readings.RemoveAll(t => grandezze.Contains(t.PhysicalQuantity) && (t.Timestamp == item.Timestamp || DeviceParameters.IsBillingMeasure(t.PhysicalQuantity) && t.Timestamp.Month == item.Timestamp.Month));
                }
            }
            LoggerManager.Debug($"ID {idtlt} - Ending readings: {readings.Count}");
        }
    }
}
