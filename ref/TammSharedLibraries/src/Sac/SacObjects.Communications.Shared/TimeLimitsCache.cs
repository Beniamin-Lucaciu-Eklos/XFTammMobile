using DBEnum;
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.TimeLimits;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class TimeLimitsCache
    {
        private static Dictionary<(string, ConnectionType), TimeSetConstraint> TimeLimitsCacheDictionary;
        private static bool Loaded;

        static TimeLimitsCache()
        {
            Load();
        }

        private static bool Load()
        {
            try
            {
                //TMBL [SHARING ConfigurationManager]
                TimeLimitsCacheDictionary = UpdateTimeLimits(SacApplication.Current.TimeLimitsOptions);
                Loaded = true;
            }
            catch (Exception ex)
            {
                TimeLimitsCacheDictionary = new Dictionary<(string, ConnectionType), TimeSetConstraint>();
                LoggerManager.Error("[TimeLimitsCache] - Update failed for exception: " + ex.Message, ex);
                Loaded = false;
            }
            return Loaded;
        }

        /// <summary>
        /// Inserisce dentro un dizionario i valori letti da app.config
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        private static Dictionary<(string, ConnectionType), TimeSetConstraint> UpdateTimeLimits(ITimeLimitsOptionsService timeLimitsOptions)
        {
            Dictionary<(string, ConnectionType), TimeSetConstraint> Diz = new Dictionary<(string, ConnectionType), TimeSetConstraint>();
            if (timeLimitsOptions?.Limits.Count > 0)
            {
                foreach (var Limiti in timeLimitsOptions.Limits)
                {
                    try
                    {
                        if (DBEnum<ConnectionType>.TryParseDBDescription(Limiti.Type, out ConnectionType Con, true))
                        {
                            Diz.Add((Limiti.Disco, Con),
                            new TimeSetConstraint
                            {
                                Lower = TimeSpan.FromMinutes(Limiti.LowerLimitOfMinutes),
                                Upper = TimeSpan.FromMinutes(Limiti.UpperLimitOfMinutes)
                            });
                        }
                        else
                        {
                            LoggerManager.Error($"[TimeLimitsCache] - {Limiti.Type} is not a valid ConnectionType");
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"[TimeLimitsCache] - TimeLimits {Limiti.Disco} init exception: {ex.Message}", ex);
                        return Diz;
                    }
                }
                return Diz;
            }
            else
            {
                LoggerManager.Warn("[TimeLimitsCache] - Section <TimeLimits> not present in the configuration file or empty");
                return Diz;
            }
        }

        /// <summary>
        /// Restituisce i corretti limiti per il set del clock in base al disco, al tipo di servizio, al tipo di comunicazione 
        /// e allo stato del modulo R-GMS31
        /// </summary>
        /// <param name="Disco"></param>
        /// <param name="Type"></param>
        /// <param name="Service"></param>
        /// <returns></returns>
        public static TimeSetConstraint GetTimeConstraint(string Disco, ConnectionType Type, ServiceType Service)
        {

            //Se il modulo non è attivo restituisce i dati di default
            if (!ModulesCache.IsAuthorized(Disco, ModulesCache.MODULOTIMELIMITS))
                return DefaultTimeCostraint(Type);

            //Se non è un meter gas restituisce i valori di default
            if (Service != ServiceType.Gas)
                return DefaultTimeCostraint(Type);

            TimeSetConstraint Limits;
            if (!TimeLimitsCacheDictionary.TryGetValue((Disco, Type), out Limits))
                return DefaultTimeCostraint(Type);

            //Controllo se i limiti rispettano alcuni criteri scelti in fase di analisi (mail di Cosimo del 20/02/2024 13:40)
            if (Limits.Upper > TimeSpan.FromMinutes(240) || Limits.Lower >= Limits.Upper || Limits.Lower < TimeSpan.FromMinutes(1))
                return DefaultTimeCostraint(Type);

            return Limits;
        }

        /// <summary>
        /// Valori di default per il set del clock
        /// </summary>
        /// <param name="Type"></param>
        /// <returns></returns>
        public static TimeSetConstraint DefaultTimeCostraint(ConnectionType Type)
        {
            TimeSetConstraint LimitToSkipSetClock = new TimeSetConstraint();
            switch (Type)
            {
                case ConnectionType.RF:
                    LimitToSkipSetClock.Lower = TimeSpan.FromMinutes(1);
                    LimitToSkipSetClock.Upper = TimeSpan.FromMinutes(240);
                    break;
                default:// Per tutti gli altri tipi lasciamo i valori che sono sempre stati usati dal SAC
                    LimitToSkipSetClock.Lower = TimeSpan.FromMinutes(1);
                    LimitToSkipSetClock.Upper = TimeSpan.FromMinutes(120);
                    break;
            }
            return LimitToSkipSetClock;
        }
    }
}
