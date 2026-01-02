using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication._0001_MonthlyCommunications;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using static Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication._0001_MonthlyCommunications.TestCaseHelper;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication
{
    public static class MonthlyCommunicationsMemberData
    {
        public static IEnumerable<object[]> GetTestCaseData()
        {
            yield return new object[] { CommunicationTest_1 };
            yield return new object[] { CommunicationTest_2 };
            yield return new object[] { CommunicationTest_3 };
            yield return new object[] { CommunicationTest_4 };
            yield return new object[] { CommunicationTest_5 };
            yield return new object[] { CommunicationTest_6 };
            yield return new object[] { CommunicationTest_7 };
            yield return new object[] { CommunicationTest_8 };
            yield return new object[] { CommunicationTest_9 };
            yield return new object[] { CommunicationTest_10 };
            yield return new object[] { CommunicationTest_11 };
            yield return new object[] { CommunicationTest_12 };
            yield return new object[] { CommunicationTest_13 };
            yield return new object[] { CommunicationTest_14 };
            yield return new object[] { CommunicationTest_15 };
            yield return new object[] { CommunicationTest_16 };
            yield return new object[] { CommunicationTest_17 };
            yield return new object[] { CommunicationTest_18 };
            yield return new object[] { CommunicationTest_19 };
            yield return new object[] { CommunicationTest_20 };
            yield return new object[] { CommunicationTest_21 };
            yield return new object[] { CommunicationTest_22 };
            yield return new object[] { CommunicationTest_23 };
            yield return new object[] { CommunicationTest_24 };
            yield return new object[] { CommunicationTest_25 };
            yield return new object[] { CommunicationTest_26 };
            yield return new object[] { CommunicationTest_27 };
            yield return new object[] { CommunicationTest_28 };
            yield return new object[] { CommunicationTest_29 };
            yield return new object[] { CommunicationTest_30 };
            yield return new object[] { CommunicationTest_31 };
            yield return new object[] { CommunicationTest_32 };
            yield return new object[] { CommunicationTest_33 };
            yield return new object[] { CommunicationTest_34 };
        }

        private static MemberData CommunicationTest_1 = new MemberData
        {
            description = "Test 1: Filter by PDM",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "IT250T19890315" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 27)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_315,
                DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315") 
            }
        };

        private static MemberData CommunicationTest_2 = new MemberData
        {
            description = "Test 2: Filter by PDM with Like",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Like,
                    Value = new List<string>() { "T19861" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 27)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_113,
                DeviceDataOutput.DeviceSerialNumber_029,
                DeviceDataOutput.DeviceSerialNumber_130
            }
        };

        private static MemberData CommunicationTest_3 = new MemberData
        {
            description = "Test 3: Filter by PDM",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "IT250T19861130" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 26)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { DeviceDataOutput.DeviceSerialNumber_130 }
        };

        private static MemberData CommunicationTest_4 = new MemberData
        {
            description = "Test 4: Filter by PDM",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "IT250T19890315" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 25)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { DeviceDataOutput.DeviceSerialNumber_315 }
        };

        private static MemberData CommunicationTest_5 = new MemberData
        {
            description = "Test 5: Filter by PDM",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "IT250T19890315" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 24),
                    ToValue = new DateTime(2022, 02, 25)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_6 = new MemberData
        {
            description = "Test 6: Filter by Date Range",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 24),
                    ToValue = new DateTime(2022, 02, 25)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() {
                DeviceDataOutput.DeviceSerialNumber_214,
                DeviceDataOutput.DeviceSerialNumber_130,
                DeviceDataOutput.DeviceSerialNumber_113,
                DeviceDataOutput.DeviceSerialNumber_029,
                DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_7 = new MemberData
        {
            description = "Test 7: Filter by Serial Number",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DeviceSerialNumber = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "PIT19861130" }
                },
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() {
                DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
            }
        };

        private static MemberData CommunicationTest_8 = new MemberData
        {
            description = "Test 8: Filter by Serial Number with Like",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DeviceSerialNumber = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Like,
                    Value = new List<string>() { "10" }
                },
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() {
                DeviceDataOutput.DeviceSerialNumber_029,
            }
        };

        private static MemberData CommunicationTest_9 = new MemberData
        {
            description = "Test 9: Filter by Serial Number with Date Range",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DeviceSerialNumber = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "PIT19861130" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 25)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() {
                DeviceDataOutput.DeviceSerialNumber_130,
            }
        };

        private static MemberData CommunicationTest_10 = new MemberData
        {
            description = "Test 10: Filter by Serial Number with Date Range",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DeviceSerialNumber = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "MIT19890315" }
                },

                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 24),
                    ToValue = new DateTime(2022, 02, 28)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_11 = new MemberData
        {
            description = "Test 11: Filter by Serial Number with Date Range",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DeviceSerialNumber = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { "MIT19890315" }
                },
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 24)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
                {
                    x.SupplyPointCode = string.Empty;
                    x.MdmPhysicalDeliveryPointsCategory = null;
                })
            }
        };

        private static MemberData CommunicationTest_12 = new MemberData
        {
            description = "Test 12: Filter by SPID Type",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(MdmPhysicalDeliveryPointsCategory.ElectricOutput, MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_029,
               DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
            }
        };

        private static MemberData CommunicationTest_13 = new MemberData
        {
            description = "Test 13: Filter by SPID Type and Date Range",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(MdmPhysicalDeliveryPointsCategory.ElectricOutput, MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 24)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_029,
               DeviceDataOutput.DeviceSerialNumber_130,
            }
        };

        private static MemberData CommunicationTest_14 = new MemberData
        {
            description = "Test 14: Filter by Protocol",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                HesProtocolCode = new TrnStringArrayFilter()
                {
                    Mode = TrnFilterMode.Equal,
                    Value = new List<string>() { DeviceHesProtocolCode.SIEMENS }
                },
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315")
            }
        };

        private static MemberData CommunicationTest_15 = new MemberData
        {
            description = "Test 15: Filter by Actual, Date Range and Search Mode",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 17)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_130,
               DeviceDataOutput.DeviceSerialNumber_029,
               DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_16 = new MemberData
        {
            description = "Test 16: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 17)
                },
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_130,
               DeviceDataOutput.DeviceSerialNumber_029
            }
        };

        private static MemberData CommunicationTest_17 = new MemberData
        {
            description = "Test 17: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 17)
                },
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_18 = new MemberData
        {
            description = "Test 18: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 28)
                },
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_113,
               DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
               {
                    x.SupplyPointCode = string.Empty;
                    x.MdmPhysicalDeliveryPointsCategory = null;
               }),
               DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
               DeviceDataOutput.DeviceSerialNumber_029,
               DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_19 = new MemberData
        {
            description = "Test 19: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 20),
                    ToValue = new DateTime(2022, 02, 28)
                },
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_113,
               DeviceDataOutput.DeviceSerialNumber_029
            }
        };

        private static MemberData CommunicationTest_20 = new MemberData
        {
            description = "Test 20: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllFailed),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 28)
                },
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
               DeviceDataOutput.DeviceSerialNumber_113,
               DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
               {
                    x.SupplyPointCode = string.Empty;
                    x.MdmPhysicalDeliveryPointsCategory = null;
               })
            }
        };

        private static MemberData CommunicationTest_21 = new MemberData
        {
            description = "Test 21: Filter by Actual, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.NoCommunications),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_113,
               DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
               {
                    x.SupplyPointCode = string.Empty;
                    x.MdmPhysicalDeliveryPointsCategory = null;
               }),
               DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_22 = new MemberData
        {
            description = "Test 22: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.NoCommunications),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 21),
                    ToValue = new DateTime(2022, 02, 22)
                },
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214
            }
        };

        private static MemberData CommunicationTest_23 = new MemberData
        {
            description = "Test 23: Filter by Actual, Date Range and Search Mode",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 28)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
               DeviceDataOutput.DeviceSerialNumber_214,
               DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
               DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
               {
                    x.SupplyPointCode = string.Empty;
                    x.MdmPhysicalDeliveryPointsCategory = null;
               }),
               DeviceDataOutput.DeviceSerialNumber_029,
               DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_24 = new MemberData
        {
            description = "Test 24: Filter by Actual, Date Range and Search Mode",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 28)
                },
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_25 = new MemberData
        {
            description = "Test 25: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 21),
                    ToValue = new DateTime(2022, 02, 25)
                },
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() 
            {
              DeviceDataOutput.DeviceSerialNumber_130
            }
        };

        private static MemberData CommunicationTest_26 = new MemberData
        {
            description = "Test 26: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false),
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_27 = new MemberData
        {
            description = "Test 27: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllFailed),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_28 = new MemberData
        {
            description = "Test 28: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully),
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() { }
        };

        private static MemberData CommunicationTest_29 = new MemberData
        {
            description = "Test 29: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.NoCommunications),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>() 
            {
                DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315")
            }
        };

        private static MemberData CommunicationTest_30 = new MemberData
        {
            description = "Test 30: Filter by Actual",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 14)
                }
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_214,
                DeviceDataOutput.DeviceSerialNumber_130,
                DeviceDataOutput.DeviceSerialNumber_113,
                DeviceDataOutput.DeviceSerialNumber_315,
                DeviceDataOutput.DeviceSerialNumber_029
            }
        };

        private static MemberData CommunicationTest_31 = new MemberData
        {
            description = "Test 31: Filter by Actual, Search Mode",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.NoCommunications, MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_214,
                DeviceDataOutput.DeviceSerialNumber_130.Clone().ChangeMemberDataProperties(x => x.SupplyPointCode = "IT250T19890315"),
                DeviceDataOutput.DeviceSerialNumber_113,
                DeviceDataOutput.DeviceSerialNumber_315.Clone().ChangeMemberDataProperties(x =>
                   {
                        x.SupplyPointCode = string.Empty;
                        x.MdmPhysicalDeliveryPointsCategory = null;
                   }),
                DeviceDataOutput.DeviceSerialNumber_029,
                DeviceDataOutput.DeviceSerialNumber_928
            }
        };

        private static MemberData CommunicationTest_32 = new MemberData
        {
            description = "Test 32: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 21),
                    ToValue = new DateTime(2022, 02, 25)
                },
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully, MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_130,
                DeviceDataOutput.DeviceSerialNumber_113,
                DeviceDataOutput.DeviceSerialNumber_029
            }
        };

        private static MemberData CommunicationTest_33 = new MemberData
        {
            description = "Test 33: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 14),
                    ToValue = new DateTime(2022, 02, 17)
                },
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully, MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully),
                DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(false)
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_928
            }
        };


        private static MemberData CommunicationTest_34 = new MemberData
        {
            description = "Test 34: Filter by Actual, Date Range, Search Mode and Expected",

            filters = new WebDeviceCommunicationPeriodInfoV1Filters()
            {
                DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 02, 17),
                    ToValue = new DateTime(2022, 02, 19)
                },
                DailyDeviceCommunicationOutcome = new TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome>(MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully, MdmDailyDeviceCommunicationOutcome.AllFailed),
                DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.AllDays),
            },

            ExpectedDevicesCommunications = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DeviceSerialNumber_928,
                DeviceDataOutput.DeviceSerialNumber_029,
                DeviceDataOutput.DeviceSerialNumber_130,
                DeviceDataOutput.DeviceSerialNumber_214
            }
        };
    }
}