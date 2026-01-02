using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.Alarms
{
    public static class AlarmV1MemberData
    {
        public static IEnumerable<object[]> GetTestCaseData()
        {
            yield return new object[] { AlarmTest_all };
            yield return new object[] { AlarmTest_1 };
            yield return new object[] { AlarmTest_1A };
            yield return new object[] { AlarmTest_2 };
            yield return new object[] { AlarmTest_3 };
            yield return new object[] { AlarmTest_4 };
            yield return new object[] { AlarmTest_5 };
            yield return new object[] { AlarmTest_5A };
            yield return new object[] { AlarmTest_5B };
            yield return new object[] { AlarmTest_5C };
            yield return new object[] { AlarmTest_5D };
            yield return new object[] { AlarmTest_6 };
            yield return new object[] { AlarmTest_7 };
            yield return new object[] { AlarmTest_8 };
        }

        private static readonly MemberData AlarmTest_all = new()
        {
            description = "Test - All filters",

            filters = new WebAlarmV1Filters()
            {
                SupplyPointCode = new TrnStringArrayFilter("IT250T19860625") { Mode = TrnFilterMode.Equal },
                DeviceSerialNumber = new TrnStringArrayFilter("UIT19860625") { Mode = TrnFilterMode.Equal },
                HesProtocolCode = new TrnStringArrayFilter(DeviceHesProtocolCode.EMH) { Mode = TrnFilterMode.Equal },
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DaysWithoutConsumption) { Mode = TrnFilterMode.Equal },

                Category = new TrnEnumArrayFilter<MdmAlarmCategory>()
                {
                    Value = new List<MdmAlarmCategory> { MdmAlarmCategory.Consumption },
                    Mode = TrnFilterMode.Equal
                },

                ElectricMeterCategory = new TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind>()
                {
                    Value = new List<MdmMeterCategoryForElectricServiceKind> { MdmMeterCategoryForElectricServiceKind.GME },
                    Mode = TrnFilterMode.Equal
                },

                PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>()
                {
                    Value = new List<MdmPhysicalDeliveryPointsCategory> { MdmPhysicalDeliveryPointsCategory.ElectricProduction },
                    Mode = TrnFilterMode.Equal
                },

                Source = new TrnEnumArrayFilter<MdmAlarmSource>()
                {
                    Value = new List<MdmAlarmSource> { MdmAlarmSource.Measurement },
                    Mode = TrnFilterMode.Equal
                },

                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.DaysWithoutConsumption;
                    el.Source = MdmAlarmSource.Measurement;
                    el.Category = MdmAlarmCategory.Consumption;
                    el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_1 = new()
        {
            description = "Test 1 - Search by PDM",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                SupplyPointCode = new TrnStringArrayFilter("IT250T19860625") { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = (uint)MdmDeviceEvent.FailedClockSynchro;
                    el.Source = MdmAlarmSource.Event;
                    el.Category = MdmAlarmCategory.Clock;
                    el.Status = MdmAlarmStatus.ToBeSolved;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                }),
                
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el => 
                {
                    el.Value = MdmAlarmValue.MissingDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.Low;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el => 
                {
                    el.Value = MdmAlarmValue.DaysWithoutConsumption;
                    el.Source = MdmAlarmSource.Measurement;
                    el.Category = MdmAlarmCategory.Consumption;
                    el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_1A = new()
        {
            description = "Test 1A - Search by PDM",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                SupplyPointCode = new TrnStringArrayFilter("IT250T19880214") { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 01, 01), new DateTime(2022, 01, 31), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_3,

                DeviceDataOutput.DataOutput_3.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.High;
                    el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_2 = new()
        {
            description = "Test 2 - Search by PDM and state",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                SupplyPointCode = new TrnStringArrayFilter("IT250T19860625") { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 02), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                }),
                
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.MissingDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.Low;
                }),
            }
        };

        private static readonly MemberData AlarmTest_3 = new()
        {
            description = "Test 3 - Search by Serial Number",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                DeviceSerialNumber = new TrnStringArrayFilter("TIT19860726") { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_2.Clone(),
                
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                { 
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),
                
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                { 
                  el.Value = MdmAlarmValue.DeviceNeverCommunicating;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Communications;
                  el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_4 = new()
        {
            description = "Test 4 - Search by Protocol",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                HesProtocolCode = new TrnStringArrayFilter(DeviceHesProtocolCode.EMH) { Mode = TrnFilterMode.Equal }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = (uint)MdmDeviceEvent.FailedClockSynchro;
                    el.Source = MdmAlarmSource.Event;
                    el.Category = MdmAlarmCategory.Clock;
                    el.Status = MdmAlarmStatus.ToBeSolved;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                }),
                
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.MissingDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.Low;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.DaysWithoutConsumption;
                    el.Source = MdmAlarmSource.Measurement;
                    el.Category = MdmAlarmCategory.Consumption;
                    el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_5 = new()
        {
            description = "Test 5 - Search by Value",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DeviceNeverCommunicating, (int)MdmAlarmValue.ClockMisalignment) { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {       
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),
                
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.DeviceNeverCommunicating;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Communications;
                  el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_5A = new()
        {
            description = "Test 5A - Search by Value",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DeviceNeverCommunicating, (int)MdmAlarmValue.ClockMisalignment) { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.ToBeSolved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>() {}
        };

        private static readonly MemberData AlarmTest_5B = new()
        {
            description = "Test 5B - Search by Value",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DeviceNeverCommunicating, (int)MdmAlarmValue.ClockMisalignment) { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),

                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.DeviceNeverCommunicating;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Communications;
                  el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_5C = new()
        {
            description = "Test 5C - Search by Value",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DeviceNeverCommunicating, (int)MdmAlarmValue.ClockMisalignment) { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 25), new DateTime(2022, 09, 25), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.ToBeSolved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>() {}
        };

        private static readonly MemberData AlarmTest_5D = new()
        {
            description = "Test 5D - Search by Value",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Value = new TrnIntArrayFilter((int)MdmAlarmValue.DeviceNeverCommunicating, (int)MdmAlarmValue.ClockMisalignment) { Mode = TrnFilterMode.Equal },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 25), new DateTime(2022, 09, 25), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                },
                Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                {
                    Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                    Mode = TrnFilterMode.Equal
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_6 = new()
        {
            description = "Test 6 - Search by Category",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Category = new TrnEnumArrayFilter<MdmAlarmCategory>()
                {
                    Value = new List<MdmAlarmCategory> { MdmAlarmCategory.Clock },
                    Mode = TrnFilterMode.Equal
                },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = (uint)MdmDeviceEvent.FailedClockSynchro;
                    el.Source = MdmAlarmSource.Event;
                    el.Category = MdmAlarmCategory.Clock;
                    el.Status = MdmAlarmStatus.ToBeSolved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_7 = new()
        {
            description = "Test 7 - SPID Type",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>()
                {
                    Value = new List<MdmPhysicalDeliveryPointsCategory> { MdmPhysicalDeliveryPointsCategory.ElectricProduction },
                    Mode = TrnFilterMode.Equal
                },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = (uint)MdmDeviceEvent.FailedClockSynchro;
                    el.Source = MdmAlarmSource.Event;
                    el.Category = MdmAlarmCategory.Clock;
                    el.Status = MdmAlarmStatus.ToBeSolved;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                }),
                
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.MissingDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.Low;
                }),

                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.DaysWithoutConsumption;
                    el.Source = MdmAlarmSource.Measurement;
                    el.Category = MdmAlarmCategory.Consumption;
                    el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };

        private static readonly MemberData AlarmTest_8 = new()
        {
            description = "Test 8 - Search by Source",

            filters = new WebAlarmV1Filters()
            {
                IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true),
                Source = new TrnEnumArrayFilter<MdmAlarmSource>()
                {
                    Value = new List<MdmAlarmSource> { MdmAlarmSource.Device },
                    Mode = TrnFilterMode.Equal
                },
                StartDate = new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30), StringDateMode.yyyyMMdd)
                {
                    Mode = TrnFilterMode.Between
                }
            },

            ExpectedOutput = new List<ExpectedOutput>()
            {
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.FailedDeviceCommunications;
                }),
                
                DeviceDataOutput.DataOutput_1.Clone().ChangeMemberDataProperties(el =>
                {
                    el.Value = MdmAlarmValue.MissingDeviceCommunications;
                    el.Severity = MdmAlarmSeverity.Low;
                }),

                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.ClockMisalignment;
                  el.Severity = MdmAlarmSeverity.Medium;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Clock;
                  el.Status = MdmAlarmStatus.Solved;
                }),
                
                DeviceDataOutput.DataOutput_2.Clone().ChangeMemberDataProperties(el =>
                {
                  el.Value = MdmAlarmValue.DeviceNeverCommunicating;
                  el.Source = MdmAlarmSource.Device;
                  el.Category = MdmAlarmCategory.Communications;
                  el.Status = MdmAlarmStatus.Solved;
                }),
            }
        };
    }
}