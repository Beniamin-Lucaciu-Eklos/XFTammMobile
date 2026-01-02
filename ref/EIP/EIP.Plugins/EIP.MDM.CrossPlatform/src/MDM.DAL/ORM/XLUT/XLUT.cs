using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT
{
    [ExcludeFromCodeCoverage]
    public class XLUTKEY : TrnModelKey
    {
        public const string Code = "XLUTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Key
        /// </summary>
        public string KLU { get; set; }

        /// <summary>
        /// Name Lut
        /// </summary>
        public string LUT { get; set; }

        /// <summary>
        /// Services List
        /// </summary>
        public string LKS { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(KLU), KeyToString(LUT), KeyToString(LKS) };
        }

        public override void MapKeys(string[] keys)
        {
            KLU = ToStringKey(keys[0]);
            LUT = ToStringKey(keys[1]);
            LKS = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(KLU) && IsKeyValid(LUT) && IsKeyValid(LKS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class XLUT : XLUTKEY, ITrnModel
    {
        /// <summary>
        /// Description
        /// </summary>
        public string DL { get; set; }

        /// <summary>
        /// Operation Area
        /// </summary>
        public string AO { get; set; }

        /// <summary>
        /// Sorting
        /// </summary>
        public int ORN { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        public string CAT { get; set; }

        /// <summary>
        /// Module / Parameter that allows the visibility of the line in the SW
        /// </summary>
        public string PARAM { get; set; }

        /// <summary>
        /// coefficient
        /// </summary>
        public string COEF { get; set; }
    }
}
