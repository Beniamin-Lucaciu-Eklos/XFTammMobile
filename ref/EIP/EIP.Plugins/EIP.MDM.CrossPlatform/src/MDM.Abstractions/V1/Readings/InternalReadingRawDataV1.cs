using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [ExcludeFromCodeCoverage]
    public class InternalReadingRawDataV1 : ReadingRawDataV1
    {
        public InternalReadingRawDataV1() { }

        public InternalReadingRawDataV1(ReadingRawDataV1 reading, MdmExternalDataSource source, Guid? requestId, int? orderIndex)
        {
            Id = reading.Id;
            DeviceSerialNumber = reading.DeviceSerialNumber;
            RemoteReadingId = reading.RemoteReadingId;
            ValidationStatus = reading.ValidationStatus;
            ValidationDetail = reading.ValidationDetail;
            Timestamp = reading.Timestamp;
            PhysicalQuantity = reading.PhysicalQuantity;
            ReadingType = reading.ReadingType;
            Origin = reading.Origin;
            Value = reading.Value;
            ValueRate1 = reading.ValueRate1;
            ValueRate2 = reading.ValueRate2;
            ValueRate3 = reading.ValueRate3;
            ValueRate4 = reading.ValueRate4;
            ValueRate5 = reading.ValueRate5;
            ValueRate6 = reading.ValueRate6;
            RequestId = requestId;
            Source = source;
            OrderIndex = orderIndex;

            ApplyRetrocompatibilityRules();
        }

        public MdmExternalDataSource? Source { get; set; }

        public Guid? RequestId { get; set; }

        public int? OrderIndex { get; set; }


        public void ApplyRetrocompatibilityRules()
        {
            if (ReadingType.HasValue && !ReadingType.HasDefinedValue())
            {
                switch ((int)ReadingType)
                {
                    case 1:
                        {
                            ReadingType = MdmReadingType.Instantaneous;
                            Origin = MdmReadingOrigin.Installation;
                        }
                        break;

                    case 2:
                        {
                            ReadingType = MdmReadingType.Instantaneous;
                            Origin = MdmReadingOrigin.Removal;
                        }
                        break;
                }
            }
        }
    }

    public static class InternalReadingRawDataV1Extensions
    {
        public static IEnumerable<ReadingV1> ToReadingV1(this IEnumerable<InternalReadingRawDataV1> items, DateTime receivingDate, CompanyMainInfoV1 company, string supplyPointCode, ITrnContext context)
        {
            List<ReadingV1> readings = new List<ReadingV1>();

            if (items != null)
                items.Each(x =>
                {
                    readings.Add(x.ToReadingV1(receivingDate, company, supplyPointCode, context));
                });

            return readings;
        }

        public static ReadingV1 ToReadingV1(this InternalReadingRawDataV1 item, DateTime receivingDate, CompanyMainInfoV1 company, string supplyPointCode, ITrnContext context)
        {
            var unitOfMeasurement = item.PhysicalQuantity != null ? ReadingsExtensions.MapMdmUnitOfMeasurement(item.PhysicalQuantity.Value) : null;

            return new ReadingV1
            {
                DeviceSerialNumber = item.DeviceSerialNumber,
                Origin = item.Origin.Wrap(context),
                PhysicalQuantity = item.PhysicalQuantity.Wrap(context),
                ReadingType = item.ReadingType.Wrap(context),
                Source = item.Source.Wrap(context),
                SupplyPointCode = supplyPointCode,
                Timestamp = item.Timestamp ?? DateTime.MinValue,
                UnitOfMeasurement = unitOfMeasurement.Wrap(context),
                Value = item.Value,
                ValueRate1 = item.ValueRate1,
                ValueRate2 = item.ValueRate2,
                ValueRate3 = item.ValueRate3,
                ValueRate4 = item.ValueRate4,
                ValueRate5 = item.ValueRate5,
                ValueRate6 = item.ValueRate6,
                Company = company,
                ValidationStatus = item.ValidationStatus.Wrap(context),
                ValidationDetail = item.ValidationDetail,
                ReceivingDate = receivingDate,
            };
        }
    }
}
