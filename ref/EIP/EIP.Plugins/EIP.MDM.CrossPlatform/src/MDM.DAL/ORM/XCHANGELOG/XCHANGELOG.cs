using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XCHANGELOG
{
    [ExcludeFromCodeCoverage]
    public class XCHANGELOGKEY : TrnModelKey
    {
        public const string Code = "XCHANGELOGKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Application Name
        /// </summary>
        public TrnApplicationKind APPN { get; set; }

        /// <summary>
        /// Date of release on branch "master"
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTA { get; set; }

        /// <summary>
        /// Version
        /// </summary>
        public string VER { get; set; }

        /// <summary>
        /// Language: IT = Italian, EN = English, CH = Chinese
        /// </summary>
        public TrnLanguage LNG { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyEnumToString(APPN), KeyToString(DTA, StringDateMode.yyyyMMddHHmmss), KeyToString(VER), KeyEnumToString(LNG) };
        }

        public override void MapKeys(string[] keys)
        {
            APPN = ToEnumKey<TrnApplicationKind>(keys[0]).Value;
            DTA = ToDateTimeKey(keys[1], StringDateMode.yyyyMMddHHmmss);
            VER = ToStringKey(keys[2]);
            LNG = ToEnumKey<TrnLanguage>(keys[3]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(APPN) && IsKeyValid(DTA) && IsKeyValid(VER) && IsKeyValid(LNG);
        }
    }

    /// <summary>
    /// Changelog
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class XCHANGELOG : XCHANGELOGKEY, ITrnModel
    {
        /// <summary>
        /// Date of upgrade on customer DataBase
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        /// Notes (on proper language)
        /// </summary>
        [Column(DbType.String)]
        public string NTE { get; set; }

        /// <summary>
        /// In case feature depends upon a specific module, add it (match field MDL.CMDL)
        /// </summary>
        public string CMDL { get; set; }
    }
}