using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW
{
    [ExcludeFromCodeCoverage]
    public class M_PLGFRMWKEY : TrnModelKey
    {
        public const string Code = "M_PLGFRMWKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key PLG
        /// </summary>
        public string KPL { get; set; }

        /// <summary>
        /// Key M_FRMW
        /// </summary>
        public string FLN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KPL), KeyToString(FLN) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPL = ToStringKey(keys[1]);
            FLN = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPL) && IsKeyValid(FLN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PLGFRMW : M_PLGFRMWKEY, ITrnModel
    {
        /// <summary>
        /// Data allineamento con tutti HES                   
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UHD { get; set; }
    }
}
