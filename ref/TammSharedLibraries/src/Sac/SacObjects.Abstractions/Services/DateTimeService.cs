using System;
using System.Collections.Generic;

namespace SACObjects.Abstractions.Services;

public interface IDateTimeService
{
    /// <summary>
    /// Gets the server time zone
    /// </summary>
    /// <returns>
    /// A System.TimeZone object that represents the current local time zone
    /// </returns>
    TimeZone CurrentTimeZone { get; }

    /// <summary>
    /// Known Timezones
    /// </summary>
    IReadOnlyList<string> KnownTimeZones { get; }
}

public class DateTimeService : IDateTimeService
{
    private static readonly List<string> _knownTimeZones = new List<string>() { //L'asterisco indica una TimeZone che NON utilizza l'ora legale
                "Morocco Standard Time",             //0	  (UTC) Casablanca
                "UTC",                               //1	  (UTC) Coordinated Universal Time
                "GMT Standard Time",                 //2	  (UTC) Dublin, Edinburgh, Lisbon, London
                "Greenwich Standard Time",           //3	* (UTC) Monrovia, Reykjavik
                "W. Europe Standard Time",           //4	  (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
                "Central Europe Standard Time",      //5	  (UTC+01:00) Belgrade, Bratislava, Budapest, Ljubljana, Prague
                "Romance Standard Time",             //6	  (UTC+01:00) Brussels, Copenhagen, Madrid, Paris
                "Central European Standard Time",    //7	  (UTC+01:00) Sarajevo, Skopje, Warsaw, Zagreb
                "W. Central Africa Standard Time",   //8	* (UTC+01:00) West Central Africa
                "Namibia Standard Time",             //9	  (UTC+01:00) Windhoek
                "Jordan Standard Time",              //10	  (UTC+02:00) Amman
                "GTB Standard Time",                 //11	  (UTC+02:00) Athens, Bucharest
                "Middle East Standard Time",         //12	  (UTC+02:00) Beirut
                "Egypt Standard Time",               //13	  (UTC+02:00) Cairo
                "Syria Standard Time",               //14	  (UTC+02:00) Damascus
                "E. Europe Standard Time",           //15	  (UTC+02:00) E. Europe, Chisinau
                "South Africa Standard Time",        //16	* (UTC+02:00) Harare, Pretoria
                "FLE Standard Time",                 //17	  (UTC+02:00) Helsinki, Kyiv, Riga, Sofia, Tallinn, Vilnius
                "Turkey Standard Time",              //18	  (UTC+02:00) Istanbul
                "Israel Standard Time",              //19	  (UTC+02:00) Jerusalem
                "Kaliningrad Standard Time",         //20	  (UTC+02:00) Kaliningrad (RTZ 1)
                "Libya Standard Time",               //21	  (UTC+02:00) Tripoli
                "Arabic Standard Time",              //22	* (UTC+03:00) Baghdad
                "Arab Standard Time",                //23	* (UTC+03:00) Kuwait, Riyadh
                "Belarus Standard Time",             //24	  (UTC+03:00) Minsk
                "Russian Standard Time",             //25	  (UTC+03:00) Moscow, St. Petersburg, Volgograd (RTZ 2)
                "E. Africa Standard Time",           //26	* (UTC+03:00) Nairobi
                "Iran Standard Time",                //27	  (UTC+03:30) Tehran
                "Arabian Standard Time",             //28	* (UTC+04:00) Abu Dhabi, Muscat
                "Azerbaijan Standard Time",          //29	  (UTC+04:00) Baku
                "Russia Time Zone 3",                //30	  (UTC+04:00) Izhevsk, Samara (RTZ 3)
                "Mauritius Standard Time",           //31	* (UTC+04:00) Port Louis
                "Georgian Standard Time",            //32	* (UTC+04:00) Tbilisi
                "Caucasus Standard Time",            //33	  (UTC+04:00) Yerevan
                "Afghanistan Standard Time",         //34	* (UTC+04:30) Kabul
                "West Asia Standard Time",           //35	* (UTC+05:00) Ashgabat, Tashkent
                "Ekaterinburg Standard Time",        //36	  (UTC+05:00) Ekaterinburg (RTZ 4)
                "Pakistan Standard Time",            //37	* (UTC+05:00) Islamabad, Karachi
                "India Standard Time",               //38	* (UTC+05:30) Chennai, Kolkata, Mumbai, New Delhi
                "Sri Lanka Standard Time",           //39	* (UTC+05:30) Sri Jayawardenepura
                "Nepal Standard Time",               //40	* (UTC+05:45) Kathmandu
                "Central Asia Standard Time",        //41	* (UTC+06:00) Astana
                "Bangladesh Standard Time",          //42	* (UTC+06:00) Dhaka
                "N. Central Asia Standard Time",     //43	  (UTC+06:00) Novosibirsk (RTZ 5)
                "Myanmar Standard Time",             //44	* (UTC+06:30) Yangon (Rangoon)
                "SE Asia Standard Time",             //45	* (UTC+07:00) Bangkok, Hanoi, Jakarta
                "North Asia Standard Time",          //46	  (UTC+07:00) Krasnoyarsk (RTZ 6)
                "China Standard Time",               //47	* (UTC+08:00) Beijing, Chongqing, Hong Kong, Urumqi
                "North Asia East Standard Time",     //48	  (UTC+08:00) Irkutsk (RTZ 7)
                "Singapore Standard Time",           //49	* (UTC+08:00) Kuala Lumpur, Singapore
                "W. Australia Standard Time",        //50	* (UTC+08:00) Perth
                "Taipei Standard Time",              //51	* (UTC+08:00) Taipei
                "Ulaanbaatar Standard Time",         //52	* (UTC+08:00) Ulaanbaatar
                "Tokyo Standard Time",               //53	* (UTC+09:00) Osaka, Sapporo, Tokyo
                "Korea Standard Time",               //54	* (UTC+09:00) Seoul
                "Yakutsk Standard Time",             //55	  (UTC+09:00) Yakutsk (RTZ 8)
                "Cen. Australia Standard Time",      //56	  (UTC+09:30) Adelaide
                "AUS Central Standard Time",         //57	* (UTC+09:30) Darwin
                "E. Australia Standard Time",        //58	* (UTC+10:00) Brisbane
                "AUS Eastern Standard Time",         //59	  (UTC+10:00) Canberra, Melbourne, Sydney
                "West Pacific Standard Time",        //60	* (UTC+10:00) Guam, Port Moresby
                "Tasmania Standard Time",            //61	  (UTC+10:00) Hobart
                "Magadan Standard Time",             //62	* (UTC+10:00) Magadan
                "Vladivostok Standard Time",         //63	  (UTC+10:00) Vladivostok, Magadan (RTZ 9)
                "Russia Time Zone 10",               //64	  (UTC+11:00) Chokurdakh (RTZ 10)
                "Central Pacific Standard Time",     //65	* (UTC+11:00) Solomon Is., New Caledonia
                "Russia Time Zone 11",               //66	  (UTC+12:00) Anadyr, Petropavlovsk-Kamchatsky (RTZ 11)
                "New Zealand Standard Time",         //67	  (UTC+12:00) Auckland, Wellington
                "UTC+12",                            //68	* (UTC+12:00) Coordinated Universal Time+12
                "Fiji Standard Time",                //69	  (UTC+12:00) Fiji
                "Kamchatka Standard Time",           //70	  (UTC+12:00) Petropavlovsk-Kamchatsky - Old
                "Tonga Standard Time",               //71	* (UTC+13:00) Nuku'alofa
                "Samoa Standard Time",               //72	  (UTC+13:00) Samoa
                "Line Islands Standard Time",        //73	  (UTC+14:00) Kiritimati Island
                "Azores Standard Time",              //74	  (UTC-01:00) Azores
                "Cape Verde Standard Time",          //75	* (UTC-01:00) Cabo Verde Is.
                "UTC-02",                            //76	* (UTC-02:00) Coordinated Universal Time-02
                "Mid-Atlantic Standard Time",        //77	  (UTC-02:00) Mid-Atlantic - Old
                "E. South America Standard Time",    //78	  (UTC-03:00) Brasilia
                "Argentina Standard Time",           //79	* (UTC-03:00) Buenos Aires
                "SA Eastern Standard Time",          //80	* (UTC-03:00) Cayenne, Fortaleza
                "Greenland Standard Time",           //81	  (UTC-03:00) Greenland
                "Montevideo Standard Time",          //82	  (UTC-03:00) Montevideo
                "Bahia Standard Time",               //83	  (UTC-03:00) Salvador
                "Newfoundland Standard Time",        //84	  (UTC-03:30) Newfoundland
                "Paraguay Standard Time",            //85	  (UTC-04:00) Asuncion
                "Atlantic Standard Time",            //86	  (UTC-04:00) Atlantic Time (Canada)
                "Central Brazilian Standard Time",   //87	  (UTC-04:00) Cuiaba
                "SA Western Standard Time",          //88	* (UTC-04:00) Georgetown, La Paz, Manaus, San Juan
                "Pacific SA Standard Time",          //89	  (UTC-04:00) Santiago
                "Venezuela Standard Time",           //90	* (UTC-04:30) Caracas
                "SA Pacific Standard Time",          //91	* (UTC-05:00) Bogota, Lima, Quito, Rio Branco
                "Eastern Standard Time",             //92	  (UTC-05:00) Eastern Time (US & Canada)
                "US Eastern Standard Time",          //93	  (UTC-05:00) Indiana (East)
                "Central America Standard Time",     //94	* (UTC-06:00) Central America
                "Central Standard Time",             //95	  (UTC-06:00) Central Time (US & Canada)
                "Central Standard Time (Mexico)",    //96	  (UTC-06:00) Guadalajara, Mexico City, Monterrey
                "Canada Central Standard Time",      //97	* (UTC-06:00) Saskatchewan
                "US Mountain Standard Time",         //98	* (UTC-07:00) Arizona
                "Mountain Standard Time (Mexico)",   //99	  (UTC-07:00) Chihuahua, La Paz, Mazatlan
                "Mountain Standard Time",            //100	  (UTC-07:00) Mountain Time (US & Canada)
                "Pacific Standard Time (Mexico)",    //101	  (UTC-08:00) Baja California
                "Pacific Standard Time",             //102	  (UTC-08:00) Pacific Time (US & Canada)
                "Alaskan Standard Time",             //103	  (UTC-09:00) Alaska
                "Hawaiian Standard Time",            //104	* (UTC-10:00) Hawaii
                "UTC-11",                            //105	* (UTC-11:00) Coordinated Universal Time-11
                "Dateline Standard Time",            //106	* (UTC-12:00) International Date Line West

                //dal 107 al 138 aggiunti il 09-09-2020
                "Aleutian Standard Time",            //107    (UTC-10:00) Isole Aleutine
                "Marquesas Standard Time",           //108    (UTC-09:30) Isole Marquesas
                "UTC-09",                            //109    (UTC-09:00) Coordinated Universal Time-09
                "UTC-08",                            //110    (UTC-08:00) Coordinated Universal Time-08
                "Easter Island Standard Time",       //111    (UTC-06:00) Isola di Pasqua
                "Eastern Standard Time (Mexico)",    //112    (UTC-05:00) Chetumal
                "Haiti Standard Time",               //113    (UTC-05:00) Haiti
                "Cuba Standard Time",                //114    (UTC-05:00) L'Avana
                "Turks And Caicos Standard Time",    //115    (UTC-05:00) Turks e Caicos
                "Tocantins Standard Time",           //116    (UTC-03:00) Araguaina
                "Magallanes Standard Time",          //117    (UTC-03:00) Punta Arenas
                "Saint Pierre Standard Time",        //118    (UTC-03:00) Saint-Pierre e Miquelon
                "Sao Tome Standard Time",            //119    (UTC+00:00) Sao Tome
                "West Bank Standard Time",           //120    (UTC+02:00) Gaza, Hebron
                "Sudan Standard Time",               //121    (UTC+02:00) Khartoum
                "Astrakhan Standard Time",           //122    (UTC+04:00) Astrakhan, Ulyanovsk
                "Saratov Standard Time",             //123    (UTC+04:00) Saratov
                "Volgograd Standard Time",           //124    (UTC+04:00) Volgograd
                "Qyzylorda Standard Time",           //125    (UTC+05:00) Qyzylorda, Astana
                "Omsk Standard Time",                //126    (UTC+06:00) Omsk
                "Altai Standard Time",               //127    (UTC+07:00) Barnaul, Gorno-Altaysk
                "W. Mongolia Standard Time",         //128    (UTC+07:00) Hovd
                "Tomsk Standard Time",               //129    (UTC+07:00) Tomsk
                "Aus Central W. Standard Time",      //130    (UTC+08:45) Eucla
                "Transbaikal Standard Time",         //131    (UTC+09:00) Chita
                "North Korea Standard Time",         //132    (UTC+09:00) Pyongyang
                "Lord Howe Standard Time",           //133    (UTC+10:30) Isola di Lord Howe
                "Bougainville Standard Time",        //134    (UTC+11:00) Bougainville
                "Norfolk Standard Time",             //135    (UTC+11:00) Norfolk
                "Sakhalin Standard Time",            //136    (UTC+11:00) Sakhalin
                "Chatham Islands Standard Time",     //137    (UTC+12:45) Isole Chatham
                "UTC+13",                            //138    (UTC+13:00) Coordinated Universal Time+13
                //aggiornamento del 04-08-2025
                "Yukon Standard Time",               //139    (UTC-07:00) Yukon
                "South Sudan Standard Time",         //140    (UTC+02:00) Juba
        };

    /// <inheritdoc/>
    public IReadOnlyList<string> KnownTimeZones => _knownTimeZones;

    /// <inheritdoc/>
    public TimeZone CurrentTimeZone => TimeZone.CurrentTimeZone;
}
