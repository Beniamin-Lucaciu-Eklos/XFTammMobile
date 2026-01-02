using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    [ExcludeFromCodeCoverage]
    public class M_ILPQAKEY : TrnModelKey
    {
        public const string Code = nameof(M_ILPQAKEY);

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

    [ExcludeFromCodeCoverage]
    public class M_ILPQA : M_ILPQAKEY, ITrnModel
    {
        /// <summary>
        /// Start date (yyyyMMddHHmmss): the record can be processed starting from this date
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
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }
        /// <summary>
        /// Importing date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }
        /// <summary>
        /// Number of samples with check fields (CYYXX) in Ok, OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int? NCO { get; set; }

        /// <summary>
        /// Number of samples with check fields (CYYXX) in OutOfRange, Invalid
        /// </summary>
        public int? NCK { get; set; }

        /// <summary>
        /// Number of samples with NULL or check fields (CYYXX) equal to Null
        /// </summary>
        public int? NCE { get; set; }

        /// <summary>
        /// Number of samples with check fields(CYYXX) in OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int? NCG { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ILPQA_AlarmInfo : M_ILPQAKEY, ITrnModel
    {
        /// <summary>
        /// Start date (yyyyMMddHHmmss): the record can be processed starting from this date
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
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }
        /// <summary>
        /// Importing date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }
        /// <summary>
        /// Number of samples with check fields (CYYXX) in Ok, OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int? NCO { get; set; }

        /// <summary>
        /// Number of samples with check fields (CYYXX) in OutOfRange, Invalid
        /// </summary>
        public int? NCK { get; set; }

        /// <summary>
        /// Number of samples with NULL or check fields (CYYXX) equal to Null
        /// </summary>
        public int? NCE { get; set; }

        /// <summary>
        /// Number of samples with check fields(CYYXX) in OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int? NCG { get; set; }

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }
    }
}
