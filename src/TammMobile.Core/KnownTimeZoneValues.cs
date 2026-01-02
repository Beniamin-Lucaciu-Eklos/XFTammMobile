using DBEnum;
using TammMobile.Core.Attributes;

namespace TammMobile.Core
{
    public static class KnownTimeZoneId
    {
        public const string HawaiianStandardTimeId = "Hawaii";
        public const string AlaskanStandardTimeId = "Alaska";
        public const string PacificStandardTimeId = "America/Los Angeles";
        public const string MountainStandardTimeId = "America/Denver";
        public const string CentralStandardTimeId = "America/Chicago";
        public const string EasternStandardTimeId = "America/New York";
        public const string PacificSAStandardTimeId = "America/Santiago";
        public const string WesternSAStandardTimeId = "America/LaPaz";
        public const string AtlanticStandardTimeId = "Canada";
        public const string GMTStandardTimeId = "Europe/Dublin";
        public const string WEuropeStandardTimeId = "Europe/Amsterdam";
        public const string FLEStandardTimeId = "Europe/Helsinki";
        public const string RussianStandardTimeId = "Europe/Moscow";
        public const string IranStandardTimeId = "Asia/Tehran";
        public const string AzerbaijanStandardTimeId = "Baku";
        public const string WestAsiaStandardTimeId = "Asia/Tashkent";
        public const string ChinaStandardTimeId = "Asia/Hong_Kong";
        public const string CentralAsiaStandardTimeId = "Astana";
    }

    public enum KnownTimeZoneValue
    {
        [DBValue("030")]
        [DBTaggedDescription("030", KnownTimeZoneId.HawaiianStandardTimeId)]
        [DBTags("030")]
        [DBDescription("Hawaii")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(true)] //[TMBL-EMA] TRUE??
        [TimeZoneDeviation(-600)]
        HawaiianStandardTime,

        [DBValue("035")]
        [DBTaggedDescription("035", KnownTimeZoneId.AlaskanStandardTimeId)]
        [DBTags("035")]
        [DBDescription("Alaska")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-540)]
        AlaskanStandardTime,

        [DBValue("040")]
        [DBTaggedDescription("040", KnownTimeZoneId.PacificStandardTimeId)]
        [DBTags("040")]
        [DBDescription("America/Los Angeles")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-480)]
        PacificStandardTime,

        [DBValue("042")]
        [DBTaggedDescription("042", KnownTimeZoneId.MountainStandardTimeId)]
        [DBTags("042")]
        [DBDescription("America/Denver")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-420)]
        MountainStandardTime,

        [DBValue("044")]
        [DBTaggedDescription("044", KnownTimeZoneId.CentralStandardTimeId)]
        [DBTags("044")]
        [DBDescription("America/Chicago")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-360)]
        CentralStandardTime,

        [DBValue("050")]
        [DBTaggedDescription("050", KnownTimeZoneId.EasternStandardTimeId)]
        [DBTags("050")]
        [DBDescription("America/New York")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-300)]
        EasternStandardTime,

        [DBValue("055")]
        [DBTaggedDescription("055", KnownTimeZoneId.WesternSAStandardTimeId)]
        [DBTags("055")]
        [DBDescription("America/La_Paz")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(false)]
        [TimeZoneDeviation(-240)]
        WesternSAStandardTime,

        [DBValue("089")]
        [DBTaggedDescription("089", KnownTimeZoneId.PacificSAStandardTimeId)]
        [DBTags("089")]
        [DBDescription("America/Santiago")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(false)]
        [TimeZoneDeviation(-240)]
        PacificSAStandardTime,

        [DBValue("057")]
        [DBTaggedDescription("057", KnownTimeZoneId.AtlanticStandardTimeId)]
        [DBTags("057")]
        [DBDescription("Canada")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(-240)]
        AtlanticStandardTime,

        [DBValue("085")]
        [DBTaggedDescription("085", KnownTimeZoneId.GMTStandardTimeId)]
        [DBTags("085")]
        [DBDescription("Europe/Dublin")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(0)]
        GMTStandardTime,

        [DBValue("110")]
        [DBTaggedDescription("110", KnownTimeZoneId.WEuropeStandardTimeId)]
        [DBTags("110")]
        [DBDescription("Europe/Amsterdam")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(60)]
        WEuropeStandardTime,

        [DBValue("125")]
        [DBTaggedDescription("125", KnownTimeZoneId.FLEStandardTimeId)]
        [DBTags("125")]
        [DBDescription("Europe/Helsinki")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(120)]
        FLEStandardTime,

        [DBValue("145")]
        [DBTaggedDescription("145", KnownTimeZoneId.RussianStandardTimeId)]
        [DBTags("145")]
        [DBDescription("Europe/Moscow")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(180)]
        RussianStandardTime,

        [DBValue("160")]
        [DBTaggedDescription("160", KnownTimeZoneId.IranStandardTimeId)]
        [DBTags("160")]
        [DBDescription("Asia/Tehran")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(210)]
        IranStandardTime,

        [DBValue("170")]
        [DBTaggedDescription("170", KnownTimeZoneId.AzerbaijanStandardTimeId)]
        [DBTags("170")]
        [DBDescription("Baku")]
        [SupportDLS(true)]
        [SupportDLSBeginEndSettings(true)]
        [TimeZoneDeviation(240)]
        AzerbaijanStandardTime,

        [DBValue("185")]
        [DBTaggedDescription("185", KnownTimeZoneId.WestAsiaStandardTimeId)]
        [DBTags("185")]
        [DBDescription("Asia/Tashkent")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        [TimeZoneDeviation(300)]
        WestAsiaStandardTime,

        [DBValue("200")]
        [DBTaggedDescription("200", KnownTimeZoneId.CentralAsiaStandardTimeId)]
        [DBTags("200")]
        [DBDescription("Astana")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        [TimeZoneDeviation(360)]
        CentralAsiaStandardTime,

        [DBValue("210")]
        [DBTaggedDescription("210", KnownTimeZoneId.ChinaStandardTimeId)]
        [DBTags("210")]
        [DBDescription("Asia/Hong_Kong")]
        [SupportDLS(false)]
        [SupportDLSBeginEndSettings(false)]
        [TimeZoneDeviation(480)]
        ChinaStandardTime,
    }
}
