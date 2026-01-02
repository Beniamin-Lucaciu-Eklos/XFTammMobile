using DBEnum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Core.UIHelpers
{
    public static class ItemsSourceHelper
    {
        public static TrnUIObservableCollection<KnownTimeZoneValue?> UITimezones()
        {
            TrnUIObservableCollection<KnownTimeZoneValue?> items = new TrnUIObservableCollection<KnownTimeZoneValue?>();

            items.Add(new TrnUIValue<KnownTimeZoneValue?>(null, string.Empty));
            DBEnum<KnownTimeZoneValue>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<NBIoTMode> UINBIoTModes()
        {
            TrnUIObservableCollection<NBIoTMode> items = new TrnUIObservableCollection<NBIoTMode>();

            //items.Add(new TrnUIValue<NBIoTMode>(0, string.Empty));
            DBEnum<NBIoTMode>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<PairingCommunicationModuleReading> UIPairingCommunicationModuleReadingItems()
        {
            TrnUIObservableCollection<PairingCommunicationModuleReading> items = new TrnUIObservableCollection<PairingCommunicationModuleReading>();

            DBEnum<PairingCommunicationModuleReading>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<PairingCommunicationModuleWriting> UIPairingCommunicationModuleWritingItems()
        {
            TrnUIObservableCollection<PairingCommunicationModuleWriting> items = new TrnUIObservableCollection<PairingCommunicationModuleWriting>();

            DBEnum<PairingCommunicationModuleWriting>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<PM1AffiliationModality?> UIAffiliationModalities()
        {
            TrnUIObservableCollection<PM1AffiliationModality?> modalities = new TrnUIObservableCollection<PM1AffiliationModality?>();
            modalities.Add(new TrnUIValue<PM1AffiliationModality?>(null, string.Empty));
            DBEnum<PM1AffiliationModality>.GetConstants().Each(x => modalities.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return modalities;
        }

        public static TrnUIObservableCollection<DeviceAssociationKind?> UIDeviceAssociationKinds(IEnumerable<DeviceAssociationKind> associationKinds)
        {
            TrnUIObservableCollection<DeviceAssociationKind?> modalities = new TrnUIObservableCollection<DeviceAssociationKind?>();
            modalities.Add(new TrnUIValue<DeviceAssociationKind?>(null, string.Empty));
            associationKinds.Each(x => modalities.Add(new TrnUIValue<DeviceAssociationKind?>(x, ResourcesHelper.GetLocalizedDBDescription(x))));

            return modalities;
        }

        public static TrnUIObservableCollection<DLMSPM1OrphanNetworkStatusMode> UIOrphanNetworkStatusModes()
        {
            TrnUIObservableCollection<DLMSPM1OrphanNetworkStatusMode> items = new TrnUIObservableCollection<DLMSPM1OrphanNetworkStatusMode>();

            DBEnum<DLMSPM1OrphanNetworkStatusMode>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static string FormatAsUITime(TimeSpan? value)
        {
            return value is not null ? value.Value.ToString(@"hh\:mm") : null;
        }

        public static string PackTimeHHmm(TimeSpan? value)
        {
            return PackTimeHHmm(value is not null ? DateTime.Now.Date.Add(value.Value) : (DateTime?)null);
        }

        public static string PackTimeHHmm(DateTime? value)
        {
            string hoursAndMinutes = value is not null ? value.Value.ToString("HHmm", CultureInfo.InvariantCulture) : null;
            return hoursAndMinutes;
        }

        public static List<TrnUIValue<TimeSpan?>> UIStartOfConventionalGasDays(TimeSpan? additionalEntry, IDeviceModel model)
        {
            List<TrnUIValue<TimeSpan?>> items = new List<TrnUIValue<TimeSpan?>>();

            Action<TimeSpan?, string> addUIStartOfConventionalGasDay = new Action<TimeSpan?, string>((ts, mask) =>
            {
                items.Add(new TrnUIValue<TimeSpan?>(ts, string.Format(mask, FormatAsUITime(ts))));
            });

            addUIStartOfConventionalGasDay(Constants.DefaultStartOfConventionalDay, "StartOfConventionalGasDayTimeOnlyMask".GetClientResource());
            addUIStartOfConventionalGasDay(TimeSpan.Zero, "StartOfConventionalGasDayTimeOnlyMask".GetClientResource());
            addUIStartOfConventionalGasDay(new TimeSpan(7, 0, 0), "StartOfConventionalGasDayTimeOnlyMask".GetClientResource());

            if (additionalEntry is not null && !items.Any(x => PackTimeHHmm(x.Value) == PackTimeHHmm(additionalEntry)))
            {
                addUIStartOfConventionalGasDay(additionalEntry, "StartOfConventionalGasDayForCustomMask".GetClientResource());
            }

            return items;
        }

        public static TrnUIObservableCollection<CommunicationType> UICommunicationTypes()
        {
            TrnUIObservableCollection<CommunicationType> items = new TrnUIObservableCollection<CommunicationType>();

            DBEnum<CommunicationType>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UIPushSchedulerSettingsYears()
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));
            items.Add(new TrnUIValue<uint?>(0, ResourcesHelper.GetResourceString("AllYears")));
            int todayYear = DateTime.Today.Year;
            items.Add(new TrnUIValue<uint?>((uint)DateTime.Today.Year, todayYear.ToString()));
            items.Add(new TrnUIValue<uint?>((uint)DateTime.Today.Year + 1, (todayYear + 1).ToString()));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UIPushSchedulerSettingsMonthNames()
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));
            items.Add(new TrnUIValue<uint?>(0, ResourcesHelper.GetResourceString("AllMonths")));
            items.Add(new TrnUIValue<uint?>(13, ResourcesHelper.GetResourceString("GeneralMonthSummerTimeStart")));
            items.Add(new TrnUIValue<uint?>(14, ResourcesHelper.GetResourceString("GeneralMonthEndOfSummerTime")));
            items.Add(new TrnUIValue<uint?>(1, ResourcesHelper.GetResourceString("GeneralMonthNameJanuary")));
            items.Add(new TrnUIValue<uint?>(2, ResourcesHelper.GetResourceString("GeneralMonthNameFebruary")));
            items.Add(new TrnUIValue<uint?>(3, ResourcesHelper.GetResourceString("GeneralMonthNameMarch")));
            items.Add(new TrnUIValue<uint?>(4, ResourcesHelper.GetResourceString("GeneralMonthNameApril")));
            items.Add(new TrnUIValue<uint?>(5, ResourcesHelper.GetResourceString("GeneralMonthNameMay")));
            items.Add(new TrnUIValue<uint?>(6, ResourcesHelper.GetResourceString("GeneralMonthNameJune")));
            items.Add(new TrnUIValue<uint?>(7, ResourcesHelper.GetResourceString("GeneralMonthNameJuly")));
            items.Add(new TrnUIValue<uint?>(8, ResourcesHelper.GetResourceString("GeneralMonthNameAugust")));
            items.Add(new TrnUIValue<uint?>(9, ResourcesHelper.GetResourceString("GeneralMonthNameSeptember")));
            items.Add(new TrnUIValue<uint?>(10, ResourcesHelper.GetResourceString("GeneralMonthNameOctober")));
            items.Add(new TrnUIValue<uint?>(11, ResourcesHelper.GetResourceString("GeneralMonthNameNovember")));
            items.Add(new TrnUIValue<uint?>(12, ResourcesHelper.GetResourceString("GeneralMonthNameDecember")));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UIPushSchedulerSettingsDaysInMonth()
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));
            items.Add(new TrnUIValue<uint?>(0, ResourcesHelper.GetResourceString("AllDays")));
            items.Add(new TrnUIValue<uint?>(32, ResourcesHelper.GetResourceString("PenultimateDayOfMonth")));
            items.Add(new TrnUIValue<uint?>(33, ResourcesHelper.GetResourceString("LastDayOfMonth")));

            Enumerable.Range(1, 31).Each(x => items.Add(new TrnUIValue<uint?>((uint)x, x.ToString())));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UIPushSchedulerSettingsDayOfWeekNames()
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));
            items.Add(new TrnUIValue<uint?>(0, ResourcesHelper.GetResourceString("AllDays")));

            items.Add(new TrnUIValue<uint?>(8, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromBeginningOfTheMonth")));
            items.Add(new TrnUIValue<uint?>(9, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromSecondDayOfTheMonth")));
            items.Add(new TrnUIValue<uint?>(10, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromThirdDayOfTheMonth")));

            items.Add(new TrnUIValue<uint?>(11, ResourcesHelper.GetResourceString("EndOfBillingPeriod")));
            items.Add(new TrnUIValue<uint?>(12, ResourcesHelper.GetResourceString("IntervalPeriod")));

            items.Add(new TrnUIValue<uint?>(1, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameMonday")));
            items.Add(new TrnUIValue<uint?>(2, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameTuesday")));
            items.Add(new TrnUIValue<uint?>(3, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameWednesday")));
            items.Add(new TrnUIValue<uint?>(4, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameThursday")));
            items.Add(new TrnUIValue<uint?>(5, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameFriday")));
            items.Add(new TrnUIValue<uint?>(6, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameSaturday")));
            items.Add(new TrnUIValue<uint?>(7, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameSunday")));

            return items;
        }

        public static TrnUIObservableCollection<byte?> UIManualCommunicationPushIndexes()
        {
            TrnUIObservableCollection<byte?> items = new TrnUIObservableCollection<byte?>();
            items.Add(new TrnUIValue<byte?>(null, string.Empty));
            items.Add(new TrnUIValue<byte?>(1, ResourcesHelper.GetResourceString("ManualCommunicationPushPush1")));
            items.Add(new TrnUIValue<byte?>(2, ResourcesHelper.GetResourceString("ManualCommunicationPushPush2")));
            items.Add(new TrnUIValue<byte?>(3, ResourcesHelper.GetResourceString("ManualCommunicationPushPush3")));
            items.Add(new TrnUIValue<byte?>(4, ResourcesHelper.GetResourceString("ManualCommunicationPushPush4")));

            return items;
        }

        public static TrnUIObservableCollection<int?> UICewePrometerPeriods()
        {
            TrnUIObservableCollection<int?> items = new TrnUIObservableCollection<int?>();
            items.Add(new TrnUIValue<int?>(null, string.Empty));
            items.Add(new TrnUIValue<int?>(60, "1"));
            items.Add(new TrnUIValue<int?>(120, "2"));
            items.Add(new TrnUIValue<int?>(180, "3"));
            items.Add(new TrnUIValue<int?>(240, "4"));
            items.Add(new TrnUIValue<int?>(300, "5"));
            items.Add(new TrnUIValue<int?>(600, "10"));
            items.Add(new TrnUIValue<int?>(900, "15"));
            items.Add(new TrnUIValue<int?>(1200, "20"));
            items.Add(new TrnUIValue<int?>(1800, "30"));
            items.Add(new TrnUIValue<int?>(3600, "60"));

            return items;
        }

        public static TrnUIObservableCollection<string> UICewePrometerChannelCounts()
        {
            TrnUIObservableCollection<string> items = new TrnUIObservableCollection<string>();
            items.Add(new TrnUIValue<string>(null, string.Empty));
            Enumerable.Range(1, 10).Each(x => items.Add(new TrnUIValue<string>($"{x}", $"{x}")));

            return items;
        }

        public static TrnUIObservableCollection<ChannelLogPhase?> UIChannelLogPhases()
        {
            TrnUIObservableCollection<ChannelLogPhase?> items = new TrnUIObservableCollection<ChannelLogPhase?>();
            items.Add(new TrnUIValue<ChannelLogPhase?>(null, string.Empty));
            DBEnum<ChannelLogPhase>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<DeviceMeasureKind?> UIChannelDeviceMeasureKinds()
        {
            TrnUIObservableCollection<DeviceMeasureKind?> items = new TrnUIObservableCollection<DeviceMeasureKind?>();
            items.Add(new TrnUIValue<DeviceMeasureKind?>(null, string.Empty));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ImportedActiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ImportedActiveEnergy)));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ExportedActiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ExportedActiveEnergy)));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ImportedReactiveInductiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ImportedReactiveInductiveEnergy)));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy)));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ExportedReactiveInductiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ExportedReactiveInductiveEnergy)));
            items.Add(new TrnUIValue<DeviceMeasureKind?>(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy, ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy)));

            return items;
        }

        public static TrnUIObservableCollection<ChannelLogValueType?> UIChannelLogValueTypes()
        {
            TrnUIObservableCollection<ChannelLogValueType?> items = new TrnUIObservableCollection<ChannelLogValueType?>();
            items.Add(new TrnUIValue<ChannelLogValueType?>(null, string.Empty));
            DBEnum<ChannelLogValueType>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UILoadProfilePeriods()
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));

            items.Add(new TrnUIValue<uint?>(0, "Devices_GME_LoadProfilePeriodNoRec".GetClientResource()));
            items.Add(new TrnUIValue<uint?>(300, "5"));
            items.Add(new TrnUIValue<uint?>(900, "15"));
            items.Add(new TrnUIValue<uint?>(1800, "30"));
            items.Add(new TrnUIValue<uint?>(3600, "60"));
            items.Add(new TrnUIValue<uint?>(86400, "Devices_GME_LoadProfilePeriod1Day".GetClientResource()));

            return items;
        }

        public static TrnUIObservableCollection<uint?> UILoadProfileObjects(int maximumLoadProfileObjects)
        {
            TrnUIObservableCollection<uint?> items = new TrnUIObservableCollection<uint?>();
            items.Add(new TrnUIValue<uint?>(null, string.Empty));
            Enumerable.Range(1, maximumLoadProfileObjects).Each(x => items.Add(new TrnUIValue<uint?>((uint)x, x.ToString())));

            return items;
        }

        public static TrnUIObservableCollection<CommunicationPriority?> UICommunicationPriorities()
        {
            TrnUIObservableCollection<CommunicationPriority?> items = new TrnUIObservableCollection<CommunicationPriority?>();

            items.Add(new TrnUIValue<CommunicationPriority?>(null, string.Empty));
            DBEnum<CommunicationPriority>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }

        public static TrnUIObservableCollection<byte?> UISacTestCommunicationModalitiesForWater()
        {
            TrnUIObservableCollection<byte?> items = new TrnUIObservableCollection<byte?>();
            items.Add(new TrnUIValue<byte?>(null, string.Empty));
            items.Add(new TrnUIValue<byte?>(1, ResourcesHelper.GetResourceString("ModalityLoRaWater")));
            items.Add(new TrnUIValue<byte?>(2, ResourcesHelper.GetResourceString("ModalityWMbusWater")));

            return items;
        }

#if DEBUG_TEST_FEATURES
        public static TrnUIObservableCollection<Debugging.TMDebugTarget> UIDebugTargets()
        {
            TrnUIObservableCollection<Debugging.TMDebugTarget> items = new TrnUIObservableCollection<Debugging.TMDebugTarget>();

            DBEnum<Debugging.TMDebugTarget>.GetConstants().Each(x => items.Add(x, x.ToString()));
            return items;
        }

        public static TrnUIObservableCollection<DeviceModelKind?> UIPreselectedModelKinds()
        {
            TrnUIObservableCollection<DeviceModelKind?> items = new TrnUIObservableCollection<DeviceModelKind?>();

            items.Add(new TrnUIValue<DeviceModelKind?>(null, string.Empty));
            DBEnum<DeviceModelKind>.GetConstants().Each(x => items.Add(x, x.ToString()));
            return items;
        }
#endif
        public static TrnUIObservableCollection<PhysicalChannel?> UIPhysicalChannels()
        {
            TrnUIObservableCollection<PhysicalChannel?> items = new TrnUIObservableCollection<PhysicalChannel?>();
            items.Add(new TrnUIValue<PhysicalChannel?>(null, string.Empty));
            DBEnum<PhysicalChannel>.GetConstants().Each(x => items.Add(x, ResourcesHelper.GetLocalizedDBDescription(x)));

            return items;
        }
    }
}
