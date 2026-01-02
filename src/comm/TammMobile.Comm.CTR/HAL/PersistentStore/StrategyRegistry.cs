using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using TammMobile.Comm.Ctr.Types;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore
{
    [Serializable]
    public class StrategyRegistry
    {
        private XmlSerializableDictionary<int, ProfileEntry> profiles;

        public string CODUTE { get; set; }          // identificativo univoco del PDR/Misuratore
        public string NFON { get; set; }          // numero telefono FONIA del misuratore
        public string NDAT { get; set; }          // numero telefono DATI del misuratore
        public Costruttore COST { get; set; }
        public int CAPACITY { get; set; }
        public DateTime DTI { get; set; }
        public string CODEVE1 { get; set; }                /* Coda 1, può essere un ID o una Data nel caso DLMS */

        public string CODEVE2 { get; set; }                /* Coda 2, può essere un ID o una Data nel caso DLMS */

        public string CODEVE3 { get; set; }                /* Coda 3, può essere un ID o una Data nel caso DLMS */

        public string CODEVE4 { get; set; }                /* Coda 4, può essere un ID o una Data nel caso DLMS */

        public string CODEVE5 { get; set; }                /* Coda 5, può essere un ID o una Data nel caso DLMS */

        public string FST { get; set; }

        public string RIFSAC { get; set; }

        public int CODSLA { get; set; }

        public int CODSLABK { get; set; }

        public Classe CLA { get; set; }

        public string DISCO { get; set; }

        public StrategyWindow WINDOW { get; set; }

        public OutboundPolicyMode OUTPOLICY { get; set; }

        public byte TMZ { get; set; } // offset da Greenwich, ignorando l'ora legale

        public DSTValue DST { get; set; }    //DST

        public string VF { get; set; } // Versione del firmware

        public string CAP { get; set; } // Classe apparato (A, B, AA1, AB1, etc.)

        public string DLWFST { get; set; } // Stato avanzamento (di un eventuale) download

        public DateTime DTUPD { get; set; } // Data Ultima Lettura Configurazione

        public int PUPD { get; set; } // Frequenza (in giorni) di aggiornamento della configurazione

        public DateTime DTUPP { get; set; } // Data Ultima Lettura Configurazione

        public int PUPP { get; set; } // Frequenza (in giorni) di aggiornamento della configurazione

        public string IDTLT { get; set; } // ID Telelettura

        public int PER { get; set; } // PERiodo per le chiamate periodiche (in secondi)

        public string IIP { get; set; } //IP Statico
        //Aggiunta del 22/10/13 per consentire l'accesso al cmapo ADDR ai FIO

        public string ADDR { get; set; } //Configurazione indirizzi locali

        public InboundCommunicationMode MCI { get; set; } // Modo comunicazione Inbound


        public XmlSerializableDictionary<int, ProfileEntry> Profiles { get { return profiles; } set { profiles = value; } }

        public StrategyRegistry()
        {
            CODUTE = string.Empty;
        }

        public StrategyRegistry DeepCopy()
        {
            MemoryStream mem = new MemoryStream();
            DataContractSerializer ser = new DataContractSerializer(typeof(StrategyRegistry));
            ser.WriteObject(mem, this);
            mem.Flush();
            mem.Position = 0;
            XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(mem, new XmlDictionaryReaderQuotas());
            StrategyRegistry res = (StrategyRegistry)ser.ReadObject(reader, true);
            mem.Close();
            mem.Dispose();

            return res;
        }
    }
}
