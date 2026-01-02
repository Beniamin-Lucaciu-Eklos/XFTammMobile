using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public interface IQuarterHourlyGrouped
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string DUT { get; set; }

        public string DNE1 { get; set; }

        public TrnTimeZone? TMZ { get; set; }

        public string CODMSE { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        public DateTime? DTG { get; set; }

        public DateTime? DTE { get; set; }

        public MdmExternalDataSource? RSRC { get; set; }

        public string TariffValue { get; set; }
        public string DefaultTariff { get; set; }

        public int? EndHourDay { get; set; }

        public MdmTariffDay WEEKT { get; set; }

        public double? QHOURLY0015 { get; set; }

        public double? QHOURLY0030 { get; set; }

        public double? QHOURLY0045 { get; set; }

        public double? QHOURLY0100 { get; set; }

        public double? QHOURLY0115 { get; set; }

        public double? QHOURLY0130 { get; set; }

        public double? QHOURLY0145 { get; set; }

        public double? QHOURLY0200 { get; set; }

        public double? QHOURLY0215 { get; set; }

        public double? QHOURLY0230 { get; set; }

        public double? QHOURLY0245 { get; set; }

        public double? QHOURLY0300 { get; set; }

        public double? QHOURLY0315 { get; set; }

        public double? QHOURLY0330 { get; set; }

        public double? QHOURLY0345 { get; set; }

        public double? QHOURLY0400 { get; set; }
        public double? QHOURLY0415 { get; set; }
        public double? QHOURLY0430 { get; set; }
        public double? QHOURLY0445 { get; set; }
        public double? QHOURLY0500 { get; set; }
        public double? QHOURLY0515 { get; set; }
        public double? QHOURLY0530 { get; set; }
        public double? QHOURLY0545 { get; set; }
        public double? QHOURLY0600 { get; set; }
        public double? QHOURLY0615 { get; set; }
        public double? QHOURLY0630 { get; set; }
        public double? QHOURLY0645 { get; set; }
        public double? QHOURLY0700 { get; set; }
        public double? QHOURLY0715 { get; set; }
        public double? QHOURLY0730 { get; set; }
        public double? QHOURLY0745 { get; set; }
        public double? QHOURLY0800 { get; set; }
        public double? QHOURLY0815 { get; set; }
        public double? QHOURLY0830 { get; set; }
        public double? QHOURLY0845 { get; set; }
        public double? QHOURLY0900 { get; set; }
        public double? QHOURLY0915 { get; set; }
        public double? QHOURLY0930 { get; set; }
        public double? QHOURLY0945 { get; set; }
        public double? QHOURLY1000 { get; set; }
        public double? QHOURLY1015 { get; set; }
        public double? QHOURLY1030 { get; set; }
        public double? QHOURLY1045 { get; set; }
        public double? QHOURLY1100 { get; set; }
        public double? QHOURLY1115 { get; set; }
        public double? QHOURLY1130 { get; set; }
        public double? QHOURLY1145 { get; set; }
        public double? QHOURLY1200 { get; set; }
        public double? QHOURLY1215 { get; set; }
        public double? QHOURLY1230 { get; set; }
        public double? QHOURLY1245 { get; set; }
        public double? QHOURLY1300 { get; set; }
        public double? QHOURLY1315 { get; set; }
        public double? QHOURLY1330 { get; set; }
        public double? QHOURLY1345 { get; set; }
        public double? QHOURLY1400 { get; set; }
        public double? QHOURLY1415 { get; set; }
        public double? QHOURLY1430 { get; set; }
        public double? QHOURLY1445 { get; set; }
        public double? QHOURLY1500 { get; set; }
        public double? QHOURLY1515 { get; set; }
        public double? QHOURLY1530 { get; set; }
        public double? QHOURLY1545 { get; set; }
        public double? QHOURLY1600 { get; set; }
        public double? QHOURLY1615 { get; set; }
        public double? QHOURLY1630 { get; set; }
        public double? QHOURLY1645 { get; set; }
        public double? QHOURLY1700 { get; set; }
        public double? QHOURLY1715 { get; set; }
        public double? QHOURLY1730 { get; set; }
        public double? QHOURLY1745 { get; set; }
        public double? QHOURLY1800 { get; set; }
        public double? QHOURLY1815 { get; set; }
        public double? QHOURLY1830 { get; set; }
        public double? QHOURLY1845 { get; set; }
        public double? QHOURLY1900 { get; set; }
        public double? QHOURLY1915 { get; set; }
        public double? QHOURLY1930 { get; set; }
        public double? QHOURLY1945 { get; set; }
        public double? QHOURLY2000 { get; set; }
        public double? QHOURLY2015 { get; set; }
        public double? QHOURLY2030 { get; set; }
        public double? QHOURLY2045 { get; set; }
        public double? QHOURLY2100 { get; set; }
        public double? QHOURLY2115 { get; set; }
        public double? QHOURLY2130 { get; set; }
        public double? QHOURLY2145 { get; set; }
        public double? QHOURLY2200 { get; set; }
        public double? QHOURLY2215 { get; set; }
        public double? QHOURLY2230 { get; set; }
        public double? QHOURLY2245 { get; set; }
        public double? QHOURLY2300 { get; set; }
        public double? QHOURLY2315 { get; set; }
        public double? QHOURLY2330 { get; set; }
        public double? QHOURLY2345 { get; set; }
        public double? QHOURLY2400 { get; set; }
        public double? QHOURLY2415 { get; set; }
        public double? QHOURLY2430 { get; set; }
        public double? QHOURLY2445 { get; set; }
        public double? QHOURLY2500 { get; set; }

        public MdmLoadProfileValidityRawData? VALIDITY0015 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0030 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0045 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0100 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0115 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0130 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0145 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0200 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0215 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0230 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0245 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0300 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0315 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0330 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0345 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0400 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0415 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0430 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0445 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0500 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0515 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0530 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0545 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0600 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0615 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0630 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0645 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0700 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0715 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0730 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0745 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0800 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0815 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0830 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0845 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0900 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0915 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0930 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY0945 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1000 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1015 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1030 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1045 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1100 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1115 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1130 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1145 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1200 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1215 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1230 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1245 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1300 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1315 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1330 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1345 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1400 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1415 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1430 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1445 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1500 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1515 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1530 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1545 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1600 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1615 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1630 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1645 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1700 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1715 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1730 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1745 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1800 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1815 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1830 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1845 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1900 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1915 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1930 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY1945 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2000 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2015 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2030 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2045 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2100 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2115 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2130 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2145 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2200 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2215 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2230 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2245 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2300 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2315 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2330 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2345 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2400 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2415 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2430 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2445 { get; set; }
        public MdmLoadProfileValidityRawData? VALIDITY2500 { get; set; }
    }
}
