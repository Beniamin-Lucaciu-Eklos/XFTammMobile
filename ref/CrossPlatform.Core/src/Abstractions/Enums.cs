using DBEnum;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Application kind
    /// </summary>
    public enum TrnApplicationKind
    {
        [DBValue("D")]
        Desktop,
        [DBValue("W")]
        Web,
        [DBValue("M")]
        Mobile
    }

    public enum TrnTimeZone
    {
        [DBValue("-1")] // Undefined
        [DBDescription("Undefined")]
        Undefined,
        [DBValue("0")] // (UTC) Casablanca
        [DBDescription("Morocco Standard Time")]
        MoroccoStandardTime,
        [DBValue("1")] // (UTC) Coordinated Universal Time
        [DBDescription("UTC")]
        UTC,
        [DBValue("2")] // (UTC) Dublin, Edinburgh, Lisbon, London
        [DBDescription("GMT Standard Time")]
        GMTStandardTime,
        [DBValue("3")] // (UTC) Monrovia, Reykjavik
        [DBDescription("Greenwich Standard Time")]
        GreenwichStandardTime,
        [DBValue("4")] // (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
        [DBDescription("W. Europe Standard Time")]
        WestEuropeStandardTime,
        [DBValue("5")] // (UTC+01:00) Belgrade, Bratislava, Budapest, Ljubljana, Prague
        [DBDescription("Central Europe Standard Time")]
        CentralEuropeStandardTime,
        [DBValue("6")] // (UTC+01:00) Brussels, Copenhagen, Madrid, Paris
        [DBDescription("Romance Standard Time")]
        RomanceStandardTime,
        [DBValue("7")] // (UTC+01:00) Sarajevo, Skopje, Warsaw, Zagreb
        [DBDescription("Central European Standard Time")]
        CentralEuropeanStandardTime,
        [DBValue("8")] // (UTC+01:00) West Central Africa
        [DBDescription("W. Central Africa Standard Time")]
        WestCentralAfricaStandardTime,
        [DBValue("9")] // (UTC+01:00) Windhoek
        [DBDescription("Namibia Standard Time")]
        NamibiaStandardTime,
        [DBValue("10")] // (UTC+02:00) Amman
        [DBDescription("Jordan Standard Time")]
        JordanStandardTime,
        [DBValue("11")] // (UTC+02:00) Athens, Bucharest
        [DBDescription("GTB Standard Time")]
        GTBStandardTime,
        [DBValue("12")] // (UTC+02:00) Beirut
        [DBDescription("Middle East Standard Time")]
        MiddleEastStandardTime,
        [DBValue("13")] // (UTC+02:00) Cairo
        [DBDescription("Egypt Standard Time")]
        EgyptStandardTime,
        [DBValue("14")] // (UTC+02:00) Damascus
        [DBDescription("Syria Standard Time")]
        SyriaStandardTime,
        [DBValue("15")] // (UTC+02:00) E. Europe
        [DBDescription("E. Europe Standard Time")]
        EastEuropeStandardTime,
        [DBValue("16")] // (UTC+02:00) Harare, Pretoria
        [DBDescription("South Africa Standard Time")]
        SouthAfricaStandardTime,
        [DBValue("17")] // (UTC+02:00) Helsinki, Kyiv, Riga, Sofia, Tallinn, Vilnius
        [DBDescription("FLE Standard Time")]
        FLEStandardTime,
        [DBValue("18")] // (UTC+02:00) Istanbul
        [DBDescription("Turkey Standard Time")]
        TurkeyStandardTime,
        [DBValue("19")] // (UTC+02:00) Jerusalem
        [DBDescription("Israel Standard Time")]
        IsraelStandardTime,
        [DBValue("20")] // (UTC+02:00) Kaliningrad (RTZ 1)
        [DBDescription("Kaliningrad Standard Time")]
        KaliningradStandardTime,
        [DBValue("21")] // (UTC+02:00) Tripoli
        [DBDescription("Libya Standard Time")]
        LibyaStandardTime,
        [DBValue("22")] // (UTC+03:00) Baghdad
        [DBDescription("Arabic Standard Time")]
        ArabicStandardTime,
        [DBValue("23")] // (UTC+03:00) Kuwait, Riyadh
        [DBDescription("Arab Standard Time")]
        ArabStandardTime,
        [DBValue("24")] // (UTC+03:00) Minsk
        [DBDescription("Belarus Standard Time")]
        BelarusStandardTime,
        [DBValue("25")] // (UTC+03:00) Moscow, St. Petersburg, Volgograd (RTZ 2)
        [DBDescription("Russian Standard Time")]
        RussianStandardTime,
        [DBValue("26")] // (UTC+03:00) Nairobi
        [DBDescription("E. Africa Standard Time")]
        EastAfricaStandardTime,
        [DBValue("27")] // (UTC+03:30) Tehran
        [DBDescription("Iran Standard Time")]
        IranStandardTime,
        [DBValue("28")] // (UTC+04:00) Abu Dhabi, Muscat
        [DBDescription("Arabian Standard Time")]
        ArabianStandardTime,
        [DBValue("29")] // (UTC+04:00) Baku
        [DBDescription("Azerbaijan Standard Time")]
        AzerbaijanStandardTime,
        [DBValue("30")] // (UTC+04:00) Izhevsk, Samara (RTZ 3)
        [DBDescription("Russia Time Zone 3")]
        RussiaTimeZone3,
        [DBValue("31")] // (UTC+04:00) Port Louis
        [DBDescription("Mauritius Standard Time")]
        MauritiusStandardTime,
        [DBValue("32")] // (UTC+04:00) Tbilisi
        [DBDescription("Georgian Standard Time")]
        GeorgianStandardTime,
        [DBValue("33")] // (UTC+04:00) Yerevan
        [DBDescription("Caucasus Standard Time")]
        CaucasusStandardTime,
        [DBValue("34")] // (UTC+04:30) Kabul
        [DBDescription("Afghanistan Standard Time")]
        AfghanistanStandardTime,
        [DBValue("35")] // (UTC+05:00) Ashgabat, Tashkent
        [DBDescription("West Asia Standard Time")]
        WestAsiaStandardTime,
        [DBValue("36")] // (UTC+05:00) Ekaterinburg (RTZ 4)
        [DBDescription("Ekaterinburg Standard Time")]
        EkaterinburgStandardTime,
        [DBValue("37")] // (UTC+05:00) Islamabad, Karachi
        [DBDescription("Pakistan Standard Time")]
        PakistanStandardTime,
        [DBValue("38")] // (UTC+05:30) Chennai, Kolkata, Mumbai, New Delhi
        [DBDescription("India Standard Time")]
        IndiaStandardTime,
        [DBValue("39")] // (UTC+05:30) Sri Jayawardenepura
        [DBDescription("Sri Lanka Standard Time")]
        SriLankaStandardTime,
        [DBValue("40")] // (UTC+05:45) Kathmandu
        [DBDescription("Nepal Standard Time")]
        NepalStandardTime,
        [DBValue("41")] // (UTC+06:00) Astana
        [DBDescription("Central Asia Standard Time")]
        CentralAsiaStandardTime,
        [DBValue("42")] // (UTC+06:00) Dhaka
        [DBDescription("Bangladesh Standard Time")]
        BangladeshStandardTime,
        [DBValue("43")] // (UTC+06:00) Novosibirsk (RTZ 5)
        [DBDescription("N. Central Asia Standard Time")]
        NorthCentralAsiaStandardTime,
        [DBValue("44")] // (UTC+06:30) Yangon (Rangoon)
        [DBDescription("Myanmar Standard Time")]
        MyanmarStandardTime,
        [DBValue("45")] // (UTC+07:00) Bangkok, Hanoi, Jakarta
        [DBDescription("SE Asia Standard Time")]
        SEAsiaStandardTime,
        [DBValue("46")] // (UTC+07:00) Krasnoyarsk (RTZ 6)
        [DBDescription("North Asia Standard Time")]
        NorthAsiaStandardTime,
        [DBValue("47")] // (UTC+08:00) Beijing, Chongqing, Hong Kong, Urumqi
        [DBDescription("China Standard Time")]
        ChinaStandardTime,
        [DBValue("48")] // (UTC+08:00) Irkutsk (RTZ 7)
        [DBDescription("North Asia East Standard Time")]
        NorthAsiaEastStandardTime,
        [DBValue("49")] // (UTC+08:00) Kuala Lumpur, Singapore
        [DBDescription("Singapore Standard Time")]
        SingaporeStandardTime,
        [DBValue("50")] // (UTC+08:00) Perth
        [DBDescription("W. Australia Standard Time")]
        WestAustraliaStandardTime,
        [DBValue("51")] // (UTC+08:00) Taipei
        [DBDescription("Taipei Standard Time")]
        TaipeiStandardTime,
        [DBValue("52")] // (UTC+08:00) Ulaanbaatar
        [DBDescription("Ulaanbaatar Standard Time")]
        UlaanbaatarStandardTime,
        [DBValue("53")] // (UTC+09:00) Osaka, Sapporo, Tokyo
        [DBDescription("Tokyo Standard Time")]
        TokyoStandardTime,
        [DBValue("54")] // (UTC+09:00) Seoul
        [DBDescription("Korea Standard Time")]
        KoreaStandardTime,
        [DBValue("55")] // (UTC+09:00) Yakutsk (RTZ 8)
        [DBDescription("Yakutsk Standard Time")]
        YakutskStandardTime,
        [DBValue("56")] // (UTC+09:30) Adelaide
        [DBDescription("Cen. Australia Standard Time")]
        CentralAustraliaStandardTime,
        [DBValue("57")] // (UTC+09:30) Darwin
        [DBDescription("AUS Central Standard Time")]
        AUSCentralStandardTime,
        [DBValue("58")] // (UTC+10:00) Brisbane
        [DBDescription("E. Australia Standard Time")]
        EastAustraliaStandardTime,
        [DBValue("59")] // (UTC+10:00) Canberra, Melbourne, Sydney
        [DBDescription("AUS Eastern Standard Time")]
        AUSEasternStandardTime,
        [DBValue("60")] // (UTC+10:00) Guam, Port Moresby
        [DBDescription("West Pacific Standard Time")]
        WestPacificStandardTime,
        [DBValue("61")] // (UTC+10:00) Hobart
        [DBDescription("Tasmania Standard Time")]
        TasmaniaStandardTime,
        [DBValue("62")] // (UTC+10:00) Magadan
        [DBDescription("Magadan Standard Time")]
        MagadanStandardTime,
        [DBValue("63")] // (UTC+10:00) Vladivostok, Magadan (RTZ 9)
        [DBDescription("Vladivostok Standard Time")]
        VladivostokStandardTime,
        [DBValue("64")] // (UTC+11:00) Chokurdakh (RTZ 10)
        [DBDescription("Russia Time Zone 10")]
        RussiaTimeZone10,
        [DBValue("65")] // (UTC+11:00) Solomon Is., New Caledonia
        [DBDescription("Central Pacific Standard Time")]
        CentralPacificStandardTime,
        [DBValue("66")] // (UTC+12:00) Anadyr, Petropavlovsk-Kamchatsky (RTZ 11)
        [DBDescription("Russia Time Zone 11")]
        RussiaTimeZone11,
        [DBValue("67")] // (UTC+12:00) Auckland, Wellington
        [DBDescription("New Zealand Standard Time")]
        NewZealandStandardTime,
        [DBValue("68")] // (UTC+12:00) Coordinated Universal Time+12
        [DBDescription("UTC+12")]
        UTCplus12,
        [DBValue("69")] // (UTC+12:00) Fiji
        [DBDescription("Fiji Standard Time")]
        FijiStandardTime,
        [DBValue("70")] // (UTC+12:00) Petropavlovsk-Kamchatsky - Old
        [DBDescription("Kamchatka Standard Time")]
        KamchatkaStandardTime,
        [DBValue("71")] // (UTC+13:00) Nuku'alofa
        [DBDescription("Tonga Standard Time")]
        TongaStandardTime,
        [DBValue("72")] // (UTC+13:00) Samoa
        [DBDescription("Samoa Standard Time")]
        SamoaStandardTime,
        [DBValue("73")] // (UTC+14:00) Kiritimati Island
        [DBDescription("Line Islands Standard Time")]
        LineIslandsStandardTime,
        [DBValue("74")] // (UTC-01:00) Azores
        [DBDescription("Azores Standard Time")]
        AzoresStandardTime,
        [DBValue("75")] // (UTC-01:00) Cabo Verde Is.
        [DBDescription("Cape Verde Standard Time")]
        CapeVerdeStandardTime,
        [DBValue("76")] // (UTC-02:00) Coordinated Universal Time-02
        [DBDescription("UTC-02")]
        UTCminus02,
        [DBValue("77")] // (UTC-02:00) Mid-Atlantic - Old
        [DBDescription("Mid-Atlantic Standard Time")]
        MidAtlanticStandardTime,
        [DBValue("78")] // (UTC-03:00) Brasilia
        [DBDescription("E. South America Standard Time")]
        EastSouthAmericaStandardTime,
        [DBValue("79")] // (UTC-03:00) Buenos Aires
        [DBDescription("Argentina Standard Time")]
        ArgentinaStandardTime,
        [DBValue("80")] // (UTC-03:00) Cayenne, Fortaleza
        [DBDescription("SA Eastern Standard Time")]
        SAEasternStandardTime,
        [DBValue("81")] // (UTC-03:00) Greenland
        [DBDescription("Greenland Standard Time")]
        GreenlandStandardTime,
        [DBValue("82")] // (UTC-03:00) Montevideo
        [DBDescription("Montevideo Standard Time")]
        MontevideoStandardTime,
        [DBValue("83")] // (UTC-03:00) Salvador
        [DBDescription("Bahia Standard Time")]
        BahiaStandardTime,
        [DBValue("84")] // (UTC-03:30) Newfoundland
        [DBDescription("Newfoundland Standard Time")]
        NewfoundlandStandardTime,
        [DBValue("85")] // (UTC-04:00) Asuncion
        [DBDescription("Paraguay Standard Time")]
        ParaguayStandardTime,
        [DBValue("86")] // (UTC-04:00) Atlantic Time (Canada)
        [DBDescription("Atlantic Standard Time")]
        AtlanticStandardTime,
        [DBValue("87")] // (UTC-04:00) Cuiaba
        [DBDescription("Central Brazilian Standard Time")]
        CentralBrazilianStandardTime,
        [DBValue("88")] // (UTC-04:00) Georgetown, La Paz, Manaus, San Juan
        [DBDescription("SA Western Standard Time")]
        SAWesternStandardTime,
        [DBValue("89")] // (UTC-04:00) Santiago
        [DBDescription("Pacific SA Standard Time")]
        PacificSAStandardTime,
        [DBValue("90")] // (UTC-04:30) Caracas
        [DBDescription("Venezuela Standard Time")]
        VenezuelaStandardTime,
        [DBValue("91")] // (UTC-05:00) Bogota, Lima, Quito, Rio Branco
        [DBDescription("SA Pacific Standard Time")]
        SAPacificStandardTime,
        [DBValue("92")] // (UTC-05:00) Eastern Time (US & Canada)
        [DBDescription("Eastern Standard Time")]
        EasternStandardTime,
        [DBValue("93")] // (UTC-05:00) Indiana (East)
        [DBDescription("US Eastern Standard Time")]
        USEasternStandardTime,
        [DBValue("94")] // (UTC-06:00) Central America
        [DBDescription("Central America Standard Time")]
        CentralAmericaStandardTime,
        [DBValue("95")] // (UTC-06:00) Central Time (US & Canada)
        [DBDescription("Central Standard Time")]
        CentralStandardTime,
        [DBValue("96")] // (UTC-06:00) Guadalajara, Mexico City, Monterrey
        [DBDescription("Central Standard Time (Mexico)")]
        CentralStandardTimeMexico,
        [DBValue("97")] // (UTC-06:00) Saskatchewan
        [DBDescription("Canada Central Standard Time")]
        CanadaCentralStandardTime,
        [DBValue("98")] // (UTC-07:00) Arizona
        [DBDescription("US Mountain Standard Time")]
        USMountainStandardTime,
        [DBValue("99")] // (UTC-07:00) Chihuahua, La Paz, Mazatlan
        [DBDescription("Mountain Standard Time (Mexico)")]
        MountainStandardTimeMexico,
        [DBValue("100")] // (UTC-07:00) Mountain Time (US & Canada)
        [DBDescription("Mountain Standard Time")]
        MountainStandardTime,
        [DBValue("101")] // (UTC-08:00) Baja California
        [DBDescription("Pacific Standard Time (Mexico)")]
        PacificStandardTimeMexico,
        [DBValue("102")] // (UTC-08:00) Pacific Time (US & Canada)
        [DBDescription("Pacific Standard Time")]
        PacificStandardTime,
        [DBValue("103")] // (UTC-09:00) Alaska
        [DBDescription("Alaskan Standard Time")]
        AlaskanStandardTime,
        [DBValue("104")] // (UTC-10:00) Hawaii
        [DBDescription("Hawaiian Standard Time")]
        HawaiianStandardTime,
        [DBValue("105")] // (UTC-11:00) Coordinated Universal Time-11
        [DBDescription("UTC-11")]
        UTCminus11,
        [DBValue("106")] // (UTC-12:00) International Date Line West
        [DBDescription("Dateline Standard Time")]
        DatelineStandardTime,
        [DBValue("107")] // (UTC-10:00) Isole Aleutine
        [DBDescription("Aleutian Standard Time")]
        AleutianStandardTime,
        [DBValue("108")] // (UTC-09:30) Isole Marquesas
        [DBDescription("Marquesas Standard Time")]
        MarquesasStandardTime,
        [DBValue("109")] // (UTC-09:00) Coordinated Universal Time-09
        [DBDescription("UTC-09")]
        UTCminus09,
        [DBValue("110")] // (UTC-08:00) Coordinated Universal Time-08
        [DBDescription("UTC-08")]
        UTCminus08,
        [DBValue("111")] // (UTC-06:00) Isola di Pasqua
        [DBDescription("Easter Island Standard Time")]
        EasterIslandStandardTime,
        [DBValue("112")] // (UTC-05:00) Chetumal
        [DBDescription("Eastern Standard Time (Mexico)")]
        EasternStandardTimeMexico,
        [DBValue("113")] // (UTC-05:00) Haiti
        [DBDescription("Haiti Standard Time")]
        HaitiStandardTime,
        [DBValue("114")] // (UTC-05:00) L'Avana
        [DBDescription("Cuba Standard Time")]
        CubaStandardTime,
        [DBValue("115")] // (UTC-05:00) Turks e Caicos
        [DBDescription("Turks And Caicos Standard Time")]
        TurksAndCaicosStandardTime,
        [DBValue("116")] // (UTC-03:00) Araguaina
        [DBDescription("Tocantins Standard Time")]
        TocantinsStandardTime,
        [DBValue("117")] // (UTC-03:00) Punta Arenas
        [DBDescription("Magallanes Standard Time")]
        MagallanesStandardTime,
        [DBValue("118")] // (UTC-03:00) Saint-Pierre & Miquelon
        [DBDescription("Saint Pierre Standard Time")]
        SaintPierreStandardTime,
        [DBValue("119")] // (UTC+00:00) Sao Tome
        [DBDescription("Sao Tome Standard Time")]
        SaoTomeStandardTime,
        [DBValue("120")] // (UTC+02:00) Gaza, Hebron
        [DBDescription("West Bank Standard Time")]
        WestBankStandardTime,
        [DBValue("121")] // (UTC+02:00) Khartoum
        [DBDescription("Sudan Standard Time")]
        SudanStandardTime,
        [DBValue("122")] // (UTC+04:00) Astrakhan, Ulyanovsk
        [DBDescription("Astrakhan Standard Time")]
        AstrakhanStandardTime,
        [DBValue("123")] // (UTC+04:00) Saratov
        [DBDescription("Saratov Standard Time")]
        SaratovStandardTime,
        [DBValue("124")] // (UTC+04:00) Volgograd
        [DBDescription("Volgograd Standard Time")]
        VolgogradStandardTime,
        [DBValue("125")] // (UTC+05:00) Qyzylorda
        [DBDescription("Qyzylorda Standard Time")]
        QyzylordaStandardTime,
        [DBValue("126")] // (UTC+06:00) Omsk
        [DBDescription("Omsk Standard Time")]
        OmskStandardTime,
        [DBValue("127")] // (UTC+07:00) Barnaul, Gorno-Altaysk
        [DBDescription("Altai Standard Time")]
        AltaiStandardTime,
        [DBValue("128")] // (UTC+07:00) Hovd
        [DBDescription("W. Mongolia Standard Time")]
        WestMongoliaStandardTime,
        [DBValue("129")] // (UTC+07:00) Tomsk
        [DBDescription("Tomsk Standard Time")]
        TomskStandardTime,
        [DBValue("130")] // (UTC+08:45) Eucla
        [DBDescription("Aus Central W. Standard Time")]
        AusCentralWestStandardTime,
        [DBValue("131")] // (UTC+09:00) Chita
        [DBDescription("Transbaikal Standard Time")]
        TransbaikalStandardTime,
        [DBValue("132")] // (UTC+09:00) Pyongyang
        [DBDescription("North Korea Standard Time")]
        NorthKoreaStandardTime,
        [DBValue("133")] // (UTC+10:30) Isola di Lord Howe
        [DBDescription("Lord Howe Standard Time")]
        LordHoweStandardTime,
        [DBValue("134")] // (UTC+11:00) Bougainville
        [DBDescription("Bougainville Standard Time")]
        BougainvilleStandardTime,
        [DBValue("135")] // (UTC+11:00) Norfolk
        [DBDescription("Norfolk Standard Time")]
        NorfolkStandardTime,
        [DBValue("136")] // (UTC+11:00) Sakhalin
        [DBDescription("Sakhalin Standard Time")]
        SakhalinStandardTime,
        [DBValue("137")] // (UTC+12:45) Isole Chatham
        [DBDescription("Chatham Islands Standard Time")]
        ChathamIslandsStandardTime,
        [DBValue("138")] // (UTC+13:00) Coordinated Universal Time+13
        [DBDescription("UTC+13")]
        UTCplus13,
    }

    public enum TrnDaylightSavingTime
    {
        [DBValue("D")]
        Disabled,
        /// <summary>
        /// Rule EU: ftp://ftp.iana.org/tz/data/europe
        /// </summary>
        [DBValue("E")]
        Europe
    }

    public enum TrnAuthenticationKind
    {
        Form,
        ActiveDirectory
    }

    public enum TrnLoginResult
    {
        Success = 0,
        Failed = 1,
        Disabled = 2,
        NotAllowed = 3,
        PasswordExpired = 4,
        SuccessAndMustChangePassword = 5,
        SuccessAndAskChangePassword = 6
    }
}