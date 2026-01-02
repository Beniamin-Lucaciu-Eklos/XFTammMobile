using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications
{
    public class IdentifyData
    {
        public string idtlt;
        public Costruttore? cost;

        public IdentifyData()
        {
            idtlt = string.Empty;
            cost = null;
        }

        public IdentifyData(string idtlt)
        {
            this.idtlt = idtlt;
            cost = null;
        }

        public IdentifyData(string idtlt, Costruttore cost)
        {
            this.idtlt = idtlt;
            this.cost = cost;
        }

        public IdentifyData(StrategyRegistryEnhanced anagrafica)
        {
            this.idtlt = anagrafica.IDTLT;
            this.cost = anagrafica.COST;
        }
    }

}
