using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.Types
{
    public class CTRConf : MeterConfiguration
    {
        public ushort? StatoSigilli { get; set; }
        public List<VoluntaryConfiguration> VoluntaryConfigurations { get; set; }

        public CTRConf()
        {
            VoluntaryConfigurations = new List<VoluntaryConfiguration>();
        }
    }
}
