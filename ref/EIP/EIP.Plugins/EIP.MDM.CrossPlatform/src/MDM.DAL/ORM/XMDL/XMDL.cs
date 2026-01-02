using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL
{
    [ExcludeFromCodeCoverage]
    public class XMDLKEY : TrnModelKey
    {
        public const string Code = "XMDLKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Application name
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Module Name
        /// </summary>
        public string CMDL { get; set; }

        /// <summary>
        /// Language
        /// </summary>
        public TrnLanguage LNG { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyEnumToString(APPN), KeyToString(CMDL), KeyEnumToString(LNG) };
        }

        public override void MapKeys(string[] keys)
        {
            APPN = ToEnumKey<TrnApplicationKind>(keys[0]).Value;
            CMDL = ToStringKey(keys[1]);
            LNG = ToEnumKey<TrnLanguage>(keys[2]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(APPN) && IsKeyValid(CMDL) && IsKeyValid(LNG);
        }
    }

    [ExcludeFromCodeCoverage]
    public class XMDL : XMDLKEY, ITrnModel
    {
        /// <summary>
        /// Module Code
        /// </summary>
        public string NMDL { get; set; }

        /// <summary>
        /// Module Description
        /// </summary>
        [Column(DbType.String)]
        public string DMDL { get; set; }
    }
}
