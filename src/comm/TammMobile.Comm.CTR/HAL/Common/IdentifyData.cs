using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public class IdentifyData
    {
        public string meterId;
        public string idtlt;
        public Costruttore? cost;

        public IdentifyData()
        {
            meterId = string.Empty;
            idtlt = string.Empty;
            cost = null;
        }

        public IdentifyData(string pdr)
        {
            meterId = pdr;
            idtlt = string.Empty;
            cost = null;
        }

        public IdentifyData(string meterId, string idtlt, Costruttore cost)
        {
            this.meterId = meterId;
            this.idtlt = idtlt;
            this.cost = cost;
        }

        public IdentifyData(StrategyRegistry anagrafica)
        {
            this.meterId = anagrafica.CODUTE;
            this.idtlt = anagrafica.IDTLT;
            this.cost = anagrafica.COST;
        }
    }
}
