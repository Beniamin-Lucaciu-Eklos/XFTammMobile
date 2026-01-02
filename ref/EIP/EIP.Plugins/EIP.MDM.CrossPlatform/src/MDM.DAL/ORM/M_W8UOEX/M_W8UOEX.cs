using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX
{
    [ExcludeFromCodeCoverage]
    public class M_W8UOEXKEY : TrnModelKey
    {
        public const string Code = "M_W8UOEXKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// FORN Key
        /// </summary>
        public string KUO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KUO)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUO);
        }
    }

    /// <summary>
    /// W8UO (Work force Operational Unit) extension
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_W8UOEX : M_W8UOEXKEY, ITrnModel
    {
        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public Int64? PTAG { get; set; }

        /// <summary>
        /// Check values (Json): 
        /// * Description (W8UO.RAG), 
        /// * Kind (Internal = W8UO.KFO is null, External otherwise)
        /// </summary>
        public string VCHECK { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmmss)
        /// </summary>
        public long UPD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_W8UOEX_W8UO : M_W8UOEX
    {
        /// <summary>
        /// Description
        /// </summary>
        public string RAG;

        /// <summary>
        /// FORN key if external provider
        /// </summary>
        public string KFO;

        /// <summary>
        /// Company ID from W8UO
        /// </summary>
        public string W8IDN;
    }
}
