using DBEnum;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistentStore
{
    [Serializable]
    public class SacInfo
    {
        /// <summary>
        /// Indirizzo IP del SAC
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// Indica il livello di sicurezza del servizio esposto (http o https)
        /// </summary>
        public string Security { get; set; }

        /// <summary>
        /// Indica la porta sulla quale è esposto il servizio
        /// </summary>
        public string Port { get; set; }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(Port))
                return $"{Security}://{Ip}/SACServiceRealTime/";
            else
                return $"{Security}://{Ip}:{Port}/SACServiceRealTime/";
        }
    }
}
