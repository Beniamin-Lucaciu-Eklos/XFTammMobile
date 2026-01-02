using System;
using System.Linq;
using TammMobile.Comm.Shared.Events;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Types.Readings.Events
{
    public class IEC21EventLogbookMetersitCaptureObjects : EventCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            //1)	Leggendo dal registro 9000 (senza passare nessun parametro) ricevo la segunete stringa:  9CD88700 89EA530F 0400 0200 00 1D 01 FF
            //9CD88700 ->    0087D89c 4byte info aggiuntiva, è una specifica dell’evento ( in questo caso i secondi di sincronizzazione )
            //89EA530F  ->   0F53EA89  data espressa come numero di secondi trascorsi dal 1/1/2010
            //0400 -> xx xx 2 byte non hanno un significato concordato ma sono di riempimento
            //0200 -> enumeratore dell’evento ( numero dell’evento )
            //00 -> sempre zero nel registro degli eventi metrologici 
            //1D -> codice evento : 29 sincronizzazione temporale
            //01 -> evento di attivazione ( alcuni eventi quando rientrano loggano 0 )
            //FF -> riempimento

            var logbook = (string)RawValues.FirstOrDefault();

            if (!logbook.IsNullOrEmpty() && (logbook.Length >= 28))
            {
                AdditionalInfo = logbook.Substring(0, 8);

                string seconds = logbook.Substring(8, 8);

                long secondsFrom2010 = seconds.ToInvertedHexString().ParseHexStringAsLong();

                EventCounter = logbook.Substring(20, 4).ParseHexStringAsInt();

                EventCode = logbook.Substring(26, 2).ParseHexStringAsInt();

                LocalDateTime = new DateTime(2010, 1, 1).AddSeconds(secondsFrom2010);

                return true;
            }

            return false;
        }

        public string AdditionalInfo { get; private set; }
    }
}
