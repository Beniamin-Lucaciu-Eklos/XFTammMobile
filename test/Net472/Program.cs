using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;

namespace TammMobile.Tests
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            new TammMobile.Tests.Shared.Resources.ResourcesTester().ReorderResx();
            new TammMobile.Tests.Shared.Resources.ResourcesTester().ResxMismatch();
            new TammMobile.Tests.Shared.Resources.ResourcesTester().ResxDuplicates();

            //ShowStartAndEndDates();
            //global::Xamarin.Forms.Forms.Init(null);

            //Action<string> supportsDsl = knownTzi =>
            //{
            //    var tzi = TimeZoneInfo.FindSystemTimeZoneById(knownTzi);
            //    Console.WriteLine($"{knownTzi}: {tzi.SupportsDaylightSavingTime} - {tzi.GetAdjustmentRules().Count()}");
            //    Console.WriteLine("");

            //};

            //foreach (TimeZoneInfo z in TimeZoneInfo.GetSystemTimeZones())
            //{
            //    supportsDsl(z.Id);
            //}



            //supportsDsl(KnownTimeZoneId.HawaiianStandardTimeId);
            //supportsDsl(KnownTimeZoneId.AlaskanStandardTimeId);
            //supportsDsl(KnownTimeZoneId.PacificStandardTimeId);
            //supportsDsl(KnownTimeZoneId.MountainStandardTimeId);
            //supportsDsl(KnownTimeZoneId.CentralStandardTimeId);
            //supportsDsl(KnownTimeZoneId.EasternStandardTimeId);
            ////supportsDsl(KnownTimeZoneId.PacificSAStandardTimeId = "America/Santiago";
            ////supportsDsl(KnownTimeZoneId.WesternSAStandardTimeId = "America/LaPaz";
            //supportsDsl(KnownTimeZoneId.AtlanticStandardTimeId);
            //supportsDsl(KnownTimeZoneId.GMTStandardTimeId);
            //supportsDsl(KnownTimeZoneId.WEuropeStandardTimeId);
            //supportsDsl(KnownTimeZoneId.FLEStandardTimeId);
            //supportsDsl(KnownTimeZoneId.RussianStandardTimeId);
            //supportsDsl(KnownTimeZoneId.IranStandardTimeId);
            //supportsDsl(KnownTimeZoneId.AzerbaijanStandardTimeId);
            //supportsDsl(KnownTimeZoneId.WestAsiaStandardTimeId);
            //supportsDsl(KnownTimeZoneId.ChinaStandardTimeId);
            //supportsDsl(KnownTimeZoneId.CentralAsiaStandardTimeId);


            //KnownTimeZoneId
            //TrnDateTimeHelper.GetTimeZoneInfo(TrnTimeZone.AfghanistanStandardTime


            //await new ReadingsExportTester().ExportEventsToCsvAsync();

            //new LandisTester().GMESuperTest();
            //new LandisTester().ShortNameByFirmwareVersionWithSacXml();
            //new LandisTester().Test_LANDISGYRTotalizzatori();
            //await new LandisHistoricalTester().Landis_QuarterHour_ShouldSuccess();
            //new GMETester().ISKRA_Traces_ShouldSuccess();
            //new GMETester().ISKRA_Readout_ShouldSuccess();
            //new GMETester().Test_SIEMENS();
            //await new IECReadTester().TestReading();

            await Task.Delay(0);
        }

        private enum WeekOfMonth
        {
            First = 1,
            Second = 2,
            Third = 3,
            Fourth = 4,
            Last = 5,
        }

        private static void ShowStartAndEndDates()
        {
            // Get all time zones from system
            ReadOnlyCollection<TimeZoneInfo> timeZones = TimeZoneInfo.GetSystemTimeZones();
            string[] monthNames = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames;
            // Get each time zone
            foreach (TimeZoneInfo timeZone in timeZones)
            {
                TimeZoneInfo.AdjustmentRule[] adjustments = timeZone.GetAdjustmentRules();
                // Display message for time zones with no adjustments
                if (adjustments.Length == 0)
                {
                    Console.WriteLine("{0} has no adjustment rules", timeZone.StandardName);
                }
                else
                {
                    // Handle time zones with 1 or 2+ adjustments differently
                    bool showCount = false;
                    int ctr = 0;
                    string spacer = "";

                    Console.WriteLine("{0} Adjustment rules", timeZone.StandardName);
                    if (adjustments.Length > 1)
                    {
                        showCount = true;
                        spacer = "   ";
                    }
                    // Iterate adjustment rules
                    foreach (TimeZoneInfo.AdjustmentRule adjustment in adjustments)
                    {
                        if (showCount)
                        {
                            Console.WriteLine("   Adjustment rule #{0}", ctr + 1);
                            ctr++;
                        }
                        // Display general adjustment information
                        Console.WriteLine("{0}   Start Date: {1:D}", spacer, adjustment.DateStart);
                        Console.WriteLine("{0}   End Date: {1:D}", spacer, adjustment.DateEnd);
                        Console.WriteLine("{0}   Time Change: {1}:{2:00} hours", spacer,
                                          adjustment.DaylightDelta.Hours, adjustment.DaylightDelta.Minutes);
                        // Get transition start information
                        TimeZoneInfo.TransitionTime transitionStart = adjustment.DaylightTransitionStart;
                        Console.Write("{0}   Annual Start: ", spacer);
                        if (transitionStart.IsFixedDateRule)
                        {
                            Console.WriteLine("On {0} {1} at {2:t}",
                                              monthNames[transitionStart.Month - 1],
                                              transitionStart.Day,
                                              transitionStart.TimeOfDay);
                        }
                        else
                        {
                            Console.WriteLine("The {0} {1} of {2} at {3:t}",
                                              ((WeekOfMonth)transitionStart.Week).ToString(),
                                              transitionStart.DayOfWeek.ToString(),
                                              monthNames[transitionStart.Month - 1],
                                              transitionStart.TimeOfDay);
                        }
                        // Get transition end information
                        TimeZoneInfo.TransitionTime transitionEnd = adjustment.DaylightTransitionEnd;
                        Console.Write("{0}   Annual End: ", spacer);
                        if (transitionEnd.IsFixedDateRule)
                        {
                            Console.WriteLine("On {0} {1} at {2:t}",
                                              monthNames[transitionEnd.Month - 1],
                                              transitionEnd.Day,
                                              transitionEnd.TimeOfDay);
                        }
                        else
                        {
                            Console.WriteLine("The {0} {1} of {2} at {3:t}",
                                              ((WeekOfMonth)transitionEnd.Week).ToString(),
                                              transitionEnd.DayOfWeek.ToString(),
                                              monthNames[transitionEnd.Month - 1],
                                              transitionEnd.TimeOfDay);
                        }
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
