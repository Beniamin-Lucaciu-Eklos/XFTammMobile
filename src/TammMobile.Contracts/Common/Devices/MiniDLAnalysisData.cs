using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class MiniDLAnalysisData : IMiniDLAnalysisData
    {
        public MiniDLAnalysisData()
        {
            TS = new DeviceValue<float>("TS");
            PS = new DeviceValue<float>("PS");
            THS = new DeviceValue<float>("THS");
            TGR = new DeviceValue<float>("TGR");
            PGR = new DeviceValue<float>("PGR");
            N2 = new DeviceValue<float>("N2");
            CO2 = new DeviceValue<float>("CO2");
            H2 = new DeviceValue<float>("H2");
            CO = new DeviceValue<float>("CO");
            RHOS = new DeviceValue<float>("RHOS");
            HV = new DeviceValue<float>("HV");
            TD = new DeviceValue<float>("TD");
            PD = new DeviceValue<float>("PD");
            TH = new DeviceValue<float>("TH");
            GRGR = new DeviceValue<float>("GRGR");
            ZFormula = new DeviceValue<MiniDLCompressibilityFormula>("ZFormula");
            ZSP = new DeviceValue<float>("ZSP");
        }

        public IDeviceValue<float> TS { get; protected set; }

        public IDeviceValue<float> PS { get; protected set; }

        public IDeviceValue<float> THS { get; protected set; }

        public IDeviceValue<float> TGR { get; protected set; }

        public IDeviceValue<float> PGR { get; protected set; }

        public IDeviceValue<float> N2 { get; protected set; }

        public IDeviceValue<float> CO2 { get; protected set; }

        public IDeviceValue<float> H2 { get; protected set; }

        public IDeviceValue<float> CO { get; protected set; }

        public IDeviceValue<float> RHOS { get; protected set; }

        public IDeviceValue<float> HV { get; protected set; }

        public IDeviceValue<float> TD { get; protected set; }

        public IDeviceValue<float> PD { get; protected set; }

        public IDeviceValue<float> TH { get; protected set; }

        public IDeviceValue<float> GRGR { get; protected set; }

        public IDeviceValue<MiniDLCompressibilityFormula> ZFormula { get; protected set; }

        public IDeviceValue<float> ZSP { get; protected set; }

        public void AssignFrom(IMiniDLAnalysisData other)
        {
            if (other != null)
            {
                TS.AssignFrom(other.TS);
                PS.AssignFrom(other.PS);
                THS.AssignFrom(other.THS);
                TGR.AssignFrom(other.TGR);
                PGR.AssignFrom(other.PGR);
                N2.AssignFrom(other.N2);
                CO2.AssignFrom(other.CO2);
                H2.AssignFrom(other.H2);
                CO.AssignFrom(other.CO);
                RHOS.AssignFrom(other.RHOS);
                HV.AssignFrom(other.HV);
                TD.AssignFrom(other.TD);
                PD.AssignFrom(other.PD);
                TH.AssignFrom(other.TH);
                GRGR.AssignFrom(other.GRGR);
                ZFormula.AssignFrom(other.ZFormula);
                ZSP.AssignFrom(other.ZSP);
            }
        }
    }
}
