using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CFT
{
    [ExcludeFromCodeCoverage]
    public class M_CFTKEY : TrnModelKey
    {
        public const string Code = "M_CFTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company Key
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ID Identity
        /// </summary>
        public int ID { get; set; }


        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(ID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            ID = ToIntKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(ID);
        }
    }

    /// <summary>
    /// Device Parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_CFT : M_CFTKEY, ITrnModel
    {
        public M_CFT()
        {
        }
        /// <summary>
        /// Supply point Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// P standard P Oersonalizzato
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTIN { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEN { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString());
        }
    }
}