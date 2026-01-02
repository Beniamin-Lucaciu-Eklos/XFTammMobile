using SharedDataStore.Configurations;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    [DataContract]
    public class GasMeterConfiguration : DeviceConfiguration, IFrameCounters
    {                        
        public ushort? StatoSigilli { get; set; }

        [DataMember]
        public List<VoluntaryConfiguration> VoluntaryConfigurations { get; set; }

        public GasMeterConfiguration()
        {
            VoluntaryConfigurations = new List<VoluntaryConfiguration>();
        }

        [DataMember]
        public VolumeConversionGroup VolumeConversion { get; set; }
        [DataMember]
        public ConfigParametersGroup ConfigParameters { get; set; }

        [DataMember]
        public int? FCON { get; set; }
        [DataMember]
        public int? FCOF { get; set; }
        [DataMember]
        public int? FCON_FC { get; set; }

        [DataMember]
        public int? DaysWithoutCommsThreshold { get; set; }
        [DataMember]
        public uint? TamperingAttemptsThreshold { get; set; }
        [DataMember]
        public int? PINcode { get; set; }
        [DataMember]
        public string ValveConfigurationPGV { get; set; }
        [DataMember]
        public string IMSetup { get; set; }
        [DataMember]
        public string ValveConfigurationPGVUS { get; set; }
        [DataMember]
        public string AlarmMask { get; set; }
        [DataMember]  // per ora lo mettiamo qui. (Spostare se bisogno)
        public int? EOB { get; set; }
        [DataMember]
        public string ValveConfigurationPGVSAGEMCOM { get; set; }
    }    
}
