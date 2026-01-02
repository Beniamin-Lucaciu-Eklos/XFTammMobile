using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CFR
{
    [ExcludeFromCodeCoverage]
    public class M_CFRKEY : TrnModelKey
    {
        public const string Code = "M_CFRKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company Key
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// ID Identity M_CFT
        /// </summary>
        public int IDT { get; set; }

        /// <summary>
        /// Type (F1, F2, F3, F4, F5, F6)
        /// </summary>
        public string TYPF { get; set; }

        /// <summary>
        /// From Data
        /// </summary>
        public int CMIN { get; set; }

        /// <summary>
        /// To Data
        /// </summary>
        public int CMAX { get; set; }

        /// <summary>
        /// Day of week  (0...6, 0 = Sunday,  P = Prefestivo, F = Festivo)
        /// </summary>
        public string WDAY { get; set; }
        /// <summary>
        /// Specific GG 
        /// </summary>
        public string SDAY { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(IDT), KeyToString(TYPF), KeyToString(CMIN), KeyToString(CMAX), KeyToString(WDAY), KeyToString(SDAY)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            IDT = ToIntKey(keys[1]);
            TYPF = ToStringKey(keys[1]);
            CMIN = ToIntKey(keys[1]);
            CMAX = ToIntKey(keys[1]);
            WDAY = ToStringKey(keys[1]);
            SDAY = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(IDT) && IsKeyValid(TYPF) && IsKeyValid(CMIN) && IsKeyValid(CMAX) && IsKeyValid(WDAY) && IsKeyValid(SDAY);
        }
    }

    /// <summary>
    /// Device Parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_CFR : M_CFRKEY, ITrnModel
    {
        public M_CFR()
        {
        }
        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString());
        }
    }
}