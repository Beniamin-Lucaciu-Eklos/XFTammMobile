using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    [ExcludeFromCodeCoverage]
    public class M_ALMDLYKEY : TrnModelKey
    {
        public const string Code = nameof(M_ALMDLYKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Alarm Value
        /// </summary>
        public int VAL { get; set; }


        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(KSE), KeyToString(IDN), KeyToString(VAL)
            };
        }

        public override void MapKeys(string[] keys)
        {
            KSE = ToStringKey(keys[0]);
            IDN = ToStringKey(keys[0]);
            VAL = (int)ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(KSE) && IsKeyValid(IDN) && IsKeyValid(VAL);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_ALMDLY : M_ALMDLYKEY
    {

        /// <summary>
        /// Date (yyyyMMdd)
        /// </summary>
        public string DTLY { get; set; }

        /// <summary>
        /// Processing tag (calculated as a date in yyMMddHHmmssfff format)
        /// </summary>
        public long PTAG { get; set; }
    }
}
