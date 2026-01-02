using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles
{
    public static class QuarterHourLoadProfileV1MappingHelper
    {
        private const int LoadProfileMaxLength = 100;

        private const int N_SAMPLES_PERDAY = 96;

        public static MonthlyLoadProfileAggregatedV1 MapMonthlyLoadProfileV1(MdmServiceKind service, uint version, M_ILPQMonthlyGrouped ilpqMGrouped, DateTime searchDate, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            MonthlyLoadProfileAggregatedV1 dto = new MonthlyLoadProfileAggregatedV1();

            dto.Id = null; //TODO: CODUTE;FROM of search;TO of search;TYPQ
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = ilpqMGrouped.CODUTE;
            dto.SupplyPointCustomer = ilpqMGrouped.DUT;
            dto.DeviceSerialNumber = ilpqMGrouped.CODMSE;
            dto.Granularity = ilpqMGrouped.GRAN.Wrap(context);
            dto.DateFrom = from;
            dto.DateTo = to;
            dto.SizeClass = SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(ilpqMGrouped.SIZE_CLASS).Wrap(context);
            dto.PhysicalQuantityCode = MapLoadProfileMeasureTypeCode(measureType);
            dto.PhysicalQuantityDescription = MapLoadProfileMeasureTypeDescription(measureType, context);
            dto.UnitOfMeasurement = MapMdmUnitOfMeasurement(measureType).Wrap(context);
            dto.LatestTimestamp = ilpqMGrouped.DTMAX;
            dto.Status = ilpqMGrouped.MSE_FMS.Wrap(context);
            dto.MonthlyValue1 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY01, from, ilpqMGrouped.NCO01, ilpqMGrouped.NCK01, ilpqMGrouped.NCG01, ilpqMGrouped.NCE01, context);
            dto.MonthlyValue2 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY02, from.AddMonths(1), ilpqMGrouped.NCO02, ilpqMGrouped.NCK02, ilpqMGrouped.NCG02, ilpqMGrouped.NCE02, context);
            dto.MonthlyValue3 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY03, from.AddMonths(2), ilpqMGrouped.NCO03, ilpqMGrouped.NCK03, ilpqMGrouped.NCG03, ilpqMGrouped.NCE03, context);
            dto.MonthlyValue4 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY04, from.AddMonths(3), ilpqMGrouped.NCO04, ilpqMGrouped.NCK04, ilpqMGrouped.NCG04, ilpqMGrouped.NCE04, context);
            dto.MonthlyValue5 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY05, from.AddMonths(4), ilpqMGrouped.NCO05, ilpqMGrouped.NCK05, ilpqMGrouped.NCG05, ilpqMGrouped.NCE05, context);
            dto.MonthlyValue6 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY06, from.AddMonths(5), ilpqMGrouped.NCO06, ilpqMGrouped.NCK06, ilpqMGrouped.NCG06, ilpqMGrouped.NCE06, context);
            dto.MonthlyValue7 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY07, from.AddMonths(6), ilpqMGrouped.NCO07, ilpqMGrouped.NCK07, ilpqMGrouped.NCG07, ilpqMGrouped.NCE07, context);
            dto.MonthlyValue8 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY08, from.AddMonths(7), ilpqMGrouped.NCO08, ilpqMGrouped.NCK08, ilpqMGrouped.NCG08, ilpqMGrouped.NCE08, context);
            dto.MonthlyValue9 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY09, from.AddMonths(8), ilpqMGrouped.NCO09, ilpqMGrouped.NCK09, ilpqMGrouped.NCG09, ilpqMGrouped.NCE09, context);
            dto.MonthlyValue10 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY10, from.AddMonths(9), ilpqMGrouped.NCO10, ilpqMGrouped.NCK10, ilpqMGrouped.NCG10, ilpqMGrouped.NCE10, context);
            dto.MonthlyValue11 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY11, from.AddMonths(10), ilpqMGrouped.NCO11, ilpqMGrouped.NCK11, ilpqMGrouped.NCG11, ilpqMGrouped.NCE11, context);
            dto.MonthlyValue12 = MapMonthlyLoadProfileValueV1(ilpqMGrouped.TMZ, searchDate, ilpqMGrouped.MONTHLY12, from.AddMonths(11), ilpqMGrouped.NCO12, ilpqMGrouped.NCK12, ilpqMGrouped.NCG12, ilpqMGrouped.NCE12, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ilpqMGrouped, context);

            return dto;
        }

        private static MonthlyLoadProfileValueV1 MapMonthlyLoadProfileValueV1(TrnTimeZone? timeZone, DateTime searchDate, double? readingValue, DateTime readingDate, int numOk, int numKo, int numInterruption, int numNull, ITrnContext context)
        {
            MonthlyLoadProfileValueV1 dto = new MonthlyLoadProfileValueV1();

            dto.Value = readingValue;
            dto.Year = readingDate.Year;
            dto.Month = readingDate.Month;

            var daylightSaving = MapMdmDaylightSavingByYearAndMonth(readingDate.Year, readingDate.Month, timeZone);

            if (daylightSaving == MdmDaylightSaving.SpringForward)
            {
                numNull = numNull >= 4 ? numNull - 4 : numNull;
                numOk = numOk > 0 ? numOk + 4 : numOk;
            }

            dto.Validity = SetMonthValidity(searchDate, readingDate, numOk, numKo, numInterruption, numNull, readingValue.HasValue).Wrap(context);

            return dto;
        }

        private static MdmLoadProfileValidityGrouped SetMonthValidity(DateTime searchDate, DateTime readingDate, int numOk, int numKo, int numInterruption, int numNull, bool hasValue)
        {
            int searchMonths = (searchDate.Year * 12) + searchDate.Month;
            int readingMonths = (readingDate.Year * 12) + readingDate.Month;

            var validity = MdmLoadProfileValidityGrouped.Disabled;

            if (readingMonths > searchMonths)
                validity = MapMdmLoadProfileValidityGroupedFutureSample(numKo, hasValue);
            else if (readingMonths == searchMonths)
                validity = MapMapMdmLoadProfileValidityGroupedCurrentSample(numOk, numKo, numInterruption, numNull);
            else
                validity = MapMapMapMdmLoadProfileValidityGroupedPastSample(numOk, numKo, numInterruption, numNull);

            return validity;
        }

        public static DailyLoadProfileAggregatedV1 MapDailyLoadProfileV1(MdmServiceKind service, uint version, M_ILPQDailyGrouped ilpqDGrouped, DateTime searchDate, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            DailyLoadProfileAggregatedV1 dto = new DailyLoadProfileAggregatedV1();
            dto.SizeClass = SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(ilpqDGrouped.SIZE_CLASS).Wrap(context);
            dto.Id = null; //TODO: CODUTE;DATE of Search;TYPQ
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = ilpqDGrouped.CODUTE;
            dto.SupplyPointCustomer = ilpqDGrouped.DUT;
            dto.DeviceSerialNumber = ilpqDGrouped.CODMSE;
            dto.Granularity = ilpqDGrouped.GRAN.Wrap(context);
            dto.DateFrom = from;
            dto.DateTo = to;
            dto.PhysicalQuantityCode = MapLoadProfileMeasureTypeCode(measureType);
            dto.PhysicalQuantityDescription = MapLoadProfileMeasureTypeDescription(measureType, context);
            dto.UnitOfMeasurement = MapMdmUnitOfMeasurement(measureType).Wrap(context);
            dto.Source = MapMdmExternalDataSource(ilpqDGrouped, context);
            dto.LatestTimestamp = ilpqDGrouped.DTMAX;
            dto.Status = ilpqDGrouped.MSE_FMS.Wrap(context);
            dto.DailyValue1 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY01, from, 1, ilpqDGrouped.NCO01, ilpqDGrouped.NCK01, ilpqDGrouped.NCG01, ilpqDGrouped.NCE01, context);
            dto.DailyValue2 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY02, from, 2, ilpqDGrouped.NCO02, ilpqDGrouped.NCK02, ilpqDGrouped.NCG02, ilpqDGrouped.NCE02, context);
            dto.DailyValue3 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY03, from, 3, ilpqDGrouped.NCO03, ilpqDGrouped.NCK03, ilpqDGrouped.NCG03, ilpqDGrouped.NCE03, context);
            dto.DailyValue4 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY04, from, 4, ilpqDGrouped.NCO04, ilpqDGrouped.NCK04, ilpqDGrouped.NCG04, ilpqDGrouped.NCE04, context);
            dto.DailyValue5 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY05, from, 5, ilpqDGrouped.NCO05, ilpqDGrouped.NCK05, ilpqDGrouped.NCG05, ilpqDGrouped.NCE05, context);
            dto.DailyValue6 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY06, from, 6, ilpqDGrouped.NCO06, ilpqDGrouped.NCK06, ilpqDGrouped.NCG06, ilpqDGrouped.NCE06, context);
            dto.DailyValue7 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY07, from, 7, ilpqDGrouped.NCO07, ilpqDGrouped.NCK07, ilpqDGrouped.NCG07, ilpqDGrouped.NCE07, context);
            dto.DailyValue8 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY08, from, 8, ilpqDGrouped.NCO08, ilpqDGrouped.NCK08, ilpqDGrouped.NCG08, ilpqDGrouped.NCE08, context);
            dto.DailyValue9 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY09, from, 9, ilpqDGrouped.NCO09, ilpqDGrouped.NCK09, ilpqDGrouped.NCG09, ilpqDGrouped.NCE09, context);
            dto.DailyValue10 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY10, from, 10, ilpqDGrouped.NCO10, ilpqDGrouped.NCK10, ilpqDGrouped.NCG10, ilpqDGrouped.NCE10, context);
            dto.DailyValue11 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY11, from, 11, ilpqDGrouped.NCO11, ilpqDGrouped.NCK11, ilpqDGrouped.NCG11, ilpqDGrouped.NCE11, context);
            dto.DailyValue12 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY12, from, 12, ilpqDGrouped.NCO12, ilpqDGrouped.NCK12, ilpqDGrouped.NCG12, ilpqDGrouped.NCE12, context);
            dto.DailyValue13 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY13, from, 13, ilpqDGrouped.NCO13, ilpqDGrouped.NCK13, ilpqDGrouped.NCG13, ilpqDGrouped.NCE13, context);
            dto.DailyValue14 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY14, from, 14, ilpqDGrouped.NCO14, ilpqDGrouped.NCK14, ilpqDGrouped.NCG14, ilpqDGrouped.NCE14, context);
            dto.DailyValue15 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY15, from, 15, ilpqDGrouped.NCO15, ilpqDGrouped.NCK15, ilpqDGrouped.NCG15, ilpqDGrouped.NCE15, context);
            dto.DailyValue16 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY16, from, 16, ilpqDGrouped.NCO16, ilpqDGrouped.NCK16, ilpqDGrouped.NCG16, ilpqDGrouped.NCE16, context);
            dto.DailyValue17 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY17, from, 17, ilpqDGrouped.NCO17, ilpqDGrouped.NCK17, ilpqDGrouped.NCG17, ilpqDGrouped.NCE17, context);
            dto.DailyValue18 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY18, from, 18, ilpqDGrouped.NCO18, ilpqDGrouped.NCK18, ilpqDGrouped.NCG18, ilpqDGrouped.NCE18, context);
            dto.DailyValue19 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY19, from, 19, ilpqDGrouped.NCO19, ilpqDGrouped.NCK19, ilpqDGrouped.NCG19, ilpqDGrouped.NCE19, context);
            dto.DailyValue20 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY20, from, 20, ilpqDGrouped.NCO20, ilpqDGrouped.NCK20, ilpqDGrouped.NCG20, ilpqDGrouped.NCE20, context);
            dto.DailyValue21 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY21, from, 21, ilpqDGrouped.NCO21, ilpqDGrouped.NCK21, ilpqDGrouped.NCG21, ilpqDGrouped.NCE21, context);
            dto.DailyValue22 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY22, from, 22, ilpqDGrouped.NCO22, ilpqDGrouped.NCK22, ilpqDGrouped.NCG22, ilpqDGrouped.NCE22, context);
            dto.DailyValue23 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY23, from, 23, ilpqDGrouped.NCO23, ilpqDGrouped.NCK23, ilpqDGrouped.NCG23, ilpqDGrouped.NCE23, context);
            dto.DailyValue24 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY24, from, 24, ilpqDGrouped.NCO24, ilpqDGrouped.NCK24, ilpqDGrouped.NCG24, ilpqDGrouped.NCE24, context);
            dto.DailyValue25 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY25, from, 25, ilpqDGrouped.NCO25, ilpqDGrouped.NCK25, ilpqDGrouped.NCG25, ilpqDGrouped.NCE25, context);
            dto.DailyValue26 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY26, from, 26, ilpqDGrouped.NCO26, ilpqDGrouped.NCK26, ilpqDGrouped.NCG26, ilpqDGrouped.NCE26, context);
            dto.DailyValue27 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY27, from, 27, ilpqDGrouped.NCO27, ilpqDGrouped.NCK27, ilpqDGrouped.NCG27, ilpqDGrouped.NCE27, context);
            dto.DailyValue28 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY28, from, 28, ilpqDGrouped.NCO28, ilpqDGrouped.NCK28, ilpqDGrouped.NCG28, ilpqDGrouped.NCE28, context);
            dto.DailyValue29 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY29, from, 29, ilpqDGrouped.NCO29, ilpqDGrouped.NCK29, ilpqDGrouped.NCG29, ilpqDGrouped.NCE29, context);
            dto.DailyValue30 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY30, from, 30, ilpqDGrouped.NCO30, ilpqDGrouped.NCK30, ilpqDGrouped.NCG30, ilpqDGrouped.NCE30, context);
            dto.DailyValue31 = MapDailyLoadProfileValueV1(ilpqDGrouped.TMZ, searchDate, ilpqDGrouped.DAILY31, from, 31, ilpqDGrouped.NCO31, ilpqDGrouped.NCK31, ilpqDGrouped.NCG31, ilpqDGrouped.NCE31, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ilpqDGrouped, context);

            return dto;
        }

        private static TrnEnum<MdmExternalDataSource> MapMdmExternalDataSource(M_ILPQDailyGrouped ilpqDGrouped, ITrnContext context)
        {
            var sourceList = new List<MdmExternalDataSource>();
            if (ilpqDGrouped.ISHES)
                sourceList.Add(MdmExternalDataSource.Hes);
            if (ilpqDGrouped.ISIMPORTED)
                sourceList.Add(MdmExternalDataSource.Import);
            if (ilpqDGrouped.ISMOBILE)
                sourceList.Add(MdmExternalDataSource.Mobile);
            if (sourceList.Count > 0)
                return sourceList.Count > 1 ? MdmExternalDataSource.Multiple.Wrap(context) : sourceList[0].Wrap(context);

            return null;
        }

        private static DailyLoadProfileValueV1 MapDailyLoadProfileValueV1(TrnTimeZone? timeZone, DateTime searchDate, double? readingValue, DateTime dtBase, int days, int numOk, int numKo, int numInterruption, int numNull, ITrnContext context)
        {
            if (DateTime.DaysInMonth(dtBase.Year, dtBase.Month) < days)
                return new DailyLoadProfileValueV1();

            var readingDate = new DateTime(dtBase.Year, dtBase.Month, days);

            var daylightSaving = MapMdmDaylightSavingBySampledate(readingDate, timeZone);

            if (daylightSaving == MdmDaylightSaving.SpringForward)
            {
                numNull = numNull >= 4 ? numNull - 4 : numNull;
                numOk = numOk > 0 ? numOk + 4 : numOk;
            }

            return MapDailyLoadProfileValueV1(searchDate, readingValue, readingDate, numOk, numKo, numInterruption, numNull, context);
        }

        private static DailyLoadProfileValueV1 MapDailyLoadProfileValueV1(DateTime searchDate, double? readingValue, DateTime readingDate, int numOk, int numKo, int numInterruption, int numNull, ITrnContext context)
        {
            DailyLoadProfileValueV1 dto = new DailyLoadProfileValueV1();

            dto.Value = readingValue;
            dto.Date = readingDate;
            dto.Validity = SetDayValidity(searchDate, readingDate, numOk, numKo, numInterruption, numNull, readingValue.HasValue).Wrap(context);

            return dto;
        }

        private static MdmLoadProfileValidityGrouped SetDayValidity(DateTime searchDate, DateTime readingDate, int numOk, int numKo, int numInterruption, int numNull, bool hasValue)
        {
            DateTime searchDay = new DateTime(searchDate.Year, searchDate.Month, searchDate.Day);
            DateTime readingDay = new DateTime(readingDate.Year, readingDate.Month, readingDate.Day);

            MdmLoadProfileValidityGrouped validity;

            if (readingDay > searchDay)
                validity = MapMdmLoadProfileValidityGroupedFutureSample(numKo, hasValue);

            else if (readingDay == searchDay)
                validity = MapMapMdmLoadProfileValidityGroupedCurrentSample(numOk, numKo, numInterruption, numNull);

            else
                validity = MapMapMapMdmLoadProfileValidityGroupedPastSample(numOk, numKo, numInterruption, numNull);

            return validity;
        }

        private static MdmLoadProfileValidityGrouped MapMdmLoadProfileValidityGroupedFutureSample(int numKo, bool hasValue)
        {
            MdmLoadProfileValidityGrouped validity = MdmLoadProfileValidityGrouped.Disabled;

            if (hasValue && numKo == 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAllValid;

            else if (hasValue && numKo > 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid;

            return validity;
        }

        private static MdmLoadProfileValidityGrouped MapMapMdmLoadProfileValidityGroupedCurrentSample(int numOk, int numKo, int numInterruption, int numNull)
        {
            MdmLoadProfileValidityGrouped validity = MdmLoadProfileValidityGrouped.Disabled;

            if (numOk == 0 && numNull == 0 && numKo == 0)
                validity = MdmLoadProfileValidityGrouped.Disabled;

            else if (numOk == 0 && numNull > 0 && numKo == 0)
                validity = MdmLoadProfileValidityGrouped.NoSamples;

            else if (numNull == 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAllValid;

            else if (numNull == 0 && numKo == 0 && numInterruption > 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInterruption;

            else if (numNull == 0 && numKo > 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInvalid;

            else if (numNull > 0 && numKo == 0 && numInterruption > 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInterruption;

            else if (numNull > 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAllValid;

            else if (numNull > 0 && numKo > 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid;

            return validity;
        }

        private static MdmLoadProfileValidityGrouped MapMapMapMdmLoadProfileValidityGroupedPastSample(int numOk, int numKo, int numInterruption, int numNull)
        {
            MdmLoadProfileValidityGrouped validity = MdmLoadProfileValidityGrouped.Disabled;

            if (numOk == 0 && numNull == 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.Disabled;

            else if (numOk == 0 && numNull > 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.NoSamples;

            else if (numNull == 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAllValid;

            else if (numNull == 0 && numKo == 0 && numInterruption > 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInterruption;

            else if (numNull == 0 && numKo > 0)
                validity = MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInvalid;

            else if (numNull > 0 && numKo == 0 && numInterruption > 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInterruption;

            else if (numNull > 0 && numKo == 0 && numInterruption == 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAllValid;

            else if (numNull > 0 && numKo > 0)
                validity = MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid;

            return validity;
        }
        //WeekTariffConfigurationV1 requestedConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(element.VAL, UnitOfWork.Context);

        public static HourlyLoadProfileAggregatedV1 MapHourlyLoadProfileV1(MdmServiceKind service, uint version, M_ILPQHourlyGrouped ilpqHGrouped, MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            HourlyLoadProfileAggregatedV1 dto = new HourlyLoadProfileAggregatedV1();

            dto.Id = null; //TODO: CODUTE;FROM of search;TO of search;TYPQ
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = ilpqHGrouped.CODUTE;
            dto.SupplyPointCustomer = ilpqHGrouped.DUT;
            dto.DeviceSerialNumber = ilpqHGrouped.CODMSE;
            dto.Granularity = ilpqHGrouped.GRAN.Wrap(context);
            dto.PhysicalQuantityCode = MapLoadProfileMeasureTypeCode(measureType);
            dto.PhysicalQuantityDescription = MapLoadProfileMeasureTypeDescription(measureType, context);
            dto.UnitOfMeasurement = MapMdmUnitOfMeasurement(measureType).Wrap(context);
            dto.Date = ilpqHGrouped.DTG;
            dto.DaylightSaving = MapMdmDaylightSavingBySampledate(ilpqHGrouped.DTG, ilpqHGrouped.TMZ).Wrap();
            dto.LatestTimestamp = ilpqHGrouped.DTE;
            dto.Source = ilpqHGrouped.RSRC.Wrap(context);
            dto.HourlyValue1 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY01, ilpqHGrouped.VALIDITY01, context);
            dto.HourlyValue2 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY02, ilpqHGrouped.VALIDITY02, context);
            dto.HourlyValue3 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY03, ilpqHGrouped.VALIDITY03, context);
            dto.HourlyValue4 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY04, ilpqHGrouped.VALIDITY04, context);
            dto.HourlyValue5 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY05, ilpqHGrouped.VALIDITY05, context);
            dto.HourlyValue6 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY06, ilpqHGrouped.VALIDITY06, context);
            dto.HourlyValue7 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY07, ilpqHGrouped.VALIDITY07, context);
            dto.HourlyValue8 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY08, ilpqHGrouped.VALIDITY08, context);
            dto.HourlyValue9 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY09, ilpqHGrouped.VALIDITY09, context);
            dto.HourlyValue10 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY10, ilpqHGrouped.VALIDITY10, context);
            dto.HourlyValue11 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY11, ilpqHGrouped.VALIDITY11, context);
            dto.HourlyValue12 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY12, ilpqHGrouped.VALIDITY12, context);
            dto.HourlyValue13 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY13, ilpqHGrouped.VALIDITY13, context);
            dto.HourlyValue14 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY14, ilpqHGrouped.VALIDITY14, context);
            dto.HourlyValue15 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY15, ilpqHGrouped.VALIDITY15, context);
            dto.HourlyValue16 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY16, ilpqHGrouped.VALIDITY16, context);
            dto.HourlyValue17 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY17, ilpqHGrouped.VALIDITY17, context);
            dto.HourlyValue18 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY18, ilpqHGrouped.VALIDITY18, context);
            dto.HourlyValue19 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY19, ilpqHGrouped.VALIDITY19, context);
            dto.HourlyValue20 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY20, ilpqHGrouped.VALIDITY20, context);
            dto.HourlyValue21 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY21, ilpqHGrouped.VALIDITY21, context);
            dto.HourlyValue22 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY22, ilpqHGrouped.VALIDITY22, context);
            dto.HourlyValue23 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY23, ilpqHGrouped.VALIDITY23, context);
            dto.HourlyValue24 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY24, ilpqHGrouped.VALIDITY24, context);
            dto.HourlyValue25 = MapHourlyLoadProfileValueV1(ilpqHGrouped.HOURLY25, ilpqHGrouped.VALIDITY25, context);

            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ilpqHGrouped, context);

            return dto;
        }

        public static HourlyLoadProfileAggregatedV1 MapHourlyLoadProfileV1(MdmServiceKind service, uint version, M_ILPDEHourlyGrouped ilpdeHGrouped, MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            HourlyLoadProfileAggregatedV1 dto = new HourlyLoadProfileAggregatedV1();

            dto.Id = null; //TODO: CODUTE;FROM of search;TO of search;TYPQ
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = ilpdeHGrouped.CODUTE;
            dto.SupplyPointCustomer = ilpdeHGrouped.DUT;
            dto.DeviceSerialNumber = ilpdeHGrouped.CODMSE;
            dto.Granularity = ilpdeHGrouped.GRAN.Wrap(context);
            dto.PhysicalQuantityCode = MapLoadProfileMeasureTypeCode(measureType);
            dto.PhysicalQuantityDescription = MapLoadProfileMeasureTypeDescription(measureType, context);
            dto.UnitOfMeasurement = MapMdmUnitOfMeasurement(measureType).Wrap(context);
            dto.Date = ilpdeHGrouped.DTG;
            dto.DaylightSaving = MapMdmDaylightSavingBySampledate(ilpdeHGrouped.DTG, ilpdeHGrouped.TMZ).Wrap();
            dto.LatestTimestamp = ilpdeHGrouped.DTE;
            // dto.Source = ilpdeHGrouped.RSRC.Wrap(context);
            dto.HourlyValue1 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY01, ilpdeHGrouped.VALIDITY01, context);
            dto.HourlyValue2 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY02, ilpdeHGrouped.VALIDITY02, context);
            dto.HourlyValue3 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY03, ilpdeHGrouped.VALIDITY03, context);
            dto.HourlyValue4 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY04, ilpdeHGrouped.VALIDITY04, context);
            dto.HourlyValue5 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY05, ilpdeHGrouped.VALIDITY05, context);
            dto.HourlyValue6 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY06, ilpdeHGrouped.VALIDITY06, context);
            dto.HourlyValue7 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY07, ilpdeHGrouped.VALIDITY07, context);
            dto.HourlyValue8 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY08, ilpdeHGrouped.VALIDITY08, context);
            dto.HourlyValue9 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY09, ilpdeHGrouped.VALIDITY09, context);
            dto.HourlyValue10 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY10, ilpdeHGrouped.VALIDITY10, context);
            dto.HourlyValue11 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY11, ilpdeHGrouped.VALIDITY11, context);
            dto.HourlyValue12 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY12, ilpdeHGrouped.VALIDITY12, context);
            dto.HourlyValue13 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY13, ilpdeHGrouped.VALIDITY13, context);
            dto.HourlyValue14 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY14, ilpdeHGrouped.VALIDITY14, context);
            dto.HourlyValue15 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY15, ilpdeHGrouped.VALIDITY15, context);
            dto.HourlyValue16 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY16, ilpdeHGrouped.VALIDITY16, context);
            dto.HourlyValue17 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY17, ilpdeHGrouped.VALIDITY17, context);
            dto.HourlyValue18 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY18, ilpdeHGrouped.VALIDITY18, context);
            dto.HourlyValue19 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY19, ilpdeHGrouped.VALIDITY19, context);
            dto.HourlyValue20 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY20, ilpdeHGrouped.VALIDITY20, context);
            dto.HourlyValue21 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY21, ilpdeHGrouped.VALIDITY21, context);
            dto.HourlyValue22 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY22, ilpdeHGrouped.VALIDITY22, context);
            dto.HourlyValue23 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY23, ilpdeHGrouped.VALIDITY23, context);
            dto.HourlyValue24 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY24, ilpdeHGrouped.VALIDITY24, context);
            dto.HourlyValue25 = MapHourlyLoadProfileValueV1(ilpdeHGrouped.HOURLY25, ilpdeHGrouped.VALIDITY25, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ilpdeHGrouped, context);
            return dto;
        }

        public static HourlyLoadProfileValueV1 MapHourlyLoadProfileValueV1(double? value, MdmLoadProfileValidityGrouped? validity, ITrnContext context)
        {
            return new HourlyLoadProfileValueV1()
            {
                Value = value,
                Validity = validity.Wrap(context),
                //Rate = rate,
            };
        }

        public static MdmLoadProfileValidity MapQuarterHourlyInternalValidity(MdmLoadProfileValidityRawData? validity)
        {
            if (!validity.HasValue)
                return MdmLoadProfileValidity.Undefined;

            switch (validity)
            {
                case MdmLoadProfileValidityRawData.Ok:
                    return MdmLoadProfileValidity.Valid;
                case MdmLoadProfileValidityRawData.OutageLongerThan1Minute:
                case MdmLoadProfileValidityRawData.OutageOfLessThan1Minute:
                    return MdmLoadProfileValidity.Outage;
                case MdmLoadProfileValidityRawData.OutOfRange:
                case MdmLoadProfileValidityRawData.Invalid:
                    return MdmLoadProfileValidity.Invalid;
                case MdmLoadProfileValidityRawData.Null:
                    return MdmLoadProfileValidity.Null;
                default:
                    throw new TrnNotSupportedException($"MdmInternalLoadProfileValidity {validity} not supported");
            }
        }

        public static QuarterHourlyLoadProfileAggregatedV1 MapQuarterHourlyLoadProfileV1(MdmServiceKind service, uint version, IQuarterHourlyGrouped ilpqQHGrouped, MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            QuarterHourlyLoadProfileAggregatedV1 dto = new QuarterHourlyLoadProfileAggregatedV1();

            List<TariffConfigurationV1> tariffs = null;
            bool isCustomConfiguration = false;

            if (!string.IsNullOrEmpty(ilpqQHGrouped.TariffValue))
            {
                var requestedConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(ilpqQHGrouped.TariffValue, context);
                if (requestedConfiguration != null && Terranova.Tamm.Abstractions.WeekTariffConfigurationExtensions.HasApplicableCustomConfiguration(requestedConfiguration))
                {
                    isCustomConfiguration = true;
                    if (requestedConfiguration.TariffConfigurations.Exists(tt => tt.Day == ilpqQHGrouped.WEEKT))
                    {
                        tariffs = requestedConfiguration.TariffConfigurations.Where(tt => tt.Day == ilpqQHGrouped.WEEKT).First().Configurations.OrderBy(tt => tt.EndTime).ToList();
                    }
                }
            }

            if (!isCustomConfiguration)
            {
                var dayConf = SwSettingV1MappingHelper.MapDayTariffConfiguration(ilpqQHGrouped.DefaultTariff, ilpqQHGrouped.WEEKT);
                if (dayConf != null && dayConf.Configurations != null && dayConf.Configurations.Count > 0)
                {
                    tariffs = dayConf.Configurations;
                }
            }

            if (tariffs.IsNullOrEmpty())
            {
                tariffs = new List<TariffConfigurationV1>();
                tariffs.Add(new TariffConfigurationV1() { Code = "", EndTime = new TimeSpan(23, 59, 59) });
            }

            Dictionary<int, Dictionary<int, string>> dtoTariffs = new Dictionary<int, Dictionary<int, string>>();
            dtoTariffs.Add(0, null);
            dtoTariffs.Add(1, new Dictionary<int, string>());
            dtoTariffs.Add(2, new Dictionary<int, string>());
            dtoTariffs.Add(3, new Dictionary<int, string>());
            dtoTariffs.Add(4, new Dictionary<int, string>());

            int indexTariff = 0;
            int hourTariff = (tariffs[indexTariff].EndTime.Value.Hours * 4) + (tariffs[indexTariff].EndTime.Value.Minutes / 15);
            for (int i = 0; i <= 23; i++)
            {
                for (int e = 1; e <= 4; e++)
                {
                    int currentQuarterHour = (i * 4) + e;

                    if (currentQuarterHour > hourTariff && tariffs.Count > indexTariff + 1)
                    {
                        indexTariff++;
                        hourTariff = (tariffs[indexTariff].EndTime.Value.Hours * 4) + (tariffs[indexTariff].EndTime.Value.Minutes / 15);
                    }
                    dtoTariffs[e].Add(i, tariffs[indexTariff].Code);

                }
            }

            dto.Id = null; //TODO: CODUTE;FROM of search;TO of search;TYPQ
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = ilpqQHGrouped.CODUTE;
            dto.SupplyPointCustomer = ilpqQHGrouped.DUT;
            dto.DeviceSerialNumber = ilpqQHGrouped.CODMSE;
            dto.Granularity = ilpqQHGrouped.GRAN.Wrap(context);
            dto.PhysicalQuantityCode = MapLoadProfileMeasureTypeCode(measureType);
            dto.PhysicalQuantityDescription = MapLoadProfileMeasureTypeDescription(measureType, context);
            dto.UnitOfMeasurement = MapMdmUnitOfMeasurement(measureType).Wrap(context);
            dto.Date = ilpqQHGrouped.DTG;
            dto.LatestTimestamp = ilpqQHGrouped.DTE;
            dto.DaylightSaving = MapMdmDaylightSavingBySampledate(ilpqQHGrouped.DTG, ilpqQHGrouped.TMZ).Wrap();
            dto.Source = ilpqQHGrouped.RSRC.Wrap(context);
            dto.QuarterHourlyValue0015 = MapQuarterHourlyLoadProfileValueV10015(ilpqQHGrouped, dtoTariffs[1], context);
            dto.QuarterHourlyValue1530 = MapQuarterHourlyLoadProfileValueV11530(ilpqQHGrouped, dtoTariffs[2], context);
            dto.QuarterHourlyValue3045 = MapQuarterHourlyLoadProfileValueV13045(ilpqQHGrouped, dtoTariffs[3], context);
            dto.QuarterHourlyValue4500 = MapQuarterHourlyLoadProfileValueV14500(ilpqQHGrouped, dtoTariffs[4], context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ilpqQHGrouped, context);

            return dto;
        }

        public static QuarterHourlyLoadProfileValueV1 MapQuarterHourlyLoadProfileValueV10015(IQuarterHourlyGrouped ilpqQHGrouped, Dictionary<int, string> rates, ITrnContext context)
        {
            int ofg = (ilpqQHGrouped.EndHourDay ?? 1);
            return new QuarterHourlyLoadProfileValueV1()
            {
                Value1 = ilpqQHGrouped.QHOURLY0015,
                Value2 = ilpqQHGrouped.QHOURLY0115,
                Value3 = ilpqQHGrouped.QHOURLY0215,
                Value4 = ilpqQHGrouped.QHOURLY0315,
                Value5 = ilpqQHGrouped.QHOURLY0415,
                Value6 = ilpqQHGrouped.QHOURLY0515,
                Value7 = ilpqQHGrouped.QHOURLY0615,
                Value8 = ilpqQHGrouped.QHOURLY0715,
                Value9 = ilpqQHGrouped.QHOURLY0815,
                Value10 = ilpqQHGrouped.QHOURLY0915,
                Value11 = ilpqQHGrouped.QHOURLY1015,
                Value12 = ilpqQHGrouped.QHOURLY1115,
                Value13 = ilpqQHGrouped.QHOURLY1215,
                Value14 = ilpqQHGrouped.QHOURLY1315,
                Value15 = ilpqQHGrouped.QHOURLY1415,
                Value16 = ilpqQHGrouped.QHOURLY1515,
                Value17 = ilpqQHGrouped.QHOURLY1615,
                Value18 = ilpqQHGrouped.QHOURLY1715,
                Value19 = ilpqQHGrouped.QHOURLY1815,
                Value20 = ilpqQHGrouped.QHOURLY1915,
                Value21 = ilpqQHGrouped.QHOURLY2015,
                Value22 = ilpqQHGrouped.QHOURLY2115,
                Value23 = ilpqQHGrouped.QHOURLY2215,
                Value24 = ilpqQHGrouped.QHOURLY2315,
                Value25 = ilpqQHGrouped.QHOURLY2415,
                Validity1 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0015).Wrap(context),
                Validity2 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0115).Wrap(context),
                Validity3 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0215).Wrap(context),
                Validity4 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0315).Wrap(context),
                Validity5 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0415).Wrap(context),
                Validity6 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0515).Wrap(context),
                Validity7 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0615).Wrap(context),
                Validity8 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0715).Wrap(context),
                Validity9 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0815).Wrap(context),
                Validity10 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0915).Wrap(context),
                Validity11 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1015).Wrap(context),
                Validity12 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1115).Wrap(context),
                Validity13 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1215).Wrap(context),
                Validity14 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1315).Wrap(context),
                Validity15 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1415).Wrap(context),
                Validity16 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1515).Wrap(context),
                Validity17 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1615).Wrap(context),
                Validity18 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1715).Wrap(context),
                Validity19 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1815).Wrap(context),
                Validity20 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1915).Wrap(context),
                Validity21 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2015).Wrap(context),
                Validity22 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2115).Wrap(context),
                Validity23 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2215).Wrap(context),
                Validity24 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2315).Wrap(context),
                Validity25 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2415).Wrap(context),
                Rate1 = rates[0],
                Rate2 = rates[1],
                Rate3 = rates[2],
                Rate4 = rates[3],
                Rate5 = rates[4],
                Rate6 = rates[5],
                Rate7 = rates[6],
                Rate8 = rates[7],
                Rate9 = rates[8],
                Rate10 = rates[9],
                Rate11 = rates[10],
                Rate12 = rates[11],
                Rate13 = rates[12],
                Rate14 = rates[13],
                Rate15 = rates[14],
                Rate16 = rates[15],
                Rate17 = rates[16],
                Rate18 = rates[17],
                Rate19 = rates[18],
                Rate20 = rates[19],
                Rate21 = rates[20],
                Rate22 = rates[21],
                Rate23 = rates[22],
                Rate24 = rates[23],
                Rate25 = ofg == 1 ? rates[2] : ""
            };
        }

        public static QuarterHourlyLoadProfileValueV1 MapQuarterHourlyLoadProfileValueV11530(IQuarterHourlyGrouped ilpqQHGrouped, Dictionary<int, string> rates, ITrnContext context)
        {
            int ofg = (ilpqQHGrouped.EndHourDay ?? 1);
            return new QuarterHourlyLoadProfileValueV1()
            {
                Value1 = ilpqQHGrouped.QHOURLY0030,
                Value2 = ilpqQHGrouped.QHOURLY0130,
                Value3 = ilpqQHGrouped.QHOURLY0230,
                Value4 = ilpqQHGrouped.QHOURLY0330,
                Value5 = ilpqQHGrouped.QHOURLY0430,
                Value6 = ilpqQHGrouped.QHOURLY0530,
                Value7 = ilpqQHGrouped.QHOURLY0630,
                Value8 = ilpqQHGrouped.QHOURLY0730,
                Value9 = ilpqQHGrouped.QHOURLY0830,
                Value10 = ilpqQHGrouped.QHOURLY0930,
                Value11 = ilpqQHGrouped.QHOURLY1030,
                Value12 = ilpqQHGrouped.QHOURLY1130,
                Value13 = ilpqQHGrouped.QHOURLY1230,
                Value14 = ilpqQHGrouped.QHOURLY1330,
                Value15 = ilpqQHGrouped.QHOURLY1430,
                Value16 = ilpqQHGrouped.QHOURLY1530,
                Value17 = ilpqQHGrouped.QHOURLY1630,
                Value18 = ilpqQHGrouped.QHOURLY1730,
                Value19 = ilpqQHGrouped.QHOURLY1830,
                Value20 = ilpqQHGrouped.QHOURLY1930,
                Value21 = ilpqQHGrouped.QHOURLY2030,
                Value22 = ilpqQHGrouped.QHOURLY2130,
                Value23 = ilpqQHGrouped.QHOURLY2230,
                Value24 = ilpqQHGrouped.QHOURLY2330,
                Value25 = ilpqQHGrouped.QHOURLY2430,
                Validity1 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0030).Wrap(context),
                Validity2 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0130).Wrap(context),
                Validity3 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0230).Wrap(context),
                Validity4 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0330).Wrap(context),
                Validity5 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0430).Wrap(context),
                Validity6 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0530).Wrap(context),
                Validity7 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0630).Wrap(context),
                Validity8 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0730).Wrap(context),
                Validity9 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0830).Wrap(context),
                Validity10 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0930).Wrap(context),
                Validity11 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1030).Wrap(context),
                Validity12 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1130).Wrap(context),
                Validity13 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1230).Wrap(context),
                Validity14 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1330).Wrap(context),
                Validity15 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1430).Wrap(context),
                Validity16 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1530).Wrap(context),
                Validity17 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1630).Wrap(context),
                Validity18 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1730).Wrap(context),
                Validity19 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1830).Wrap(context),
                Validity20 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1930).Wrap(context),
                Validity21 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2030).Wrap(context),
                Validity22 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2130).Wrap(context),
                Validity23 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2230).Wrap(context),
                Validity24 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2330).Wrap(context),
                Validity25 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2430).Wrap(context),
                Rate1 = rates[0],
                Rate2 = rates[1],
                Rate3 = rates[2],
                Rate4 = rates[3],
                Rate5 = rates[4],
                Rate6 = rates[5],
                Rate7 = rates[6],
                Rate8 = rates[7],
                Rate9 = rates[8],
                Rate10 = rates[9],
                Rate11 = rates[10],
                Rate12 = rates[11],
                Rate13 = rates[12],
                Rate14 = rates[13],
                Rate15 = rates[14],
                Rate16 = rates[15],
                Rate17 = rates[16],
                Rate18 = rates[17],
                Rate19 = rates[18],
                Rate20 = rates[19],
                Rate21 = rates[20],
                Rate22 = rates[21],
                Rate23 = rates[22],
                Rate24 = rates[23],
                Rate25 = ofg == 1 ? rates[2] : ""

            };
        }

        public static QuarterHourlyLoadProfileValueV1 MapQuarterHourlyLoadProfileValueV13045(IQuarterHourlyGrouped ilpqQHGrouped, Dictionary<int, string> rates, ITrnContext context)
        {
            int ofg = (ilpqQHGrouped.EndHourDay ?? 1);
            return new QuarterHourlyLoadProfileValueV1()
            {
                Value1 = ilpqQHGrouped.QHOURLY0045,
                Value2 = ilpqQHGrouped.QHOURLY0145,
                Value3 = ilpqQHGrouped.QHOURLY0245,
                Value4 = ilpqQHGrouped.QHOURLY0345,
                Value5 = ilpqQHGrouped.QHOURLY0445,
                Value6 = ilpqQHGrouped.QHOURLY0545,
                Value7 = ilpqQHGrouped.QHOURLY0645,
                Value8 = ilpqQHGrouped.QHOURLY0745,
                Value9 = ilpqQHGrouped.QHOURLY0845,
                Value10 = ilpqQHGrouped.QHOURLY0945,
                Value11 = ilpqQHGrouped.QHOURLY1045,
                Value12 = ilpqQHGrouped.QHOURLY1145,
                Value13 = ilpqQHGrouped.QHOURLY1245,
                Value14 = ilpqQHGrouped.QHOURLY1345,
                Value15 = ilpqQHGrouped.QHOURLY1445,
                Value16 = ilpqQHGrouped.QHOURLY1545,
                Value17 = ilpqQHGrouped.QHOURLY1645,
                Value18 = ilpqQHGrouped.QHOURLY1745,
                Value19 = ilpqQHGrouped.QHOURLY1845,
                Value20 = ilpqQHGrouped.QHOURLY1945,
                Value21 = ilpqQHGrouped.QHOURLY2045,
                Value22 = ilpqQHGrouped.QHOURLY2145,
                Value23 = ilpqQHGrouped.QHOURLY2245,
                Value24 = ilpqQHGrouped.QHOURLY2345,
                Value25 = ilpqQHGrouped.QHOURLY2445,
                Validity1 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0045).Wrap(context),
                Validity2 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0145).Wrap(context),
                Validity3 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0245).Wrap(context),
                Validity4 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0345).Wrap(context),
                Validity5 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0445).Wrap(context),
                Validity6 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0545).Wrap(context),
                Validity7 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0645).Wrap(context),
                Validity8 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0745).Wrap(context),
                Validity9 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0845).Wrap(context),
                Validity10 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0945).Wrap(context),
                Validity11 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1045).Wrap(context),
                Validity12 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1145).Wrap(context),
                Validity13 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1245).Wrap(context),
                Validity14 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1345).Wrap(context),
                Validity15 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1445).Wrap(context),
                Validity16 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1545).Wrap(context),
                Validity17 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1645).Wrap(context),
                Validity18 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1745).Wrap(context),
                Validity19 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1845).Wrap(context),
                Validity20 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1945).Wrap(context),
                Validity21 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2045).Wrap(context),
                Validity22 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2145).Wrap(context),
                Validity23 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2245).Wrap(context),
                Validity24 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2345).Wrap(context),
                Validity25 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2445).Wrap(context),
                Rate1 = rates[0],
                Rate2 = rates[1],
                Rate3 = rates[2],
                Rate4 = rates[3],
                Rate5 = rates[4],
                Rate6 = rates[5],
                Rate7 = rates[6],
                Rate8 = rates[7],
                Rate9 = rates[8],
                Rate10 = rates[9],
                Rate11 = rates[10],
                Rate12 = rates[11],
                Rate13 = rates[12],
                Rate14 = rates[13],
                Rate15 = rates[14],
                Rate16 = rates[15],
                Rate17 = rates[16],
                Rate18 = rates[17],
                Rate19 = rates[18],
                Rate20 = rates[19],
                Rate21 = rates[20],
                Rate22 = rates[21],
                Rate23 = rates[22],
                Rate24 = rates[23],
                Rate25 = ofg == 1 ? rates[2] : ""

            };
        }

        public static QuarterHourlyLoadProfileValueV1 MapQuarterHourlyLoadProfileValueV14500(IQuarterHourlyGrouped ilpqQHGrouped, Dictionary<int, string> rates, ITrnContext context)
        {
            int ofg = (ilpqQHGrouped.EndHourDay ?? 1);
            return new QuarterHourlyLoadProfileValueV1()
            {
                Value1 = ilpqQHGrouped.QHOURLY0100,
                Value2 = ilpqQHGrouped.QHOURLY0200,
                Value3 = ilpqQHGrouped.QHOURLY0300,
                Value4 = ilpqQHGrouped.QHOURLY0400,
                Value5 = ilpqQHGrouped.QHOURLY0500,
                Value6 = ilpqQHGrouped.QHOURLY0600,
                Value7 = ilpqQHGrouped.QHOURLY0700,
                Value8 = ilpqQHGrouped.QHOURLY0800,
                Value9 = ilpqQHGrouped.QHOURLY0900,
                Value10 = ilpqQHGrouped.QHOURLY1000,
                Value11 = ilpqQHGrouped.QHOURLY1100,
                Value12 = ilpqQHGrouped.QHOURLY1200,
                Value13 = ilpqQHGrouped.QHOURLY1300,
                Value14 = ilpqQHGrouped.QHOURLY1400,
                Value15 = ilpqQHGrouped.QHOURLY1500,
                Value16 = ilpqQHGrouped.QHOURLY1600,
                Value17 = ilpqQHGrouped.QHOURLY1700,
                Value18 = ilpqQHGrouped.QHOURLY1800,
                Value19 = ilpqQHGrouped.QHOURLY1900,
                Value20 = ilpqQHGrouped.QHOURLY2000,
                Value21 = ilpqQHGrouped.QHOURLY2100,
                Value22 = ilpqQHGrouped.QHOURLY2200,
                Value23 = ilpqQHGrouped.QHOURLY2300,
                Value24 = ilpqQHGrouped.QHOURLY2400,
                Value25 = ilpqQHGrouped.QHOURLY2500,
                Validity1 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0100).Wrap(context),
                Validity2 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0200).Wrap(context),
                Validity3 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0300).Wrap(context),
                Validity4 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0400).Wrap(context),
                Validity5 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0500).Wrap(context),
                Validity6 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0600).Wrap(context),
                Validity7 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0700).Wrap(context),
                Validity8 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0800).Wrap(context),
                Validity9 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY0900).Wrap(context),
                Validity10 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1000).Wrap(context),
                Validity11 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1100).Wrap(context),
                Validity12 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1200).Wrap(context),
                Validity13 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1300).Wrap(context),
                Validity14 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1400).Wrap(context),
                Validity15 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1500).Wrap(context),
                Validity16 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1600).Wrap(context),
                Validity17 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1700).Wrap(context),
                Validity18 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1800).Wrap(context),
                Validity19 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY1900).Wrap(context),
                Validity20 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2000).Wrap(context),
                Validity21 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2100).Wrap(context),
                Validity22 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2200).Wrap(context),
                Validity23 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2300).Wrap(context),
                Validity24 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2400).Wrap(context),
                Validity25 = MapQuarterHourlyInternalValidity(ilpqQHGrouped.VALIDITY2500).Wrap(context),
                Rate1 = rates[0],
                Rate2 = rates[1],
                Rate3 = rates[2],
                Rate4 = rates[3],
                Rate5 = rates[4],
                Rate6 = rates[5],
                Rate7 = rates[6],
                Rate8 = rates[7],
                Rate9 = rates[8],
                Rate10 = rates[9],
                Rate11 = rates[10],
                Rate12 = rates[11],
                Rate13 = rates[12],
                Rate14 = rates[13],
                Rate15 = rates[14],
                Rate16 = rates[15],
                Rate17 = rates[16],
                Rate18 = rates[17],
                Rate19 = rates[18],
                Rate20 = rates[19],
                Rate21 = rates[20],
                Rate22 = rates[21],
                Rate23 = rates[22],
                Rate24 = rates[23],
                Rate25 = ofg == 1 ? rates[2] : ""

            };
        }

        public static MdmUnitOfMeasurement? MapMdmUnitOfMeasurement(MdmQuarterHourLoadProfileMeasureType measureType)
        {
            var unitOfMeasurement = MdmLoadProfileMeasureTypeMap.ContainsKey(measureType) ? MdmLoadProfileMeasureTypeMap[measureType] : (MdmUnitOfMeasurement?)null;
            return unitOfMeasurement;
        }

        public static List<M_ILPQ_SENT_INFO> MapSentQuarterHourLoadProfiles(List<InternalSentQuarterHourLoadProfileV1> dto, ITrnContext context)
        {
            var items = dto.Select(x => MapSentQuarterHourLoadProfile(x, context)).ToList();
            return items;
        }

        public static M_ILPQ_SENT_INFO MapSentQuarterHourLoadProfile(InternalSentQuarterHourLoadProfileV1 sentQuarterHourLoadProfile, ITrnContext context)
        {
            M_ILPQKEY keyMilpq = TrnModelKey.FromId<M_ILPQKEY>(sentQuarterHourLoadProfile.Id, context.Encryptor);

            return new M_ILPQ_SENT_INFO()
            {
                IDN = keyMilpq.IDN,
                KSE = keyMilpq.KSE,
                DTQ = keyMilpq.DTQ,
                TYPQ = keyMilpq.TYPQ,
                DSENT = sentQuarterHourLoadProfile.SendDate
            };
        }

        private static readonly Dictionary<MdmQuarterHourLoadProfileMeasureType, MdmUnitOfMeasurement> MdmLoadProfileMeasureTypeMap = new Dictionary<MdmQuarterHourLoadProfileMeasureType, MdmUnitOfMeasurement>
        {
            //(°K)
            //{ MdmQuarterHourLoadProfileMeasureType.Temperature, MdmUnitOfMeasurement.Kelvin }, 

            //(Wh)
            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmUnitOfMeasurement.Wh },
            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, MdmUnitOfMeasurement.Wh}, 

            //(varh)
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import, MdmUnitOfMeasurement.Varh },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export, MdmUnitOfMeasurement.Varh },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, MdmUnitOfMeasurement.Varh },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export, MdmUnitOfMeasurement.Varh },
            };

        public static string MapLoadProfileMeasureTypeCode(MdmQuarterHourLoadProfileMeasureType measureType)
        {
            string code = measureType.ToString();

            string dbDescription = measureType.GetDbDescription();

            if (!string.IsNullOrWhiteSpace(dbDescription))
                code = dbDescription;
            else
                code = code.Replace("_", string.Empty);

            return code;
        }

        public static string MapLoadProfileMeasureTypeDescription(MdmQuarterHourLoadProfileMeasureType measureType, ITrnContext context)
        {
            string description = measureType.ToString();

            string resource = measureType.Wrap(context).Description;

            if (!string.IsNullOrWhiteSpace(resource))
                description = resource;

            return description;
        }

        public static InternalQuarterHourLoadProfileV1 MapInternalQuarterHourLoadProfileV1(M_ILPQEx milpqex, ITrnContext context)
        {
            double?[] values = new double?[LoadProfileMaxLength];
            TrnEnum<MdmLoadProfileValidityRawData>[] checks = new TrnEnum<MdmLoadProfileValidityRawData>[LoadProfileMaxLength];

            values[0] = milpqex.H0015;
            values[1] = milpqex.H0030;
            values[2] = milpqex.H0045;
            values[3] = milpqex.H0100;
            values[4] = milpqex.H0115;
            values[5] = milpqex.H0130;
            values[6] = milpqex.H0145;
            values[7] = milpqex.H0200;
            values[8] = milpqex.H0215;
            values[9] = milpqex.H0230;
            values[10] = milpqex.H0245;
            values[11] = milpqex.H0300;
            values[12] = milpqex.H0315;
            values[13] = milpqex.H0330;
            values[14] = milpqex.H0345;
            values[15] = milpqex.H0400;
            values[16] = milpqex.H0415;
            values[17] = milpqex.H0430;
            values[18] = milpqex.H0445;
            values[19] = milpqex.H0500;
            values[20] = milpqex.H0515;
            values[21] = milpqex.H0530;
            values[22] = milpqex.H0545;
            values[23] = milpqex.H0600;
            values[24] = milpqex.H0615;
            values[25] = milpqex.H0630;
            values[26] = milpqex.H0645;
            values[27] = milpqex.H0700;
            values[28] = milpqex.H0715;
            values[29] = milpqex.H0730;
            values[30] = milpqex.H0745;
            values[31] = milpqex.H0800;
            values[32] = milpqex.H0815;
            values[33] = milpqex.H0830;
            values[34] = milpqex.H0845;
            values[35] = milpqex.H0900;
            values[36] = milpqex.H0915;
            values[37] = milpqex.H0930;
            values[38] = milpqex.H0945;
            values[39] = milpqex.H1000;
            values[40] = milpqex.H1015;
            values[41] = milpqex.H1030;
            values[42] = milpqex.H1045;
            values[43] = milpqex.H1100;
            values[44] = milpqex.H1115;
            values[45] = milpqex.H1130;
            values[46] = milpqex.H1145;
            values[47] = milpqex.H1200;
            values[48] = milpqex.H1215;
            values[49] = milpqex.H1230;
            values[50] = milpqex.H1245;
            values[51] = milpqex.H1300;
            values[52] = milpqex.H1315;
            values[53] = milpqex.H1330;
            values[54] = milpqex.H1345;
            values[55] = milpqex.H1400;
            values[56] = milpqex.H1415;
            values[57] = milpqex.H1430;
            values[58] = milpqex.H1445;
            values[59] = milpqex.H1500;
            values[60] = milpqex.H1515;
            values[61] = milpqex.H1530;
            values[62] = milpqex.H1545;
            values[63] = milpqex.H1600;
            values[64] = milpqex.H1615;
            values[65] = milpqex.H1630;
            values[66] = milpqex.H1645;
            values[67] = milpqex.H1700;
            values[68] = milpqex.H1715;
            values[69] = milpqex.H1730;
            values[70] = milpqex.H1745;
            values[71] = milpqex.H1800;
            values[72] = milpqex.H1815;
            values[73] = milpqex.H1830;
            values[74] = milpqex.H1845;
            values[75] = milpqex.H1900;
            values[76] = milpqex.H1915;
            values[77] = milpqex.H1930;
            values[78] = milpqex.H1945;
            values[79] = milpqex.H2000;
            values[80] = milpqex.H2015;
            values[81] = milpqex.H2030;
            values[82] = milpqex.H2045;
            values[83] = milpqex.H2100;
            values[84] = milpqex.H2115;
            values[85] = milpqex.H2130;
            values[86] = milpqex.H2145;
            values[87] = milpqex.H2200;
            values[88] = milpqex.H2215;
            values[89] = milpqex.H2230;
            values[90] = milpqex.H2245;
            values[91] = milpqex.H2300;
            values[92] = milpqex.H2315;
            values[93] = milpqex.H2330;
            values[94] = milpqex.H2345;
            values[95] = milpqex.H2400;
            values[96] = milpqex.H2415;
            values[97] = milpqex.H2430;
            values[98] = milpqex.H2445;
            values[99] = milpqex.H2500;

            checks[0] = milpqex.C0015.Wrap(context);
            checks[1] = milpqex.C0030.Wrap(context);
            checks[2] = milpqex.C0045.Wrap(context);
            checks[3] = milpqex.C0100.Wrap(context);
            checks[4] = milpqex.C0115.Wrap(context);
            checks[5] = milpqex.C0130.Wrap(context);
            checks[6] = milpqex.C0145.Wrap(context);
            checks[7] = milpqex.C0200.Wrap(context);
            checks[8] = milpqex.C0215.Wrap(context);
            checks[9] = milpqex.C0230.Wrap(context);
            checks[10] = milpqex.C0245.Wrap(context);
            checks[11] = milpqex.C0300.Wrap(context);
            checks[12] = milpqex.C0315.Wrap(context);
            checks[13] = milpqex.C0330.Wrap(context);
            checks[14] = milpqex.C0345.Wrap(context);
            checks[15] = milpqex.C0400.Wrap(context);
            checks[16] = milpqex.C0415.Wrap(context);
            checks[17] = milpqex.C0430.Wrap(context);
            checks[18] = milpqex.C0445.Wrap(context);
            checks[19] = milpqex.C0500.Wrap(context);
            checks[20] = milpqex.C0515.Wrap(context);
            checks[21] = milpqex.C0530.Wrap(context);
            checks[22] = milpqex.C0545.Wrap(context);
            checks[23] = milpqex.C0600.Wrap(context);
            checks[24] = milpqex.C0615.Wrap(context);
            checks[25] = milpqex.C0630.Wrap(context);
            checks[26] = milpqex.C0645.Wrap(context);
            checks[27] = milpqex.C0700.Wrap(context);
            checks[28] = milpqex.C0715.Wrap(context);
            checks[29] = milpqex.C0730.Wrap(context);
            checks[30] = milpqex.C0745.Wrap(context);
            checks[31] = milpqex.C0800.Wrap(context);
            checks[32] = milpqex.C0815.Wrap(context);
            checks[33] = milpqex.C0830.Wrap(context);
            checks[34] = milpqex.C0845.Wrap(context);
            checks[35] = milpqex.C0900.Wrap(context);
            checks[36] = milpqex.C0915.Wrap(context);
            checks[37] = milpqex.C0930.Wrap(context);
            checks[38] = milpqex.C0945.Wrap(context);
            checks[39] = milpqex.C1000.Wrap(context);
            checks[40] = milpqex.C1015.Wrap(context);
            checks[41] = milpqex.C1030.Wrap(context);
            checks[42] = milpqex.C1045.Wrap(context);
            checks[43] = milpqex.C1100.Wrap(context);
            checks[44] = milpqex.C1115.Wrap(context);
            checks[45] = milpqex.C1130.Wrap(context);
            checks[46] = milpqex.C1145.Wrap(context);
            checks[47] = milpqex.C1200.Wrap(context);
            checks[48] = milpqex.C1215.Wrap(context);
            checks[49] = milpqex.C1230.Wrap(context);
            checks[50] = milpqex.C1245.Wrap(context);
            checks[51] = milpqex.C1300.Wrap(context);
            checks[52] = milpqex.C1315.Wrap(context);
            checks[53] = milpqex.C1330.Wrap(context);
            checks[54] = milpqex.C1345.Wrap(context);
            checks[55] = milpqex.C1400.Wrap(context);
            checks[56] = milpqex.C1415.Wrap(context);
            checks[57] = milpqex.C1430.Wrap(context);
            checks[58] = milpqex.C1445.Wrap(context);
            checks[59] = milpqex.C1500.Wrap(context);
            checks[60] = milpqex.C1515.Wrap(context);
            checks[61] = milpqex.C1530.Wrap(context);
            checks[62] = milpqex.C1545.Wrap(context);
            checks[63] = milpqex.C1600.Wrap(context);
            checks[64] = milpqex.C1615.Wrap(context);
            checks[65] = milpqex.C1630.Wrap(context);
            checks[66] = milpqex.C1645.Wrap(context);
            checks[67] = milpqex.C1700.Wrap(context);
            checks[68] = milpqex.C1715.Wrap(context);
            checks[69] = milpqex.C1730.Wrap(context);
            checks[70] = milpqex.C1745.Wrap(context);
            checks[71] = milpqex.C1800.Wrap(context);
            checks[72] = milpqex.C1815.Wrap(context);
            checks[73] = milpqex.C1830.Wrap(context);
            checks[74] = milpqex.C1845.Wrap(context);
            checks[75] = milpqex.C1900.Wrap(context);
            checks[76] = milpqex.C1915.Wrap(context);
            checks[77] = milpqex.C1930.Wrap(context);
            checks[78] = milpqex.C1945.Wrap(context);
            checks[79] = milpqex.C2000.Wrap(context);
            checks[80] = milpqex.C2015.Wrap(context);
            checks[81] = milpqex.C2030.Wrap(context);
            checks[82] = milpqex.C2045.Wrap(context);
            checks[83] = milpqex.C2100.Wrap(context);
            checks[84] = milpqex.C2115.Wrap(context);
            checks[85] = milpqex.C2130.Wrap(context);
            checks[86] = milpqex.C2145.Wrap(context);
            checks[87] = milpqex.C2200.Wrap(context);
            checks[88] = milpqex.C2215.Wrap(context);
            checks[89] = milpqex.C2230.Wrap(context);
            checks[90] = milpqex.C2245.Wrap(context);
            checks[91] = milpqex.C2300.Wrap(context);
            checks[92] = milpqex.C2315.Wrap(context);
            checks[93] = milpqex.C2330.Wrap(context);
            checks[94] = milpqex.C2345.Wrap(context);
            checks[95] = milpqex.C2400.Wrap(context);
            checks[96] = milpqex.C2415.Wrap(context);
            checks[97] = milpqex.C2430.Wrap(context);
            checks[98] = milpqex.C2445.Wrap(context);
            checks[99] = milpqex.C2500.Wrap(context);

            return new InternalQuarterHourLoadProfileV1()
            {
                Id = new M_ILPQKEY() { IDN = milpqex.IDN, KSE = milpqex.KSE, DTQ = milpqex.DTQ, TYPQ = milpqex.TYPQ }.GetId(context.Encryptor),
                CompanyId = new SINFOKEY() { IDN = milpqex.IDN }.GetId(context.Encryptor),
                DeviceInternalKey = milpqex.KSE,
                SupplyPointCode = milpqex.CODUTE,
                Source = milpqex.RSRC.Wrap(context),
                PhysicalQuantity = milpqex.TYPQ.Wrap(context),
                Timestamp = milpqex.DTQ,
                Values = values,
                Checks = checks,
                PrimaryElementRatioTransformer = milpqex.KAPI,
                SecondaryElementRatioTransformer = milpqex.KASI
            };
        }

        public static InternalQuarterHourLoadProfileV1 MapInternalQuarterHourLoadProfileV1(M_ILPQTEx milpqex, ITrnContext context)
        {
            double?[] values = new double?[LoadProfileMaxLength];
            TrnEnum<MdmLoadProfileValidityRawData>[] checks = new TrnEnum<MdmLoadProfileValidityRawData>[LoadProfileMaxLength];

            values[0] = milpqex.H0015;
            values[1] = milpqex.H0030;
            values[2] = milpqex.H0045;
            values[3] = milpqex.H0100;
            values[4] = milpqex.H0115;
            values[5] = milpqex.H0130;
            values[6] = milpqex.H0145;
            values[7] = milpqex.H0200;
            values[8] = milpqex.H0215;
            values[9] = milpqex.H0230;
            values[10] = milpqex.H0245;
            values[11] = milpqex.H0300;
            values[12] = milpqex.H0315;
            values[13] = milpqex.H0330;
            values[14] = milpqex.H0345;
            values[15] = milpqex.H0400;
            values[16] = milpqex.H0415;
            values[17] = milpqex.H0430;
            values[18] = milpqex.H0445;
            values[19] = milpqex.H0500;
            values[20] = milpqex.H0515;
            values[21] = milpqex.H0530;
            values[22] = milpqex.H0545;
            values[23] = milpqex.H0600;
            values[24] = milpqex.H0615;
            values[25] = milpqex.H0630;
            values[26] = milpqex.H0645;
            values[27] = milpqex.H0700;
            values[28] = milpqex.H0715;
            values[29] = milpqex.H0730;
            values[30] = milpqex.H0745;
            values[31] = milpqex.H0800;
            values[32] = milpqex.H0815;
            values[33] = milpqex.H0830;
            values[34] = milpqex.H0845;
            values[35] = milpqex.H0900;
            values[36] = milpqex.H0915;
            values[37] = milpqex.H0930;
            values[38] = milpqex.H0945;
            values[39] = milpqex.H1000;
            values[40] = milpqex.H1015;
            values[41] = milpqex.H1030;
            values[42] = milpqex.H1045;
            values[43] = milpqex.H1100;
            values[44] = milpqex.H1115;
            values[45] = milpqex.H1130;
            values[46] = milpqex.H1145;
            values[47] = milpqex.H1200;
            values[48] = milpqex.H1215;
            values[49] = milpqex.H1230;
            values[50] = milpqex.H1245;
            values[51] = milpqex.H1300;
            values[52] = milpqex.H1315;
            values[53] = milpqex.H1330;
            values[54] = milpqex.H1345;
            values[55] = milpqex.H1400;
            values[56] = milpqex.H1415;
            values[57] = milpqex.H1430;
            values[58] = milpqex.H1445;
            values[59] = milpqex.H1500;
            values[60] = milpqex.H1515;
            values[61] = milpqex.H1530;
            values[62] = milpqex.H1545;
            values[63] = milpqex.H1600;
            values[64] = milpqex.H1615;
            values[65] = milpqex.H1630;
            values[66] = milpqex.H1645;
            values[67] = milpqex.H1700;
            values[68] = milpqex.H1715;
            values[69] = milpqex.H1730;
            values[70] = milpqex.H1745;
            values[71] = milpqex.H1800;
            values[72] = milpqex.H1815;
            values[73] = milpqex.H1830;
            values[74] = milpqex.H1845;
            values[75] = milpqex.H1900;
            values[76] = milpqex.H1915;
            values[77] = milpqex.H1930;
            values[78] = milpqex.H1945;
            values[79] = milpqex.H2000;
            values[80] = milpqex.H2015;
            values[81] = milpqex.H2030;
            values[82] = milpqex.H2045;
            values[83] = milpqex.H2100;
            values[84] = milpqex.H2115;
            values[85] = milpqex.H2130;
            values[86] = milpqex.H2145;
            values[87] = milpqex.H2200;
            values[88] = milpqex.H2215;
            values[89] = milpqex.H2230;
            values[90] = milpqex.H2245;
            values[91] = milpqex.H2300;
            values[92] = milpqex.H2315;
            values[93] = milpqex.H2330;
            values[94] = milpqex.H2345;
            values[95] = milpqex.H2400;
            values[96] = milpqex.H2415;
            values[97] = milpqex.H2430;
            values[98] = milpqex.H2445;
            values[99] = milpqex.H2500;

            checks[0] = milpqex.C0015.Wrap(context);
            checks[1] = milpqex.C0030.Wrap(context);
            checks[2] = milpqex.C0045.Wrap(context);
            checks[3] = milpqex.C0100.Wrap(context);
            checks[4] = milpqex.C0115.Wrap(context);
            checks[5] = milpqex.C0130.Wrap(context);
            checks[6] = milpqex.C0145.Wrap(context);
            checks[7] = milpqex.C0200.Wrap(context);
            checks[8] = milpqex.C0215.Wrap(context);
            checks[9] = milpqex.C0230.Wrap(context);
            checks[10] = milpqex.C0245.Wrap(context);
            checks[11] = milpqex.C0300.Wrap(context);
            checks[12] = milpqex.C0315.Wrap(context);
            checks[13] = milpqex.C0330.Wrap(context);
            checks[14] = milpqex.C0345.Wrap(context);
            checks[15] = milpqex.C0400.Wrap(context);
            checks[16] = milpqex.C0415.Wrap(context);
            checks[17] = milpqex.C0430.Wrap(context);
            checks[18] = milpqex.C0445.Wrap(context);
            checks[19] = milpqex.C0500.Wrap(context);
            checks[20] = milpqex.C0515.Wrap(context);
            checks[21] = milpqex.C0530.Wrap(context);
            checks[22] = milpqex.C0545.Wrap(context);
            checks[23] = milpqex.C0600.Wrap(context);
            checks[24] = milpqex.C0615.Wrap(context);
            checks[25] = milpqex.C0630.Wrap(context);
            checks[26] = milpqex.C0645.Wrap(context);
            checks[27] = milpqex.C0700.Wrap(context);
            checks[28] = milpqex.C0715.Wrap(context);
            checks[29] = milpqex.C0730.Wrap(context);
            checks[30] = milpqex.C0745.Wrap(context);
            checks[31] = milpqex.C0800.Wrap(context);
            checks[32] = milpqex.C0815.Wrap(context);
            checks[33] = milpqex.C0830.Wrap(context);
            checks[34] = milpqex.C0845.Wrap(context);
            checks[35] = milpqex.C0900.Wrap(context);
            checks[36] = milpqex.C0915.Wrap(context);
            checks[37] = milpqex.C0930.Wrap(context);
            checks[38] = milpqex.C0945.Wrap(context);
            checks[39] = milpqex.C1000.Wrap(context);
            checks[40] = milpqex.C1015.Wrap(context);
            checks[41] = milpqex.C1030.Wrap(context);
            checks[42] = milpqex.C1045.Wrap(context);
            checks[43] = milpqex.C1100.Wrap(context);
            checks[44] = milpqex.C1115.Wrap(context);
            checks[45] = milpqex.C1130.Wrap(context);
            checks[46] = milpqex.C1145.Wrap(context);
            checks[47] = milpqex.C1200.Wrap(context);
            checks[48] = milpqex.C1215.Wrap(context);
            checks[49] = milpqex.C1230.Wrap(context);
            checks[50] = milpqex.C1245.Wrap(context);
            checks[51] = milpqex.C1300.Wrap(context);
            checks[52] = milpqex.C1315.Wrap(context);
            checks[53] = milpqex.C1330.Wrap(context);
            checks[54] = milpqex.C1345.Wrap(context);
            checks[55] = milpqex.C1400.Wrap(context);
            checks[56] = milpqex.C1415.Wrap(context);
            checks[57] = milpqex.C1430.Wrap(context);
            checks[58] = milpqex.C1445.Wrap(context);
            checks[59] = milpqex.C1500.Wrap(context);
            checks[60] = milpqex.C1515.Wrap(context);
            checks[61] = milpqex.C1530.Wrap(context);
            checks[62] = milpqex.C1545.Wrap(context);
            checks[63] = milpqex.C1600.Wrap(context);
            checks[64] = milpqex.C1615.Wrap(context);
            checks[65] = milpqex.C1630.Wrap(context);
            checks[66] = milpqex.C1645.Wrap(context);
            checks[67] = milpqex.C1700.Wrap(context);
            checks[68] = milpqex.C1715.Wrap(context);
            checks[69] = milpqex.C1730.Wrap(context);
            checks[70] = milpqex.C1745.Wrap(context);
            checks[71] = milpqex.C1800.Wrap(context);
            checks[72] = milpqex.C1815.Wrap(context);
            checks[73] = milpqex.C1830.Wrap(context);
            checks[74] = milpqex.C1845.Wrap(context);
            checks[75] = milpqex.C1900.Wrap(context);
            checks[76] = milpqex.C1915.Wrap(context);
            checks[77] = milpqex.C1930.Wrap(context);
            checks[78] = milpqex.C1945.Wrap(context);
            checks[79] = milpqex.C2000.Wrap(context);
            checks[80] = milpqex.C2015.Wrap(context);
            checks[81] = milpqex.C2030.Wrap(context);
            checks[82] = milpqex.C2045.Wrap(context);
            checks[83] = milpqex.C2100.Wrap(context);
            checks[84] = milpqex.C2115.Wrap(context);
            checks[85] = milpqex.C2130.Wrap(context);
            checks[86] = milpqex.C2145.Wrap(context);
            checks[87] = milpqex.C2200.Wrap(context);
            checks[88] = milpqex.C2215.Wrap(context);
            checks[89] = milpqex.C2230.Wrap(context);
            checks[90] = milpqex.C2245.Wrap(context);
            checks[91] = milpqex.C2300.Wrap(context);
            checks[92] = milpqex.C2315.Wrap(context);
            checks[93] = milpqex.C2330.Wrap(context);
            checks[94] = milpqex.C2345.Wrap(context);
            checks[95] = milpqex.C2400.Wrap(context);
            checks[96] = milpqex.C2415.Wrap(context);
            checks[97] = milpqex.C2430.Wrap(context);
            checks[98] = milpqex.C2445.Wrap(context);
            checks[99] = milpqex.C2500.Wrap(context);

            return new InternalQuarterHourLoadProfileV1()
            {
                Id = new M_ILPQKEY() { IDN = milpqex.IDN, KSE = milpqex.KSE, DTQ = milpqex.DTQ, TYPQ = milpqex.TYPQ }.GetId(context.Encryptor),
                CompanyId = new SINFOKEY() { IDN = milpqex.IDN }.GetId(context.Encryptor),
                DeviceInternalKey = milpqex.KSE,
                SupplyPointCode = milpqex.CODUTE,
                Source = milpqex.RSRC.Wrap(context),
                PhysicalQuantity = milpqex.TYPQ.Wrap(context),
                Timestamp = milpqex.DTQ,
                Values = values,
                Checks = checks,
                PrimaryElementRatioTransformer = milpqex.KAPI,
                SecondaryElementRatioTransformer = milpqex.KASI
            };
        }

        public static M_ILPQTH MapToHistoricalExportedQuarterHourLoadProfile(M_ILPQT milpqt, ITrnContext context)
        {
            M_ILPQTH result = new M_ILPQTH()
            {
                TDEST = milpqt.TDEST,
                AVOL = milpqt.AVOL,
                DTIM = milpqt.DTIM,
                DTPV = milpqt.DTPV,
                DTS = milpqt.DTS,
                FSTPV = milpqt.FSTPV,
                IDN = milpqt.IDN,
                KSE = milpqt.KSE,
                KMU = milpqt.KMU,
                NCE = milpqt.NCE,
                NCG = milpqt.NCG,
                NCK = milpqt.NCK,
                NCO = milpqt.NCO,
                RSRC = milpqt.RSRC,
                DTE = milpqt.DTE,
                DTQ = milpqt.DTQ,
                TYPQ = milpqt.TYPQ,
                DTP = DateTime.Now,
                H0015 = milpqt.H0015,
                H0030 = milpqt.H0030,
                H0045 = milpqt.H0045,
                H0100 = milpqt.H0100,
                H0115 = milpqt.H0115,
                H0130 = milpqt.H0130,
                H0145 = milpqt.H0145,
                H0200 = milpqt.H0200,
                H0215 = milpqt.H0215,
                H0230 = milpqt.H0230,
                H0245 = milpqt.H0245,
                H0300 = milpqt.H0300,
                H0315 = milpqt.H0315,
                H0330 = milpqt.H0330,
                H0345 = milpqt.H0345,
                H0400 = milpqt.H0400,
                H0415 = milpqt.H0415,
                H0430 = milpqt.H0430,
                H0445 = milpqt.H0445,
                H0500 = milpqt.H0500,
                H0515 = milpqt.H0515,
                H0530 = milpqt.H0530,
                H0545 = milpqt.H0545,
                H0600 = milpqt.H0600,
                H0615 = milpqt.H0615,
                H0630 = milpqt.H0630,
                H0645 = milpqt.H0645,
                H0700 = milpqt.H0700,
                H0715 = milpqt.H0715,
                H0730 = milpqt.H0730,
                H0745 = milpqt.H0745,
                H0800 = milpqt.H0800,
                H0815 = milpqt.H0815,
                H0830 = milpqt.H0830,
                H0845 = milpqt.H0845,
                H0900 = milpqt.H0900,
                H0915 = milpqt.H0915,
                H0930 = milpqt.H0930,
                H0945 = milpqt.H0945,
                H1000 = milpqt.H1000,
                H1015 = milpqt.H1015,
                H1030 = milpqt.H1030,
                H1045 = milpqt.H1045,
                H1100 = milpqt.H1100,
                H1115 = milpqt.H1115,
                H1130 = milpqt.H1130,
                H1145 = milpqt.H1145,
                H1200 = milpqt.H1200,
                H1215 = milpqt.H1215,
                H1230 = milpqt.H1230,
                H1245 = milpqt.H1245,
                H1300 = milpqt.H1300,
                H1315 = milpqt.H1315,
                H1330 = milpqt.H1330,
                H1345 = milpqt.H1345,
                H1400 = milpqt.H1400,
                H1415 = milpqt.H1415,
                H1430 = milpqt.H1430,
                H1445 = milpqt.H1445,
                H1500 = milpqt.H1500,
                H1515 = milpqt.H1515,
                H1530 = milpqt.H1530,
                H1545 = milpqt.H1545,
                H1600 = milpqt.H1600,
                H1615 = milpqt.H1615,
                H1630 = milpqt.H1630,
                H1645 = milpqt.H1645,
                H1700 = milpqt.H1700,
                H1715 = milpqt.H1715,
                H1730 = milpqt.H1730,
                H1745 = milpqt.H1745,
                H1800 = milpqt.H1800,
                H1815 = milpqt.H1815,
                H1830 = milpqt.H1830,
                H1845 = milpqt.H1845,
                H1900 = milpqt.H1900,
                H1915 = milpqt.H1915,
                H1930 = milpqt.H1930,
                H1945 = milpqt.H1945,
                H2000 = milpqt.H2000,
                H2015 = milpqt.H2015,
                H2030 = milpqt.H2030,
                H2045 = milpqt.H2045,
                H2100 = milpqt.H2100,
                H2115 = milpqt.H2115,
                H2130 = milpqt.H2130,
                H2145 = milpqt.H2145,
                H2200 = milpqt.H2200,
                H2215 = milpqt.H2215,
                H2230 = milpqt.H2230,
                H2245 = milpqt.H2245,
                H2300 = milpqt.H2300,
                H2315 = milpqt.H2315,
                H2330 = milpqt.H2330,
                H2345 = milpqt.H2345,
                H2400 = milpqt.H2400,
                H2415 = milpqt.H2415,
                H2430 = milpqt.H2430,
                H2445 = milpqt.H2445,
                H2500 = milpqt.H2500,
                C0015 = milpqt.C0015,
                C0030 = milpqt.C0030,
                C0045 = milpqt.C0045,
                C0100 = milpqt.C0100,
                C0115 = milpqt.C0115,
                C0130 = milpqt.C0130,
                C0145 = milpqt.C0145,
                C0200 = milpqt.C0200,
                C0215 = milpqt.C0215,
                C0230 = milpqt.C0230,
                C0245 = milpqt.C0245,
                C0300 = milpqt.C0300,
                C0315 = milpqt.C0315,
                C0330 = milpqt.C0330,
                C0345 = milpqt.C0345,
                C0400 = milpqt.C0400,
                C0415 = milpqt.C0415,
                C0430 = milpqt.C0430,
                C0445 = milpqt.C0445,
                C0500 = milpqt.C0500,
                C0515 = milpqt.C0515,
                C0530 = milpqt.C0530,
                C0545 = milpqt.C0545,
                C0600 = milpqt.C0600,
                C0615 = milpqt.C0615,
                C0630 = milpqt.C0630,
                C0645 = milpqt.C0645,
                C0700 = milpqt.C0700,
                C0715 = milpqt.C0715,
                C0730 = milpqt.C0730,
                C0745 = milpqt.C0745,
                C0800 = milpqt.C0800,
                C0815 = milpqt.C0815,
                C0830 = milpqt.C0830,
                C0845 = milpqt.C0845,
                C0900 = milpqt.C0900,
                C0915 = milpqt.C0915,
                C0930 = milpqt.C0930,
                C0945 = milpqt.C0945,
                C1000 = milpqt.C1000,
                C1015 = milpqt.C1015,
                C1030 = milpqt.C1030,
                C1045 = milpqt.C1045,
                C1100 = milpqt.C1100,
                C1115 = milpqt.C1115,
                C1130 = milpqt.C1130,
                C1145 = milpqt.C1145,
                C1200 = milpqt.C1200,
                C1215 = milpqt.C1215,
                C1230 = milpqt.C1230,
                C1245 = milpqt.C1245,
                C1300 = milpqt.C1300,
                C1315 = milpqt.C1315,
                C1330 = milpqt.C1330,
                C1345 = milpqt.C1345,
                C1400 = milpqt.C1400,
                C1415 = milpqt.C1415,
                C1430 = milpqt.C1430,
                C1445 = milpqt.C1445,
                C1500 = milpqt.C1500,
                C1515 = milpqt.C1515,
                C1530 = milpqt.C1530,
                C1545 = milpqt.C1545,
                C1600 = milpqt.C1600,
                C1615 = milpqt.C1615,
                C1630 = milpqt.C1630,
                C1645 = milpqt.C1645,
                C1700 = milpqt.C1700,
                C1715 = milpqt.C1715,
                C1730 = milpqt.C1730,
                C1745 = milpqt.C1745,
                C1800 = milpqt.C1800,
                C1815 = milpqt.C1815,
                C1830 = milpqt.C1830,
                C1845 = milpqt.C1845,
                C1900 = milpqt.C1900,
                C1915 = milpqt.C1915,
                C1930 = milpqt.C1930,
                C1945 = milpqt.C1945,
                C2000 = milpqt.C2000,
                C2015 = milpqt.C2015,
                C2030 = milpqt.C2030,
                C2045 = milpqt.C2045,
                C2100 = milpqt.C2100,
                C2115 = milpqt.C2115,
                C2130 = milpqt.C2130,
                C2145 = milpqt.C2145,
                C2200 = milpqt.C2200,
                C2215 = milpqt.C2215,
                C2230 = milpqt.C2230,
                C2245 = milpqt.C2245,
                C2300 = milpqt.C2300,
                C2315 = milpqt.C2315,
                C2330 = milpqt.C2330,
                C2345 = milpqt.C2345,
                C2400 = milpqt.C2400,
                C2415 = milpqt.C2415,
                C2430 = milpqt.C2430,
                C2445 = milpqt.C2445,
                C2500 = milpqt.C2500,
            };

            return result;
        }


        public static MdmDaylightSaving MapMdmDaylightSavingBySampledate(DateTime? sampleDate, TrnTimeZone? timeZone)
        {
            var isDaylightSavingsTransitionStartDay = false;
            var isDaylightSavingsTransitionEndDay = false;

            if (sampleDate.HasValue && timeZone.HasValue)
            {
                var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(timeZone.Value);
                isDaylightSavingsTransitionStartDay = sampleDate.Value.IsDaylightSavingsTransitionStartDay(timeZoneInfo);
                isDaylightSavingsTransitionEndDay = sampleDate.Value.IsDaylightSavingsTransitionEndDay(timeZoneInfo);
            }

            if (isDaylightSavingsTransitionStartDay)
            {
                return MdmDaylightSaving.SpringForward;
            }
            else if (isDaylightSavingsTransitionEndDay)
            {
                return MdmDaylightSaving.WinterFallBack;
            }
            else
            {
                return MdmDaylightSaving.Default;
            }
        }

        public static MdmDaylightSaving MapMdmDaylightSavingByYearAndMonth(int year, int month, TrnTimeZone? timeZone)
        {
            var daylightSaving = MdmDaylightSaving.Default;

            DateTime firstOfYearMonth = new DateTime(year, month, 1);

            if (timeZone.HasValue)
            {
                var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(timeZone.Value);
                var daylightSavingsTransitionStartDay = firstOfYearMonth.GetDaylightSavingsTransitionStartDay(timeZoneInfo);
                var daylightSavingsTransitionEndDay = firstOfYearMonth.GetDaylightSavingsTransitionEndDay(timeZoneInfo);
                var isDaylightSavingsTransitionStartMonth = firstOfYearMonth <= daylightSavingsTransitionStartDay && daylightSavingsTransitionStartDay <= firstOfYearMonth.AddMonths(1);
                var isDaylightSavingsTransitionEndDay = firstOfYearMonth <= daylightSavingsTransitionEndDay && daylightSavingsTransitionEndDay <= firstOfYearMonth.AddMonths(1);

                if (isDaylightSavingsTransitionStartMonth)
                {
                    daylightSaving = MdmDaylightSaving.SpringForward;
                }

                if (isDaylightSavingsTransitionEndDay)
                {
                    daylightSaving = MdmDaylightSaving.WinterFallBack;
                }
            }

            return daylightSaving;
        }

        public static M_ILPQP MapInternalDeviceLoadProfileForProcessingV1(InternalDeviceLoadProfileForProcessingV1 internalLoadProfile, DateTime receivingDate, IMdmContext context)
        {
            var sinfoKey = TrnModelKey.FromId<SINFOKEY>(internalLoadProfile.CompanyId, context.Encryptor);
            var mseKey = TrnModelKey.FromId<MSEKEY>(internalLoadProfile.DeviceId, context.Encryptor);

            var loadProfile = internalLoadProfile.LoadProfile;
            ValidateLoadProfileForProcessing(loadProfile);

            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(loadProfile.TimeZone);

            double?[] values = new double?[LoadProfileMaxLength];
            MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[LoadProfileMaxLength];
            Array.Copy(loadProfile.Values, 0, values, 0, loadProfile.Values.Length > LoadProfileMaxLength ? LoadProfileMaxLength : loadProfile.Values.Length);
            Array.Copy(loadProfile.Checks, 0, checks, 0, loadProfile.Checks.Length > LoadProfileMaxLength ? LoadProfileMaxLength : loadProfile.Checks.Length);

            var dtNow = DateTime.Now;

            var nco = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesOk(loadProfile.Checks);
            var nck = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesKo(loadProfile.Checks);
            var nce = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesNullOrEmpty(loadProfile.Timestamp.Value, loadProfile.Checks, timeZoneInfo);
            var ncg = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfOutage(loadProfile.Checks);
            var avol = QuarterHourLoadProfileRawDataV1MappingHelper.GetAggregatedVolume(loadProfile.Timestamp.Value, timeZoneInfo, loadProfile.Values, loadProfile.Checks);

            var result = new M_ILPQP()
            {
                FST = MdmLoadProfileStatus.New,
                IDN = sinfoKey.IDN,
                KSE = mseKey.KSE,
                DTQ = loadProfile.Timestamp.Value,
                TYPQ = loadProfile.PhysicalQuantity.Value,
                DTE = receivingDate,
                RSRC = loadProfile.Source ?? MdmExternalDataSource.Hes,
                DTIM = dtNow,
                NCO = nco,
                NCK = nck,
                NCE = nce,
                NCG = ncg,
                AVOL = avol,
                H0015 = values[0],
                H0030 = values[1],
                H0045 = values[2],
                H0100 = values[3],
                H0115 = values[4],
                H0130 = values[5],
                H0145 = values[6],
                H0200 = values[7],
                H0215 = values[8],
                H0230 = values[9],
                H0245 = values[10],
                H0300 = values[11],
                H0315 = values[12],
                H0330 = values[13],
                H0345 = values[14],
                H0400 = values[15],
                H0415 = values[16],
                H0430 = values[17],
                H0445 = values[18],
                H0500 = values[19],
                H0515 = values[20],
                H0530 = values[21],
                H0545 = values[22],
                H0600 = values[23],
                H0615 = values[24],
                H0630 = values[25],
                H0645 = values[26],
                H0700 = values[27],
                H0715 = values[28],
                H0730 = values[29],
                H0745 = values[30],
                H0800 = values[31],
                H0815 = values[32],
                H0830 = values[33],
                H0845 = values[34],
                H0900 = values[35],
                H0915 = values[36],
                H0930 = values[37],
                H0945 = values[38],
                H1000 = values[39],
                H1015 = values[40],
                H1030 = values[41],
                H1045 = values[42],
                H1100 = values[43],
                H1115 = values[44],
                H1130 = values[45],
                H1145 = values[46],
                H1200 = values[47],
                H1215 = values[48],
                H1230 = values[49],
                H1245 = values[50],
                H1300 = values[51],
                H1315 = values[52],
                H1330 = values[53],
                H1345 = values[54],
                H1400 = values[55],
                H1415 = values[56],
                H1430 = values[57],
                H1445 = values[58],
                H1500 = values[59],
                H1515 = values[60],
                H1530 = values[61],
                H1545 = values[62],
                H1600 = values[63],
                H1615 = values[64],
                H1630 = values[65],
                H1645 = values[66],
                H1700 = values[67],
                H1715 = values[68],
                H1730 = values[69],
                H1745 = values[70],
                H1800 = values[71],
                H1815 = values[72],
                H1830 = values[73],
                H1845 = values[74],
                H1900 = values[75],
                H1915 = values[76],
                H1930 = values[77],
                H1945 = values[78],
                H2000 = values[79],
                H2015 = values[80],
                H2030 = values[81],
                H2045 = values[82],
                H2100 = values[83],
                H2115 = values[84],
                H2130 = values[85],
                H2145 = values[86],
                H2200 = values[87],
                H2215 = values[88],
                H2230 = values[89],
                H2245 = values[90],
                H2300 = values[91],
                H2315 = values[92],
                H2330 = values[93],
                H2345 = values[94],
                H2400 = values[95],
                H2415 = values[96],
                H2430 = values[97],
                H2445 = values[98],
                H2500 = values[99],
                C0015 = checks[0],
                C0030 = checks[1],
                C0045 = checks[2],
                C0100 = checks[3],
                C0115 = checks[4],
                C0130 = checks[5],
                C0145 = checks[6],
                C0200 = checks[7],
                C0215 = checks[8],
                C0230 = checks[9],
                C0245 = checks[10],
                C0300 = checks[11],
                C0315 = checks[12],
                C0330 = checks[13],
                C0345 = checks[14],
                C0400 = checks[15],
                C0415 = checks[16],
                C0430 = checks[17],
                C0445 = checks[18],
                C0500 = checks[19],
                C0515 = checks[20],
                C0530 = checks[21],
                C0545 = checks[22],
                C0600 = checks[23],
                C0615 = checks[24],
                C0630 = checks[25],
                C0645 = checks[26],
                C0700 = checks[27],
                C0715 = checks[28],
                C0730 = checks[29],
                C0745 = checks[30],
                C0800 = checks[31],
                C0815 = checks[32],
                C0830 = checks[33],
                C0845 = checks[34],
                C0900 = checks[35],
                C0915 = checks[36],
                C0930 = checks[37],
                C0945 = checks[38],
                C1000 = checks[39],
                C1015 = checks[40],
                C1030 = checks[41],
                C1045 = checks[42],
                C1100 = checks[43],
                C1115 = checks[44],
                C1130 = checks[45],
                C1145 = checks[46],
                C1200 = checks[47],
                C1215 = checks[48],
                C1230 = checks[49],
                C1245 = checks[50],
                C1300 = checks[51],
                C1315 = checks[52],
                C1330 = checks[53],
                C1345 = checks[54],
                C1400 = checks[55],
                C1415 = checks[56],
                C1430 = checks[57],
                C1445 = checks[58],
                C1500 = checks[59],
                C1515 = checks[60],
                C1530 = checks[61],
                C1545 = checks[62],
                C1600 = checks[63],
                C1615 = checks[64],
                C1630 = checks[65],
                C1645 = checks[66],
                C1700 = checks[67],
                C1715 = checks[68],
                C1730 = checks[69],
                C1745 = checks[70],
                C1800 = checks[71],
                C1815 = checks[72],
                C1830 = checks[73],
                C1845 = checks[74],
                C1900 = checks[75],
                C1915 = checks[76],
                C1930 = checks[77],
                C1945 = checks[78],
                C2000 = checks[79],
                C2015 = checks[80],
                C2030 = checks[81],
                C2045 = checks[82],
                C2100 = checks[83],
                C2115 = checks[84],
                C2130 = checks[85],
                C2145 = checks[86],
                C2200 = checks[87],
                C2215 = checks[88],
                C2230 = checks[89],
                C2245 = checks[90],
                C2300 = checks[91],
                C2315 = checks[92],
                C2330 = checks[93],
                C2345 = checks[94],
                C2400 = checks[95],
                C2415 = checks[96],
                C2430 = checks[97],
                C2445 = checks[98],
                C2500 = checks[99],
                FSTPV = null,
                DTPV = null,
                PTAG = null,
                UCD = dtNow
            };

            return result;
        }

        private static void ValidateLoadProfileForProcessing(InternalQuarterHourLoadProfileRawDataV1 loadProfile)
        {
            if (loadProfile == null)
                throw new Exception("Missing load profile info");

            if (loadProfile.Timestamp == null)
                throw new Exception("Missing load profile timestamp");

            if (loadProfile.PhysicalQuantity == null)
                throw new Exception("Missing load profile physical quantity");

            if (loadProfile.Checks.IsNullOrEmpty())
                throw new Exception("Missing load profile checks");

            if (loadProfile.Values.IsNullOrEmpty())
                throw new Exception("Missing load profile samples");
        }
    }
}
