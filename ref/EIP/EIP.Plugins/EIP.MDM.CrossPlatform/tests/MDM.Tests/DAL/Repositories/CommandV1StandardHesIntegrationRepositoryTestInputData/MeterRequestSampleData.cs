using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class MeterRequestCreateSampleData
    {
        public string CompanyInternalId { get; set; }

        public string MeterSerialNumber { get; set; }

        public MdmDeviceStatusKind? DeviceStatus { get; set; }

        public Type ExpectedType { get; set; }
    }

    public class MeterRequestCreateForStandardHesIntegrationTheoryData : TheoryData<MeterRequestCreateSampleData>
    {
        public MeterRequestCreateForStandardHesIntegrationTheoryData()
        {
            Add(new MeterRequestCreateSampleData()
            {
                CompanyInternalId = SampleORM.SampleIDN,
                MeterSerialNumber = "08T9M5C2416604029",
                DeviceStatus = MdmDeviceStatusKind.Available,
                ExpectedType = typeof(InternalCommandHesV1)
            });

            Add(new MeterRequestCreateSampleData()
            {
                CompanyInternalId = SampleORM.SampleIDN,
                DeviceStatus = MdmDeviceStatusKind.Available,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });
        }
    }
}
