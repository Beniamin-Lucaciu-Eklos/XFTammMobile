using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class StrategyRegistryEnhanced
    {
        [DataMember]
        public DeviceRegistry Registry { get; set; }

        [DataMember]
        public DeviceParameters Parameters { get; set; }

        public ProfileEntry Profile { get; set; } //Chiavi decifrate (non si possono cambiare quelle in Anagrafica perchè è solo un riferimento a quella in cache)

        public StrategyRegistryEnhanced(DeviceRegistry sr, Parameters DTM)
        {
            Registry = sr;
            Parameters = new DeviceParameters(DTM);
            Profile = new ProfileEntry();            //TODO: non sarebbe opportuno avere le chiavi decifrate nel profilo sin da ora?
        }

        public StrategyRegistryEnhanced()
        {
            Registry = new DeviceRegistry();
            Parameters = new DeviceParameters();
        }
        public StrategyRegistryEnhanced(string idtlt) : this()
        {
            Registry.IDTLT = idtlt;
        }

        //Usata solo dalla GetRegistryFromSACService per la AnagraficaLookup (Local e/o Global)
        public StrategyRegistryEnhanced(StrategyRegistry sr)
        {
            Registry = new DeviceRegistry();
            Parameters = new DeviceParameters();
            Registry.IDTLT = sr.IDTLT;
            Registry.COST = sr.COST;
            Registry.Profile = sr.Profiles;
        }


        #region utility

        public string KEY_INSTALLER
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.KEY_INSTALLER;
            }
        }

        public string KEY_NETWORK
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.KEY_NETWORK;
            }
        }

        public string KEY_MANAGEMENT
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.KEY_MANAGEMENT;
            }
        }

        public string KEY_GARANTE
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.KEY_GARANTE;
            }
        }

        public string KEY_BROADCAST
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.KEY_BROADCAST;
            }
        }

        public string PSW0
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.PSW0;
            }
        }

        public string PSW1
        {
            get
            {
                if (Profile == null)
                    return string.Empty;
                return Profile.PSW1;
            }
        }




        public string IDTLT { get { return Registry.IDTLT; } }
        public string KPDR { get { return Registry.KPDR; } }
        public DateTime DTI { get { return Registry.DTI; } }
        public int PUPP { get { return Registry.PUPP; } }
        public int PUPD { get { return Registry.PUPD; } }
        public DSTValue DST { get { return Registry.DST; } }
        public string USERCODE { get { return Registry.USERCODE; } }
        public Costruttore COST { get { return Registry.COST; } }
        public InboundCommunicationMode MCI { get { return Registry.MCI; } }
        public int OFGC { get { return Registry.OFGC; } }
        public int CODSLA { get { return Registry.CODSLA; } }
        public byte TMZ { get { return Registry.TMZ; } }
        public Classe CLA { get { return Registry.CLA; } }
        public string DISCO { get { return Registry.DISCO; } }
        public int CODSLABK { get { return Registry.CODSLABK; } }
        public string NFON { get { return Registry.NFON; } }
        public int CAPACITY { get { return Registry.CAPACITY; } }
        public OutboundPolicyMode OUTPOLICY { get { return Registry.OUTPOLICY; } }
        public string IIP { get { return Registry.IIP; } }


        public string CODEVE1 { get { return Parameters.parameters.CODEVE1; } set { Parameters.parameters.CODEVE1 = value; } }
        public string CODEVE2 { get { return Parameters.parameters.CODEVE2; } set { Parameters.parameters.CODEVE2 = value; } }
        public string CODEVE3 { get { return Parameters.parameters.CODEVE3; } set { Parameters.parameters.CODEVE3 = value; } }
        public string CODEVE4 { get { return Parameters.parameters.CODEVE4; } set { Parameters.parameters.CODEVE4 = value; } }
        public string CODEVE5 { get { return Parameters.parameters.CODEVE5; } set { Parameters.parameters.CODEVE5 = value; } }

        public DateTime DTUPP { get { return Parameters.parameters.DTUPP; } set { Parameters.parameters.DTUPP = value; } }
        public DateTime DTUPD { get { return Parameters.parameters.DTUPD; } set { Parameters.parameters.DTUPD = value; } }
        /// <summary>
        /// Versione firmware: --/-- relativamente Metrologica/NonMetrologica
        /// </summary>
        public string VF { get { return Parameters.parameters.VF; } set { Parameters.parameters.VF = value; } }
        public string DLWFST { get { return Parameters.parameters.DLWFST; } set { Parameters.parameters.DLWFST = value; } }
        public string ADDR { get { return Parameters.parameters.AUX; } set { Parameters.parameters.AUX = value; } }


        #endregion


    }
}
