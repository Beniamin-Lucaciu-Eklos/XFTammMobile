using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IMiniDLAnalysisData
    {
        IDeviceValue<float> TS { get; }

        IDeviceValue<float> PS { get; }

        IDeviceValue<float> THS { get; }

        IDeviceValue<float> TGR { get; }

        IDeviceValue<float> PGR { get; }

        IDeviceValue<float> N2 { get; }

        IDeviceValue<float> CO2 { get; }

        IDeviceValue<float> H2 { get; }

        IDeviceValue<float> CO { get; }

        IDeviceValue<float> RHOS { get; }

        IDeviceValue<float> HV { get; }

        IDeviceValue<float> TD { get; }

        IDeviceValue<float> PD { get; }

        IDeviceValue<float> TH { get; }

        IDeviceValue<float> GRGR { get; }

        IDeviceValue<MiniDLCompressibilityFormula> ZFormula { get; }

        IDeviceValue<float> ZSP { get; }
    }
}
