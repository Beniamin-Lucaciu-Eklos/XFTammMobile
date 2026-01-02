using DBEnum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using TammMobile.Contracts.Attributes;

namespace TammMobile.Contracts
{
    public static class KnownTimeZoneId
    {
        public const string PacificSAStandardTimeId = "Pacific SA Standard Time";
        public const string GMTStandardTimeId = "GMT Standard Time";
        public const string WEuropeStandardTimeId = "W. Europe Standard Time";
        public const string FLEStandardTimeId = "FLE Standard Time";
        public const string RussianStandardTimeId = "Russian Standard Time";
        public const string IranStandardTimeId = "Iran Standard Time";
        public const string ChinaStandardTimeId = "China Standard Time";
        public const string SAWesternStandardTimeId = "SA Western Standard Time";
        public const string WestAsiaStandardTime = "West Asia Standard Time";
    }

    public enum KnownTimeZoneValues
    {
        [DBValue("056")]
        [DBTaggedDescription("056", KnownTimeZoneId.PacificSAStandardTimeId)]
        [DBTags("056")]
        [DBDescription("(UTC-04:00) Santiago")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(false)]
        PacificSAStandardTime,

        [DBValue("055")]
        [DBTaggedDescription("055", KnownTimeZoneId.SAWesternStandardTimeId)]
        [DBTags("055")]
        [DBDescription("(UTC-04:00) Georgetown, La Paz, Manaus, San Juan")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(false)]
        SAWesternStandardTime,

        [DBValue("085")]
        [DBTaggedDescription("085", KnownTimeZoneId.GMTStandardTimeId)]
        [DBTags("085")]
        [DBDescription("(UTC) Greenwich Mean Time: Dublin, Edinburgh, Lisbon, London")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        GMTStandardTime,

        [DBValue("110")]
        [DBTaggedDescription("110", KnownTimeZoneId.WEuropeStandardTimeId)]
        [DBTags("110")]
        [DBDescription("(UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        WEuropeStandardTime,

        [DBValue("125")]
        [DBTaggedDescription("125", KnownTimeZoneId.FLEStandardTimeId)]
        [DBTags("125")]
        [DBDescription("(UTC+02:00) Helsinki, Kiev, Riga, Sofia, Tallinn, Vilnius")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        FLEStandardTime,

        [DBValue("145")]
        [DBTaggedDescription("145", KnownTimeZoneId.RussianStandardTimeId)]
        [DBTags("145")]
        [DBDescription("Russian Standard Time (UTC+03:00) Moscow, St. Petersburg, Volgograd")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        RussianStandardTime,

        [DBValue("160")]
        [DBTaggedDescription("160", KnownTimeZoneId.IranStandardTimeId)]
        [DBTags("160")]
        [DBDescription("(UTC+03:30) Tehran")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(false)]
        IranStandardTime,

        [DBValue("185")]
        [DBTaggedDescription("185", KnownTimeZoneId.WestAsiaStandardTime)]
        [DBTags("185")]
        [DBDescription("(UTC + 05:00) Ashkhabat, Tashkent")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        WestAsiaStandardTime,

        [DBValue("210")]
        [DBTaggedDescription("210", KnownTimeZoneId.ChinaStandardTimeId)]
        [DBTags("210")]
        [DBDescription("(UTC+08:00) Beijing, Chongqing, Hong Kong SAR, Urumqi")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        ChinaStandardTime,
    }
}
