using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CAL
{
    [ExcludeFromCodeCoverage]
    public class CALKEY : TrnModelKey
    {
        public const string Code = "CALKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Day on calendar, format yyyyMMdd
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTG { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(DTG, StringDateMode.yyyyMMdd) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            DTG = ToDateTimeKey(keys[1], StringDateMode.yyyyMMdd);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(DTG);
        }
    }

    /// <summary>
    /// Calendar
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class CAL : CALKEY, ITrnModel
    {
        /// <summary>
        /// Day name, if holiday
        /// </summary>
        public string DG { get; set; }

        /// <summary>
        /// Day type: L = Working day (Lavorativo), P = Pre-holiday (Prefestivo), F = Holiday (Festivo)
        /// </summary>
        public MdmDayType? FTG { get; set; }

        /// <summary>
        /// Day number of week: 1 = Monday, 2 = Tuesday, ..., 7 = Sunday
        /// </summary>
        public int? WKD { get; set; }

        /// <summary>
        /// Week number
        /// </summary>
        public int? WKN { get; set; }

        /// <summary>
        /// Number of hours: default 24, on daylight saving day change can be 23 or 25
        /// </summary>
        public int? NHH { get; set; }

        /// <summary>
        /// Set to X on working pre-holiday days (e.g. all Fridays and December, 24th if occurs on Thursday)
        /// </summary>
        [StringBool()]
        public bool XPF { get; set; }
    }
}