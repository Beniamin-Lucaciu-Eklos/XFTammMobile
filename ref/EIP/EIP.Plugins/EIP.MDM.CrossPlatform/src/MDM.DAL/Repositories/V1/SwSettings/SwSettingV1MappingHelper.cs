using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings
{
    public static class SwSettingV1MappingHelper
    {
        public static DefaultWorkOrderCommandSettingsV1 MapDefaultWorkOrderCommandSettingsV1(List<CFGNEG> cfgnegItems, ITrnContext context)
        {
            Func<string, CFGNEG> getItem = (param) =>
            {
                return cfgnegItems.Where(x => x.PARAM == param).FirstOrDefault();
            };

            Func<CFGNEG, CustomStringSettingV1> mapCustomStringSetting = (item) =>
            {
                var css = new CustomStringSettingV1();

                if (item != null && item.VALPARAM != null)
                {
                    string[] splitArray = item.VALPARAM.SafeSplit(TrnSeparators.ValuesSeparator);
                    if (splitArray != null && splitArray.Length == 2)
                    {
                        css.Description = splitArray[0];
                        css.Value = splitArray[1];
                    }
                }

                return css;
            };

            Func<CFGNEG, CustomUintSettingV1> mapCustomUintSetting = (item) =>
            {
                var css = new CustomUintSettingV1();

                if (item != null && item.VALPARAM != null)
                {
                    string[] splitArray = item.VALPARAM.SafeSplit(TrnSeparators.ValuesSeparator);
                    if (splitArray != null && splitArray.Length == 2)
                    {
                        css.Description = splitArray[0];
                        css.Value = splitArray[1].TryParseAsUInt(CultureInfo.InvariantCulture);
                    }
                }

                return css;
            };

            Func<CFGNEG, bool?> parseAsBoolean = (item) =>
            {
                return item != null && !item.VALPARAM.IsNullOrWhiteSpace() ? item.VALPARAM == ORMConstants.StringBoolTrueValue : (bool?)null;
            };

            var dto = new DefaultWorkOrderCommandSettingsV1();
            dto.TariffConfigurations = new List<DayTariffConfigurationV1>();

            if (!cfgnegItems.IsNullOrEmpty())
            {
                var cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode1);
                dto.CustomTariff1 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode2);
                dto.CustomTariff2 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode3);
                dto.CustomTariff3 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode4);
                dto.CustomTariff4 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency);
                dto.LoadProfileSamplingFrequency = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode);
                dto.CalendarCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode);
                dto.PegiCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1);
                dto.DeviceDisplayCustomMessage1 = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2);
                dto.DeviceDisplayCustomMessage2 = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3);
                dto.DeviceDisplayCustomMessage3 = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4);
                dto.DeviceDisplayCustomMessage4 = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5);
                dto.DeviceDisplayCustomMessage5 = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription);
                dto.DeviceDisplayTraderDescription = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber);
                dto.DeviceDisplayTraderPhoneNumber = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode1);
                dto.DeviceDisplayCustomCode1 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode2);
                dto.DeviceDisplayCustomCode2 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode3);
                dto.DeviceDisplayCustomCode3 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode4);
                dto.DeviceDisplayCustomCode4 = mapCustomStringSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate);
                dto.DeviceDisplaySupplyContractStartDate = cfgneg?.VALPARAM?.TryUnPackDateTimeyyyyMMddHHmmss();

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayMessageMode);
                dto.DeviceDisplayMessageMode = cfgneg?.VALPARAM?.TryParseDbValue<MdmDeviceDisplayMessageMode>(true);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCompanyCode);
                dto.CompanyCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderBillingStartDate);
                dto.BillingStartDate = cfgneg?.VALPARAM?.TryUnPackDateTimeyyyyMMddHHmmss();

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderTsen);
                dto.Tsen = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate);
                dto.SupplyStartDate = cfgneg?.VALPARAM?.TryUnPackDateTimeyyyyMMddHHmmss();

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate);
                dto.SupplyEndDate = cfgneg?.VALPARAM?.TryUnPackDateTimeyyyyMMddHHmmss();

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomNumberOfTokenValidityDays1);
                dto.CustomNumberOfTokenValidityDays1 = mapCustomUintSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderCustomNumberOfTokenValidityDays2);
                dto.CustomNumberOfTokenValidityDays2 = mapCustomUintSetting(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderGeographicalAreaCode);
                dto.GeographicalAreaCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode);
                dto.UnidirectionalSupplyTariffCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode);
                dto.BidirectionalSupplyTariffCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply);
                dto.BidirectionalSupply = parseAsBoolean(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower);
                dto.MonoPhaseDeviceEngagedPower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower);
                dto.MonoPhaseDeviceAvailablePower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower);
                dto.ThreePhaseDeviceEngagedPower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower);
                dto.ThreePhaseDeviceAvailablePower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower);
                dto.SemiDirectDeviceEngagedPower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower);
                dto.SemiDirectDeviceAvailablePower = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderBillingPeriodicity);
                dto.BillingPeriodicity = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode);
                dto.DeviceDisplayCustomerCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderReadingDay);
                dto.ReadingDay = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderReadingMonth);
                dto.ReadingMonth = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderReadingRecurrence);
                dto.ReadingRecurrence = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode);
                dto.DeviceDisplayCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor);
                dto.ReductionFactor = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer);
                dto.PrimaryElementRatioTransformer = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer);
                dto.SecondaryElementRatioTransformer = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply);
                dto.DisconnectableSupply = parseAsBoolean(cfgneg);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderEnabledCategoriesForCompanyCode);
               
                dto.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>();
               
                if (cfgneg != null && !cfgneg.VALPARAM.IsNullOrEmpty())
                {
                    var categories = cfgneg.VALPARAM.SafeSplit(TrnSeparators.ValuesSeparator);
                    if (!categories.IsNullOrEmpty())
                    {
                        categories.Each(x =>
                        {
                            var commandCategory = x.TryParseDbValue<MdmCommandCategory>(true)?.Value;
                            if (commandCategory != null)
                                dto.EnabledCategoriesForCompanyCode.Add(commandCategory.Value);
                        });
                    }
                }

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderMondayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Monday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderTuesdayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Tuesday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderWednesdayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Wednesday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderThursdayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Thursday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderFridayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Friday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSaturdayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Saturday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderSundayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Sunday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderBeforeHolidayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.BeforeHoliday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderHolidayTariffConfigurations);
                dto.TariffConfigurations.Add(MapDayTariffConfiguration(cfgneg, MdmTariffDay.Holiday));

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderNetworkConnectionKind);
                dto.NetworkConnectionKind = cfgneg?.VALPARAM?.TryParseDbValue<MdmNetworkConnectionKind>(true);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderAlternativeSupplyPointCode);
                dto.AlternativeSupplyPointCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderTechnologyCode);
                dto.TechnologyCode = cfgneg?.VALPARAM;

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderRetryIntervalMinutes);
                dto.RetryIntervalMinutes = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);

                cfgneg = getItem(MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfilesDepthDays);
                dto.LoadProfilesDepthDays = cfgneg?.VALPARAM?.TryParseAsUInt(CultureInfo.InvariantCulture);
            }

            return dto;
        }

        public static DayTariffConfigurationV1 MapDayTariffConfiguration(string valparam, MdmTariffDay day)
        {
            var tariffConfiguration = new DayTariffConfigurationV1()
            {
                Day = day,
            };

            if (!valparam.IsNullOrEmpty())
            {
                var configurations = valparam.SafeSplit(TrnSeparators.PropertiesSeparator);

                foreach (var configuration in configurations)
                {
                    var splittedItems = configuration.SafeSplit(TrnSeparators.ValuesSeparator);
                    if (splittedItems != null && splittedItems.Length == 2)
                    {
                        var code = splittedItems.First();
                        var endTime = splittedItems.Last().TryUnPackTimeHHmmss();

                        if (tariffConfiguration.Configurations == null)
                            tariffConfiguration.Configurations = new List<TariffConfigurationV1>();

                        tariffConfiguration.Configurations.Add(new TariffConfigurationV1 { Code = code, EndTime = endTime });
                    }
                }
            }

            return tariffConfiguration;
        }

        public static DayTariffConfigurationV1 MapDayTariffConfiguration(CFGNEG cfgneg, MdmTariffDay day)
        {
            string valparam = cfgneg != null ? cfgneg.VALPARAM : "";

            return MapDayTariffConfiguration(valparam, day);
        }

        public static List<CFGNEG> MapDefaultWorkOrderCommandSettingsToCFGNEGV1(string companyId, DefaultWorkOrderCommandSettingsV1 dto, ITrnContext context)
        {
            Func<DayTariffConfigurationV1, string> mapDayTariffConfiguration = (dayConfiguration) =>
            {
                Func<TariffConfigurationV1, string> mapTariffConfiguration = (tariffConfiguration) =>
                {
                    string rawCode = tariffConfiguration.Code?.Replace(TrnSeparators.ValuesSeparator, string.Empty)?
                                    .Replace(TrnSeparators.PropertiesSeparator, string.Empty);

                    string packedTime = tariffConfiguration.EndTime.TryPackTimeHHmmss();

                    return new string[] { rawCode, packedTime }.SafeJoin(TrnSeparators.ValuesSeparator);
                };

                string tariffConfigurations = null;

                if (dayConfiguration != null && !dayConfiguration.Configurations.IsNullOrEmpty())
                {
                    var rawConfigurations = new List<string>();

                    foreach (var configuration in dayConfiguration.Configurations)
                    {
                        var rawConfiguration = mapTariffConfiguration(configuration);
                        rawConfigurations.Add(rawConfiguration);
                    }

                    tariffConfigurations = rawConfigurations.SafeJoin(TrnSeparators.PropertiesSeparator);
                }

                return tariffConfigurations;
            };

            var keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor);

            var items = new List<CFGNEG>();

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode1,
                VALPARAM = new string[] { dto.CustomTariff1?.Description, dto.CustomTariff1?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode2,
                VALPARAM = new string[] { dto.CustomTariff2?.Description, dto.CustomTariff2?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode3,
                VALPARAM = new string[] { dto.CustomTariff3?.Description, dto.CustomTariff3?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomTariffCode4,
                VALPARAM = new string[] { dto.CustomTariff4?.Description, dto.CustomTariff4?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency,
                VALPARAM = dto.LoadProfileSamplingFrequency?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode,
                VALPARAM = dto.CalendarCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode,
                VALPARAM = dto.PegiCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1,
                VALPARAM = dto.DeviceDisplayCustomMessage1,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2,
                VALPARAM = dto.DeviceDisplayCustomMessage2,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3,
                VALPARAM = dto.DeviceDisplayCustomMessage3,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4,
                VALPARAM = dto.DeviceDisplayCustomMessage4,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5,
                VALPARAM = dto.DeviceDisplayCustomMessage5,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription,
                VALPARAM = dto.DeviceDisplayTraderDescription,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber,
                VALPARAM = dto.DeviceDisplayTraderPhoneNumber,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode1,
                VALPARAM = new string[] { dto.DeviceDisplayCustomCode1?.Description, dto.DeviceDisplayCustomCode1?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode2,
                VALPARAM = new string[] { dto.DeviceDisplayCustomCode2?.Description, dto.DeviceDisplayCustomCode2?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode3,
                VALPARAM = new string[] { dto.DeviceDisplayCustomCode3?.Description, dto.DeviceDisplayCustomCode3?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomCode4,
                VALPARAM = new string[] { dto.DeviceDisplayCustomCode4?.Description, dto.DeviceDisplayCustomCode4?.Value }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate,
                VALPARAM = dto.DeviceDisplaySupplyContractStartDate?.PackDateTimeyyyyMMddHHmmss(),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayMessageMode,
                VALPARAM = dto.DeviceDisplayMessageMode?.GetDbValue(),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCompanyCode,
                VALPARAM = dto.CompanyCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderBillingStartDate,
                VALPARAM = dto.BillingStartDate?.PackDateTimeyyyyMMddHHmmss(),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderTsen,
                VALPARAM = dto.Tsen?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate,
                VALPARAM = dto.SupplyStartDate?.PackDateTimeyyyyMMddHHmmss(),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate,
                VALPARAM = dto.SupplyEndDate?.PackDateTimeyyyyMMddHHmmss(),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomNumberOfTokenValidityDays1,
                VALPARAM = new string[] { dto.CustomNumberOfTokenValidityDays1?.Description, dto.CustomNumberOfTokenValidityDays1?.Value?.ToString(CultureInfo.InvariantCulture) }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCustomNumberOfTokenValidityDays2,
                VALPARAM = new string[] { dto.CustomNumberOfTokenValidityDays2?.Description, dto.CustomNumberOfTokenValidityDays2?.Value?.ToString(CultureInfo.InvariantCulture) }.SafeJoin(TrnSeparators.ValuesSeparator),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderGeographicalAreaCode,
                VALPARAM = dto.GeographicalAreaCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode,
                VALPARAM = dto.UnidirectionalSupplyTariffCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode,
                VALPARAM = dto.BidirectionalSupplyTariffCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply,
                VALPARAM = (dto.BidirectionalSupply ?? false) ? ORMConstants.StringBoolTrueValue : ORMConstants.StringBoolFalseValue,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower,
                VALPARAM = dto.MonoPhaseDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower,
                VALPARAM = dto.MonoPhaseDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower,
                VALPARAM = dto.ThreePhaseDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower,
                VALPARAM = dto.ThreePhaseDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower,
                VALPARAM = dto.SemiDirectDeviceEngagedPower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower,
                VALPARAM = dto.SemiDirectDeviceAvailablePower?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderBillingPeriodicity,
                VALPARAM = dto.BillingPeriodicity?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode,
                VALPARAM = dto.DeviceDisplayCustomerCode,
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderReadingDay,
                VALPARAM = dto.ReadingDay?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderReadingMonth,
                VALPARAM = dto.ReadingMonth?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderReadingRecurrence,
                VALPARAM = dto.ReadingRecurrence?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode,
                VALPARAM = dto.DeviceDisplayCode?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor,
                VALPARAM = dto.ReductionFactor?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer,
                VALPARAM = dto.PrimaryElementRatioTransformer?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer,
                VALPARAM = dto.SecondaryElementRatioTransformer?.ToString(CultureInfo.InvariantCulture),
            });
            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply,
                VALPARAM = (dto.DisconnectableSupply ?? false) ? ORMConstants.StringBoolTrueValue : ORMConstants.StringBoolFalseValue,
            });

            string categoriesValparam = null;

            if (!dto.EnabledCategoriesForCompanyCode.IsNullOrEmpty())
                categoriesValparam = dto.EnabledCategoriesForCompanyCode.Select(x => x.GetDbValue()).SafeJoin(TrnSeparators.ValuesSeparator);

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderEnabledCategoriesForCompanyCode,
                VALPARAM = categoriesValparam,
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderMondayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Monday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderTuesdayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Tuesday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderWednesdayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Wednesday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderThursdayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Thursday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderFridayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Friday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSaturdayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Saturday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderSundayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Sunday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderBeforeHolidayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.BeforeHoliday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderHolidayTariffConfigurations,
                VALPARAM = mapDayTariffConfiguration(dto.TariffConfigurations?.Where(x => x.Day == MdmTariffDay.Holiday).FirstOrDefault()),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderNetworkConnectionKind,
                VALPARAM = dto.NetworkConnectionKind?.GetDbValue(),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderAlternativeSupplyPointCode,
                VALPARAM = dto.AlternativeSupplyPointCode,
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderTechnologyCode,
                VALPARAM = dto.TechnologyCode,
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderRetryIntervalMinutes,
                VALPARAM = dto.RetryIntervalMinutes?.ToString(CultureInfo.InvariantCulture),
            });

            items.Add(new CFGNEG
            {
                IDN = keySinfo.IDN,
                PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfilesDepthDays,
                VALPARAM = dto.LoadProfilesDepthDays?.ToString(CultureInfo.InvariantCulture),
            });

            return items;
        }

        public static CFGNEG MapSwSettingV1ToCFGNEG(SwSettingV1 swSetting, ITrnContext context)
        {
            M_SCFGKEY keyCfgneg = TrnModelKey.FromId<M_SCFGKEY>(swSetting.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(swSetting.Company?.Id, context.Encryptor);

            return new CFGNEG
            {
                IDN = keyCfgneg?.IDN ?? keySinfo.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }

        public static M_SCFG MapSwSettingV1ToM_SCFG(SwSettingV1 swSetting, ITrnContext context)
        {
            M_SCFGKEY keyCfgneg = TrnModelKey.FromId<M_SCFGKEY>(swSetting.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(swSetting.Company?.Id, context.Encryptor);

            return new M_SCFG
            {
                IDN = keyCfgneg?.IDN ?? keySinfo.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }

        public static SwSettingV1 MapSwSettingV1(CFGNEGEx cfgnegEx, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = cfgnegEx.GetId(context.Encryptor),
                Key = cfgnegEx.PARAM,
                Value = cfgnegEx.VALPARAM,
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(cfgnegEx, context)
            };
        }

        public static SwSettingV1 MapSwSettingV1(M_SCFGEx mscfgEx, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = mscfgEx.GetId(context.Encryptor),
                Key = mscfgEx.PARAM,
                Value = mscfgEx.VALPARAM,
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mscfgEx, context)
            };
        }

        public static SwSettingV1 MapSwSettingV1(CFGNEG cfgneg, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = cfgneg.GetId(context.Encryptor),
                Key = cfgneg.PARAM,
                Value = cfgneg.VALPARAM,
            };
        }

        public static SwSettingV1 MapSwSettingV1(M_SCFG mscfg, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = mscfg.GetId(context.Encryptor),
                Key = mscfg.PARAM,
                Value = mscfg.VALPARAM,
            };
        }

        public static SwSettingV1 MapSwSettingV1(SwSettingBaseInfoV1 swSetting, string idn, ITrnContext context)
        {
            var company = new CompanyMainInfoV1()
            {
                Id = new SINFOKEY() { IDN = idn }.GetId(context.Encryptor)
            };

            return MapSwSettingV1(swSetting, company, context);
        }

        public static SwSettingV1 MapSwSettingV1(SwSettingBaseInfoV1 swSetting, CompanyMainInfoV1 company, ITrnContext context)
        {
            var keySinfo = TrnModelKey.FromId<SINFOKEY>(company?.Id, context.Encryptor);
            return new SwSettingV1
            {
                Id = new M_SCFGKEY() { IDN = keySinfo.IDN, PARAM = swSetting.Key }.GetId(context.Encryptor),
                Key = swSetting.Key,
                Value = swSetting.Value,
                Company = company,
            };
        }

        public static CFGNEG MapM_SCFGToCFGNEG(M_SCFG mscfg)
        {
            return new CFGNEG
            {
                IDN = mscfg.IDN,
                PARAM = mscfg.PARAM,
                VALPARAM = mscfg.VALPARAM,
            };
        }

        public static CFGNEG MapSwSettingBaseInfoV1ToCFGNEG(SwSettingBaseInfoV1 swSetting, string idn, ITrnContext context)
        {
            return new CFGNEG
            {
                IDN = idn,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }

        public static M_SCFG MapSwSettingBaseInfoV1ToM_SCFG(SwSettingBaseInfoV1 swSetting, string idn, ITrnContext context)
        {
            return new M_SCFG
            {
                IDN = idn,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }
    }
}