using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public static class ReadingRawDataV1MappingHelper
    {
        public static InternalReadingRawDataV1 MapInternalReadingRawDataV1(M_EREA merea, ITrnContext context)
        {
            InternalReadingRawDataV1 reading = new InternalReadingRawDataV1();
            FillInternalReadingRawDataV1(reading, merea, context);
            return reading;
        }

        private static void FillInternalReadingRawDataV1(InternalReadingRawDataV1 internalBuffer, M_EREA merea, ITrnContext context)
        {
            FillReadingRawDataV1(internalBuffer, merea, context);
            internalBuffer.Source = merea.RSRC;
            internalBuffer.RequestId = merea.REQID;
            internalBuffer.OrderIndex = merea.ORDC;
        }

        private static void FillReadingRawDataV1(ReadingRawDataV1 internalBuffer, M_EREA merea, ITrnContext context)
        {
            internalBuffer.DeviceSerialNumber = merea.CODMSE;
            internalBuffer.RemoteReadingId = merea.IDTLT;
            internalBuffer.PhysicalQuantity = merea.TYPL;
            internalBuffer.ReadingType = merea.TLE;
            internalBuffer.Origin = merea.TSRC;
            internalBuffer.Timestamp = merea.DTCL;
            internalBuffer.Value = merea.VTOT;
            internalBuffer.ValueRate1 = merea.VR1;
            internalBuffer.ValueRate2 = merea.VR2;
            internalBuffer.ValueRate3 = merea.VR3;
            internalBuffer.ValueRate4 = merea.VR4;
            internalBuffer.ValueRate5 = merea.VR5;
            internalBuffer.ValueRate6 = merea.VR6;
            internalBuffer.ValidationStatus = merea.FVAL;
            internalBuffer.ValidationDetail = merea.FVALD;

        }

        public static InternalReadingRawDataImportedV1 MapInternalReadingRawDataImportedV1(M_EREAImported merea, ITrnContext context)
        {
            InternalReadingRawDataImportedV1 imported = new InternalReadingRawDataImportedV1();

            FillReadingRawDataV1(imported, merea, context);
            imported.Outcome = merea.IMPRES;
            return imported;
        }

        public static M_EREA MapInternalReadingRawDataV1(InternalReadingRawDataV1 reading, ITrnContext context)
        {
            DateTime dtNow = DateTime.Now;

            reading.ApplyRetrocompatibilityRules();

            return new M_EREA()
            {
                CODMSE = reading.DeviceSerialNumber,
                IDTLT = reading.RemoteReadingId,
                DTCL = reading.Timestamp.HasValue ? reading.Timestamp.Value : DateTime.MinValue,
                TYPL = reading.PhysicalQuantity.Value,
                TLE = reading.ReadingType.Value,
                TSRC = reading.Origin.GetValueOrDefault(MdmReadingOrigin.Spontaneous),
                DTE = dtNow,
                VR1 = reading.ValueRate1,
                VR2 = reading.ValueRate2,
                VR3 = reading.ValueRate3,
                VR4 = reading.ValueRate4,
                VR5 = reading.ValueRate5,
                VR6 = reading.ValueRate6,
                VTOT = reading.Value,
                RSRC = reading.Source.Value,
                FVAL = reading.ValidationStatus.Value,
                FVALD = reading.ValidationDetail,
                REQID = reading.RequestId,
                ORDC = reading.OrderIndex
            };
        }

        public static List<ReadingData> BuildReadingData(List<InternalReadingRawDataV1> readings, string supplyPointCode, ITrnContext context, string deviceSerialNumber = null)
        {
            List<ReadingData> data = null;

            if (readings != null)
            {
                var m_ireaExItems = new List<M_IREAEx>();

                readings.Each(x =>
                {
                    var m_ireaEx = ReadingV1MappingHelper.MapInternalReadingRawDataV1(x, supplyPointCode, context, deviceSerialNumber);
                    m_ireaExItems.Add(m_ireaEx);
                });

                data = ReadingV1MappingHelper.MapReadingData(m_ireaExItems, context);
            }

            return data;
        }

        public static List<InternalReadingRawDataV1> MapInternalReadingRawDataV1(WorkOrderReadingElectricContentV1 woContent, ITrnContext context)
        {
            var ibr = new InternalReadingRawDataV1()
            {
                DeviceSerialNumber = woContent.DeviceSerialNumber,
                RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
                Timestamp = woContent.Timestamp.Value,
                PhysicalQuantity = MapMdmElectricReadingType(woContent.Type.Value),
                ReadingType = MapMdmReadingSamplingKind(woContent.SamplingKind),
                Origin = woContent.Origin,
                Value = woContent.ValueTotal.IfNull(() => woContent.ComputeMaxReadingValue()),
                ValueRate1 = woContent.ValueRate1,
                ValueRate2 = woContent.ValueRate2,
                ValueRate3 = woContent.ValueRate3,
                ValueRate4 = woContent.ValueRate4,
                ValueRate5 = woContent.ValueRate5,
                ValueRate6 = woContent.ValueRate6,
                Source = MdmExternalDataSource.Mobile,
                ValidationStatus = MdmReadingValidity.Ok,                
            };

            if (woContent.Type.Value == MdmElectricReadingType.ImportedMaxPower || woContent.Type.Value == MdmElectricReadingType.ExportedMaxPower)
            {
                ibr.Value = woContent.ValueTotal.IfNull(() => woContent.ComputeMaxReadingValue());
            }
            else
            {
                ibr.Value = woContent.ValueTotal.IfNull(() => woContent.ComputeReadingValueTotal());
            }

            List<InternalReadingRawDataV1> bufferedReadings = new List<InternalReadingRawDataV1>();
            bufferedReadings.Add(ibr);

            return bufferedReadings;
        }

        private static MdmReadingType? MapMdmReadingSamplingKind(MdmReadingSamplingKind? samplingKind)
        {
            if (!samplingKind.HasValue)
                return null;

            switch (samplingKind)
            {
                case MdmReadingSamplingKind.Instantaneous:
                    return MdmReadingType.Instantaneous;
                case MdmReadingSamplingKind.BillingPeriod:
                    return MdmReadingType.BillingPeriod;
                case MdmReadingSamplingKind.Daily:
                    return MdmReadingType.Daily;
                default:
                    return null;
            }
        }

        public static MdmReadingMeasureType MapMdmElectricReadingType(MdmElectricReadingType readingType)
        {
            switch (readingType)
            {
                case MdmElectricReadingType.ImportedActive:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;
                case MdmElectricReadingType.ExportedActive:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;
                case MdmElectricReadingType.ImportedReactiveCapacitive:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;
                case MdmElectricReadingType.ExportedReactiveCapacitive:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                case MdmElectricReadingType.ImportedReactiveInductive:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;
                case MdmElectricReadingType.ExportedReactiveInductive:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;
                case MdmElectricReadingType.ImportedMaxPower:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;
                case MdmElectricReadingType.ExportedMaxPower:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;
                default:
                    throw new TrnNotSupportedException($"MdmElectricReadingType {readingType} not supported");
            }
        }

        public static InternalReadingRawDataV1 MapReadingRawDataV1(ReadingRawDataV1 reading, MdmExternalDataSource source)
        {
            var ibr = new InternalReadingRawDataV1()
            {
                Id = reading.Id,
                DeviceSerialNumber = reading.DeviceSerialNumber,
                RemoteReadingId = reading.RemoteReadingId,
                Timestamp = reading.Timestamp,
                Source = source,
                Origin = reading.Origin,
                PhysicalQuantity = reading.PhysicalQuantity,
                ReadingType = reading.ReadingType,
                ValidationDetail = reading.ValidationDetail,
                ValidationStatus = reading.ValidationStatus,
                Value = reading.Value,
                ValueRate1 = reading.ValueRate1,
                ValueRate2 = reading.ValueRate2,
                ValueRate3 = reading.ValueRate3,
                ValueRate4 = reading.ValueRate4,
                ValueRate5 = reading.ValueRate5,
                ValueRate6 = reading.ValueRate6,
            };

            return ibr;
        }

        public static ReadingRawDataV1 MapReadingRawDataV1(InternalReadingRawDataV1 reading)
        {
            var br = new ReadingRawDataV1()
            {
                Id = reading.Id,
                DeviceSerialNumber = reading.DeviceSerialNumber,
                RemoteReadingId = reading.RemoteReadingId,
                Timestamp = reading.Timestamp,
                Origin = reading.Origin,
                PhysicalQuantity = reading.PhysicalQuantity,
                ReadingType = reading.ReadingType,
                ValidationDetail = reading.ValidationDetail,
                ValidationStatus = reading.ValidationStatus,
                Value = reading.Value,
                ValueRate1 = reading.ValueRate1,
                ValueRate2 = reading.ValueRate2,
                ValueRate3 = reading.ValueRate3,
                ValueRate4 = reading.ValueRate4,
                ValueRate5 = reading.ValueRate5,
                ValueRate6 = reading.ValueRate6
            };

            return br;
        }
    }
}