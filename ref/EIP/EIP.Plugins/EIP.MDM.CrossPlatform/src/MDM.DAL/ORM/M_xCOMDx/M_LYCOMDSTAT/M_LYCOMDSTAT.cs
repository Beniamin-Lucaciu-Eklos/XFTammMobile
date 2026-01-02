using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    [ExcludeFromCodeCoverage]
    public class M_LYCOMDSTATKEY : TrnModelKey
    {
        public const string Code = nameof(M_LYCOMDSTATKEY);

        protected override string GetCode()
        { return Code; }

        /// <summary>
        /// DTLY (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTLY { get; set; }

        /// <summary>
        /// Key table SINFO
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key table MSE
        /// </summary>
        public string KSE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(DTLY,  StringDateMode.yyyyMMdd), KeyToString(IDN), KeyToString(KSE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            DTLY = ToDateTimeKey(keys[0], StringDateMode.yyyyMMdd);
            IDN = ToStringKey(keys[1]);
            KSE = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(DTLY) && IsKeyValid(IDN) && IsKeyValid(KSE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_LYCOMDSTAT : M_LYCOMDSTATKEY, ITrnModel
    {
        /// <summary>
        /// Communications completed
        /// </summary>
        public int NFSTO { get; set; }

        /// <summary>
        /// Communications failed
        /// </summary>
        public int NFSTK { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        public long? UPD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_LYCOMDSTATXLYCOMDEx : M_LYCOMDSTAT
    {
        /// <summary>
        /// Company name
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// Meter serial number
        /// </summary>
        public string MSE_CODMSE { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string UTE_CODUTE { get; set; }

        /// <summary>
        /// Expected device communications
        /// </summary>
        public int XLYCOMD_NEXP { get; set; }

        /// <summary>
        /// Informations used to calculate expected communications
        /// </summary>
        public string XLYCOMD_DAT { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        public long XLYCOMD_UPD { get; set; }

        /// <summary>
        /// Key table MMU
        /// </summary>
        public string MMU_KMU { get; set; }

        /// <summary>
        /// Key table UTE
        /// </summary>
        public string UTE_KUT { get; set; }

        /// <summary>
        /// Key table KMTE
        /// </summary>
        public MdmMeterCategoryForElectricServiceKind METERCAT { get; set; }

        /// <summary>
        /// (XLUT) - Meter - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// (PPR) - Flag Type Category
        /// </summary>
        public string PPR_FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }

        /// <summary>
        /// Meter - Terelereading Id
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (MMU) - Meter is installed
        /// </summary>
        public string INSTALLED { get; set; }

        /// <summary>
        /// (UTC) - Contract status flag: True active, False otherwise (in activation, arrearage)
        /// </summary>
        [StringBool]
        public bool ISACTIVE { get; set; }
    }
}