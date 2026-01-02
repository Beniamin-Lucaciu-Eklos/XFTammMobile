using System;
using System.Collections.Generic;
using System.Linq;
using TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM
{
    public static class TerranovaRetiAMMV1MappingHelper
    {
        public static Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> MapInternalUnknownReadingExportedSentToMDM2V1(TammUploadOutcome[] response, Dictionary<TammRawReading, InternalUnknownReadingExportedV1> request)
        {
            var result = new Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1>();

            if (response == null)
                return result;

            var succeededOutcomes = response.Where(x => x.Outcome).ToList();

            if (succeededOutcomes.Count == 0)
                return result;

            var processingExportedDate = DateTime.Now;

            foreach (var outcome in succeededOutcomes)
            {
                var dataByKey = request.Where(x => x.Key.Id == outcome.Id).Select(x => x.Value).FirstOrDefault();
                var dataSent = new InternalUnknownReadingExportedSentToMDM2V1(dataByKey, processingExportedDate);
                result.Add(dataByKey.Id, dataSent);
            }

            return result;
        }

        public static Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> MapInternalUnknownHourlyLoadProfileExportedSentToMDM2V1(TammUploadOutcome[] response, Dictionary<TammRawHourlyTrace, InternalUnknownHourlyLoadProfileExportedV1> request)
        {
            var result = new Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1>();

            if (response == null)
                return result;

            var succeededOutcomes = response.Where(x => x.Outcome).ToList();

            if (succeededOutcomes.Count == 0)
                return result;

            var processingExportedDate = DateTime.Now;

            foreach (var outcome in succeededOutcomes)
            {
                var dataByKey = request.Where(x => x.Key.Id == outcome.Id).Select(x => x.Value).FirstOrDefault();
                var dataSent = new InternalUnknownHourlyLoadProfileExportedSentToMDM2V1(dataByKey, processingExportedDate);
                result.Add(dataByKey.Id, dataSent);
            }

            return result;
        }

        public static Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> MapInternalUnknownDeviceEventExportedSentToMDM2V1(TammUploadOutcome[] response, Dictionary<TammRawDeviceEvent, InternalUnknownDeviceEventExportedV1> request)
        {
            var result = new Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1>();

            if (response == null)
                return result;

            var succeededOutcomes = response.Where(x => x.Outcome).ToList();

            if (succeededOutcomes.Count == 0)
                return result;

            var processingExportedDate = DateTime.Now;

            foreach (var outcome in succeededOutcomes)
            {
                var dataByKey = request.Where(x => x.Key.Id == outcome.Id).Select(x => x.Value).FirstOrDefault();
                var dataSent = new InternalUnknownDeviceEventExportedSentToMDM2V1(dataByKey, processingExportedDate);
                result.Add(dataByKey.Id, dataSent);
            }

            return result;
        }

        public static Dictionary<TammRawReading, InternalUnknownReadingExportedV1> MapTammRawReading(List<InternalUnknownReadingExportedV1> readings)
        {
            var result = new Dictionary<TammRawReading, InternalUnknownReadingExportedV1>();

            if (readings == null)
                return result;

            foreach (var item in readings)
            {
                result.Add(MapTammRawReading(item), item);
            }

            return result;
        }

        public static Dictionary<TammRawHourlyTrace, InternalUnknownHourlyLoadProfileExportedV1> MapTammRawHourlyTrace(List<InternalUnknownHourlyLoadProfileExportedV1> hourlyLoadProfiles)
        {
            var result = new Dictionary<TammRawHourlyTrace, InternalUnknownHourlyLoadProfileExportedV1>();

            if (hourlyLoadProfiles == null)
                return result;

            foreach (var item in hourlyLoadProfiles)
            {
                result.Add(MapTammRawHourlyTrace(item), item);
            }

            return result;
        }

        public static Dictionary<TammRawDeviceEvent, InternalUnknownDeviceEventExportedV1> MapTammRawDeviceEvent(List<InternalUnknownDeviceEventExportedV1> deviceEvent)
        {
            var result = new Dictionary<TammRawDeviceEvent, InternalUnknownDeviceEventExportedV1>();

            if (deviceEvent == null)
                return result;

            foreach (var item in deviceEvent)
            {
                result.Add(MapTammRawDeviceEvent(item), item);
            }

            return result;
        }

        public static TammRawReading MapTammRawReading(InternalUnknownReadingExportedV1 reading)
        {
            var result = new TammRawReading()
            {
                Id = Guid.NewGuid(),
                RemoteReadingId = reading.RemoteReadingId,
                MeterSerial = reading.DeviceSerialNumber,
                SupplyPointCode = reading.SupplyPointCode,
                DaylightSavingTime = null,
                Timestamp = reading.Timestamp,
                AcquisitionTimestamp = reading.CreationDate,
                Source = MapTammEnumerationsDataSource(reading.Source),
                Validity = MapTammEnumerationsMeasureValidity(reading.ValidationStatus),
                PhysicalQuantity = MapTammEnumerationsReadingPhysicalQuantity(reading.PhysicalQuantity),
                Type = MapTammEnumerationsReadingType(reading.ReadingType),
                ValueRate1 = reading.ValueRate1 ?? reading.Value,
                ValueRate2 = reading.ValueRate2,
                ValueRate3 = reading.ValueRate3,
                ValueRate4 = reading.ValueRate4,
                ValueRate5 = reading.ValueRate5,
                ValueRate6 = reading.ValueRate6,
            };

            return result;
        }

        public static TammRawHourlyTrace MapTammRawHourlyTrace(InternalUnknownHourlyLoadProfileExportedV1 hourlyLoadProfile)
        {
            var result = new TammRawHourlyTrace()
            {
                Id = Guid.NewGuid(),
                RemoteReadingId = hourlyLoadProfile.RemoteReadingId,
                MeterSerial = hourlyLoadProfile.DeviceSerialNumber,
                SupplyPointCode = hourlyLoadProfile.SupplyPointCode,
                Timestamp = hourlyLoadProfile.Timestamp,
                AcquisitionTimestamp = hourlyLoadProfile.CreationDate,
                PhysicalQuantity = MapTammEnumerationsHourlyTracePhysicalQuantity(hourlyLoadProfile.PhysicalQuantity),
                Values = hourlyLoadProfile.Values,
                Validities = MapTammEnumerationsMeasureValidity(hourlyLoadProfile.Checks),
                DaylightSavingTimes = null,
            };

            return result;
        }

        public static TammRawDeviceEvent MapTammRawDeviceEvent(InternalUnknownDeviceEventExportedV1 deviceEvent)
        {
            var result = new TammRawDeviceEvent()
            {
                Id = Guid.NewGuid(),
                RemoteReadingId = deviceEvent.RemoteReadingId,
                MeterSerial = deviceEvent.DeviceSerialNumber,
                SupplyPointCode = deviceEvent.SupplyPointCode,
                Timestamp = deviceEvent.Timestamp,
                AcquisitionTimestamp = deviceEvent.CreationDate,
                FurtherInfo1 = deviceEvent.FurtherInfo,
                FurtherInfo2 = null,
                Info = MapTammRawDeviceEventInfo(deviceEvent)
            };

            return result;
        }

        private static TammRawDeviceEventInfo MapTammRawDeviceEventInfo(InternalUnknownDeviceEventExportedV1 deviceEvent)
        {
            return new TammRawDeviceEventInfo()
            {
                ProgressiveValue = deviceEvent.ProgressiveValue ?? -1,
                Queue = MapQueue(deviceEvent.Queue),
                RawCode = deviceEvent.RawCode,
                RawDescription = deviceEvent.RawDescription,
                Timing = MapTammEnumerationsDeviceEventTiming(deviceEvent.Timing),
                Value = MapValue(deviceEvent.Value),
            };
        }

        public static SecurityKeyV1 MapSecurityKey(MdmSecurityKeyKind kind, string encryptedValue, IMdmUnitOfWork uow)
        {
            return new SecurityKeyV1()
            {
                Kind = kind,
                Value = TUFramework.DataAccessLayer.DataProvider.Decrypt(encryptedValue)
            };
        }

        private static int? MapQueue(MdmDeviceEventQueue? queue)
        {
            if (!queue.HasValue)
                return null;

            switch (queue)
            {
                case MdmDeviceEventQueue.NonMetrological:
                    return 0;

                case MdmDeviceEventQueue.Metrological:
                    return 1;

                case MdmDeviceEventQueue.Alarm:
                    return 2;

                case MdmDeviceEventQueue.Earthquake:
                    return 4;
                
                default:
                    throw new NotImplementedException($"MdmDeviceEventQueue {queue} not mapped yet!");
            }
        }

        private static int? MapValue(MdmDeviceEvent? deviceEvent)
        {
            if (!deviceEvent.HasValue)
                return null;

            return (int)deviceEvent.Value;
        }

        private static TammEnumerationsDeviceEventTiming? MapTammEnumerationsDeviceEventTiming(MdmDeviceEventTiming? timing)
        {
            if (!timing.HasValue)
                return null;

            switch (timing.Value)
            {
                case MdmDeviceEventTiming.SnapshotDate:
                    return TammEnumerationsDeviceEventTiming.SnapshotDate;

                case MdmDeviceEventTiming.Start:
                    return TammEnumerationsDeviceEventTiming.Start;

                case MdmDeviceEventTiming.End:
                    return TammEnumerationsDeviceEventTiming.End;

                default:
                    return null;
            }
        }

        private static TammEnumerationsDataSource? MapTammEnumerationsDataSource(MdmExternalDataSource? source)
        {
            if (!source.HasValue)
                return null;

            switch (source.Value)
            {
                case MdmExternalDataSource.Hes:
                    return TammEnumerationsDataSource.Hes;

                case MdmExternalDataSource.Mobile:
                    return TammEnumerationsDataSource.Mobile;

                case MdmExternalDataSource.Import:
                    return TammEnumerationsDataSource.Import;

                default:
                    return null;
            }
        }

        private static TammEnumerationsReadingType? MapTammEnumerationsReadingType(MdmReadingType? readingType)
        {
            if (!readingType.HasValue)
                return null;

            switch (readingType.Value)
            {
                case MdmReadingType.Daily:
                    return TammEnumerationsReadingType.Daily;

                case MdmReadingType.BillingPeriod:
                    return TammEnumerationsReadingType.BillingPeriod;

                case MdmReadingType.Instantaneous:
                    return TammEnumerationsReadingType.Instantaneous;

                default:
                    return null;
            }
        }

        private static TammEnumerationsMeasureValidity? MapTammEnumerationsMeasureValidity(MdmReadingValidity? validationStatus)
        {
            if (!validationStatus.HasValue)
                return null;

            switch (validationStatus.Value)
            {
                case MdmReadingValidity.Null:
                    return TammEnumerationsMeasureValidity.Null;

                case MdmReadingValidity.Ok:
                    return TammEnumerationsMeasureValidity.Ok;

                case MdmReadingValidity.Invalid:
                    return TammEnumerationsMeasureValidity.Invalid;

                default:
                    return null;
            }
        }

        private static TammEnumerationsMeasureValidity?[] MapTammEnumerationsMeasureValidity(MdmLoadProfileValidityRawData?[] checks)
        {
            if (checks == null)
                return null;

            var tammMeasureValidityItems = new List<TammEnumerationsMeasureValidity?>();

            foreach (var item in checks)
            {
                tammMeasureValidityItems.Add(MapTammEnumerationsMeasureValidity(item));
            }

            return tammMeasureValidityItems.ToArray();
        }

        private static TammEnumerationsMeasureValidity? MapTammEnumerationsMeasureValidity(MdmLoadProfileValidityRawData? loadProfileValidity)
        {
            if (!loadProfileValidity.HasValue)
                return null;

            switch (loadProfileValidity.Value)
            {
                case MdmLoadProfileValidityRawData.Null:
                    return TammEnumerationsMeasureValidity.Null;

                case MdmLoadProfileValidityRawData.Ok:
                    return TammEnumerationsMeasureValidity.Ok;

                case MdmLoadProfileValidityRawData.Invalid:
                    return TammEnumerationsMeasureValidity.Invalid;

                default:
                    return null;
            }
        }

        private static TammEnumerationsReadingPhysicalQuantity? MapTammEnumerationsReadingPhysicalQuantity(MdmReadingMeasureType? physicalQuantity)
        {
            if (!physicalQuantity.HasValue)
                return null;

            switch (physicalQuantity.Value)
            {
                case MdmReadingMeasureType.Environment_Temperature:
                    return TammEnumerationsReadingPhysicalQuantity.Environment_Temperature;

                case MdmReadingMeasureType.Tot_VolumeBackflow_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.BackflowTotalizer;

                case MdmReadingMeasureType.Tot_Volume_Corrected:
                    return TammEnumerationsReadingPhysicalQuantity.CompensatedTotalizer;

                case MdmReadingMeasureType.Tot_VolumeInError_Corrected:
                case MdmReadingMeasureType.Tot_VolumeInError_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.ErrorTotalizer;

                case MdmReadingMeasureType.Flow_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.GrossFlow;

                case MdmReadingMeasureType.Tot_Volume_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.GrossTotalizer;

                case MdmReadingMeasureType.MaxFlow_Corrected:
                    return TammEnumerationsReadingPhysicalQuantity.MaxCompensatedFlow;

                case MdmReadingMeasureType.MaxFlow_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.MaxGrossFlow;

                case MdmReadingMeasureType.MinFlow_Corrected:
                    return TammEnumerationsReadingPhysicalQuantity.MinCompensatedFlow;

                case MdmReadingMeasureType.MinFlow_Measured:
                    return TammEnumerationsReadingPhysicalQuantity.MinGrossFlow;

                case MdmReadingMeasureType.InstantaneousPressure:
                    return TammEnumerationsReadingPhysicalQuantity.Pressure;

                case MdmReadingMeasureType.InstantaneousTemperature:
                    return TammEnumerationsReadingPhysicalQuantity.Temperature;

                default:
                    return null;
            }
        }

        private static TammEnumerationsHourlyTracePhysicalQuantity? MapTammEnumerationsHourlyTracePhysicalQuantity(MdmHourlyLoadProfilePhysicalQuantity? physicalQuantity)
        {
            if (!physicalQuantity.HasValue)
                return null;

            switch (physicalQuantity.Value)
            {
                case MdmHourlyLoadProfilePhysicalQuantity.Pressure:
                    return TammEnumerationsHourlyTracePhysicalQuantity.Pressure;

                case MdmHourlyLoadProfilePhysicalQuantity.CompensatedFlow:
                    return TammEnumerationsHourlyTracePhysicalQuantity.CompensatedFlow;

                case MdmHourlyLoadProfilePhysicalQuantity.Temperature:
                    return TammEnumerationsHourlyTracePhysicalQuantity.Temperature;

                case MdmHourlyLoadProfilePhysicalQuantity.MeasuredFlow:
                    return TammEnumerationsHourlyTracePhysicalQuantity.GrossFlow;

                case MdmHourlyLoadProfilePhysicalQuantity.CompensatedVolumeTotalizer:
                    return TammEnumerationsHourlyTracePhysicalQuantity.HourlyCompensatedTotalizer;

                case MdmHourlyLoadProfilePhysicalQuantity.MeasuredVolumeTotalizer:
                    return TammEnumerationsHourlyTracePhysicalQuantity.HourlyGrossTotalizer;

                default:
                    return null;
            }
        }
    }
}
