using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTC
{
    [ExcludeFromCodeCoverage]
    public class UTCKEY : TrnModelKey
    {
        public const string Code = "UTCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUC) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUC);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTC : UTCKEY, ITrnModel
    {
        /// <summary>
        /// Key ref UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Key rel CLIE
        /// </summary>
        public string KCLIE { get; set; }

        /// <summary>
        /// Contract creation causal
        /// </summary>
        public string CIN { get; set; }

        /// <summary>
        /// Start month
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMIN { get; set; }

        /// <summary>
        /// End month
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime AMEN { get; set; }

        public const StringDateMode DConDCofDateMode = StringDateMode.yyyyMMdd;

        private readonly TrnDbDateTime _retiDcon = new TrnDbDateTime(DConDCofDateMode);

        /// <summary>
        /// Date Start
        /// </summary>
        [Column("DCON")]
        public string DCONTextValue
        {
            get => _retiDcon.TextValue;
            set => _retiDcon.TextValue = value;
        }

        [Load(false)]
        public DateTime? DCON
        {
            get => _retiDcon.DateTimeValue;
            set => _retiDcon.DateTimeValue = value;
        }

        private readonly TrnDbDateTime _retiDcof = new TrnDbDateTime(DConDCofDateMode);

        /// <summary>
        /// Date End
        /// </summary>
        [Column("DCOF")]
        public string DCOFTextValue
        {
            get => _retiDcof.TextValue;
            set => _retiDcof.TextValue = value;
        }

        [Load(false)]
        public DateTime? DCOF
        {
            get => _retiDcof.DateTimeValue;
            set => _retiDcof.DateTimeValue = value;
        }

        /// <summary>
        /// Contract status
        /// </summary>
        public MdmSupplyContractStatusKind? FSV { get; set; }

        /// <summary>
        /// Operator last edit
        /// </summary>
        public string UPC { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTC { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTCEx : UTC
    {
        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTE) - User - Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }
    }
}
