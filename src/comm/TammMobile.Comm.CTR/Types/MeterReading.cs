using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Types
{
    public class MeterReading
    {
        //Simone: quando la lettura è una misura che fa riferimento ad un'ora il corrispondente orario va memorizzato nel campo Timestamp.
        //I campi Mese, Giorno, MeseEd, GiornoEnd e SecondiTotali servono per contenere valori aggiuntivi ottenuti da specifiche richieste CTR
        public byte Channel { get; set; }
        public OutType Grandezza { get; set; }
        public double? Valore { get; set; }
        public TMDeviceReadingValidity Check { get; set; }
        public byte Fascia { get; set; }
        public DateTime Timestamp { get; set; }   //Attenzione: deve essere riferito alla TimeZoneInfo in cui si trova il meter (comprensivo dell'eventuale ora legale)
        public double? ValMin { get; set; }
        public double? ValMax { get; set; }
        public double? ValVar { get; set; }
        public double? ValNal { get; set; }
        public double? ValNah { get; set; }
        public double? ValTfl { get; set; }
        public double? ValTfh { get; set; }
    }
}
