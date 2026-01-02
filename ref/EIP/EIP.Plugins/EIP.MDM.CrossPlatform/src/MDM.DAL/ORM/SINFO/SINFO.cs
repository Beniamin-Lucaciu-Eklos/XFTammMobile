using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    [ExcludeFromCodeCoverage]
    public class SINFOKEY : TrnModelKey
    {
        public const string Code = "SINFOKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        protected override string[] GetKeys()
        {
            return KeyToString(IDN).EnvelopInArray();
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN);
        }
    }

    /// <summary>
    /// Company
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class SINFO : SINFOKEY, ITrnModel
    {
        /// <summary>
        /// Company Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// External IDN
        /// </summary>
        public string IDNEX { get; set; }

        /// <summary>
        /// In Italy, AEEG code. If not known, same value as IDN
        /// </summary>
        public string DISCO { get; set; }

        /// <summary>
        /// Language: IT = Italian, EN = English, CH = Chinese, etc.
        /// </summary>
        public TrnLanguage? LNG { get; set; }

        /// <summary>
        /// Time zone: 1 = UTC, 4 = WestEuropeStandardTime, 47 = ChinaStandardTime, etc.
        /// </summary>
        public TrnTimeZone? TMZ { get; set; }

        /// <summary>
        /// Daylight Saving Time: E = Europe, D = Disabled
        /// </summary>
        public TrnDaylightSavingTime? LHC { get; set; }

        /// <summary>
        /// End of Gas day (6 for Italy)
        /// </summary>
        public int? OFG { get; set; }

        /// <summary>
        /// End of Electric day (0 for Italy)
        /// </summary>
        public int? OFE { get; set; }

        /// <summary>
        /// End of Water day (0 for Italy)
        /// </summary>
        public int? OFH { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DNE1), DNE1)
                .AddIf(() => nameof(LNG), LNG)
                .AddIf(() => nameof(TMZ), TMZ)
                .AddIf(() => nameof(LHC), LHC)
                .AddIf(() => nameof(OFG), OFG);
        }
    }

    [ExcludeFromCodeCoverage]
    public class SINFOEx : SINFO
    {
        /// <summary>
        /// Url plugin
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// Plugin type
        /// </summary>
        public MdmHesPluginKind TYP { get; set; }
    }
}