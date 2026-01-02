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
    public class RTConnection
    {
        /// <summary>
        /// Insieme di tutte le connessioni aperte verso il device
        /// </summary>
        public Dictionary<uint, string> Token { get; set; }
        //public SerializableDictionary<uint, string> Token { get; set; }

        /// <summary>
        /// ID del SAC che gestisce la comunicazione
        /// </summary>
        public string ID_SAC_CONN { get; set; }

        /// <summary>
        /// Informazioni sullo stato della connessione
        /// </summary>
        public string Status { get; set; }

    }
}
