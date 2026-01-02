using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Xunit;
using static EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class TammMobileWorkOrderV1RepositoryTest : MdmParallelTester
    {
        [Fact]
        public void TammMobileWorkOrderV1RepositoryTest_ExtractReadings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repo = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };

                Action<double?, double?> validateValue = (expValue, value) =>
                {
                    if (expValue.HasValue)
                        AssertTrue(value.HasValue && value.Value == expValue.Value);
                    else
                        AssertTrue(!value.HasValue);
                };

                Action<MdmReadingMeasureType?, MdmReadingMeasureType?> validateMdmReadingMeasureType = (expValue, value) =>
                {
                    if (expValue.HasValue)
                        AssertTrue(value.HasValue && value.Value == expValue.Value);
                    else
                        AssertTrue(!value.HasValue);
                };

                Action<MdmUnitOfMeasurement?, MdmUnitOfMeasurement?> validateMdmUnitOfMeasurement = (expValue, value) =>
                {
                    if (expValue.HasValue)
                        AssertTrue(value.HasValue && value.Value == expValue.Value);
                    else
                        AssertTrue(!value.HasValue);
                };

                Action<MdmReadingOrigin?, MdmReadingOrigin?> validateMdmReadingOrigin = (expValue, value) =>
                {
                    if (expValue.HasValue)
                        AssertTrue(value.HasValue && value.Value == expValue.Value);
                    else
                        AssertTrue(!value.HasValue);
                };

                Action<MdmReadingType?, MdmReadingType?> validateMdmReadingType = (expValue, value) =>
                {
                    if (expValue.HasValue)
                        AssertTrue(value.HasValue && value.Value == expValue.Value);
                    else
                        AssertTrue(!value.HasValue);
                };

                Action<ReadingV1, DateTime?, DateTime?,
                    double?, double?, double?, double?, double?, double?, double?,
                    MdmUnitOfMeasurement?, MdmReadingOrigin?,
                    string, string> validateReading = (reading, expRecDate, expTimestamp, expVtot, expV1, expV2, expV3, expV4, expV5, expV6, expUm, expOrigin, expSn, expPdm) =>
                    {

                        Validate(expRecDate, reading.ReceivingDate, true);
                        Validate(expTimestamp, reading.Timestamp, true);

                        validateValue(expVtot, reading.Value);
                        validateValue(expV1, reading.ValueRate1);
                        validateValue(expV2, reading.ValueRate2);
                        validateValue(expV3, reading.ValueRate3);
                        validateValue(expV4, reading.ValueRate4);
                        validateValue(expV5, reading.ValueRate5);
                        validateValue(expV6, reading.ValueRate6);

                        validateMdmUnitOfMeasurement(expUm, reading.UnitOfMeasurement?.Value);
                        validateMdmReadingOrigin(expOrigin, reading.Origin?.Value);

                        AssertTrue(expSn == reading.DeviceSerialNumber);
                        AssertTrue(expPdm == reading.SupplyPointCode);
                    };

                var dtNow = DateTime.Now;
                var dtCurrent = dtNow.AddDays(-1);
                var dtLastBilling = new DateTime(2021, 1, 1, 0, 0, 0);
                string serialNumber = "2132121321";
                string supplyPointCode = "IT213213221";
                var removalOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).RemovalForEnelSecondGenerationDevice(serialNumber, supplyPointCode).Value.First();

                //Input/////////////////////////////////////////////////////////////////////////////7

                //Without timestamp
                var currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = null,
                    ActiveEnergy = 1,
                    ActiveEnergyT1 = 9,
                    ActiveEnergyT2 = 10,
                    ActiveEnergyT3 = 11,
                    ActiveEnergyT4 = 12,
                    ActiveEnergyT5 = 13,
                    ActiveEnergyT6 = 14,
                };

                var lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = null,
                    ActiveEnergy = 1,
                    ActiveEnergyT1 = 9,
                    ActiveEnergyT2 = 10,
                    ActiveEnergyT3 = 11,
                    ActiveEnergyT4 = 12,
                    ActiveEnergyT5 = 13,
                    ActiveEnergyT6 = 14,
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                var readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.IsNullOrEmpty());

                //Active Energy
                currentReadings.Timestamp = dtCurrent;
                lastBillingReadings.Timestamp = dtLastBilling;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                var currentActiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastActiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentActiveEnergy,
                    dtNow, currentReadings.Timestamp,
                    currentReadings.ActiveEnergy, currentReadings.ActiveEnergyT1, currentReadings.ActiveEnergyT2, currentReadings.ActiveEnergyT3, currentReadings.ActiveEnergyT4, currentReadings.ActiveEnergyT5, currentReadings.ActiveEnergyT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActiveEnergy,
                    dtNow, lastBillingReadings.Timestamp,
                    lastBillingReadings.ActiveEnergy, lastBillingReadings.ActiveEnergyT1, lastBillingReadings.ActiveEnergyT2, lastBillingReadings.ActiveEnergyT3, lastBillingReadings.ActiveEnergyT4, lastBillingReadings.ActiveEnergyT5, lastBillingReadings.ActiveEnergyT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Active Energy without tot value
                currentReadings.ActiveEnergy = null;
                lastBillingReadings.ActiveEnergy = null;
                lastBillingReadings.ActiveEnergyT6 = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 2);

                currentActiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                lastActiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                validateReading(currentActiveEnergy,
                    dtNow, currentReadings.Timestamp,
                    69, currentReadings.ActiveEnergyT1, currentReadings.ActiveEnergyT2, currentReadings.ActiveEnergyT3, currentReadings.ActiveEnergyT4, currentReadings.ActiveEnergyT5, currentReadings.ActiveEnergyT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActiveEnergy,
                    dtNow, lastBillingReadings.Timestamp,
                    55, lastBillingReadings.ActiveEnergyT1, lastBillingReadings.ActiveEnergyT2, lastBillingReadings.ActiveEnergyT3, lastBillingReadings.ActiveEnergyT4, lastBillingReadings.ActiveEnergyT5, lastBillingReadings.ActiveEnergyT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Peak active
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    ActivePeakPower = 1,
                    ActivePeakPowerTimestamp = dtCurrent
                };

                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    ActivePeakPower = 2,
                    ActivePeakPowerTimestamp = dtLastBilling
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 2);

                var currentActivePeakPower = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Wit && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastActivePeakPower = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Wit && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();


                validateReading(currentActivePeakPower,
                   dtNow, currentReadings.ActivePeakPowerTimestamp,
                   currentReadings.ActivePeakPower, null, null, null, null, null, null,
                   MdmUnitOfMeasurement.W, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActivePeakPower,
                   dtNow, lastBillingReadings.ActivePeakPowerTimestamp,
                   lastBillingReadings.ActivePeakPower, null, null, null, null, null, null,
                   MdmUnitOfMeasurement.W, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                currentReadings.ActivePeakPowerTimestamp = null;
                lastBillingReadings.ActivePeakPower = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 0);

                //Reactive Without timestamp
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = null,
                    ReactiveEnergy = 1,
                    ReactiveEnergyT1 = 9,
                    ReactiveEnergyT2 = 10,
                    ReactiveEnergyT3 = 11,
                    ReactiveEnergyT4 = 12,
                    ReactiveEnergyT5 = 13,
                    ReactiveEnergyT6 = 14,
                };

                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = null,
                    ReactiveEnergy = 1,
                    ReactiveEnergyT1 = 9,
                    ReactiveEnergyT2 = 10,
                    ReactiveEnergyT3 = 11,
                    ReactiveEnergyT4 = 12,
                    ReactiveEnergyT5 = 13,
                    ReactiveEnergyT6 = 14,
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.IsNullOrEmpty());

                //Reactive Energy
                currentReadings.Timestamp = dtCurrent;
                lastBillingReadings.Timestamp = dtLastBilling;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                var currentReactiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastReactiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentReactiveEnergy,
                    dtNow, currentReadings.Timestamp,
                    currentReadings.ReactiveEnergy, currentReadings.ReactiveEnergyT1, currentReadings.ReactiveEnergyT2, currentReadings.ReactiveEnergyT3, currentReadings.ReactiveEnergyT4, currentReadings.ReactiveEnergyT5, currentReadings.ReactiveEnergyT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastReactiveEnergy,
                    dtNow, lastBillingReadings.Timestamp,
                    lastBillingReadings.ReactiveEnergy, lastBillingReadings.ReactiveEnergyT1, lastBillingReadings.ReactiveEnergyT2, lastBillingReadings.ReactiveEnergyT3, lastBillingReadings.ReactiveEnergyT4, lastBillingReadings.ReactiveEnergyT5, lastBillingReadings.ReactiveEnergyT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Reactive Energy without tot value
                currentReadings.ReactiveEnergy = null;
                lastBillingReadings.ReactiveEnergy = null;
                lastBillingReadings.ReactiveEnergyT6 = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                currentReactiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                lastReactiveEnergy = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentReactiveEnergy,
                    dtNow, currentReadings.Timestamp,
                    69, currentReadings.ReactiveEnergyT1, currentReadings.ReactiveEnergyT2, currentReadings.ReactiveEnergyT3, currentReadings.ReactiveEnergyT4, currentReadings.ReactiveEnergyT5, currentReadings.ReactiveEnergyT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastReactiveEnergy,
                    dtNow, lastBillingReadings.Timestamp,
                    55, lastBillingReadings.ReactiveEnergyT1, lastBillingReadings.ReactiveEnergyT2, lastBillingReadings.ReactiveEnergyT3, lastBillingReadings.ReactiveEnergyT4, lastBillingReadings.ReactiveEnergyT5, lastBillingReadings.ReactiveEnergyT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Output/////////////////////////////////////////////////////////////////////////////7

                //Without timestamp
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = null,
                    ActiveEnergyOutput = 1,
                    ActiveEnergyOutputT1 = 9,
                    ActiveEnergyOutputT2 = 10,
                    ActiveEnergyOutputT3 = 11,
                    ActiveEnergyOutputT4 = 12,
                    ActiveEnergyOutputT5 = 13,
                    ActiveEnergyOutputT6 = 14,
                };

                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = null,
                    ActiveEnergyOutput = 1,
                    ActiveEnergyOutputT1 = 9,
                    ActiveEnergyOutputT2 = 10,
                    ActiveEnergyOutputT3 = 11,
                    ActiveEnergyOutputT4 = 12,
                    ActiveEnergyOutputT5 = 13,
                    ActiveEnergyOutputT6 = 14,
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.IsNullOrEmpty());

                //Active Energy
                currentReadings.Timestamp = dtCurrent;
                lastBillingReadings.Timestamp = dtLastBilling;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                var currentActiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastActiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentActiveEnergyOutput,
                    dtNow, currentReadings.Timestamp,
                    currentReadings.ActiveEnergyOutput, currentReadings.ActiveEnergyOutputT1, currentReadings.ActiveEnergyOutputT2, currentReadings.ActiveEnergyOutputT3, currentReadings.ActiveEnergyOutputT4, currentReadings.ActiveEnergyOutputT5, currentReadings.ActiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActiveEnergyOutput,
                    dtNow, lastBillingReadings.Timestamp,
                    lastBillingReadings.ActiveEnergyOutput, lastBillingReadings.ActiveEnergyOutputT1, lastBillingReadings.ActiveEnergyOutputT2, lastBillingReadings.ActiveEnergyOutputT3, lastBillingReadings.ActiveEnergyOutputT4, lastBillingReadings.ActiveEnergyOutputT5, lastBillingReadings.ActiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Active Energy without tot value
                currentReadings.ActiveEnergyOutput = null;
                lastBillingReadings.ActiveEnergyOutput = null;
                lastBillingReadings.ActiveEnergyOutputT6 = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 2);

                currentActiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                lastActiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                validateReading(currentActiveEnergyOutput,
                    dtNow, currentReadings.Timestamp,
                    69, currentReadings.ActiveEnergyOutputT1, currentReadings.ActiveEnergyOutputT2, currentReadings.ActiveEnergyOutputT3, currentReadings.ActiveEnergyOutputT4, currentReadings.ActiveEnergyOutputT5, currentReadings.ActiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActiveEnergyOutput,
                    dtNow, lastBillingReadings.Timestamp,
                    55, lastBillingReadings.ActiveEnergyOutputT1, lastBillingReadings.ActiveEnergyOutputT2, lastBillingReadings.ActiveEnergyOutputT3, lastBillingReadings.ActiveEnergyOutputT4, lastBillingReadings.ActiveEnergyOutputT5, lastBillingReadings.ActiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Wh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Peak active
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    ActivePeakPowerOutput = 1,
                    ActivePeakPowerOutputTimestamp = dtCurrent
                };

                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    ActivePeakPowerOutput = 2,
                    ActivePeakPowerOutputTimestamp = dtLastBilling
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 2);

                var currentActivePeakPowerOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Exc && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastActivePeakPowerOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Exc && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();


                validateReading(currentActivePeakPowerOutput,
                   dtNow, currentReadings.ActivePeakPowerOutputTimestamp,
                   currentReadings.ActivePeakPowerOutput, null, null, null, null, null, null,
                   MdmUnitOfMeasurement.W, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastActivePeakPowerOutput,
                   dtNow, lastBillingReadings.ActivePeakPowerOutputTimestamp,
                   lastBillingReadings.ActivePeakPowerOutput, null, null, null, null, null, null,
                   MdmUnitOfMeasurement.W, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                currentReadings.ActivePeakPowerOutputTimestamp = null;
                lastBillingReadings.ActivePeakPowerOutput = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.Count() == 0);

                //Reactive Without timestamp
                currentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = null,
                    ReactiveEnergyOutput = 1,
                    ReactiveEnergyOutputT1 = 9,
                    ReactiveEnergyOutputT2 = 10,
                    ReactiveEnergyOutputT3 = 11,
                    ReactiveEnergyOutputT4 = 12,
                    ReactiveEnergyOutputT5 = 13,
                    ReactiveEnergyOutputT6 = 14,
                };

                lastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = null,
                    ReactiveEnergyOutput = 1,
                    ReactiveEnergyOutputT1 = 9,
                    ReactiveEnergyOutputT2 = 10,
                    ReactiveEnergyOutputT3 = 11,
                    ReactiveEnergyOutputT4 = 12,
                    ReactiveEnergyOutputT5 = 13,
                    ReactiveEnergyOutputT6 = 14,
                };

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                AssertTrue(readings.IsNullOrEmpty());

                //Reactive Energy
                currentReadings.Timestamp = dtCurrent;
                lastBillingReadings.Timestamp = dtLastBilling;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                var currentReactiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Exc && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                var lastReactiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Exc && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentReactiveEnergyOutput,
                    dtNow, currentReadings.Timestamp,
                    currentReadings.ReactiveEnergyOutput, currentReadings.ReactiveEnergyOutputT1, currentReadings.ReactiveEnergyOutputT2, currentReadings.ReactiveEnergyOutputT3, currentReadings.ReactiveEnergyOutputT4, currentReadings.ReactiveEnergyOutputT5, currentReadings.ReactiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastReactiveEnergyOutput,
                    dtNow, lastBillingReadings.Timestamp,
                    lastBillingReadings.ReactiveEnergyOutput, lastBillingReadings.ReactiveEnergyOutputT1, lastBillingReadings.ReactiveEnergyOutputT2, lastBillingReadings.ReactiveEnergyOutputT3, lastBillingReadings.ReactiveEnergyOutputT4, lastBillingReadings.ReactiveEnergyOutputT5, lastBillingReadings.ReactiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                //Reactive Energy without tot value
                currentReadings.ReactiveEnergyOutput = null;
                lastBillingReadings.ReactiveEnergyOutput = null;
                lastBillingReadings.ReactiveEnergyOutputT6 = null;

                removalOutcome.DeviceData.Data.CurrentReadings = currentReadings;
                removalOutcome.DeviceData.Data.LastBillingReadings = lastBillingReadings;

                readings = repo.TryExtractRawReadings(removalOutcome).ToReadingV1(dtNow, new CompanyMainInfoV1 { Id = removalOutcome.WorkOrder?.CompanyId }, supplyPointCode, uow.Context);

                currentReactiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Exc && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
                lastReactiveEnergyOutput = readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Exc && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();

                AssertTrue(readings.Count() == 2);

                validateReading(currentReactiveEnergyOutput,
                    dtNow, currentReadings.Timestamp,
                    69, currentReadings.ReactiveEnergyOutputT1, currentReadings.ReactiveEnergyOutputT2, currentReadings.ReactiveEnergyOutputT3, currentReadings.ReactiveEnergyOutputT4, currentReadings.ReactiveEnergyOutputT5, currentReadings.ReactiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

                validateReading(lastReactiveEnergyOutput,
                    dtNow, lastBillingReadings.Timestamp,
                    55, lastBillingReadings.ReactiveEnergyOutputT1, lastBillingReadings.ReactiveEnergyOutputT2, lastBillingReadings.ReactiveEnergyOutputT3, lastBillingReadings.ReactiveEnergyOutputT4, lastBillingReadings.ReactiveEnergyOutputT5, lastBillingReadings.ReactiveEnergyOutputT6,
                    MdmUnitOfMeasurement.Varh, MdmReadingOrigin.Removal, serialNumber, removalOutcome.DeviceData.Parameters.SupplyPointCode);

            }
        }
    }
}
