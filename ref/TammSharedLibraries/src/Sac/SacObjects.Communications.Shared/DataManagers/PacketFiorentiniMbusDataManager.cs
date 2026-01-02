using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.DataManagers
{
    public class PacketFiorentiniMbusDataManager : MBusDataManager
    {
        private DateTime UtcTimestamp;
        public PacketFiorentiniMbusDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            ManufacturerCustomTableDiz = FiorentiniMbusCustomTableDiz;
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            UtcTimestamp = ((PushMessage)dataPack).UtcTimestamp;
            return base.EstraiDati(dataPack, sr);
        }


        /// <summary>
        /// Extracts storage timestamps for the given strategy result, data read time, and list of Drh objects.
        /// This method overrides the base implementation to provide a custom timestamp extraction logic.
        /// </summary>
        /// <param name="sr">The strategy result object containing relevant data.</param>
        /// <param name="dataRead">The date and time when the data was read.</param>
        /// <param name="lista">A list of Drh objects used in the extraction process.</param>
        /// <returns>
        /// A dictionary where the key is the storage index (in this case, always 0) and the value is the UTC timestamp
        /// extracted from the data pack during the EstraiDati method.
        /// </returns>
        public override Dictionary<int, DateTime> ExtractStorageTimestamps(IStrategyResult sr, DateTime dataRead, List<Drh> lista)
        {
            return new()
            {
                [0] = UtcTimestamp
            };
        }

        private static readonly Dictionary<int, MBusValueCode> FiorentiniMbusCustomTableDiz = new()
        {
            [0x04943A] = new MBusValueCode("Volume", OutType.Tot_Vm, 0.01),
        };

        //Attenzione!! Questo override fa in modo che la misura che ha in timestamp con l'ora piena non venga 
        //utilizzata per fare una curva con un singolo campione ma venga utilizzata come totalizzatore istantaneo.
        //Questa stessa gestione verrà fatta in maniera più organica quando entreranno le modifiche dell'AbstractPacketManager.
        //Allora dovremo rimuovere questo override e sfruttare i nuovi meccanismi.
        protected override void ReadingsAggregation(IStrategyResult sr)
        {
            //Per ogni elemento di MeasuresContainer, se la grandezza è Tot_Vm_h, la cambio in Tot_Vm
            foreach (var measure in MeasuresContainer.Where(m => m.Grandezza == OutType.Tot_Vm_h))
                measure.Grandezza = OutType.Tot_Vm;

            base.ReadingsAggregation(sr);
        }
    }
}
