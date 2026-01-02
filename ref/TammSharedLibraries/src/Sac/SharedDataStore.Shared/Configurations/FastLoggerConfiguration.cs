using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace SharedDataStore
{
    [DataContract]
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class FastLoggerConfiguration : DeviceConfiguration
    {
        public FastLoggerConfiguration()
        {
            fastConfig = new FastConfig();
        }

        [DataMember]
        public FastConfig fastConfig { get; set; }


        /// <summary>
        /// Sulla base della configurazione letta dall'apparato FAST 
        /// restituisce la stringa che deve essere scritta nel campo AUX delle tabella DTM
        /// </summary>
        /// <returns>Restituisce la stringa che deve essere scritta nel campo AUX delle tabella DTM</returns>
        public string GetAuxString()
        {
            return FastConfig.JsonWrite(fastConfig);
        }
    }

    public enum EplogConfig
    {
        //Configurazione non prevista
        Unknown,

        //Configurazione base per EPLOG per Uzbekistan
        //Pressione e Temperatura minimo medio massimo ogni 900 secondi (15 Minuti)
        E_PT_900,

        //Seconda configurazione per EPLOG per Uzbekistan
        //Pressione e Temperatura minimo medio massimo ogni 300 secondi (5 Minuti)
        E_PT_300
    }

    public enum GlogConfig
    {
        //Configurazione non prevista
        Unknown,

        //Configurazione base per MLOG/GLOG per Uzbekistan
        //Pressione in ingresso, Pressione in uscita e Temperatura minimo medio massimo ogni 300 secondi (5 Minuti)
        G_PuPT_300,

        //Seconda configurazione base per MLOG/GLOG per Uzbekistan
        //Pressione in ingresso, Pressione in uscita, Temperatura minimo medio massimo ogni 300 secondi (5 Minuti)
        //Dati del quantometro a 300 secondi
        G_PuPTQ_300
    }


    //In alcuni casi, la serializzazione della FastConfig non funzionava.
    //Funziona se aggiungiamo l'attributo [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    //Ma funziona bene solo se fatta su un MemoryStream.
    [DataContract]
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class FastConfig
    {
        //Gli apparati in Uzbekistan sono stati configurati per emettere il dato in bar
        //Gli apparati italiani sono configurati per emettere il dati in millibar. 
        //Secondo Fast l'emissione del dato in bar è anomalo, almeno in Italia, ma visto che per noi
        //gli apparati in Uzbekistan hanno particolare importanza uso come default la configurazione uzbeka.
        //In questo modo in per l'Uzbekistan tutto dovrebbe continuare a funzionare correttamente senza bisogno
        //di fare alcun intervento mentre per l'Italia sarà necessario modificare nel db il campo Aux degli
        //apparati installati e copiarci il Json con le unità di misura "mbar";
        //05/01/2024 In realtà anche così era scomodo. Ogni volta che si censiva un apparato in Italia si doveva
        //poi andare a modificare il DB a mano per impostare le unità di misura a millibar. Pertanto, metto
        //il valore millibar nel costruttore e poi correggo al runtime il valore sulla base di un flag messo in 
        //configurazione o, forse ancora meglio, sulla base della TMZ. 
        public FastConfig()
        {
            eplogConfig = EplogConfig.Unknown;
            glogConfig = GlogConfig.Unknown;
            PuMeterUnit = "mbar";
            PdMeterUnit = "mbar";
            TMeterUnit = "c";
            QMeterUnit = "smc";
        }

        [DataMember]
        public EplogConfig eplogConfig { get; set; }

        [DataMember]
        public GlogConfig glogConfig { get; set; }

        [DataMember]
        public string PuMeterUnit { get; set; }

        [DataMember]
        public string PdMeterUnit { get; set; }

        [DataMember]
        public string TMeterUnit { get; set; }

        [DataMember]
        public string QMeterUnit { get; set; }

        public double getPuKmolt()
        {
            string lowerUnit = PuMeterUnit.ToLower();
            return getPKmolt(lowerUnit);
        }

        public double getPdKmolt()
        {
            string lowerUnit = PdMeterUnit.ToLower();
            return getPKmolt(lowerUnit);
        }

        private double getPKmolt(string lowerUnit)
        {
            if ((lowerUnit.ToLower() == "mbar") || (lowerUnit.ToLower() == "millibar"))
                return 0.001;
            return 1;
        }

        public double getDeltaT()
        {
            if (TMeterUnit == "c")
                return 273.15;
            return 0;
        }

        public double getQKmolt()
        {
            return 1;
        }

        public static FastConfig JsonRead(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString))
                return null;

            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(FastConfig));
            byte[] jsonBytes = Encoding.ASCII.GetBytes(jsonString);
            MemoryStream ms = new MemoryStream(jsonBytes);
            // Deserialize the data and read it from the instance.
            FastConfig fastConfig = null;
            try
            {
                fastConfig = (FastConfig)ser.ReadObject(ms);
            }
            catch (Exception ex)
            {
                _ = ex;
                //LoggerManager.Error("Error in deserializing fast configuration", ex);
                fastConfig = null;
            }
            ms.Close();
            return fastConfig;
        }

        public static string JsonWrite(FastConfig fastConfig)
        {
            MemoryStream ms = new MemoryStream();
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(FastConfig));
            ser.WriteObject(ms, fastConfig);
            ms.Close();
            return Encoding.ASCII.GetString(ms.ToArray());
        }

        public override string ToString()
        {
            return $"eplogConfig: {eplogConfig}, glogConfig: {glogConfig}, PuMeterUnit: {PuMeterUnit}, PdMeterUnit: {PdMeterUnit}, TMeterUnit: {TMeterUnit}, QMeterUnit: {QMeterUnit}";
        }
    }
}
