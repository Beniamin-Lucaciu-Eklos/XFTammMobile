using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnterLpRequestSampleData
    {
        public static readonly DateTime DefaultStartDate = new DateTime(2019, 10, 1, 0, 0, 0);
        public static readonly DateTime DefaultEndDate = new DateTime(2024, 3, 14, 0, 0, 0);

        public string CompanyInternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string MeterSerialNumber { get; set; }

        public DateTime? StartDate { get; set; }

        public MdmQuarterHourLoadProfileMeasureType[] Measures { get; set; }

        public DateTime? EndDate { get; set; }

        public Type ExpectedType { get; set; }

        //public static IEnumerable<object[]> Parameters =>
        //new List<object[]>
        //{
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with 2 Measure types: Ok"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, null, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation: missing Measures", Description = "Intentionally failing, need to change CommandV1HesEnelTwoBeatRepository"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveExport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveExport: Ko, wrong SupplyPoint"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveImport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveImport: Ko, wrong SupplyPoint"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveExport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveExport: Ko, wrong SupplyPoint"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveImport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveImport: Ko, wrong SupplyPoint"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyExport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyExport: Ko, wrong SupplyPoint"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, EndDate, typeof(InternalCommandHesV1) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyImport: Ok"
        //    new object[] { "00D4", "S_IT005E00053283", "08T9M5C2416604029", StartDate, new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, EndDate, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyImport: Ko, wrong supplyPoint"
        //};
    }

    public class EnterLpRequestTheoryData : TheoryData<EnterLpRequestSampleData>
    {
        public EnterLpRequestTheoryData()
        {
            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });
            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(InternalCommandHesV1),
            });

            Add(new EnterLpRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "S_IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                StartDate = EnterLpRequestSampleData.DefaultStartDate,
                Measures = new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import },
                EndDate = EnterLpRequestSampleData.DefaultEndDate,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException),
            });

        }
    }
}
