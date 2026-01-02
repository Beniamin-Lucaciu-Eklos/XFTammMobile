using System;

namespace TammMobile.Core
{
    public static class Constants
    {
        public static readonly TimeSpan DefaultStartOfConventionalDay = new TimeSpan(6, 0, 0);
        public const int DefaultStartOfConventionalDayHours = 6;

        public static readonly DateTime GenesisDateTime = new DateTime(2012, 1, 1);
        public static readonly DateTime MetersitDomusNextGenesisDateTime = new DateTime(2010, 1, 1);
        public static readonly DateTime SamgasWithDigicomFwGenesisDateTime = new DateTime(2012, 1, 1);
        public static readonly DateTime SamgasWithFiorentiniFwGenesisDateTime = new DateTime(2015, 1, 1);
        public static readonly DateTime SamgasAllFwGenesisDateTime = new DateTime(2015, 1, 1);
        public static readonly DateTime JanzGenesisDateTime = new DateTime(2015, 1, 1);
        public static readonly DateTime FiorentiniAllFwGenesisDateTime = new DateTime(2018, 1, 1);

        public const int AuthorityCodeMaxLength = 25;
        public const int ClientNumberMaxLength = 14;
        public const int CustomerCodeMaxLength = 4;

        public const int MaxDeviceDateTimeDeviationMinutes = 60;
        public static readonly TimeSpan DefaultCancelOverallTimeout = TimeSpan.FromMilliseconds(8000);
    }
}
