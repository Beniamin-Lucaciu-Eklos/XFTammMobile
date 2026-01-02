using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    [ExcludeFromCodeCoverage]
    public class M_ALMKEY : TrnModelKey
    {
        public const string Code = nameof(M_ALMKEY);

        protected override string GetCode() { return Code; }

        [IdentityColumn]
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
    public class M_ALM : M_ALMKEY
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        public MdmAlarmSource SRC { get; set; }

        /// <summary>
        /// Alarm Category
        /// </summary>
        public MdmAlarmCategory CAT { get; set; }

        /// <summary>
        /// Alarm Type
        /// </summary>
        public MdmAlarmType TYP { get; set; }

        /// <summary>
        /// Alarm Value
        /// </summary>
        public int VAL { get; set; }

        /// <summary>
        /// Alarm Severity
        /// </summary>
        public MdmAlarmSeverity SEV { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        /// <summary>
        /// End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTE { get; set; }

        /// <summary>
        /// Resolution Status
        /// </summary>
        public MdmAlarmStatus FST { get; set; }

        /// <summary>
        /// Last occurence ID
        /// </summary>
        public long LOKID { get; set; }

        /// <summary>
        /// Last resolution status ID
        /// </summary>
        public long LSKID { get; set; }

        /// <summary>
        /// Total number of occurrences
        /// </summary>
        public int OCCN { get; set; }

        /// <summary>
        /// Configuration in use
        /// </summary>
        public string ACFG { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last Editing Operator
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMEx : M_ALM, IWebDeviceReducedV1, ICompanyMainInfoV1
    {
        /// <summary>
        /// Company name
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// (XLUT) - Meter - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// (MSE) - Meter - Terelereading Id
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Meter serial number
        /// </summary>
        public string MSE_CODMSE { get; set; }

        /// <summary>
        /// Key table UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// (UTE) - DUT
        /// </summary>
        public string DUT { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Key table KMTE
        /// </summary>
        public MdmMeterCategoryForElectricServiceKind METERCAT { get; set; }

        /// <summary>
        /// (PPR) - Flag Type Category
        /// </summary>
        public string FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }

        /// <summary>
        /// (M_ALMO) - FINFO (Last occurence)
        /// </summary>
        [Column(DbType.String)]
        public string LASTFINFO { get; set; }

        /// <summary>
        /// (M_ALMO) - DTO (Last occurence)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime LASTDTO { get; set; }

        /// <summary>
        /// (M_ALMO) - KID (Last occurence)
        /// </summary>
        public long M_ALMOKID { get; set; }

        /// <summary>
        /// (M_ALMS) - NTE
        /// </summary>
        [Column(DbType.String)]
        public string NTE { get; set; }

        /// <summary>
        /// (M_ALMO) - FINFO
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// (M_ALMO) - DTO
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTO { get; set; }

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MTM)
        /// </summary>
        public string MTM_TTM { get; set; }

        /// <summary>
        /// (KMTE)
        /// </summary>
        public string KMTE_CODMTE { get; set; }
    }
}