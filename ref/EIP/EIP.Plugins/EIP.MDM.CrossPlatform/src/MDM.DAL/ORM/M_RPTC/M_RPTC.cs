using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_RPTC
{
    [ExcludeFromCodeCoverage]
    public class M_RPTCKEY : TrnModelKey
    {
        public const string Code = "M_RPTCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key Table M_RPTC
        /// </summary>
        public string KRPTC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KRPTC)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KRPTC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KRPTC);
        }
    }

    /// <summary>
    /// Custom reports
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_RPTC : M_RPTCKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DRPTC { get; set; }

        /// <summary>
        /// Query
        /// </summary>
        public string QRY { get; set; }

        /// <summary>
        /// Last Report Date and time (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? DTI { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DRPTC), DRPTC)
                .Add(nameof(QRY), QRY)
                .AddIf(() => nameof(DTI), DTI);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_RPTCEx : M_RPTC
    {
        public M_RPTCEx()
        {
            SupportedFilters = new List<MdmCustomReportFilter>();
        }

        /// <summary>
        /// Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        public List<MdmCustomReportFilter> SupportedFilters { get; private set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(DNE1), DNE1);
        }
    }
}