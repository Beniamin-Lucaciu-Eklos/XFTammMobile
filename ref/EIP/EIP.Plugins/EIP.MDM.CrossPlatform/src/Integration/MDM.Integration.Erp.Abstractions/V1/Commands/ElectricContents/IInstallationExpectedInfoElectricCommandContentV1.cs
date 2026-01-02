using System;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IInstallationExpectedInfoElectricCommandContentV1
    {        
        string ExpectedMeterCode { get; set; }

        string ExpectedDeviceSerialNumber { get; set; }
    }
}
