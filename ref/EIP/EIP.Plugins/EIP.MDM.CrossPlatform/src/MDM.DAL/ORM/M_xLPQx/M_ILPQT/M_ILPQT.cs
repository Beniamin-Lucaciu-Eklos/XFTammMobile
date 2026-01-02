using DBEnum;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    [ExcludeFromCodeCoverage]
    public class M_ILPQTKEY : TrnModelKey
    {
        public const string Code = "M_ILPQTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }



        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }
    }
    public enum DestinationTypeTemp {
        [DBValue("D")]
        MDMM,

        [DBValue("C")]
        MCDM
    }
    [ExcludeFromCodeCoverage]
    public class M_ILPQT : M_ILPQTKEY, ITrnModel
    {
        /// <summary>
        /// Destination type: D = MDMM, C= MCDM
        /// </summary>
        public DestinationTypeTemp TDEST { get; set; }

        /// <summary>
        /// Start date (yyyyMMddHHmmss): the record can be sent starting from this date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// ref MMU Key
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTQ { get; set; }

        /// <summary>
        /// Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType TYPQ { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Importing timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }

        /// <summary>
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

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

        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQTEx : M_ILPQT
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
}