using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class ExecutedReadingV1
    {
        public DateTime ReadingDate { get; set; }

        public string TipoLettura { get; set; }

        public double? Fascia1Attiva { get; set; }
        public double? Fascia1Reattiva { get; set; }
        public double? Fascia1ReattivaCapacitiva { get; set; }
        public double? Fascia1Picco { get; set; }

        public double? Fascia2Attiva { get; set; }
        public double? Fascia2Reattiva { get; set; }
        public double? Fascia2ReattivaCapacitiva { get; set; }
        public double? Fascia2Picco { get; set; }

        public double? Fascia3Attiva { get; set; }
        public double? Fascia3Reattiva { get; set; }
        public double? Fascia3ReattivaCapacitiva { get; set; }
        public double? Fascia3Picco { get; set; }

        public double? Fascia4Attiva { get; set; }
        public double? Fascia4Reattiva { get; set; }
        public double? Fascia4ReattivaCapacitiva { get; set; }
        public double? Fascia4Picco { get; set; }

        public double? Fascia5Attiva { get; set; }
        public double? Fascia5Reattiva { get; set; }
        public double? Fascia5ReattivaCapacitiva { get; set; }
        public double? Fascia5Picco { get; set; }

        public double? Fascia6Attiva { get; set; }
        public double? Fascia6Reattiva { get; set; }
        public double? Fascia6ReattivaCapacitiva { get; set; }
        public double? Fascia6Picco { get; set; }
    }
}