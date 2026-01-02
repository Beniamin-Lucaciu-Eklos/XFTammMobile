using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    [ExcludeFromCodeCoverage]
    public class M_ILPQKEY : TrnModelKey
    {
        public const string Code = "M_ILPQKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTQ { get; set; }

        /// <summary>
        /// Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType TYPQ { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KSE), KeyToString(DTQ,  StringDateMode.yyyyMMddHHmm), KeyEnumToString(TYPQ)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSE = ToStringKey(keys[1]);
            DTQ = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmm);
            TYPQ = ToEnumKey<MdmQuarterHourLoadProfileMeasureType>(keys[3]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSE) && IsKeyValid(DTQ) && IsKeyValid(TYPQ);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQ : M_ILPQKEY, ITrnModel
    {
        /// <summary>
        /// Number of samples with check fields (CYYXX) in Ok, OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int NCO { get; set; }

        /// <summary>
        /// Number of samples with check fields (CYYXX) in OutOfRange, Invalid
        /// </summary>
        public int NCK { get; set; }

        /// <summary>
        /// Number of samples with NULL or check fields (CYYXX) equal to Null
        /// </summary>
        public int NCE { get; set; }

        /// <summary>
        /// Number of samples with check fields(CYYXX) in OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int NCG { get; set; }

        /// <summary>
        /// Aggregated volume (only NOT NULL samples)
        /// </summary>
        public double? AVOL { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Importing date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }

        /// <summary>
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        #region load Profile
        /// <summary>
        /// H0015
        /// </summary>
        public double? H0015 { get; set; }

        /// <summary>
        /// H0030
        /// </summary>
        public double? H0030 { get; set; }

        /// <summary>
        /// H0045
        /// </summary>
        public double? H0045 { get; set; }

        /// <summary>
        /// H0100
        /// </summary>
        public double? H0100 { get; set; }

        /// <summary>
        /// H0115
        /// </summary>
        public double? H0115 { get; set; }

        /// <summary>
        /// H0130
        /// </summary>
        public double? H0130 { get; set; }

        /// <summary>
        /// H0145
        /// </summary>
        public double? H0145 { get; set; }

        /// <summary>
        /// H0200
        /// </summary>
        public double? H0200 { get; set; }

        /// <summary>
        /// H0215
        /// </summary>
        public double? H0215 { get; set; }

        /// <summary>
        /// H0230
        /// </summary>
        public double? H0230 { get; set; }

        /// <summary>
        /// H0245
        /// </summary>
        public double? H0245 { get; set; }

        /// <summary>
        /// H0300
        /// </summary>
        public double? H0300 { get; set; }

        /// <summary>
        /// H0315
        /// </summary>
        public double? H0315 { get; set; }

        /// <summary>
        /// H0330
        /// </summary>
        public double? H0330 { get; set; }

        /// <summary>
        /// H0345
        /// </summary>
        public double? H0345 { get; set; }

        /// <summary>
        /// H0400
        /// </summary>
        public double? H0400 { get; set; }

        /// <summary>
        /// H0415
        /// </summary>
        public double? H0415 { get; set; }

        /// <summary>
        /// H0430
        /// </summary>
        public double? H0430 { get; set; }

        /// <summary>
        /// H0445
        /// </summary>
        public double? H0445 { get; set; }

        /// <summary>
        /// H0500
        /// </summary>
        public double? H0500 { get; set; }

        /// <summary>
        /// H0515
        /// </summary>
        public double? H0515 { get; set; }

        /// <summary>
        /// H0530
        /// </summary>
        public double? H0530 { get; set; }

        /// <summary>
        /// H0545
        /// </summary>
        public double? H0545 { get; set; }

        /// <summary>
        /// H0600
        /// </summary>
        public double? H0600 { get; set; }

        /// <summary>
        /// H0615
        /// </summary>
        public double? H0615 { get; set; }

        /// <summary>
        /// H0630
        /// </summary>
        public double? H0630 { get; set; }

        /// <summary>
        /// H0645
        /// </summary>
        public double? H0645 { get; set; }

        /// <summary>
        /// H0700
        /// </summary>
        public double? H0700 { get; set; }

        /// <summary>
        /// H0715
        /// </summary>
        public double? H0715 { get; set; }

        /// <summary>
        /// H0730
        /// </summary>
        public double? H0730 { get; set; }

        /// <summary>
        /// H0745
        /// </summary>
        public double? H0745 { get; set; }

        /// <summary>
        /// H0800
        /// </summary>
        public double? H0800 { get; set; }

        /// <summary>
        /// H0815
        /// </summary>
        public double? H0815 { get; set; }

        /// <summary>
        /// H0830
        /// </summary>
        public double? H0830 { get; set; }

        /// <summary>
        /// H0845
        /// </summary>
        public double? H0845 { get; set; }

        /// <summary>
        /// H0900
        /// </summary>
        public double? H0900 { get; set; }

        /// <summary>
        /// H0915
        /// </summary>
        public double? H0915 { get; set; }

        /// <summary>
        /// H0930
        /// </summary>
        public double? H0930 { get; set; }

        /// <summary>
        /// H0945
        /// </summary>
        public double? H0945 { get; set; }

        /// <summary>
        /// H1000
        /// </summary>
        public double? H1000 { get; set; }

        /// <summary>
        /// H1015
        /// </summary>
        public double? H1015 { get; set; }

        /// <summary>
        /// H1030
        /// </summary>
        public double? H1030 { get; set; }

        /// <summary>
        /// H1045
        /// </summary>
        public double? H1045 { get; set; }

        /// <summary>
        /// H1100
        /// </summary>
        public double? H1100 { get; set; }

        /// <summary>
        /// H1115
        /// </summary>
        public double? H1115 { get; set; }

        /// <summary>
        /// H1130
        /// </summary>
        public double? H1130 { get; set; }

        /// <summary>
        /// H1145
        /// </summary>
        public double? H1145 { get; set; }

        /// <summary>
        /// H1200
        /// </summary>
        public double? H1200 { get; set; }

        /// <summary>
        /// H1215
        /// </summary>
        public double? H1215 { get; set; }

        /// <summary>
        /// H1230
        /// </summary>
        public double? H1230 { get; set; }

        /// <summary>
        /// H1245
        /// </summary>
        public double? H1245 { get; set; }

        /// <summary>
        /// H1300
        /// </summary>
        public double? H1300 { get; set; }

        /// <summary>
        /// H1315
        /// </summary>
        public double? H1315 { get; set; }

        /// <summary>
        /// H1330
        /// </summary>
        public double? H1330 { get; set; }

        /// <summary>
        /// H1345
        /// </summary>
        public double? H1345 { get; set; }

        /// <summary>
        /// H1400
        /// </summary>
        public double? H1400 { get; set; }

        /// <summary>
        /// H1415
        /// </summary>
        public double? H1415 { get; set; }

        /// <summary>
        /// H1430
        /// </summary>
        public double? H1430 { get; set; }

        /// <summary>
        /// H1445
        /// </summary>
        public double? H1445 { get; set; }

        /// <summary>
        /// H1500
        /// </summary>
        public double? H1500 { get; set; }

        /// <summary>
        /// H1515
        /// </summary>
        public double? H1515 { get; set; }

        /// <summary>
        /// H1530
        /// </summary>
        public double? H1530 { get; set; }

        /// <summary>
        /// H1545
        /// </summary>
        public double? H1545 { get; set; }

        /// <summary>
        /// H1600
        /// </summary>
        public double? H1600 { get; set; }

        /// <summary>
        /// H1615
        /// </summary>
        public double? H1615 { get; set; }

        /// <summary>
        /// H1630
        /// </summary>
        public double? H1630 { get; set; }

        /// <summary>
        /// H1645
        /// </summary>
        public double? H1645 { get; set; }

        /// <summary>
        /// H1700
        /// </summary>
        public double? H1700 { get; set; }

        /// <summary>
        /// H1715
        /// </summary>
        public double? H1715 { get; set; }

        /// <summary>
        /// H1730
        /// </summary>
        public double? H1730 { get; set; }

        /// <summary>
        /// H1745
        /// </summary>
        public double? H1745 { get; set; }

        /// <summary>
        /// H1800
        /// </summary>
        public double? H1800 { get; set; }

        /// <summary>
        /// H1815
        /// </summary>
        public double? H1815 { get; set; }

        /// <summary>
        /// H1830
        /// </summary>
        public double? H1830 { get; set; }

        /// <summary>
        /// H1845
        /// </summary>
        public double? H1845 { get; set; }

        /// <summary>
        /// H1900
        /// </summary>
        public double? H1900 { get; set; }

        /// <summary>
        /// H1915
        /// </summary>
        public double? H1915 { get; set; }

        /// <summary>
        /// H1930
        /// </summary>
        public double? H1930 { get; set; }

        /// <summary>
        /// H1945
        /// </summary>
        public double? H1945 { get; set; }

        /// <summary>
        /// H2000
        /// </summary>
        public double? H2000 { get; set; }

        /// <summary>
        /// H2015
        /// </summary>
        public double? H2015 { get; set; }

        /// <summary>
        /// H2030
        /// </summary>
        public double? H2030 { get; set; }

        /// <summary>
        /// H2045
        /// </summary>
        public double? H2045 { get; set; }

        /// <summary>
        /// H2100
        /// </summary>
        public double? H2100 { get; set; }

        /// <summary>
        /// H2115
        /// </summary>
        public double? H2115 { get; set; }

        /// <summary>
        /// H2130
        /// </summary>
        public double? H2130 { get; set; }

        /// <summary>
        /// H2145
        /// </summary>
        public double? H2145 { get; set; }

        /// <summary>
        /// H2200
        /// </summary>
        public double? H2200 { get; set; }

        /// <summary>
        /// H2215
        /// </summary>
        public double? H2215 { get; set; }

        /// <summary>
        /// H2230
        /// </summary>
        public double? H2230 { get; set; }

        /// <summary>
        /// H2245
        /// </summary>
        public double? H2245 { get; set; }

        /// <summary>
        /// H2300
        /// </summary>
        public double? H2300 { get; set; }

        /// <summary>
        /// H2315
        /// </summary>
        public double? H2315 { get; set; }

        /// <summary>
        /// H2330
        /// </summary>
        public double? H2330 { get; set; }

        /// <summary>
        /// H2345
        /// </summary>
        public double? H2345 { get; set; }

        /// <summary>
        /// H2400
        /// </summary>
        public double? H2400 { get; set; }

        /// <summary>
        /// H2415
        /// </summary>
        public double? H2415 { get; set; }

        /// <summary>
        /// H2430
        /// </summary>
        public double? H2430 { get; set; }

        /// <summary>
        /// H2445
        /// </summary>
        public double? H2445 { get; set; }

        /// <summary>
        /// H2500
        /// </summary>
        public double? H2500 { get; set; }

        /// <summary>
        /// C0015
        /// </summary>
        public MdmLoadProfileValidityRawData? C0015 { get; set; }

        /// <summary>
        /// C0030
        /// </summary>
        public MdmLoadProfileValidityRawData? C0030 { get; set; }

        /// <summary>
        /// C0045
        /// </summary>
        public MdmLoadProfileValidityRawData? C0045 { get; set; }

        /// <summary>
        /// C0100
        /// </summary>
        public MdmLoadProfileValidityRawData? C0100 { get; set; }

        /// <summary>
        /// C0115
        /// </summary>
        public MdmLoadProfileValidityRawData? C0115 { get; set; }

        /// <summary>
        /// C0130
        /// </summary>
        public MdmLoadProfileValidityRawData? C0130 { get; set; }

        /// <summary>
        /// C0145
        /// </summary>
        public MdmLoadProfileValidityRawData? C0145 { get; set; }

        /// <summary>
        /// C0200
        /// </summary>
        public MdmLoadProfileValidityRawData? C0200 { get; set; }

        /// <summary>
        /// C0215
        /// </summary>
        public MdmLoadProfileValidityRawData? C0215 { get; set; }

        /// <summary>
        /// C0230
        /// </summary>
        public MdmLoadProfileValidityRawData? C0230 { get; set; }

        /// <summary>
        /// C0245
        /// </summary>
        public MdmLoadProfileValidityRawData? C0245 { get; set; }

        /// <summary>
        /// C0300
        /// </summary>
        public MdmLoadProfileValidityRawData? C0300 { get; set; }

        /// <summary>
        /// C0315
        /// </summary>
        public MdmLoadProfileValidityRawData? C0315 { get; set; }

        /// <summary>
        /// C0330
        /// </summary>
        public MdmLoadProfileValidityRawData? C0330 { get; set; }

        /// <summary>
        /// C0345
        /// </summary>
        public MdmLoadProfileValidityRawData? C0345 { get; set; }

        /// <summary>
        /// C0400
        /// </summary>
        public MdmLoadProfileValidityRawData? C0400 { get; set; }

        /// <summary>
        /// C0415
        /// </summary>
        public MdmLoadProfileValidityRawData? C0415 { get; set; }

        /// <summary>
        /// C0430
        /// </summary>
        public MdmLoadProfileValidityRawData? C0430 { get; set; }

        /// <summary>
        /// C0445
        /// </summary>
        public MdmLoadProfileValidityRawData? C0445 { get; set; }

        /// <summary>
        /// C0500
        /// </summary>
        public MdmLoadProfileValidityRawData? C0500 { get; set; }

        /// <summary>
        /// C0515
        /// </summary>
        public MdmLoadProfileValidityRawData? C0515 { get; set; }

        /// <summary>
        /// C0530
        /// </summary>
        public MdmLoadProfileValidityRawData? C0530 { get; set; }

        /// <summary>
        /// C0545
        /// </summary>
        public MdmLoadProfileValidityRawData? C0545 { get; set; }

        /// <summary>
        /// C0600
        /// </summary>
        public MdmLoadProfileValidityRawData? C0600 { get; set; }

        /// <summary>
        /// C0615
        /// </summary>
        public MdmLoadProfileValidityRawData? C0615 { get; set; }

        /// <summary>
        /// C0630
        /// </summary>
        public MdmLoadProfileValidityRawData? C0630 { get; set; }

        /// <summary>
        /// C0645
        /// </summary>
        public MdmLoadProfileValidityRawData? C0645 { get; set; }

        /// <summary>
        /// C0700
        /// </summary>
        public MdmLoadProfileValidityRawData? C0700 { get; set; }

        /// <summary>
        /// C0715
        /// </summary>
        public MdmLoadProfileValidityRawData? C0715 { get; set; }

        /// <summary>
        /// C0730
        /// </summary>
        public MdmLoadProfileValidityRawData? C0730 { get; set; }

        /// <summary>
        /// C0745
        /// </summary>
        public MdmLoadProfileValidityRawData? C0745 { get; set; }

        /// <summary>
        /// C0800
        /// </summary>
        public MdmLoadProfileValidityRawData? C0800 { get; set; }

        /// <summary>
        /// C0815
        /// </summary>
        public MdmLoadProfileValidityRawData? C0815 { get; set; }

        /// <summary>
        /// C0830
        /// </summary>
        public MdmLoadProfileValidityRawData? C0830 { get; set; }

        /// <summary>
        /// C0845
        /// </summary>
        public MdmLoadProfileValidityRawData? C0845 { get; set; }

        /// <summary>
        /// C0900
        /// </summary>
        public MdmLoadProfileValidityRawData? C0900 { get; set; }

        /// <summary>
        /// C0915
        /// </summary>
        public MdmLoadProfileValidityRawData? C0915 { get; set; }

        /// <summary>
        /// C0930
        /// </summary>
        public MdmLoadProfileValidityRawData? C0930 { get; set; }

        /// <summary>
        /// C0945
        /// </summary>
        public MdmLoadProfileValidityRawData? C0945 { get; set; }

        /// <summary>
        /// C1000
        /// </summary>
        public MdmLoadProfileValidityRawData? C1000 { get; set; }

        /// <summary>
        /// C1015
        /// </summary>
        public MdmLoadProfileValidityRawData? C1015 { get; set; }

        /// <summary>
        /// C1030
        /// </summary>
        public MdmLoadProfileValidityRawData? C1030 { get; set; }

        /// <summary>
        /// C1045
        /// </summary>
        public MdmLoadProfileValidityRawData? C1045 { get; set; }

        /// <summary>
        /// C1100
        /// </summary>
        public MdmLoadProfileValidityRawData? C1100 { get; set; }

        /// <summary>
        /// C1115
        /// </summary>
        public MdmLoadProfileValidityRawData? C1115 { get; set; }

        /// <summary>
        /// C1130
        /// </summary>
        public MdmLoadProfileValidityRawData? C1130 { get; set; }

        /// <summary>
        /// C1145
        /// </summary>
        public MdmLoadProfileValidityRawData? C1145 { get; set; }

        /// <summary>
        /// C1200
        /// </summary>
        public MdmLoadProfileValidityRawData? C1200 { get; set; }

        /// <summary>
        /// C1215
        /// </summary>
        public MdmLoadProfileValidityRawData? C1215 { get; set; }

        /// <summary>
        /// C1230
        /// </summary>
        public MdmLoadProfileValidityRawData? C1230 { get; set; }

        /// <summary>
        /// C1245
        /// </summary>
        public MdmLoadProfileValidityRawData? C1245 { get; set; }

        /// <summary>
        /// C1300
        /// </summary>
        public MdmLoadProfileValidityRawData? C1300 { get; set; }

        /// <summary>
        /// C1315
        /// </summary>
        public MdmLoadProfileValidityRawData? C1315 { get; set; }

        /// <summary>
        /// C1330
        /// </summary>
        public MdmLoadProfileValidityRawData? C1330 { get; set; }

        /// <summary>
        /// C1345
        /// </summary>
        public MdmLoadProfileValidityRawData? C1345 { get; set; }

        /// <summary>
        /// C1400
        /// </summary>
        public MdmLoadProfileValidityRawData? C1400 { get; set; }

        /// <summary>
        /// C1415
        /// </summary>
        public MdmLoadProfileValidityRawData? C1415 { get; set; }

        /// <summary>
        /// C1430
        /// </summary>
        public MdmLoadProfileValidityRawData? C1430 { get; set; }

        /// <summary>
        /// C1445
        /// </summary>
        public MdmLoadProfileValidityRawData? C1445 { get; set; }

        /// <summary>
        /// C1500
        /// </summary>
        public MdmLoadProfileValidityRawData? C1500 { get; set; }

        /// <summary>
        /// C1515
        /// </summary>
        public MdmLoadProfileValidityRawData? C1515 { get; set; }

        /// <summary>
        /// C1530
        /// </summary>
        public MdmLoadProfileValidityRawData? C1530 { get; set; }

        /// <summary>
        /// C1545
        /// </summary>
        public MdmLoadProfileValidityRawData? C1545 { get; set; }

        /// <summary>
        /// C1600
        /// </summary>
        public MdmLoadProfileValidityRawData? C1600 { get; set; }

        /// <summary>
        /// C1615
        /// </summary>
        public MdmLoadProfileValidityRawData? C1615 { get; set; }

        /// <summary>
        /// C1630
        /// </summary>
        public MdmLoadProfileValidityRawData? C1630 { get; set; }

        /// <summary>
        /// C1645
        /// </summary>
        public MdmLoadProfileValidityRawData? C1645 { get; set; }

        /// <summary>
        /// C1700
        /// </summary>
        public MdmLoadProfileValidityRawData? C1700 { get; set; }

        /// <summary>
        /// C1715
        /// </summary>
        public MdmLoadProfileValidityRawData? C1715 { get; set; }

        /// <summary>
        /// C1730
        /// </summary>
        public MdmLoadProfileValidityRawData? C1730 { get; set; }

        /// <summary>
        /// C1745
        /// </summary>
        public MdmLoadProfileValidityRawData? C1745 { get; set; }

        /// <summary>
        /// C1800
        /// </summary>
        public MdmLoadProfileValidityRawData? C1800 { get; set; }

        /// <summary>
        /// C1815
        /// </summary>
        public MdmLoadProfileValidityRawData? C1815 { get; set; }

        /// <summary>
        /// C1830
        /// </summary>
        public MdmLoadProfileValidityRawData? C1830 { get; set; }

        /// <summary>
        /// C1845
        /// </summary>
        public MdmLoadProfileValidityRawData? C1845 { get; set; }

        /// <summary>
        /// C1900
        /// </summary>
        public MdmLoadProfileValidityRawData? C1900 { get; set; }

        /// <summary>
        /// C1915
        /// </summary>
        public MdmLoadProfileValidityRawData? C1915 { get; set; }

        /// <summary>
        /// C1930
        /// </summary>
        public MdmLoadProfileValidityRawData? C1930 { get; set; }

        /// <summary>
        /// C1945
        /// </summary>
        public MdmLoadProfileValidityRawData? C1945 { get; set; }

        /// <summary>
        /// C2000
        /// </summary>
        public MdmLoadProfileValidityRawData? C2000 { get; set; }

        /// <summary>
        /// C2015
        /// </summary>
        public MdmLoadProfileValidityRawData? C2015 { get; set; }

        /// <summary>
        /// C2030
        /// </summary>
        public MdmLoadProfileValidityRawData? C2030 { get; set; }

        /// <summary>
        /// C2045
        /// </summary>
        public MdmLoadProfileValidityRawData? C2045 { get; set; }

        /// <summary>
        /// C2100
        /// </summary>
        public MdmLoadProfileValidityRawData? C2100 { get; set; }

        /// <summary>
        /// C2115
        /// </summary>
        public MdmLoadProfileValidityRawData? C2115 { get; set; }

        /// <summary>
        /// C2130
        /// </summary>
        public MdmLoadProfileValidityRawData? C2130 { get; set; }

        /// <summary>
        /// C2145
        /// </summary>
        public MdmLoadProfileValidityRawData? C2145 { get; set; }

        /// <summary>
        /// C2200
        /// </summary>
        public MdmLoadProfileValidityRawData? C2200 { get; set; }

        /// <summary>
        /// C2215
        /// </summary>
        public MdmLoadProfileValidityRawData? C2215 { get; set; }

        /// <summary>
        /// C2230
        /// </summary>
        public MdmLoadProfileValidityRawData? C2230 { get; set; }

        /// <summary>
        /// C2245
        /// </summary>
        public MdmLoadProfileValidityRawData? C2245 { get; set; }

        /// <summary>
        /// C2300
        /// </summary>
        public MdmLoadProfileValidityRawData? C2300 { get; set; }

        /// <summary>
        /// C2315
        /// </summary>
        public MdmLoadProfileValidityRawData? C2315 { get; set; }

        /// <summary>
        /// C2330
        /// </summary>
        public MdmLoadProfileValidityRawData? C2330 { get; set; }

        /// <summary>
        /// C2345
        /// </summary>
        public MdmLoadProfileValidityRawData? C2345 { get; set; }

        /// <summary>
        /// C2400
        /// </summary>
        public MdmLoadProfileValidityRawData? C2400 { get; set; }

        /// <summary>
        /// C2415
        /// </summary>
        public MdmLoadProfileValidityRawData? C2415 { get; set; }

        /// <summary>
        /// C2430
        /// </summary>
        public MdmLoadProfileValidityRawData? C2430 { get; set; }

        /// <summary>
        /// C2445
        /// </summary>
        public MdmLoadProfileValidityRawData? C2445 { get; set; }

        /// <summary>
        /// C2500
        /// </summary>
        public MdmLoadProfileValidityRawData? C2500 { get; set; }
        #endregion
        
        /// <summary>
        /// Pre-validation result
        /// </summary>
        public MdmLoadProfilePrevalidationResult? FSTPV { get; set; }

        /// <summary>
        /// Pre-validation Date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTPV { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(IDN), IDN)
                .Add(nameof(KSE), KSE)
                .Add(nameof(DTQ), DTQ)
                .Add(nameof(TYPQ), TYPQ);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQEx : M_ILPQ
    {
        public string CODUTE { get; set; }

        public uint? KAPI { get; set; }

        public uint? KASI { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(CODUTE), CODUTE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQMonthly
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string CODMSE { get; set; }

        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public string DUT { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTMAX { get; set; }

        [StringDate(StringDateMode.yyyyMM)]
        public DateTime MES { get; set; }

        public double TOT { get; set; }

        public int GG { get; set; }

        public uint? KAPI { get; set; }

        public uint? KASI { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQMonthlyGrouped
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string DUT { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public TrnTimeZone? TMZ { get; set; }

        public string CODMSE { get; set; }

        public MdmDeviceStatusKind MSE_FMS { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTMAX { get; set; }

        public string SIZE_CLASS { get; set; }

        public double? MONTHLY01 { get; set; }

        public double? MONTHLY02 { get; set; }

        public double? MONTHLY03 { get; set; }

        public double? MONTHLY04 { get; set; }

        public double? MONTHLY05 { get; set; }

        public double? MONTHLY06 { get; set; }

        public double? MONTHLY07 { get; set; }

        public double? MONTHLY08 { get; set; }

        public double? MONTHLY09 { get; set; }

        public double? MONTHLY10 { get; set; }

        public double? MONTHLY11 { get; set; }

        public double? MONTHLY12 { get; set; }

        public int NCO01 { get; set; }

        public int NCO02 { get; set; }

        public int NCO03 { get; set; }

        public int NCO04 { get; set; }

        public int NCO05 { get; set; }

        public int NCO06 { get; set; }

        public int NCO07 { get; set; }

        public int NCO08 { get; set; }

        public int NCO09 { get; set; }

        public int NCO10 { get; set; }

        public int NCO11 { get; set; }

        public int NCO12 { get; set; }

        public int NCK01 { get; set; }

        public int NCK02 { get; set; }

        public int NCK03 { get; set; }

        public int NCK04 { get; set; }

        public int NCK05 { get; set; }

        public int NCK06 { get; set; }

        public int NCK07 { get; set; }

        public int NCK08 { get; set; }

        public int NCK09 { get; set; }

        public int NCK10 { get; set; }

        public int NCK11 { get; set; }

        public int NCK12 { get; set; }

        public int NCE01 { get; set; }

        public int NCE02 { get; set; }

        public int NCE03 { get; set; }

        public int NCE04 { get; set; }

        public int NCE05 { get; set; }

        public int NCE06 { get; set; }

        public int NCE07 { get; set; }

        public int NCE08 { get; set; }

        public int NCE09 { get; set; }

        public int NCE10 { get; set; }

        public int NCE11 { get; set; }

        public int NCE12 { get; set; }

        public int NCG01 { get; set; }

        public int NCG02 { get; set; }

        public int NCG03 { get; set; }

        public int NCG04 { get; set; }

        public int NCG05 { get; set; }

        public int NCG06 { get; set; }

        public int NCG07 { get; set; }

        public int NCG08 { get; set; }

        public int NCG09 { get; set; }

        public int NCG10 { get; set; }

        public int NCG11 { get; set; }

        public int NCG12 { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQDailyGrouped
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string DUT { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public TrnTimeZone? TMZ { get; set; }

        public string CODMSE { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTMAX { get; set; }

        [StringBool()]
        public bool ISIMPORTED { get; set; }

        [StringBool()]
        public bool ISHES { get; set; }

        [StringBool()]
        public bool ISMOBILE { get; set; }

        public string SIZE_CLASS { get; set; }

        public MdmDeviceStatusKind MSE_FMS { get; set; }

        public double? DAILY01 { get; set; }

        public double? DAILY02 { get; set; }

        public double? DAILY03 { get; set; }

        public double? DAILY04 { get; set; }

        public double? DAILY05 { get; set; }

        public double? DAILY06 { get; set; }

        public double? DAILY07 { get; set; }

        public double? DAILY08 { get; set; }

        public double? DAILY09 { get; set; }

        public double? DAILY10 { get; set; }

        public double? DAILY11 { get; set; }

        public double? DAILY12 { get; set; }

        public double? DAILY13 { get; set; }

        public double? DAILY14 { get; set; }

        public double? DAILY15 { get; set; }

        public double? DAILY16 { get; set; }

        public double? DAILY17 { get; set; }

        public double? DAILY18 { get; set; }

        public double? DAILY19 { get; set; }

        public double? DAILY20 { get; set; }

        public double? DAILY21 { get; set; }

        public double? DAILY22 { get; set; }

        public double? DAILY23 { get; set; }

        public double? DAILY24 { get; set; }

        public double? DAILY25 { get; set; }

        public double? DAILY26 { get; set; }

        public double? DAILY27 { get; set; }

        public double? DAILY28 { get; set; }

        public double? DAILY29 { get; set; }

        public double? DAILY30 { get; set; }

        public double? DAILY31 { get; set; }

        public int NCO01 { get; set; }

        public int NCO02 { get; set; }

        public int NCO03 { get; set; }

        public int NCO04 { get; set; }

        public int NCO05 { get; set; }

        public int NCO06 { get; set; }

        public int NCO07 { get; set; }

        public int NCO08 { get; set; }

        public int NCO09 { get; set; }

        public int NCO10 { get; set; }

        public int NCO11 { get; set; }

        public int NCO12 { get; set; }

        public int NCO13 { get; set; }

        public int NCO14 { get; set; }

        public int NCO15 { get; set; }

        public int NCO16 { get; set; }

        public int NCO17 { get; set; }

        public int NCO18 { get; set; }

        public int NCO19 { get; set; }

        public int NCO20 { get; set; }

        public int NCO21 { get; set; }

        public int NCO22 { get; set; }

        public int NCO23 { get; set; }

        public int NCO24 { get; set; }

        public int NCO25 { get; set; }

        public int NCO26 { get; set; }

        public int NCO27 { get; set; }

        public int NCO28 { get; set; }

        public int NCO29 { get; set; }

        public int NCO30 { get; set; }

        public int NCO31 { get; set; }

        public int NCK01 { get; set; }

        public int NCK02 { get; set; }

        public int NCK03 { get; set; }

        public int NCK04 { get; set; }

        public int NCK05 { get; set; }

        public int NCK06 { get; set; }

        public int NCK07 { get; set; }

        public int NCK08 { get; set; }

        public int NCK09 { get; set; }

        public int NCK10 { get; set; }

        public int NCK11 { get; set; }

        public int NCK12 { get; set; }

        public int NCK13 { get; set; }

        public int NCK14 { get; set; }

        public int NCK15 { get; set; }

        public int NCK16 { get; set; }

        public int NCK17 { get; set; }

        public int NCK18 { get; set; }

        public int NCK19 { get; set; }

        public int NCK20 { get; set; }

        public int NCK21 { get; set; }

        public int NCK22 { get; set; }

        public int NCK23 { get; set; }

        public int NCK24 { get; set; }

        public int NCK25 { get; set; }

        public int NCK26 { get; set; }

        public int NCK27 { get; set; }

        public int NCK28 { get; set; }

        public int NCK29 { get; set; }

        public int NCK30 { get; set; }

        public int NCK31 { get; set; }

        public int NCG01 { get; set; }

        public int NCG02 { get; set; }

        public int NCG03 { get; set; }

        public int NCG04 { get; set; }

        public int NCG05 { get; set; }

        public int NCG06 { get; set; }

        public int NCG07 { get; set; }

        public int NCG08 { get; set; }

        public int NCG09 { get; set; }

        public int NCG10 { get; set; }

        public int NCG11 { get; set; }

        public int NCG12 { get; set; }

        public int NCG13 { get; set; }

        public int NCG14 { get; set; }

        public int NCG15 { get; set; }

        public int NCG16 { get; set; }

        public int NCG17 { get; set; }

        public int NCG18 { get; set; }

        public int NCG19 { get; set; }

        public int NCG20 { get; set; }

        public int NCG21 { get; set; }

        public int NCG22 { get; set; }

        public int NCG23 { get; set; }

        public int NCG24 { get; set; }

        public int NCG25 { get; set; }

        public int NCG26 { get; set; }

        public int NCG27 { get; set; }

        public int NCG28 { get; set; }

        public int NCG29 { get; set; }

        public int NCG30 { get; set; }

        public int NCG31 { get; set; }

        public int NCE01 { get; set; }

        public int NCE02 { get; set; }

        public int NCE03 { get; set; }

        public int NCE04 { get; set; }

        public int NCE05 { get; set; }

        public int NCE06 { get; set; }

        public int NCE07 { get; set; }

        public int NCE08 { get; set; }

        public int NCE09 { get; set; }

        public int NCE10 { get; set; }

        public int NCE11 { get; set; }

        public int NCE12 { get; set; }

        public int NCE13 { get; set; }

        public int NCE14 { get; set; }

        public int NCE15 { get; set; }

        public int NCE16 { get; set; }

        public int NCE17 { get; set; }

        public int NCE18 { get; set; }

        public int NCE19 { get; set; }

        public int NCE20 { get; set; }

        public int NCE21 { get; set; }

        public int NCE22 { get; set; }

        public int NCE23 { get; set; }

        public int NCE24 { get; set; }

        public int NCE25 { get; set; }

        public int NCE26 { get; set; }

        public int NCE27 { get; set; }

        public int NCE28 { get; set; }

        public int NCE29 { get; set; }

        public int NCE30 { get; set; }

        public int NCE31 { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQHourlyGrouped
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string DUT { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public TrnTimeZone? TMZ { get; set; }

        public string CODMSE { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTG { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTE { get; set; }

        public MdmExternalDataSource? RSRC { get; set; }

        public double? HOURLY01 { get; set; }

        public double? HOURLY02 { get; set; }

        public double? HOURLY03 { get; set; }

        public double? HOURLY04 { get; set; }

        public double? HOURLY05 { get; set; }

        public double? HOURLY06 { get; set; }

        public double? HOURLY07 { get; set; }

        public double? HOURLY08 { get; set; }

        public double? HOURLY09 { get; set; }

        public double? HOURLY10 { get; set; }

        public double? HOURLY11 { get; set; }

        public double? HOURLY12 { get; set; }

        public double? HOURLY13 { get; set; }

        public double? HOURLY14 { get; set; }

        public double? HOURLY15 { get; set; }

        public double? HOURLY16 { get; set; }

        public double? HOURLY17 { get; set; }

        public double? HOURLY18 { get; set; }

        public double? HOURLY19 { get; set; }

        public double? HOURLY20 { get; set; }

        public double? HOURLY21 { get; set; }

        public double? HOURLY22 { get; set; }

        public double? HOURLY23 { get; set; }

        public double? HOURLY24 { get; set; }

        public double? HOURLY25 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY01 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY02 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY03 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY04 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY05 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY06 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY07 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY08 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY09 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY10 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY11 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY12 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY13 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY14 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY15 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY16 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY17 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY18 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY19 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY20 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY21 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY22 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY23 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY24 { get; set; }

        public MdmLoadProfileValidityGrouped? VALIDITY25 { get; set; }

        public string TariffValue { get; set; }

        public MdmTariffDay WEEKT { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQQuarterHourlyGrouped : IQuarterHourlyGrouped
    {
        public string IDN { get; set; }

        public string CODUTE { get; set; }

        public string DUT { get; set; }

        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public TrnTimeZone? TMZ { get; set; }

        public string CODMSE { get; set; }

        public MdmLoadProfileGranularity GRAN { get; set; }

        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTG { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmm)]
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

    [ExcludeFromCodeCoverage]
    public class M_ILPQ_SENT_INFO : M_ILPQKEY
    {
        /// <summary>
        /// Notification Date to Erp (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DSENT { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQ_SENT_M_ILPDE_INFO : M_ILPQKEY
    {
        /// <summary>
        /// Notification Date to M_ILPDE (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DSENTE { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQChartKEY : TrnModelKey
    {
        public const string Code = "M_ILPQChartKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTG { get; set; }

        /// <summary>
        /// Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType TYPQ { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(DTG,  StringDateMode.yyyyMMdd), KeyEnumToString(TYPQ)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            DTG = ToDateTimeKey(keys[1], StringDateMode.yyyyMMdd);
            TYPQ = ToEnumKey<MdmQuarterHourLoadProfileMeasureType>(keys[2]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(DTG) && IsKeyValid(TYPQ);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQChart : M_ILPQChartKEY
    {
        /// <summary>
        /// Series #1
        /// </summary>
        public int? SERIES1 { get; set; }

        /// <summary>
        /// Series #2
        /// </summary>
        public int? SERIES2 { get; set; }

        /// <summary>
        /// Series #3
        /// </summary>
        public int? SERIES3 { get; set; }

        /// <summary>
        /// Series #4
        /// </summary>
        public int? SERIES4 { get; set; }

        /// <summary>
        /// Series #5
        /// </summary>
        public int? SERIES5 { get; set; }

        /// <summary>
        /// Series #6
        /// </summary>
        public int? SERIES6 { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQChartEx : M_ILPQChart
    {
        /// <summary>
        /// (SINFO) - Description
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }
    }
}
