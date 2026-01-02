using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnterMeterRemoveRequestSampleData
    {
        public string CompanyInternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string MeterSerialNumber { get; set; }

        public Type ExpectedType { get; set; }

        //public static IEnumerable<object[]> Parameters =>
        //new List<object[]>
        //{
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", typeof(InternalCommandHesV1) }, // TestName = "RemoveMeter_EnterRequest: Ok parameters"
        //    new object[] { "00D4", "IT005E00053283", null, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "RemoveMeter_EnterRequest: missing SerialNumber"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", typeof(System.Xml.Schema.XmlSchemaValidationException) }, //, TestName = "RemoveMeter_EnterRequest: wrong SupplyPoint"
        //    new object[] { "00D4", null, "08T9M5C2416604029", typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_EnterMeterRemove_Validation: missing SupplyPoint")]
        //    new object[] { null, "IT005E00053283", "08T9M5C2416604029", typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "RemoveMeter_EnterRequest: missing companyInternalId"
        //};
    }

    public class EnterMeterRemoveRequestTheoryData : TheoryData<EnterMeterRemoveRequestSampleData>
    {
        public EnterMeterRemoveRequestTheoryData()
        {
            Add(new EnterMeterRemoveRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                ExpectedType = typeof(InternalCommandHesV1)
            });// TestName = "RemoveMeter_EnterRequest: Ok parameters"

            Add(new EnterMeterRemoveRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = null,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });// TestName = "RemoveMeter_EnterRequest: missing SerialNumber"

            Add(new EnterMeterRemoveRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });// TestName = "RemoveMeter_EnterRequest: wrong SupplyPoint"

            Add(new EnterMeterRemoveRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = null,
                MeterSerialNumber = "08T9M5C2416604029",
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });// TestName = "BEAT_Xml_EnterMeterRemove_Validation: missing SupplyPoint")]"

            Add(new EnterMeterRemoveRequestSampleData()
            {
                CompanyInternalId = null,
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                ExpectedType = typeof(InternalCommandHesV1)
            });// RemoveMeter_EnterRequest: missing companyInternalId allowed
        }
    }
}
