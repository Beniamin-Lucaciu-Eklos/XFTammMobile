using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications
{
    public class Codeves
    {
        public Codeves(ICodeve anagrafica)
        {
            this.Anagrafica = anagrafica;
            LastKnownEvents = new uint?[Enum.GetNames(typeof(LogSource)).Length];
        }
        readonly ICodeve Anagrafica;
        readonly uint?[] LastKnownEvents;

        public uint GetLastKnown(LogSource src)
        {
            if (LastKnownEvents[(int)src].HasValue)
                return LastKnownEvents[(int)src].Value;
            uint result = src switch
            {
                LogSource.standard => DecodeCodeve(Anagrafica.CODEVE1),
                LogSource.metrological => DecodeCodeve(Anagrafica.CODEVE2),
                LogSource.metrological_alarm => DecodeCodeve(Anagrafica.CODEVE3),
                LogSource.communication => DecodeCodeve(Anagrafica.CODEVE4),
                LogSource.commparameter => DecodeCodeve(Anagrafica.CODEVE5),
                _ => throw new ArgumentOutOfRangeException("LogSrc can't be " + src.ToString()),
            };
            return result;
        }

        public void SetLastKnown(LogSource src, uint value)
        {
            LastKnownEvents[(int)src] = value;
        }

        //Nuova Gestione CODEVE con lo UnixTime dell'evento
        //NO, meglio non usare lo UnixTime: il vero UnixTime è sempre riferito ad UTC, diventa troppo complesso
        //meglio usare i secondi trascorsi dal 1/1/2001 00:00:00 ... i secondi del millennio :-) (trascurando il fuso)
        //Nel passare dal vecchio metodo all'attuale occorre un periodo di transizione.
        //Nel caso arrivasse qualche valore nel vecchio formato va intercettato
        static uint DecodeCodeve(string codeve)
        {
            if (string.IsNullOrEmpty(codeve))
                return 0;
            if (codeve.Length >= 14)
                return LegacyDecodeCodeve(codeve);
            uint.TryParse(codeve, out uint result);
            return result;
        }
        static uint LegacyDecodeCodeve(string codeve)
        {
            DateTime tmp = SACUtils.UnpackDateTimeSec(codeve) ?? EpochLibrary.Millenniumm.Value;
            return EpochLibrary.Millenniumm.FromDateTime(tmp);
        }

        /// <summary>
        /// Aggiornamento dei CODEVE in anagrafica affinché alle prossime comunicazioni non vengano richiesti eventi già noti
        /// Se non ci fosse questo aggiornamento  in tempo reale i codeve sarebbero aggiornati il giorno successivo al rinfresco del PDRStore
        /// Se il metodo viene chiamato senza specificare la lista degli ingressi digitali e/o il codeve da usare per gli ingressi digitali
        /// adotto dei valori di default tali per cui il codeve degli ingressi digitali non viene aggiornato. Questo per evitare di 
        /// sovrascrivere inutilmente un codeve che potrebbe essere usato dagli eventi 
        /// ATTENZIONE: un riavvio del servizio perde queste informazioni ripartendo dal valore del PDRStore
        /// </summary>
        /// <param name="events">nuovi eventi raccolti durante la strategia</param>
        public void UpdateAnagrafica(IEnumerable<MeterEvent> events, IEnumerable<DinStatusInfo> dins = null)
        {
            UpdateLastLoadedCodEves(events, dins);
            UpdateAnagrafica();
        }
        private void UpdateAnagrafica()
        {
            //Questo metodo viene invocato esclusivamente da dispositivi con strategie di tipo 'ReceivingService' (non 'NetworkManager') e allora non serve invocare il PDrInfoSource
            //Procedo quindi al solo aggiornamento dei CODEVE in memoria
            //Quando i CODEVE saranno campi numerici nella DTM si potrà semplificare ulteriormente
            if (LastKnownEvents[0].HasValue && LastKnownEvents[0] != DecodeCodeve(Anagrafica.CODEVE1))
            {
                Anagrafica.CODEVE1 = LastKnownEvents[0].Value.ToString();
            }
            if (LastKnownEvents[1].HasValue && LastKnownEvents[1] != DecodeCodeve(Anagrafica.CODEVE2))
            {
                Anagrafica.CODEVE2 = LastKnownEvents[1].Value.ToString();
            }
            if (LastKnownEvents[2].HasValue && LastKnownEvents[2] != DecodeCodeve(Anagrafica.CODEVE3))
            {
                Anagrafica.CODEVE3 = LastKnownEvents[2].Value.ToString();
            }
            if (LastKnownEvents[3].HasValue && LastKnownEvents[3] != DecodeCodeve(Anagrafica.CODEVE4))
            {
                Anagrafica.CODEVE4 = LastKnownEvents[3].Value.ToString();
            }
            if (LastKnownEvents[4].HasValue && LastKnownEvents[4] != DecodeCodeve(Anagrafica.CODEVE5))
            {
                Anagrafica.CODEVE5 = LastKnownEvents[4].Value.ToString();
            }
        }

        private void UpdateLastLoadedCodEves(IEnumerable<MeterEvent> events, IEnumerable<DinStatusInfo> dins)
        {
            foreach (var ValidEventsFromSameSource in events.Where(t => !t.ExcludeFromCodeve).GroupBy(v => v.SourceQueue))
            {
                LastKnownEvents[ValidEventsFromSameSource.Key] = ValidEventsFromSameSource.Max(k => k.ProgressivoEvento);
            }

            //Aggiorno il codeve relativo ai DIN
            //Per adesso uso sempre CODEVE5 per i DIN.
            //Vorrei poter usare una costante, ma se la metto in Codeves non posso usarla nel costruttore della 
            //StrategyResultLocal perchè dovrei includere SACObjects.Communications.
            //Non posso nemmeno metterla in DinStatusInfo o in StrategyResultLocal perchè sono classi che poi vengono 
            //serializzate, e temo che questo crei problemi alla serializzazione.  
            //Non vale la pena
            int dinLogSource = 4;
            if (dins?.Any() == true)
            {
                LastKnownEvents[dinLogSource] = dins.Max(dsi => dsi.ProgressivoDin);
            }
        }
    }
}
