using System.Collections.Generic;

namespace BEATWSWriteMeterRegisters
{
    public class WorkOrderEndDeviceConfigurationElectricContentV1
    {
        public string Code { get; set; }

        public string ProfileCode { get; set; }

        public List<EndDeviceConfigurationV1> Configurations { get; set; }
    }
}
